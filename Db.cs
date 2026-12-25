using System.Data;
using Microsoft.Data.SqlClient;

namespace ReuEmergency;

/// <summary>
/// Подключение к базе данных emergency и выполнение запросов.
/// Параметры всегда передаются через SqlParameter (защита от SQL-инъекций).
/// </summary>
public static class Db
{
    // Экземпляр SQL Server Express: localhost\SQLEXPRESS
    public const string ConnectionString =
        "Server=localhost\\SQLEXPRESS;Database=emergency;Trusted_Connection=True;TrustServerCertificate=True;";

    public static SqlParameter P(string name, object? value) =>
        new SqlParameter(name, value ?? DBNull.Value);

    // Запрос SELECT: возвращает таблицу
    public static DataTable Query(string sql, params SqlParameter[] ps)
    {
        using var conn = new SqlConnection(ConnectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddRange(ps);
        var table = new DataTable();
        new SqlDataAdapter(cmd).Fill(table);
        return table;
    }

    // Команда изменения данных: возвращает число затронутых строк
    public static int Execute(string sql, params SqlParameter[] ps)
    {
        using var conn = new SqlConnection(ConnectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddRange(ps);
        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    // Запрос, возвращающий одно значение
    public static object? Scalar(string sql, params SqlParameter[] ps)
    {
        using var conn = new SqlConnection(ConnectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddRange(ps);
        conn.Open();
        return cmd.ExecuteScalar();
    }
}
