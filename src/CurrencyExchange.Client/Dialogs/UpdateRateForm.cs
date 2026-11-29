using CurrencyExchange.Client.Networking;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;

namespace CurrencyExchange.Client.Dialogs;

public sealed class UpdateRateForm : Form
{
    private readonly ApiClient _api;
    private readonly ExchangeRateDto _rate;
    private readonly NumericUpDown _buy = new() { DecimalPlaces = 4, Maximum = 100000, Minimum = 0.0001m, Increment = 0.01m };
    private readonly NumericUpDown _sell = new() { DecimalPlaces = 4, Maximum = 100000, Minimum = 0.0001m, Increment = 0.01m };
    private readonly Button _save = new() { Text = "Сохранить" };

    public UpdateRateForm(ApiClient api, ExchangeRateDto rate)
    {
        _api = api;
        _rate = rate;
        Text = $"Курс {rate.CurrencyCode} — {rate.CurrencyName}";
        ClientSize = new Size(400, 240);
        MinimumSize = new Size(400, 240);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;

        _buy.Value = rate.BuyRate;
        _sell.Value = rate.SellRate;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, Padding = new Padding(16) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));      // Buy
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));      // Sell
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));      // spacer
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));      // Save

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

        Row(0, "Курс покупки:", _buy);
        Row(1, "Курс продажи:", _sell);
        _save.Dock = DockStyle.Fill;
        layout.Controls.Add(_save, 1, 3);

        _save.Click += async (_, _) => await SaveAsync();
        Controls.Add(layout);
        AcceptButton = _save;
    }

    private async Task SaveAsync()
    {
        _save.Enabled = false;
        try
        {
            await _api.SendAsync<UpdateRateResponse>(
                CommandNames.UpdateRate,
                new UpdateRateRequest(_rate.CurrencyId, _buy.Value, _sell.Value));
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
