using System.Data;
using Microsoft.Data.SqlClient;
using static ReuEmergency.Db;

namespace ReuEmergency;

/// <summary>
/// Все запросы приложения к базе данных собраны в одном месте.
/// Формы вызывают эти методы и не работают с SQL напрямую.
/// </summary>
public static class Repository
{
    // ---------- Справочники для выпадающих списков ----------
    public static DataTable GetHouses() => Query(@"
        SELECT id_house, street + N', д. ' + house_number AS title
        FROM House ORDER BY street, house_number");

    // Заявитель необязателен, поэтому форма добавляет пустой пункт списка
    public static DataTable GetResidents() => Query(@"
        SELECT r.id_resident,
               r.full_name + N' (' + h.street + N', д. ' + h.house_number
                           + N', кв. ' + CAST(a.number AS NVARCHAR(10)) + N')' AS title
        FROM Resident r
        JOIN Apartment a ON a.id_apartment = r.id_apartment
        JOIN House h ON h.id_house = a.id_house
        ORDER BY r.full_name");

    public static DataTable GetEmergencyTypes() => Query(@"
        SELECT t.id_type,
               t.name + N' (' + p.name + N', ' + CAST(t.normative_hours AS NVARCHAR(10)) + N' ч)' AS title
        FROM EmergencyType t
        JOIN Priority p ON p.id_priority = t.id_priority
        ORDER BY p.id_priority, t.name");

    public static DataTable GetDispatchers() => Query(@"
        SELECT e.id_employee, e.full_name
        FROM Employee e JOIN Role ro ON ro.id_role = e.id_role
        WHERE ro.title = N'Диспетчер АДС' ORDER BY e.full_name");

    // Исполнители: слесари, электромонтёры и кровельщики
    public static DataTable GetExecutors() => Query(@"
        SELECT e.id_employee, e.full_name + N' (' + ro.title + N')' AS title
        FROM Employee e JOIN Role ro ON ro.id_role = e.id_role
        WHERE ro.title IN (N'Слесарь-сантехник', N'Электромонтёр', N'Кровельщик')
        ORDER BY e.full_name");

    public static DataTable GetMaterials() =>
        Query("SELECT id_material, name + N', ' + unit AS title FROM Material ORDER BY name");

    public static DataTable GetStatuses() =>
        Query("SELECT id_status, name FROM Status ORDER BY id_status");

    // ---------- Аварии ----------
    // Список аварий для таблицы. statuses – какие статусы показывать (null – все).
    // executorId заполняется для исполнителя: он видит только свои аварии.
    public static DataTable GetEmergencies(IEnumerable<string>? statuses, int? executorId = null)
    {
        var sql = "SELECT * FROM v_EmergencyOverview WHERE 1 = 1";
        var ps = new List<SqlParameter>();
        var list = statuses?.ToList();
        if (list != null && list.Count > 0)
        {
            var names = new List<string>();
            for (int i = 0; i < list.Count; i++)
            {
                names.Add("@s" + i);
                ps.Add(P("@s" + i, list[i]));
            }
            sql += " AND status IN (" + string.Join(", ", names) + ")";
        }
        if (executorId != null) { sql += " AND id_executor = @e"; ps.Add(P("@e", executorId)); }
        return Query(sql + " ORDER BY is_overdue DESC, deadline", ps.ToArray());
    }

    // ---------- Вход в приложение ----------
    // В базе хранится SHA-256 хеш пароля, сам пароль не хранится.
    public static Employee? Authenticate(string login, string password)
    {
        var t = Query(@"
            SELECT e.id_employee, e.full_name, e.login, ro.title
            FROM Employee e JOIN Role ro ON ro.id_role = e.id_role
            WHERE e.login = @l
              AND e.password_hash = CONVERT(CHAR(64), HASHBYTES('SHA2_256', @p), 2)",
            P("@l", login), P("@p", password));
        if (t.Rows.Count == 0) return null;
        var row = t.Rows[0];
        return Employee.Create(Convert.ToInt32(row["id_employee"]),
            row["full_name"].ToString()!, row["login"].ToString()!, row["title"].ToString()!);
    }

    // ---------- Акт ----------
    public static DataTable GetActHeader(int emergencyId) => Query(@"
        SELECT a.id_act, a.completed_at, a.cause, a.comment,
               o.address, o.place, o.emergency_type, o.executor
        FROM Act a JOIN v_EmergencyOverview o ON o.id_emergency = a.id_emergency
        WHERE a.id_emergency = @id", P("@id", emergencyId));

    public static DataTable GetActMaterials(int actId) => Query(@"
        SELECT m.name AS [Материал], m.unit AS [Ед. изм.], am.quantity AS [Количество]
        FROM ActMaterial am JOIN Material m ON m.id_material = am.id_material
        WHERE am.id_act = @a", P("@a", actId));

    // ---------- Изменение данных ----------
    // Регистрация аварии: срок устранения рассчитывает хранимая процедура
    // по нормативу вида аварии
    public static int RegisterEmergency(int houseId, int? residentId, int typeId,
                                        string place, string description, int dispatcherId)
    {
        var id = Scalar("EXEC usp_RegisterEmergency @h, @r, @t, @p, @d, @disp",
            P("@h", houseId), P("@r", residentId), P("@t", typeId),
            P("@p", place), P("@d", description), P("@disp", dispatcherId));
        return Convert.ToInt32(id);
    }

    // Назначение исполнителя (статус становится «Назначена»)
    public static void AssignExecutor(int emergencyId, int executorId) =>
        Execute("EXEC usp_AssignExecutor @req, @ex", P("@req", emergencyId), P("@ex", executorId));

    public static void SetStatus(int emergencyId, EmergencyStatus status) =>
        Execute("UPDATE Emergency SET id_status = @st WHERE id_emergency = @id",
            P("@st", (int)status), P("@id", emergencyId));

    // Текущий статус и исполнитель аварии (нужны для проверок перед действиями)
    public static (EmergencyStatus Status, bool HasExecutor) GetEmergencyState(int emergencyId)
    {
        var t = Query("SELECT id_status, id_executor FROM Emergency WHERE id_emergency = @id",
            P("@id", emergencyId));
        var row = t.Rows[0];
        return ((EmergencyStatus)Convert.ToInt32(row["id_status"]),
                row["id_executor"] != DBNull.Value);
    }

    // Закрытие аварии: акт + материалы + статус «Закрыта» одной транзакцией.
    // Если любой шаг завершится ошибкой, изменения откатятся полностью.
    public static void CloseEmergency(int emergencyId, string cause, string comment,
                                      List<ActMaterial> materials)
    {
        if (GetEmergencyState(emergencyId).Status != EmergencyStatus.Fixed)
            throw new InvalidOperationException("Закрыть можно только устранённую аварию.");

        using var conn = new SqlConnection(ConnectionString);
        conn.Open();
        using var tran = conn.BeginTransaction();
        try
        {
            var cmd = new SqlCommand(@"
                INSERT INTO Act(id_emergency, completed_at, cause, comment)
                OUTPUT INSERTED.id_act
                VALUES (@req, GETDATE(), @cause, @c)", conn, tran);
            cmd.Parameters.AddWithValue("@req", emergencyId);
            cmd.Parameters.AddWithValue("@cause", cause);
            cmd.Parameters.AddWithValue("@c", string.IsNullOrWhiteSpace(comment)
                ? DBNull.Value : comment);
            int actId = (int)cmd.ExecuteScalar()!;

            foreach (var m in materials)
            {
                var mc = new SqlCommand(
                    "INSERT INTO ActMaterial(id_act, id_material, quantity) VALUES (@a, @m, @q)",
                    conn, tran);
                mc.Parameters.AddWithValue("@a", actId);
                mc.Parameters.AddWithValue("@m", m.MaterialId);
                mc.Parameters.AddWithValue("@q", m.Quantity);
                mc.ExecuteNonQuery();
            }

            var uc = new SqlCommand(
                "UPDATE Emergency SET id_status = @st WHERE id_emergency = @id", conn, tran);
            uc.Parameters.AddWithValue("@st", (int)EmergencyStatus.Closed);
            uc.Parameters.AddWithValue("@id", emergencyId);
            uc.ExecuteNonQuery();

            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    // ---------- Отчёты ----------
    public static DataTable GetStatusReport() => Query(
        "SELECT status AS [Статус], COUNT(*) AS [Количество] FROM v_EmergencyOverview " +
        "GROUP BY status ORDER BY COUNT(*) DESC");

    public static DataTable GetOverdueEmergencies() => Query(@"
        SELECT id_emergency AS [№], address AS [Адрес], emergency_type AS [Вид аварии],
               priority AS [Срочность], status AS [Статус], deadline AS [Срок]
        FROM v_EmergencyOverview WHERE is_overdue = 1 ORDER BY deadline");
}
