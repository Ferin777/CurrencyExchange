using CurrencyExchange.Client.Dialogs;
using CurrencyExchange.Client.Networking;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;

namespace CurrencyExchange.Client.Tabs;

public sealed class UsersTab : UserControl
{
    private readonly ApiClient _api;
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoGenerateColumns = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false
    };
    private readonly Button _refreshBtn = new() { Text = "Обновить", AutoSize = true, MinimumSize = new Size(100, 32) };
    private readonly Button _addBtn = new() { Text = "Создать пользователя", AutoSize = true, MinimumSize = new Size(170, 32) };
    private readonly Button _toggleBtn = new() { Text = "Активировать / деактивировать", AutoSize = true, MinimumSize = new Size(230, 32) };

    public UsersTab(ApiClient api)
    {
        _api = api;

        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(UserDto.Id), HeaderText = "ID", Width = 50 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(UserDto.Login), HeaderText = "Логин", Width = 130 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(UserDto.FullName), HeaderText = "ФИО", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(UserDto.RoleDisplayName), HeaderText = "Роль", Width = 200 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn 
        { 
            DataPropertyName = nameof(UserDto.OperationLimitByn), 
            HeaderText = "Лимит BYN", 
            Width = 100,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
        });
        _grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = nameof(UserDto.IsActive), HeaderText = "Активен", Width = 80 });

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(6, 6, 6, 4),
            WrapContents = true
        };
        toolbar.Controls.Add(_refreshBtn);
        toolbar.Controls.Add(_addBtn);
        toolbar.Controls.Add(_toggleBtn);

        _refreshBtn.Click += async (_, _) => await LoadAsync();
        _addBtn.Click += async (_, _) => await AddAsync();
        _toggleBtn.Click += async (_, _) => await ToggleActiveAsync();

        Controls.Add(_grid);
        Controls.Add(toolbar);
        Load += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            var resp = await _api.SendAsync<GetUsersResponse>(CommandNames.GetUsers, null);
            _grid.DataSource = resp.Users.ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task AddAsync()
    {
        using var dlg = new CreateUserForm(_api);
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await LoadAsync();
    }

    private async Task ToggleActiveAsync()
    {
        if (_grid.CurrentRow?.DataBoundItem is not UserDto user) return;

        _toggleBtn.Enabled = false;   // защита от двойного клика (дефект Д-3)
        try
        {
            await _api.SendAsync<UserDto>(
                CommandNames.SetUserActive,
                new SetUserActiveRequest(user.Id, !user.IsActive));
            await LoadAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _toggleBtn.Enabled = true;
        }
    }
}
