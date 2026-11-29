using CurrencyExchange.Client.Dialogs;
using CurrencyExchange.Client.Forms;
using CurrencyExchange.Client.Networking;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Enums;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;

namespace CurrencyExchange.Client.Tabs;

public sealed class OperationsTab : UserControl
{
    private readonly ApiClient _api;
    private readonly UserDto _user;

    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoGenerateColumns = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false
    };

    private readonly DateTimePicker _from = new() { Format = DateTimePickerFormat.Short, Width = 130 };
    private readonly DateTimePicker _to = new() { Format = DateTimePickerFormat.Short, Width = 130 };
    private readonly ComboBox _currencyFilter = new() { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _typeFilter = new() { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _search = new() { Width = 220, PlaceholderText = "Клиент / комментарий / оператор" };
    private readonly CheckBox _showVoided = new() { Text = "Показать аннулированные", AutoSize = true, Checked = true, Padding = new Padding(6, 8, 0, 0) };
    private readonly Button _loadBtn = new() { Text = "Показать", AutoSize = true, MinimumSize = new Size(100, 32) };
    private readonly Button _addBtn = new() { Text = "Новая операция", AutoSize = true, MinimumSize = new Size(140, 32) };
    private readonly Button _voidBtn = new() { Text = "Аннулировать", AutoSize = true, MinimumSize = new Size(130, 32) };
    private readonly Button _printReceiptBtn = new() { Text = "Печать квитанции", AutoSize = true, MinimumSize = new Size(150, 32) };

    private readonly FlowLayoutPanel _toolbar = new()
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        Padding = new Padding(6, 6, 6, 4),
        WrapContents = true
    };

    private List<ExchangeRateDto> _rates = new();
    private bool _opAscending = true;
    private string _opLastSorted = "";

    public OperationsTab(ApiClient api, UserDto user)
    {
        _api = api;
        _user = user;
        _from.Value = DateTime.Today.AddDays(-30);
        _to.Value = DateTime.Today;

        BuildColumns();
        BuildToolbar();

        _grid.RowPrePaint += (_, e) =>
        {
            if (e.RowIndex >= 0 && _grid.Rows[e.RowIndex].DataBoundItem is OperationDto op && op.IsVoided)
            {
                _grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Gray;
                _grid.Rows[e.RowIndex].DefaultCellStyle.Font = new Font(_grid.Font, FontStyle.Strikeout);
            }
        };

        _grid.ColumnHeaderMouseClick += (_, e) => SortOperations(e.ColumnIndex);

        _loadBtn.Click += async (_, _) => await LoadAsync();
        _addBtn.Click += async (_, _) => await AddAsync();
        _voidBtn.Click += async (_, _) => await VoidAsync();
        _printReceiptBtn.Click += async (_, _) => await PrintReceiptAsync();
        _showVoided.CheckedChanged += async (_, _) => await LoadAsync();

        _voidBtn.Enabled = _user.RoleName == RoleNames.Administrator;

        Controls.Add(_grid);
        Controls.Add(_toolbar);
        Load += async (_, _) => await InitialLoadAsync();
    }

    private void BuildToolbar()
    {
        _toolbar.Controls.Add(new Label { Text = "С:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
        _toolbar.Controls.Add(_from);
        _toolbar.Controls.Add(new Label { Text = "по:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
        _toolbar.Controls.Add(_to);
        _toolbar.Controls.Add(new Label { Text = "Валюта:", AutoSize = true, Padding = new Padding(6, 8, 0, 0) });
        _toolbar.Controls.Add(_currencyFilter);
        _toolbar.Controls.Add(new Label { Text = "Тип:", AutoSize = true, Padding = new Padding(6, 8, 0, 0) });
        _toolbar.Controls.Add(_typeFilter);
        _toolbar.Controls.Add(_search);
        _toolbar.Controls.Add(_showVoided);
        _toolbar.Controls.Add(_loadBtn);
        _toolbar.Controls.Add(_addBtn);
        _toolbar.Controls.Add(_voidBtn);
        _toolbar.Controls.Add(_printReceiptBtn);
    }

    private void BuildColumns()
    {
        void AddCol(string name, string header, int width)
        {
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = name,
                HeaderText = header,
                Width = width,
                Resizable = DataGridViewTriState.True,
                SortMode = DataGridViewColumnSortMode.Programmatic
            });
        }

        AddCol(nameof(OperationDto.OperationNumber), "Номер", 140);
        AddCol(nameof(OperationDto.CreatedAt), "Дата/время", 150);
        AddCol(nameof(OperationDto.ClientFullName), "Клиент", 200);
        AddCol(nameof(OperationDto.Type), "Тип", 100);
        AddCol(nameof(OperationDto.CurrencyCode), "Валюта", 80);
        AddCol(nameof(OperationDto.Amount), "Сумма", 100);
        AddCol(nameof(OperationDto.Rate), "Курс", 100);
        AddCol(nameof(OperationDto.AmountByn), "Сумма BYN", 110);
        AddCol(nameof(OperationDto.UserLogin), "Оператор", 120);

        _grid.Columns.Add(new DataGridViewCheckBoxColumn
        {
            DataPropertyName = nameof(OperationDto.IsVoided),
            HeaderText = "Аннул.",
            Width = 70,
            Resizable = DataGridViewTriState.True,
            SortMode = DataGridViewColumnSortMode.Programmatic
        });

        AddCol(nameof(OperationDto.Comment), "Комментарий", 200);

        _grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            var prop = _grid.Columns[e.ColumnIndex].DataPropertyName;

            if (prop == nameof(OperationDto.Type))
            {
                if (e.Value is OperationType t)
                    e.Value = t == OperationType.Buy ? "Покупка" : "Продажа";
                else if (e.Value is string s)
                    e.Value = s == "Buy" ? "Покупка" : "Продажа";
                e.FormattingApplied = true;
            }
            else if (prop == nameof(OperationDto.CreatedAt))
            {
                if (e.Value is DateTime dt)
                    e.Value = dt.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
                else if (e.Value is string dateStr && DateTime.TryParse(dateStr, out DateTime parsed))
                    e.Value = parsed.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
                e.FormattingApplied = true;
            }
            else if (prop == nameof(OperationDto.Amount) || prop == nameof(OperationDto.AmountByn))
            {
                if (e.Value is decimal dec)
                    e.Value = dec.ToString("N2");
                else if (e.Value is string numStr && decimal.TryParse(numStr, out decimal parsed))
                    e.Value = parsed.ToString("N2");
                e.FormattingApplied = true;
            }
            else if (prop == nameof(OperationDto.Rate))
            {
                if (e.Value is decimal rate)
                    e.Value = rate.ToString("N4");
                else if (e.Value is string rateStr && decimal.TryParse(rateStr, out decimal parsed))
                    e.Value = parsed.ToString("N4");
                e.FormattingApplied = true;
            }
        };
    }

    private void SortOperations(int columnIndex)
    {
        if (_grid.DataSource is not List<OperationDto> list) return;
        var colName = _grid.Columns[columnIndex].DataPropertyName;
        if (string.IsNullOrEmpty(colName)) return;

        if (_opLastSorted == colName)
            _opAscending = !_opAscending;
        else
        {
            _opLastSorted = colName;
            _opAscending = true;
        }

        var sorted = _opAscending
            ? list.OrderBy(op => GetOpSortKey(op, colName)).ToList()
            : list.OrderByDescending(op => GetOpSortKey(op, colName)).ToList();

        _grid.DataSource = sorted;
    }

    private object GetOpSortKey(OperationDto op, string colName) => colName switch
    {
        nameof(OperationDto.OperationNumber) => op.OperationNumber,
        nameof(OperationDto.CreatedAt) => op.CreatedAt,
        nameof(OperationDto.ClientFullName) => op.ClientFullName ?? "",
        nameof(OperationDto.Type) => op.Type.ToString(),
        nameof(OperationDto.CurrencyCode) => op.CurrencyCode,
        nameof(OperationDto.Amount) => op.Amount,
        nameof(OperationDto.Rate) => op.Rate,
        nameof(OperationDto.AmountByn) => op.AmountByn,
        nameof(OperationDto.UserLogin) => op.UserLogin,
        nameof(OperationDto.IsVoided) => op.IsVoided,
        nameof(OperationDto.Comment) => op.Comment ?? "",
        _ => ""
    };

    private async Task InitialLoadAsync()
    {
        try
        {
            _rates = (await _api.SendAsync<GetRatesResponse>(CommandNames.GetRates, null)).Rates.ToList();

            _currencyFilter.Items.Clear();
            _currencyFilter.Items.Add("(все)");
            foreach (var r in _rates) _currencyFilter.Items.Add(r.CurrencyCode);
            _currencyFilter.SelectedIndex = 0;

            _typeFilter.Items.Clear();
            _typeFilter.Items.Add("(все)");
            _typeFilter.Items.Add("Покупка");
            _typeFilter.Items.Add("Продажа");
            _typeFilter.SelectedIndex = 0;

            await LoadAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task LoadAsync()
    {
        try
        {
            var from = _from.Value.Date.ToUniversalTime();
            var to = _to.Value.Date.AddDays(1).AddSeconds(-1).ToUniversalTime();

            int? currencyId = _currencyFilter.SelectedIndex > 0
                ? _rates[_currencyFilter.SelectedIndex - 1].CurrencyId
                : null;

            OperationType? type = _typeFilter.SelectedIndex switch
            {
                1 => OperationType.Buy,
                2 => OperationType.Sell,
                _ => null
            };

            var resp = await _api.SendAsync<GetOperationsResponse>(
                CommandNames.GetOperations,
                new GetOperationsRequest(
                    from, to,
                    ClientId: null,
                    CurrencyId: currencyId,
                    Type: type,
                    SearchText: string.IsNullOrWhiteSpace(_search.Text) ? null : _search.Text.Trim(),
                    IncludeVoided: _showVoided.Checked,
                    Limit: 2000));

            _grid.DataSource = resp.Operations.ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task AddAsync()
    {
        using var dlg = new CreateOperationForm(_api);
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await LoadAsync();
    }

    private async Task VoidAsync()
    {
        if (_grid.CurrentRow?.DataBoundItem is not OperationDto op) return;
        if (op.IsVoided)
        {
            MessageBox.Show(this, $"Операция уже аннулирована.\nПричина: {op.VoidReason}", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new VoidOperationForm(_api, op);
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await LoadAsync();
    }

    private async Task PrintReceiptAsync()
    {
        if (_grid.CurrentRow?.DataBoundItem is not OperationDto op)
        {
            MessageBox.Show(this, "Выберите операцию в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (op.IsVoided)
        {
            MessageBox.Show(this, "Нельзя распечатать квитанцию для аннулированной операции.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dlg = new ReceiptForm(op);
        dlg.ShowDialog(this);
    }
}
