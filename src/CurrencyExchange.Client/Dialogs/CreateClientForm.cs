using CurrencyExchange.Client.Networking;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;

namespace CurrencyExchange.Client.Dialogs;

public sealed class CreateClientForm : Form
{
    private readonly ApiClient _api;
    private readonly TextBox _fullName = new();
    private readonly TextBox _passport = new();
    private readonly TextBox _phone = new();
    private readonly TextBox _email = new();
    private readonly Button _save = new() { Text = "Создать" };

    public CreateClientForm(ApiClient api)
    {
        _api = api;
        Text = "Новый клиент";
        ClientSize = new Size(400, 260);
        MinimumSize = new Size(400, 260);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5, Padding = new Padding(16) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 4; i++)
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

        Row(0, "ФИО*:", _fullName);
        Row(1, "Паспорт:", _passport);
        Row(2, "Телефон:", _phone);
        Row(3, "E-mail:", _email);
        _save.Dock = DockStyle.Fill;
        layout.Controls.Add(_save, 1, 4);

        _save.Click += async (_, _) => await SaveAsync();
        Controls.Add(layout);
        AcceptButton = _save;
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(_fullName.Text))
        {
            MessageBox.Show(this, "ФИО обязательно.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _save.Enabled = false;
        try
        {
            await _api.SendAsync<CreateClientResponse>(
                CommandNames.CreateClient,
                new CreateClientRequest(_fullName.Text, _passport.Text, _phone.Text, _email.Text));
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
