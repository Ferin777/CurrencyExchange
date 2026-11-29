using CurrencyExchange.Client.Branding;
using CurrencyExchange.Client.Networking;
using CurrencyExchange.Client.Reporting;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;

namespace CurrencyExchange.Client.Tabs;

public sealed class ReportsTab : UserControl
{
    private readonly ApiClient _api;
    private readonly UserDto _user;

    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoGenerateColumns = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect
    };
    private readonly DateTimePicker _from = new() { Format = DateTimePickerFormat.Short, Width = 130 };
    private readonly DateTimePicker _to = new() { Format = DateTimePickerFormat.Short, Width = 130 };
    private readonly ComboBox _currencyFilter = new() { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _run = new() { Text = "Построить", AutoSize = true, MinimumSize = new Size(110, 32) };
    private readonly Button _exportTxt = new() { Text = "Экспорт в TXT", AutoSize = true, MinimumSize = new Size(130, 32), Enabled = false };
    private readonly Button _exportXlsx = new() { Text = "Экспорт в Excel", AutoSize = true, MinimumSize = new Size(140, 32), Enabled = false };
    private readonly Label _total = new()
    {
        Dock = DockStyle.Bottom,
        Height = 32,
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(6, 4, 6, 4),
        Font = new Font("Segoe UI", 10, FontStyle.Bold)
    };

    private List<ExchangeRateDto> _rates = new();
    private GetReportResponse? _lastReport;
    private DateTime _lastFrom;
    private DateTime _lastTo;
    private string? _lastCurrencyCode;

    public ReportsTab(ApiClient api, UserDto user)
    {
        _api = api;
        _user = user;
        _from.Value = DateTime.Today.AddDays(-30);
        _to.Value = DateTime.Today;

        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ReportCurrencyTotal.CurrencyCode), HeaderText = "Валюта", Width = 90 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ReportCurrencyTotal.TotalAmount), HeaderText = "Сумма в валюте", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ReportCurrencyTotal.TotalAmountByn), HeaderText = "Сумма BYN", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ReportCurrencyTotal.OperationCount), HeaderText = "Кол-во операций", Width = 150 });

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(6, 6, 6, 4),
            WrapContents = true
        };
        toolbar.Controls.Add(new Label { Text = "С:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
        toolbar.Controls.Add(_from);
        toolbar.Controls.Add(new Label { Text = "по:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
        toolbar.Controls.Add(_to);
        toolbar.Controls.Add(new Label { Text = "Валюта:", AutoSize = true, Padding = new Padding(6, 8, 0, 0) });
        toolbar.Controls.Add(_currencyFilter);
        toolbar.Controls.Add(_run);
        toolbar.Controls.Add(_exportTxt);
        toolbar.Controls.Add(_exportXlsx);

        _run.Click += async (_, _) => await BuildAsync();
        _exportTxt.Click += (_, _) => Export("txt");
        _exportXlsx.Click += (_, _) => Export("xlsx");

        Controls.Add(_grid);
        Controls.Add(_total);
        Controls.Add(toolbar);

        Load += async (_, _) => await LoadRatesAsync();
    }

    private async Task LoadRatesAsync()
    {
        try
        {
            _rates = (await _api.SendAsync<GetRatesResponse>(CommandNames.GetRates, null)).Rates.ToList();
            _currencyFilter.Items.Clear();
            _currencyFilter.Items.Add("(все)");
            foreach (var r in _rates) _currencyFilter.Items.Add(r.CurrencyCode);
            _currencyFilter.SelectedIndex = 0;
            await BuildAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task BuildAsync()
    {
        try
        {
            var from = _from.Value.Date;
            var to = _to.Value.Date;
            int? currencyId = _currencyFilter.SelectedIndex > 0
                ? _rates[_currencyFilter.SelectedIndex - 1].CurrencyId
                : null;

            var resp = await _api.SendAsync<GetReportResponse>(
                CommandNames.GetReport,
                new GetReportRequest(from.ToUniversalTime(), to.AddDays(1).AddSeconds(-1).ToUniversalTime(), currencyId));

            _grid.DataSource = resp.Totals.ToList();
            _total.Text = $"Всего операций за период: {resp.TotalOperationCount}";

            _lastReport = resp;
            _lastFrom = from;
            _lastTo = to;
            _lastCurrencyCode = _currencyFilter.SelectedIndex > 0
                ? _rates[_currencyFilter.SelectedIndex - 1].CurrencyCode
                : null;

            _exportTxt.Enabled = resp.Totals.Count > 0;
            _exportXlsx.Enabled = resp.Totals.Count > 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Export(string format)
    {
        if (_lastReport is null) return;

        var (filter, ext) = format switch
        {
            "xlsx" => ("Excel (*.xlsx)|*.xlsx", "xlsx"),
            _ => ("Текстовый файл (*.txt)|*.txt", "txt")
        };

        using var sfd = new SaveFileDialog
        {
            Filter = filter + "|Все файлы (*.*)|*.*",
            FileName = $"Отчёт_{AppBrand.BankShortName.Replace(" ", "_")}_{_lastFrom:yyyyMMdd}_{_lastTo:yyyyMMdd}.{ext}"
        };

        if (sfd.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            if (format == "xlsx")
                ReportExporter.ExportToXlsx(sfd.FileName, _lastReport, _lastFrom, _lastTo, _user, _lastCurrencyCode);
            else
                ReportExporter.ExportToTxt(sfd.FileName, _lastReport, _lastFrom, _lastTo, _user, _lastCurrencyCode);

            var open = MessageBox.Show(this,
                $"Отчёт сохранён:\n{sfd.FileName}\n\nОткрыть файл?",
                "Готово", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (open == DialogResult.Yes)
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Не удалось сохранить отчёт:\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
