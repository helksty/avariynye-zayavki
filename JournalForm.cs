using System.Data;

namespace ReuEmergency;

/// <summary>Режим окна со списком аварий: каждый режим показывает только нужные роли кнопки.</summary>
public enum JournalMode { Journal, Assign, Work, Close, Acts }

/// <summary>
/// Список аварий. Режим определяет заголовок, набор статусов в таблице и единственные
/// доступные кнопки: журнал (диспетчер), назначение и закрытие (мастер),
/// просмотр актов (мастер), мои аварии (исполнитель).
/// </summary>
public partial class JournalForm : Form
{
    private Employee _user = null!;
    private JournalMode _mode;
    private bool _loading;
    private static readonly Color OverdueColor = Color.FromArgb(255, 205, 210);

    public JournalForm()
    {
        InitializeComponent();
    }

    public JournalForm(Employee user, JournalMode mode) : this()
    {
        _user = user;
        _mode = mode;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;
        ConfigureMode();
        LoadData();
    }

    private void ConfigureMode()
    {
        btnAction1.Visible = false;
        btnAction2.Visible = false;
        pnlFilter.Visible = false;
        switch (_mode)
        {
            case JournalMode.Journal:
                Text = lblTitle.Text = "Журнал аварий";
                lblHint.Text = "Все аварии участка. Список можно отфильтровать по статусу. " +
                               "Строки, выделенные розовым цветом, просрочены.";
                pnlFilter.Visible = true;
                _loading = true;
                cbStatus.Items.Add("Все");
                foreach (DataRow r in Repository.GetStatuses().Rows) cbStatus.Items.Add(r["name"].ToString()!);
                cbStatus.SelectedIndex = 0;
                _loading = false;
                break;
            case JournalMode.Assign:
                Text = lblTitle.Text = "Назначение исполнителя";
                lblHint.Text = "Выберите аварию со статусом «Принята» или «Назначена» и нажмите «Назначить исполнителя».";
                btnAction1.Text = "Назначить исполнителя";
                btnAction1.Visible = true;
                break;
            case JournalMode.Work:
                Text = lblTitle.Text = "Мои аварии";
                lblHint.Text = "Выберите назначенную аварию и нажмите «Взять в работу». " +
                               "После окончания работ выберите аварию и нажмите «Отметить «Устранена»».";
                btnAction1.Text = "Взять в работу";
                btnAction2.Text = "Отметить «Устранена»";
                btnAction1.Visible = btnAction2.Visible = true;
                break;
            case JournalMode.Close:
                Text = lblTitle.Text = "Закрытие аварии";
                lblHint.Text = "В списке аварии со статусом «Устранена». Выберите аварию и нажмите «Закрыть аварию (акт)».";
                btnAction1.Text = "Закрыть аварию (акт)";
                btnAction1.Visible = true;
                break;
            case JournalMode.Acts:
                Text = lblTitle.Text = "Просмотр актов";
                lblHint.Text = "Закрытые аварии, по которым оформлен акт. Выберите аварию и нажмите «Показать акт».";
                btnAction1.Text = "Показать акт";
                btnAction1.Visible = true;
                break;
        }
        // Без панели фильтра таблица занимает освободившееся место
        int top = pnlFilter.Visible ? 115 : 80;
        dgv.SetBounds(15, top, 1070, 485 - top);
    }

    private void LoadData()
    {
        try
        {
            string[]? statuses = _mode switch
            {
                JournalMode.Assign => new[] { "Принята", "Назначена" },
                JournalMode.Work => new[] { "Назначена", "В работе" },
                JournalMode.Close => new[] { "Устранена" },
                JournalMode.Acts => new[] { "Закрыта" },
                _ => cbStatus.SelectedIndex > 0 ? new[] { cbStatus.SelectedItem!.ToString()! } : null
            };
            int? executorId = _mode == JournalMode.Work ? _user.Id : null;   // исполнитель видит только свои аварии
            dgv.DataSource = Repository.GetEmergencies(statuses, executorId);
        }
        catch (Exception ex) { Ui.Error("Не удалось загрузить данные:\n" + ex.Message); }
    }

