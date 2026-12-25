using System.Data;

namespace ReuEmergency;

/// <summary>Просмотр акта аварийного ремонта.</summary>
public partial class ActForm : Form
{
    private int _emergencyId;

    public ActForm()
    {
        InitializeComponent();
    }

    public ActForm(int emergencyId) : this()
    {
        _emergencyId = emergencyId;
        Text = $"Акт аварийного ремонта — авария № {emergencyId}";
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;
        try
        {
            var t = Repository.GetActHeader(_emergencyId);
            if (t.Rows.Count == 0) { txtHeader.Text = "Акт по этой аварии не найден."; return; }
            var r = t.Rows[0];
            txtHeader.Text =
                $"АКТ № {r["id_act"]} аварийного ремонта\r\n\r\n" +
                $"Дата устранения: {Convert.ToDateTime(r["completed_at"]):dd.MM.yyyy HH:mm}\r\n" +
                $"Адрес: {r["address"]}\r\n" +
                $"Место: {r["place"]}\r\n" +
                $"Вид аварии: {r["emergency_type"]}\r\n" +
                $"Исполнитель: {r["executor"]}\r\n" +
                $"Причина аварии: {r["cause"]}\r\n" +
                $"Выполненные работы: {r["comment"]}";
            var materials = Repository.GetActMaterials(Convert.ToInt32(r["id_act"]));
            dgvMaterials.DataSource = materials;
            if (materials.Rows.Count == 0)
                lblMaterials.Text = "Использованные материалы: не указаны";
        }
        catch (Exception ex) { Ui.Error("Не удалось загрузить акт:\n" + ex.Message); }
    }

    private void btnClose_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
