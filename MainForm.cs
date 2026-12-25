namespace ReuEmergency;

/// <summary>
/// Главная кнопочная форма. Поле «Роль» и описание функций заполняются автоматически
/// по роли вошедшего сотрудника, кнопки чужих функций заблокированы.
/// </summary>
public partial class MainForm : Form
{
    private Employee _user = null!;

    // Конструктор без параметров нужен конструктору форм Visual Studio
    public MainForm()
    {
        InitializeComponent();
    }

    public MainForm(Employee user) : this()
    {
        _user = user;
        txtUser.Text = user.FullName;
        txtRole.Text = user.RoleTitle;
        txtRoleInfo.Text = user.RoleDescription;

        btnRegister.Enabled = user.CanRegister;
        btnJournal.Enabled = user.CanJournal;
        btnAssign.Enabled = user.CanAssign;
        btnWork.Enabled = user.CanWork;
        btnClose.Enabled = user.CanClose;
        btnActs.Enabled = user.CanShowAct;
        btnReport.Enabled = user.CanReport;
    }

    private void btnRegister_Click(object? sender, EventArgs e)
    {
        using var f = new EmergencyForm(_user);
        f.ShowDialog(this);
    }

    private void OpenJournal(JournalMode mode)
    {
        using var f = new JournalForm(_user, mode);
        f.ShowDialog(this);
    }

    private void btnJournal_Click(object? sender, EventArgs e) => OpenJournal(JournalMode.Journal);
    private void btnAssign_Click(object? sender, EventArgs e) => OpenJournal(JournalMode.Assign);
    private void btnWork_Click(object? sender, EventArgs e) => OpenJournal(JournalMode.Work);
    private void btnClose_Click(object? sender, EventArgs e) => OpenJournal(JournalMode.Close);
    private void btnActs_Click(object? sender, EventArgs e) => OpenJournal(JournalMode.Acts);

    private void btnReport_Click(object? sender, EventArgs e)
    {
        using var f = new ReportForm();
        f.ShowDialog(this);
    }

    private void btnExit_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