    private void cbStatus_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loading) LoadData();
    }

    // Заголовки столбцов и подсветка просроченных строк
    private void dgv_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        var headers = new Dictionary<string, string>
        {
            ["id_emergency"] = "№", ["created_at"] = "Принята", ["address"] = "Адрес", ["place"] = "Место",
            ["emergency_type"] = "Вид аварии", ["priority"] = "Срочность", ["status"] = "Статус",
            ["deadline"] = "Срок устранения", ["resident"] = "Заявитель", ["executor"] = "Исполнитель"
        };
        foreach (DataGridViewColumn c in dgv.Columns)
        {
            if (headers.TryGetValue(c.Name, out var title)) c.HeaderText = title;
            else c.Visible = false;   // служебные столбцы id_executor и is_overdue
        }
        if (dgv.Columns.Contains("id_emergency")) dgv.Columns["id_emergency"]!.FillWeight = 25;
        if (dgv.Columns.Contains("created_at")) dgv.Columns["created_at"]!.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        if (dgv.Columns.Contains("deadline")) dgv.Columns["deadline"]!.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

        // Просроченные аварии (срок прошёл, работы не завершены) выделяются розовым цветом
        foreach (DataGridViewRow row in dgv.Rows)
        {
            if (row.DataBoundItem is DataRowView v && Emergency.FromRow(v.Row).IsOverdue())
                row.DefaultCellStyle.BackColor = OverdueColor;
        }
    }

    // Выбранная авария: номер, статус и краткое описание для заголовков диалогов
    private (int Id, string Status, string Info)? Selected()
    {
        if (dgv.CurrentRow?.DataBoundItem is not DataRowView v)
        {
            Ui.Info("Выберите аварию в таблице.");
            return null;
        }
        int id = Convert.ToInt32(v["id_emergency"]);
        string info = $"Авария № {id}: {v["emergency_type"]}\r\n{v["address"]}, {v["place"]}";
        return (id, v["status"].ToString()!, info);
    }

    private void btnAction1_Click(object? sender, EventArgs e)
    {
        if (Selected() is not { } sel) return;
        switch (_mode)
        {
            case JournalMode.Assign:
            {
                if (sel.Status != "Принята" && sel.Status != "Назначена")
                {
                    Ui.Error("Назначить исполнителя можно только для принятой или назначенной аварии.");
                    return;
                }
                using var f = new AssignForm(sel.Id, sel.Info);
                if (f.ShowDialog(this) == DialogResult.OK) LoadData();
                break;
            }
            case JournalMode.Work:
            {
                if (sel.Status != "Назначена")
                {
                    Ui.Error("Взять в работу можно только назначенную аварию.");
                    return;
                }
                ((Executor)_user).MarkInWork(sel.Id);
                LoadData();
                break;
            }
            case JournalMode.Close:
            {
                if (Repository.GetEmergencyState(sel.Id).Status != EmergencyStatus.Fixed)
                {
                    Ui.Error("Закрыть можно только устранённую аварию.");
                    return;
                }
                using var f = new CloseForm(sel.Id, sel.Info);
                if (f.ShowDialog(this) == DialogResult.OK) LoadData();
                break;
            }
            case JournalMode.Acts:
            {
                using var f = new ActForm(sel.Id);
                f.ShowDialog(this);
                break;
            }
        }
    }

    private void btnAction2_Click(object? sender, EventArgs e)
    {
        // Вторая кнопка есть только в режиме «Мои аварии»: отметка об устранении
        if (Selected() is not { } sel) return;
        if (sel.Status != "В работе")
        {
            Ui.Error("Отметить устранение можно только для аварии в работе.");
            return;
        }
        ((Executor)_user).MarkFixed(sel.Id);
        LoadData();
    }

    private void btnCloseWindow_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
