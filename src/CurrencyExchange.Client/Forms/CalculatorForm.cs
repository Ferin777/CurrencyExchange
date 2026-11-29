using CurrencyExchange.Client.Branding;
using CurrencyExchange.Client.Networking;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Responses;

namespace CurrencyExchange.Client.Forms;

public sealed class CalculatorForm : Form
{
    private readonly DataGridView _ratesGrid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoGenerateColumns = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        RowHeadersVisible = false
    };

    private readonly ComboBox _currencyBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280 };
    private readonly NumericUpDown _amountBox = new() { DecimalPlaces = 2, Maximum = 1_000_000_000m, Increment = 100m, Width = 280 };
    private readonly ComboBox _directionBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280 };
    private readonly Label _resultLabel = new() { AutoSize = false, Height = 50, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.DarkGreen };

    private readonly Button _connectBtn = new() { Text = "Обновить курсы", AutoSize = true, MinimumSize = new Size(150, 40) };
    private readonly Button _closeBtn = new() { Text = "Закрыть", AutoSize = true, MinimumSize = new Size(120, 40) };
    private readonly Label _statusLabel = new() { Text = "Загрузка курсов...", ForeColor = Color.Gray, Dock = DockStyle.Bottom, Height = 28, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(16, 0, 0, 0) };

    private ApiClient? _api;
    private List<ExchangeRateDto> _rates = new();

    public CalculatorForm()
    {
        Text = $"{AppBrand.ProductName} — Калькулятор обмена";
        Width = 850;
        Height = 780;
        MinimumSize = new Size(750, 650);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 60,
            BackColor = Color.FromArgb(0, 63, 110),
            Padding = new Padding(16, 8, 16, 8)
        };
        header.Controls.Add(new Label
        {
            Text = $"{AppBrand.BankFullName}  ·  Калькулятор обмена",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        });

        _ratesGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ExchangeRateDto.CurrencyCode), HeaderText = "Код", Width = 70 });
        _ratesGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ExchangeRateDto.CurrencyName), HeaderText = "Валюта", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _ratesGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "BuyDisplay", HeaderText = "Покупка", Width = 120 });
        _ratesGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "SellDisplay", HeaderText = "Продажа", Width = 120 });
        _ratesGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "PerLabel", HeaderText = "За", Width = 60 });

        _ratesGrid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            if (_ratesGrid.Rows[e.RowIndex].DataBoundItem is not ExchangeRateDto r) return;

            var colName = _ratesGrid.Columns[e.ColumnIndex].Name;
            if (colName == "BuyDisplay")
            {
                e.Value = (r.BuyRate * r.RatePer).ToString("N4");
                e.FormattingApplied = true;
            }
            else if (colName == "SellDisplay")
            {
                e.Value = (r.SellRate * r.RatePer).ToString("N4");
                e.FormattingApplied = true;
            }
            else if (colName == "PerLabel")
            {
                e.Value = r.RatePer == 1 ? "1" : r.RatePer.ToString();
                e.FormattingApplied = true;
            }
        };

        var calcPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 280,
            ColumnCount = 2,
            RowCount = 5,
            Padding = new Padding(24, 20, 24, 20)
        };
        calcPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
        calcPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 4; i++)
            calcPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        calcPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        void Row(int r, string label, Control c)
        {
            calcPanel.Controls.Add(new Label { Text = label, TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11) }, 0, r);
            c.Dock = DockStyle.Fill;
            calcPanel.Controls.Add(c, 1, r);
        }

        Row(0, "Валюта:", _currencyBox);
        Row(1, "Операция:", _directionBox);
        Row(2, "Сумма:", _amountBox);
        Row(3, "Итог:", _resultLabel);

        var btnRow = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 12, 0, 0) };
        btnRow.Controls.Add(_connectBtn);
        btnRow.Controls.Add(_closeBtn);
        calcPanel.Controls.Add(btnRow, 1, 4);

        var disclaimer = new Label
        {
            Text = "Курсы носят информационный характер. Точный курс фиксируется в момент совершения операции.",
            ForeColor = Color.Gray,
            Font = new Font("Segoe UI", 8),
            AutoSize = false,
            Height = 24,
            Dock = DockStyle.Bottom,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(24, 0, 0, 0)
        };

        Controls.Add(_ratesGrid);
        Controls.Add(calcPanel);
        Controls.Add(disclaimer);
        Controls.Add(_statusLabel);
        Controls.Add(header);

        _directionBox.Items.Add("Покупка банком (сдаю валюту → получаю BYN)");
        _directionBox.Items.Add("Продажа банком (покупаю валюту за BYN)");
        _directionBox.SelectedIndex = 0;

        _connectBtn.Click += async (_, _) => await ConnectAndLoadAsync();
        _closeBtn.Click += (_, _) => Close();
        _currencyBox.SelectedIndexChanged += (_, _) => Calculate();
        _directionBox.SelectedIndexChanged += (_, _) => Calculate();
        _amountBox.ValueChanged += (_, _) => Calculate();

        Load += async (_, _) => await ConnectAndLoadAsync();
        FormClosed += (_, _) => { _api?.Dispose(); _api = null; };
    }

    private async Task ConnectAndLoadAsync()
    {
        _connectBtn.Enabled = false;
        _connectBtn.Text = "Загрузка...";
        _statusLabel.Text = "Подключение к серверу...";
        _statusLabel.ForeColor = Color.Gray;
        try
        {
            _api?.Dispose();
            _api = new ApiClient();
            await _api.ConnectAsync("127.0.0.1", 5555);

            var resp = await _api.SendAsync<GetRatesResponse>(CommandNames.GetPublicRates, null);
            _rates = resp.Rates.ToList();

            _ratesGrid.DataSource = null;
            _ratesGrid.DataSource = _rates.ToList();

            _currencyBox.Items.Clear();
            foreach (var r in _rates)
                _currencyBox.Items.Add($"{r.CurrencyCode} — {r.CurrencyName}");
            
            if (_rates.Count > 0)
            {
                _currencyBox.SelectedIndex = 0;
                Calculate();
            }

            _statusLabel.Text = $"Курсы актуальны на {DateTime.Now:dd.MM.yyyy HH:mm}. Источник: API НБРБ.";
            _statusLabel.ForeColor = Color.DarkGreen;
        }
        catch (Exception ex)
        {
            _statusLabel.ForeColor = Color.Firebrick;
            _statusLabel.Text = "Сервер не запущен. Запустите приложение-сервер и попробуйте снова.";
            MessageBox.Show(this, "Ошибка подключения: " + ex.Message + "\n\nУбедитесь, что сервер запущен.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            _connectBtn.Enabled = true;
            _connectBtn.Text = "Обновить курсы";
        }
    }

    private void Calculate()
    {
        if (_currencyBox.SelectedIndex < 0 || _rates.Count == 0)
        {
            _resultLabel.Text = "";
            return;
        }

        var rate = _rates[_currencyBox.SelectedIndex];
        var amount = _amountBox.Value;

        if (_directionBox.SelectedIndex == 0)
        {
            var byn = Math.Round(amount * rate.BuyRate, 2, MidpointRounding.AwayFromZero);
            _resultLabel.Text = $"{byn:N2} BYN";
            _statusLabel.Text = $"Курс покупки: {rate.BuyRate * rate.RatePer:N4} за {rate.RatePer} {rate.CurrencyCode}";
            _statusLabel.ForeColor = Color.DarkGreen;
        }
        else
        {
            var byn = Math.Round(amount * rate.SellRate, 2, MidpointRounding.AwayFromZero);
            _resultLabel.Text = $"{byn:N2} BYN";
            _statusLabel.Text = $"Курс продажи: {rate.SellRate * rate.RatePer:N4} за {rate.RatePer} {rate.CurrencyCode}";
            _statusLabel.ForeColor = Color.DarkGreen;
        }
    }
}
