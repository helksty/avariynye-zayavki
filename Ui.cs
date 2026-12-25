namespace ReuEmergency;

/// <summary>Стандартные сообщения пользователю.</summary>
static class Ui
{
    public static void Error(string text) =>
        MessageBox.Show(text, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Info(string text) =>
        MessageBox.Show(text, "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
