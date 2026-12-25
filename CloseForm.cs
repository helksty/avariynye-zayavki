using System.ComponentModel;

namespace ReuEmergency;

/// <summary>Диалог закрытия аварии: причина, выполненные работы и материалы акта.</summary>
public partial class CloseForm : Form
{
    private int _emergencyId;
    private readonly BindingList<ActMaterial> _materials = new();

    public CloseForm()
    {
        InitializeComponent();
    }

    public CloseForm(int emergencyId, string info) : this()
    {
        _emergencyId = emergencyId;
        lblInfo.Text = info;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;
        dgvMaterials.DataSource = _materials;
        dgvMaterials.Columns["MaterialId"]!.Visible = false;
        dgvMaterials.Columns["Name"]!.HeaderText = "Материал";
        dgvMaterials.Columns["Quantity"]!.HeaderText = "Количество";
        try
        {
            cbMaterial.DataSource = Repository.GetMaterials();
            cbMaterial.DisplayMember = "title"; cbMaterial.ValueMember = "id_material";
        }
        catch (Exception ex) { Ui.Error("Не удалось загрузить материалы:\n" + ex.Message); }
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (cbMaterial.SelectedValue == null) return;
        int id = Convert.ToInt32(cbMaterial.SelectedValue);
        // Пара «акт – материал» уникальна (первичный ключ таблицы ActMaterial)
        if (_materials.Any(m => m.MaterialId == id))
        {
            Ui.Error("Материал уже добавлен в акт.");
            return;
        }
        _materials.Add(new ActMaterial
        {
            MaterialId = id,
            Name = ((System.Data.DataRowView)cbMaterial.SelectedItem!)["title"].ToString()!,
            Quantity = numQty.Value
        });
    }

    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (dgvMaterials.CurrentRow?.DataBoundItem is ActMaterial m) _materials.Remove(m);
    }

    private void btnOk_Click(object? sender, EventArgs e)
    {
        if (txtCause.Text.Trim().Length < 5)
        {
            Ui.Error("Укажите причину аварии (не менее 5 символов).");
            return;
        }
        if (txtWork.Text.Trim().Length < 5)
        {
            Ui.Error("Опишите выполненные работы (не менее 5 символов).");
            return;
        }
        try
        {
            Repository.CloseEmergency(_emergencyId, txtCause.Text.Trim(), txtWork.Text.Trim(), _materials.ToList());
            Ui.Info("Акт оформлен, авария закрыта.");
            DialogResult = DialogResult.OK;
        }
        catch (InvalidOperationException ex) { Ui.Error(ex.Message); }
        catch (Exception ex) { Ui.Error("Не удалось закрыть аварию:\n" + ex.Message); }
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
    }
}
