using System.Data;

namespace ReuEmergency;

/// <summary>Диалог регистрации новой аварии (диспетчер).</summary>
public partial class EmergencyForm : Form
{
    private Employee _user = null!;

    public EmergencyForm()
    {
        InitializeComponent();
    }

    public EmergencyForm(Employee user) : this()
    {
        _user = user;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;
        try
        {
            cbHouse.DataSource = Repository.GetHouses();
            cbHouse.DisplayMember = "title"; cbHouse.ValueMember = "id_house";

            // Заявитель необязателен: аварию могли выявить при обходе
            var residents = Repository.GetResidents();
            var empty = residents.NewRow();
            empty["id_resident"] = DBNull.Value;
            empty["title"] = "— не указан —";
            residents.Rows.InsertAt(empty, 0);
            cbResident.DataSource = residents;
            cbResident.DisplayMember = "title"; cbResident.ValueMember = "id_resident";

            cbType.DataSource = Repository.GetEmergencyTypes();
            cbType.DisplayMember = "title"; cbType.ValueMember = "id_type";
        }
        catch (Exception ex) { Ui.Error("Не удалось загрузить справочники:\n" + ex.Message); }
    }

    private void btnOk_Click(object? sender, EventArgs e)
    {
        // Проверка обязательных полей
        if (string.IsNullOrWhiteSpace(txtPlace.Text) || string.IsNullOrWhiteSpace(txtDescription.Text)
            || cbHouse.SelectedValue == null || cbType.SelectedValue == null)
        {
            Ui.Error("Заполните все обязательные поля.");
            return;
        }
        try
        {
            int? residentId = cbResident.SelectedValue is null or DBNull
                ? null : Convert.ToInt32(cbResident.SelectedValue);
            ((Dispatcher)_user).RegisterEmergency(
                Convert.ToInt32(cbHouse.SelectedValue), residentId, Convert.ToInt32(cbType.SelectedValue),
                txtPlace.Text.Trim(), txtDescription.Text.Trim());
            Ui.Info("Авария зарегистрирована. Срок устранения рассчитан по нормативу вида аварии.");
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { Ui.Error("Не удалось зарегистрировать аварию:\n" + ex.Message); }
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
    }
}
