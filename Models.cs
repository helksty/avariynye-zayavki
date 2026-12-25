using System.Data;

namespace ReuEmergency;

/// <summary>Статусы аварийной заявки (совпадают с id в таблице Status).</summary>
public enum EmergencyStatus { Accepted = 1, Assigned = 2, InWork = 3, Fixed = 4, Closed = 5 }

public class House
{
    public int IdHouse { get; set; }
    public string Street { get; set; } = "";
    public string HouseNumber { get; set; } = "";
    public override string ToString() => $"{Street}, д. {HouseNumber}";
}

public class Apartment
{
    public int IdApartment { get; set; }
    public int Number { get; set; }
}

public class Resident
{
    public int IdResident { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
}

public class EmergencyType
{
    public int IdType { get; set; }
    public string Name { get; set; } = "";
    public string Priority { get; set; } = "";
    public int NormativeHours { get; set; }
    // Срок устранения аварии, зарегистрированной в момент from
    public DateTime GetDeadline(DateTime from) => from.AddHours(NormativeHours);
}

public class Material
{
    public int IdMaterial { get; set; }
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
}

/// <summary>Строка акта: материал и его количество.</summary>
public class ActMaterial
{
    public int MaterialId { get; set; }
    public string Name { get; set; } = "";
    public decimal Quantity { get; set; }
}

public class Act
{
    public int IdAct { get; set; }
    public DateTime CompletedAt { get; set; }
    public string Cause { get; set; } = "";
    public string Comment { get; set; } = "";
    public List<ActMaterial> Materials { get; } = new();
}

public class Emergency
{
    public int IdEmergency { get; set; }
    public DateTime Deadline { get; set; }
    public EmergencyStatus Status { get; set; }

    // Просрочена: срок прошёл, а работы не завершены
    public bool IsOverdue() =>
        Deadline < DateTime.Now
        && Status != EmergencyStatus.Fixed
        && Status != EmergencyStatus.Closed;

    public static EmergencyStatus StatusFromName(string name) => name switch
    {
        "Принята" => EmergencyStatus.Accepted,
        "Назначена" => EmergencyStatus.Assigned,
        "В работе" => EmergencyStatus.InWork,
        "Устранена" => EmergencyStatus.Fixed,
        _ => EmergencyStatus.Closed
    };

    // Создание объекта по строке представления v_EmergencyOverview
    public static Emergency FromRow(DataRow r) => new Emergency
    {
        IdEmergency = Convert.ToInt32(r["id_emergency"]),
        Deadline = Convert.ToDateTime(r["deadline"]),
        Status = StatusFromName(r["status"].ToString()!)
    };
}

/// <summary>Сотрудник предприятия. Права определяются ролью (наследником).</summary>
public abstract class Employee
{
    public int Id { get; }
    public string FullName { get; }
    public string Login { get; }
    public string RoleTitle { get; }

    protected Employee(int id, string fullName, string login, string roleTitle)
    {
        Id = id; FullName = fullName; Login = login; RoleTitle = roleTitle;
    }

    // Описание функций роли: выводится на главной кнопочной форме в поле «Доступные функции»
    public abstract string RoleDescription { get; }

    // Какие кнопки главной формы доступны роли (остальные блокируются)
    public virtual bool CanRegister => false;
    public virtual bool CanJournal => false;
    public virtual bool CanAssign => false;
    public virtual bool CanWork => false;
    public virtual bool CanClose => false;
    public virtual bool CanShowAct => false;
    public virtual bool CanReport => false;

    // По названию должности создаётся объект нужного класса
    public static Employee Create(int id, string fullName, string login, string roleTitle) =>
        roleTitle switch
        {
            "Диспетчер АДС" => new Dispatcher(id, fullName, login, roleTitle),
            "Мастер участка" => new Master(id, fullName, login, roleTitle),
            "Руководитель" => new Manager(id, fullName, login, roleTitle),
            _ => new Executor(id, fullName, login, roleTitle)
        };
}

public class Dispatcher : Employee
{
    public Dispatcher(int id, string n, string l, string r) : base(id, n, l, r) { }
    public override string RoleDescription =>
        "Принимает аварийные заявки по телефону и регистрирует их в системе (срок устранения " +
        "рассчитывается автоматически), просматривает журнал аварий и фильтрует его по статусу.";
    public override bool CanRegister => true;
    public override bool CanJournal => true;

    public int RegisterEmergency(int houseId, int? residentId, int typeId, string place, string description) =>
        Repository.RegisterEmergency(houseId, residentId, typeId, place, description, Id);
}

public class Master : Employee
{
    public Master(int id, string n, string l, string r) : base(id, n, l, r) { }
    public override string RoleDescription =>
        "Назначает исполнителей на принятые аварии, закрывает устранённые аварии актом " +
        "(причина, выполненные работы, материалы) и просматривает оформленные акты.";
    public override bool CanAssign => true;
    public override bool CanClose => true;
    public override bool CanShowAct => true;

    public void AssignExecutor(int emergencyId, int executorId) =>
        Repository.AssignExecutor(emergencyId, executorId);

    public DataTable ControlDeadline() => Repository.GetOverdueEmergencies();

    public void CloseEmergency(int emergencyId, string cause, string comment, List<ActMaterial> materials) =>
        Repository.CloseEmergency(emergencyId, cause, comment, materials);
}

public class Executor : Employee
{
    public Executor(int id, string n, string l, string r) : base(id, n, l, r) { }
    public override string RoleDescription =>
        "Видит только назначенные ему аварии, отмечает начало работ («В работе») " +
        "и их завершение («Устранена»).";
    public override bool CanWork => true;

    public void MarkInWork(int emergencyId) => Repository.SetStatus(emergencyId, EmergencyStatus.InWork);
    public void MarkFixed(int emergencyId) => Repository.SetStatus(emergencyId, EmergencyStatus.Fixed);
}

public class Manager : Employee
{
    public Manager(int id, string n, string l, string r) : base(id, n, l, r) { }
    public override string RoleDescription =>
        "Просматривает отчёт: количество аварий по статусам и список просроченных аварий.";
    public override bool CanReport => true;

    public DataTable BuildReport() => Repository.GetStatusReport();
}
