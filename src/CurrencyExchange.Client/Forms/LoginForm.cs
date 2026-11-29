using CurrencyExchange.Client.Networking;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;

namespace CurrencyExchange.Client.Forms;

public sealed class LoginForm : Form
{
    public ApiClient Api { get; }
    public SessionDto? Session { get; private set; }

    private readonly TextBox _hostBox = new() { Text = "127.0.0.1" };
    private readonly NumericUpDown _portBox = new() { Minimum = 1, Maximum = 65535, Value = 5555 };
    private readonly TextBox _loginBox = new() { Text = "admin" };
    private readonly TextBox _passwordBox = new() { UseSystemPasswordChar = true };
    private readonly Button _loginBtn = new() { Text = "Войти" };
    private readonly Button _calcBtn = new() { Text = "Калькулятор обмена" };
    private readonly Label _statusLabel = new() { Text = "", ForeColor = Color.Firebrick, Dock = DockStyle.Fill };

    public LoginForm(ApiClient api)
    {
        Api = api;

        Text = "Вход — Валютно-обменные операции";
        ClientSize = new Size(420, 340);
        MinimumSize = new Size(440, 400);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;
        MinimizeBox = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 8,
            Padding = new Padding(16)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 7; i++)
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        void AddLabeled(string text, Control c, int row)
        {
            layout.Controls.Add(new Label { Text = text, TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, row);
            c.Dock = DockStyle.Fill;
            layout.Controls.Add(c, 1, row);
        }

        AddLabeled("Сервер:", _hostBox, 0);
        AddLabeled("Порт:", _portBox, 1);
        AddLabeled("Логин:", _loginBox, 2);
        AddLabeled("Пароль:", _passwordBox, 3);

        _loginBtn.Dock = DockStyle.Fill;
        layout.Controls.Add(_loginBtn, 1, 4);

        _calcBtn.Dock = DockStyle.Fill;
        layout.Controls.Add(_calcBtn, 1, 5);

        layout.Controls.Add(_statusLabel, 0, 6);
        layout.SetColumnSpan(_statusLabel, 2);

        _loginBtn.Click += async (_, _) => await TryLoginAsync();
        _calcBtn.Click += (_, _) =>
        {
            using var calc = new CalculatorForm();
            calc.ShowDialog(this);
        };
        AcceptButton = _loginBtn;

        Controls.Add(layout);
    }

    private async Task TryLoginAsync()
    {
        _loginBtn.Enabled = false;
        _statusLabel.Text = "";
        try
        {
            Api.Disconnect();
            await Api.ConnectAsync(_hostBox.Text.Trim(), (int)_portBox.Value);

            var resp = await Api.SendAsync<LoginResponse>(
                CommandNames.Login,
                new LoginRequest(_loginBox.Text.Trim(), _passwordBox.Text));

            Api.SetToken(resp.Session.Token);
            Session = resp.Session;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _statusLabel.Text = ex.Message;
        }
        finally
        {
            _loginBtn.Enabled = true;
        }
    }
}
