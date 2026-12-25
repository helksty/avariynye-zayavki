using System.Data;

namespace ReuEmergency;

/// <summary>Отчёт руководителя: аварии по статусам и список просроченных аварий.</summary>
public partial class ReportForm : Form
{
    public ReportForm()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;
        try
        {
            var byStatus = Repository.GetStatusReport();
            int total = byStatus.Rows.Cast<DataRow>().Sum(r => Convert.ToInt32(r["Количество"]));
            lblTotal.Text = $"Всего аварий: {total}";
            dgvStatus.DataSource = byStatus;
            dgvOverdue.DataSource = Repository.GetOverdueEmergencies();
        }
        catch (Exception ex) { Ui.Error("Не удалось построить отчёт:\n" + ex.Message); }
    }

    private void btnClose_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
