namespace ReuEmergency;

/// <summary>Диалог назначения исполнителя (мастер участка).</summary>
public partial class AssignForm : Form
{
    private int _emergencyId;

    public AssignForm()
    {
        InitializeComponent();
    }

    public AssignForm(int emergencyId, string info) : this()
    {
        _emergencyId = emergencyId;
        lblInfo.Text = info;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;
        try
        {
            cbExecutor.DataSource = Repository.GetExecutors();
            cbExecutor.DisplayMember = "title"; cbExecutor.ValueMember = "id_employee";
        }
        catch (Exception ex) { Ui.Error("Не удалось загрузить список исполнителей:\n" + ex.Message); }
    }

    private void btnOk_Click(object? sender, EventArgs e)
    {
        if (cbExecutor.SelectedValue == null)
        {
            Ui.Error("Выберите исполнителя.");
            return;
        }
        try
        {
            Repository.AssignExecutor(_emergencyId, Convert.ToInt32(cbExecutor.SelectedValue));
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { Ui.Error("Не удалось назначить исполнителя:\n" + ex.Message); }
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
    }
}
