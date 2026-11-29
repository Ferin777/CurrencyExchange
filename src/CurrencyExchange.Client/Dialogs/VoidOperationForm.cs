using CurrencyExchange.Client.Networking;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Requests;

namespace CurrencyExchange.Client.Dialogs;

public sealed class VoidOperationForm : Form
{
    private readonly ApiClient _api;
    private readonly OperationDto _op;
    private readonly TextBox _reason = new() { Multiline = true, Height = 80 };
    private readonly Button _save = new() { Text = "Аннулировать операцию" };

    public VoidOperationForm(ApiClient api, OperationDto op)
    {
        _api = api;
        _op = op;
        Text = "Аннулирование операции";
        ClientSize = new Size(500, 320);
        MinimumSize = new Size(500, 320);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;

        var info =
            $"Номер:           {op.OperationNumber}\n" +
            $"Дата:            {op.CreatedAt.ToLocalTime():dd.MM.yyyy HH:mm}\n" +
            $"Клиент:          {op.ClientFullName ?? "—"}\n" +
            $"Тип:             {(op.Type == Shared.Enums.OperationType.Buy ? "Покупка" : "Продажа")}\n" +
            $"Сумма:           {op.Amount:N2} {op.CurrencyCode}\n" +
            $"Курс:            {op.Rate:N4}\n" +
            $"Сумма BYN:       {op.AmountByn:N2}\n" +
            $"Оператор:        {op.UserLogin}";

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(16) };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 180));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        layout.Controls.Add(new Label
        {
            Text = info,
            Font = new Font("Consolas", 9),
            Dock = DockStyle.Fill,
            AutoSize = false
        });
        layout.Controls.Add(new Label
        {
            Text = "Причина аннулирования (обязательно, не менее 5 символов):",
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            AutoSize = true
        });
        _reason.Dock = DockStyle.Fill;
        layout.Controls.Add(_reason);
        _save.Dock = DockStyle.Fill;
        layout.Controls.Add(_save);

        Controls.Add(layout);
        AcceptButton = _save;
        _save.Click += async (_, _) => await SaveAsync();
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(_reason.Text) || _reason.Text.Trim().Length < 5)
        {
            MessageBox.Show(this, "Укажите причину аннулирования (не менее 5 символов).",
                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(this,
            $"Аннулировать операцию {_op.OperationNumber}?\n\n" +
            "Операция останется в журнале со статусом «Аннулирована» и не будет учитываться в отчётах.\n" +
            "Отменить это действие невозможно.",
            "Подтверждение",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        _save.Enabled = false;
        try
        {
            await _api.SendAsync<OperationDto>(
                CommandNames.VoidOperation,
                new VoidOperationRequest(_op.Id, _reason.Text.Trim()));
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
