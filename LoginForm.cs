namespace ReuEmergency;

/// <summary>Окно входа по логину и паролю; роль определяется по логину.</summary>
public partial class LoginForm : Form
{
    public Employee? User { get; private set; }

    public LoginForm()
    {
        InitializeComponent();
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrEmpty(txtPassword.Text))
        {
            Ui.Error("Введите логин и пароль.");
            return;
        }
        try
        {
            var user = Repository.Authenticate(txtLogin.Text.Trim(), txtPassword.Text);
            if (user == null)
            {
                Ui.Error("Неверный логин или пароль.");
                txtPassword.Clear();
                return;
            }
            User = user;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Ui.Error("Не удалось подключиться к базе данных. Проверьте строку подключения в Db.cs.\n\n" + ex.Message);
        }
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
    }
}
