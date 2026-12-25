namespace ReuEmergency;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        // Сначала окно входа, затем главная кнопочная форма
        using var login = new LoginForm();
        if (login.ShowDialog() != DialogResult.OK || login.User == null) return;
        Application.Run(new MainForm(login.User));
    }
}
