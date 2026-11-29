using CurrencyExchange.Client.Forms;
using CurrencyExchange.Client.Networking;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Enums;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;

namespace CurrencyExchange.Client.Dialogs;

public sealed class CreateOperationForm : Form
{
    private readonly ApiClient _api;
    private readonly ComboBox _client = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _currency = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _type = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _amount = new() { DecimalPlaces = 2, Minimum = 0.01m, Maximum = 1_000_000_000m, Increment = 100m };
    private readonly Label _rateValue = new() { Text = "—", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Label _totalValue = new() { Text = "—", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.DarkGreen, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly TextBox _comment = new();
    private readonly Button _save = new() { Text = "Выполнить операцию" };

    private List<ExchangeRateDto> _rates = new();
    private List<ClientDto> _clients = new();

    public CreateOperationForm(ApiClient api)
    {
        _api = api;
        Text = "Новая валютно-обменная операция";
        ClientSize = new Size(480, 340);
        MinimumSize = new Size(480, 340);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 8, Padding = new Padding(16) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 7; i++)
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        void Row(int r, string label, Control c)
        {
            layout.Controls.Add(new Label
            {
                Text = label,
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill
            }, 0, r);
            c.Dock = DockStyle.Fill;
            layout.Controls.Add(c, 1, r);
        }

        Row(0, "Клиент:", _client);
        Row(1, "Валюта:", _currency);
        Row(2, "Тип операции:", _type);
        Row(3, "Сумма в валюте:", _amount);
        Row(4, "Курс:", _rateValue);
        Row(5, "Сумма к оплате:", _totalValue);
        Row(6, "Комментарий:", _comment);
        _save.Dock = DockStyle.Fill;
        layout.Controls.Add(_save, 1, 7);

        _currency.SelectedIndexChanged += (_, _) => UpdatePreview();
        _type.SelectedIndexChanged += (_, _) => UpdatePreview();
        _amount.ValueChanged += (_, _) => UpdatePreview();
        _save.Click += async (_, _) => await SaveAsync();

        Controls.Add(layout);
        AcceptButton = _save;

        Load += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            _rates = (await _api.SendAsync<GetRatesResponse>(CommandNames.GetRates, null)).Rates.ToList();

            // ВАЖНО: GetClientsRequest теперь (Search, IncludeArchived, Limit)
            // Раньше было (Search, Limit) — вот откуда была ошибка int→bool.
            _clients = (await _api.SendAsync<GetClientsResponse>(
                CommandNames.GetClients,
                new GetClientsRequest(null, IncludeArchived: false, Limit: 500))).Clients.ToList();

            _currency.Items.Clear();
            foreach (var r in _rates) _currency.Items.Add($"{r.CurrencyCode} — {r.CurrencyName}");
            if (_rates.Count > 0) _currency.SelectedIndex = 0;

            _client.Items.Clear();
            _client.Items.Add("(без клиента)");
            foreach (var c in _clients) _client.Items.Add($"{c.FullName} (ID {c.Id})");
            _client.SelectedIndex = 0;

            _type.Items.Clear();
            _type.Items.Add("Покупка валюты банком");
            _type.Items.Add("Продажа валюты банком");
            _type.SelectedIndex = 0;

            UpdatePreview();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    private void UpdatePreview()
    {
        if (_currency.SelectedIndex < 0 || _rates.Count == 0 || _type.SelectedIndex < 0) return;
        var rate = _rates[_currency.SelectedIndex];
        var applied = _type.SelectedIndex == 0 ? rate.BuyRate : rate.SellRate;
        _rateValue.Text = applied.ToString("N4");
        _totalValue.Text = (_amount.Value * applied).ToString("N2") + " BYN";
    }

    private async Task SaveAsync()
    {
        _save.Enabled = false;
        try
        {
            var rate = _rates[_currency.SelectedIndex];
            var type = _type.SelectedIndex == 0 ? OperationType.Buy : OperationType.Sell;
            int? clientId = _client.SelectedIndex > 0 ? _clients[_client.SelectedIndex - 1].Id : null;

            var resp = await _api.SendAsync<CreateOperationResponse>(
                CommandNames.CreateOperation,
                new CreateOperationRequest(clientId, rate.CurrencyId, type, _amount.Value, _comment.Text));

            if (MessageBox.Show(this, "Операция успешно проведена. Распечатать квитанцию?", "Успех",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using var dlg = new ReceiptForm(resp.Operation);
                dlg.ShowDialog(this);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _save.Enabled = true;
        }
    }
}
