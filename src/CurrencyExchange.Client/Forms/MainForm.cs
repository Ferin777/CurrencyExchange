using CurrencyExchange.Client.Branding;
using CurrencyExchange.Client.Dialogs;
using CurrencyExchange.Client.Networking;
using CurrencyExchange.Client.Tabs;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Protocol;

namespace CurrencyExchange.Client.Forms;

public sealed class MainForm : Form
{
    private readonly ApiClient _api;
    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
    private readonly ToolStripButton _logoutBtn = new("Выйти") { Alignment = ToolStripItemAlignment.Right };

    public bool LogoutRequested { get; private set; }

    public MainForm(ApiClient api, SessionDto session)
    {
        _api = api;

        Text = AppBrand.WindowTitle("Главное окно");
        Width = 1320;
        Height = 820;
        MinimumSize = new Size(1024, 680);
        StartPosition = FormStartPosition.CenterScreen;

        // === Шапка с названием банка ===
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.FromArgb(0, 63, 110),
            Padding = new Padding(16, 8, 16, 8)
        };
        var brandLine = new Label
        {
            Text = $"{AppBrand.BankFullName}  ·  {AppBrand.ProductName}",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var version = new Label
        {
            Text = $"v{AppBrand.ProductVersion}",
            ForeColor = Color.LightSteelBlue,
            Font = new Font("Segoe UI", 9),
            AutoSize = false,
            Dock = DockStyle.Right,
            Width = 80,
            TextAlign = ContentAlignment.MiddleRight
        };
        header.Controls.Add(brandLine);
        header.Controls.Add(version);

        // === Меню ===
        var menu = new MenuStrip();
        var fileMenu = new ToolStripMenuItem("Файл");
        fileMenu.DropDownItems.Add(new ToolStripMenuItem("Выйти", null, async (_, _) => await LogoutAsync()));
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        fileMenu.DropDownItems.Add(new ToolStripMenuItem("Закрыть приложение", null, (_, _) => Close()));

        var helpMenu = new ToolStripMenuItem("Справка");
        helpMenu.DropDownItems.Add(new ToolStripMenuItem("О программе", null, (_, _) =>
        {
            using var dlg = new AboutForm();
            dlg.ShowDialog(this);
        }));

        menu.Items.Add(fileMenu);
        menu.Items.Add(helpMenu);

        // === Вкладки ===
        _tabs.TabPages.Add(Page("Курсы валют", new RatesTab(_api, session.User)));
        _tabs.TabPages.Add(Page("Клиенты", new ClientsTab(_api)));
        _tabs.TabPages.Add(Page("Операции", new OperationsTab(_api, session.User)));

        if (session.User.RoleName == RoleNames.Administrator)
        {
            _tabs.TabPages.Add(Page("Отчёты", new ReportsTab(_api, session.User)));
            _tabs.TabPages.Add(Page("Пользователи", new UsersTab(_api)));
        }

        // === Статус-бар ===
        var status = new StatusStrip();
        status.Items.Add(new ToolStripStatusLabel(AppBrand.BankShortName) { Font = new Font("Segoe UI", 9, FontStyle.Bold) });
        status.Items.Add(new ToolStripStatusLabel("|") { ForeColor = Color.Gray });
        status.Items.Add(new ToolStripStatusLabel($"{session.User.FullName} ({session.User.RoleDisplayName})"));
        status.Items.Add(new ToolStripStatusLabel("") { Spring = true });
        status.Items.Add(_logoutBtn);

        _logoutBtn.Click += async (_, _) => await LogoutAsync();

        Controls.Add(_tabs);
        Controls.Add(status);
        Controls.Add(header);
        Controls.Add(menu);
        MainMenuStrip = menu;
    }

    private async Task LogoutAsync()
    {
        _logoutBtn.Enabled = false;
        try
        {
            if (_api.IsConnected)
                await _api.SendNoResultAsync(CommandNames.Logout, null);
        }
        catch
        {
            // Локальный выход выполняется всегда
        }
        finally
        {
            _api.SetToken(null);
            _api.Disconnect();
            LogoutRequested = true;
            Close();
        }
    }

    private static TabPage Page(string title, Control content)
    {
        var page = new TabPage(title) { Padding = new Padding(4) };
        content.Dock = DockStyle.Fill;
        page.Controls.Add(content);
        return page;
    }
}
