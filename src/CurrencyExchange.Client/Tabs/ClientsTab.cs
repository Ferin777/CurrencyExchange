using CurrencyExchange.Client.Dialogs;
using CurrencyExchange.Client.Networking;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;

namespace CurrencyExchange.Client.Tabs;

public sealed class ClientsTab : UserControl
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
    private readonly TextBox _search = new() { Width = 300, PlaceholderText = "Поиск по ФИО / паспорту / телефону" };
    private readonly CheckBox _showArchived = new() { Text = "Показать архивные", AutoSize = true, Padding = new Padding(6, 8, 0, 0) };
    private readonly Button _searchBtn = new() { Text = "Найти", AutoSize = true, MinimumSize = new Size(90, 32) };
    private readonly Button _addBtn = new() { Text = "Добавить клиента", AutoSize = true, MinimumSize = new Size(150, 32) };
    private readonly Button _deleteBtn = new() { Text = "Архивировать клиента", AutoSize = true, MinimumSize = new Size(170, 32) };

    public ClientsTab(ApiClient api)
    {
        _api = api;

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

        AddCol(nameof(ClientDto.Id), "ID", 50);
        AddCol(nameof(ClientDto.FullName), "ФИО", 250);
        AddCol(nameof(ClientDto.Passport), "Паспорт", 130);
        AddCol(nameof(ClientDto.Phone), "Телефон", 160);
        AddCol(nameof(ClientDto.Email), "E-mail", 200);
        
        var dateCol = new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ClientDto.CreatedAt),
            HeaderText = "Создан",
            Width = 140,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" },
            Resizable = DataGridViewTriState.True,
            SortMode = DataGridViewColumnSortMode.Programmatic
        };
        _grid.Columns.Add(dateCol);

        var activeCol = new DataGridViewCheckBoxColumn
        {
            DataPropertyName = nameof(ClientDto.IsActive),
            HeaderText = "Активен",
            Width = 80,
            Resizable = DataGridViewTriState.True,
            SortMode = DataGridViewColumnSortMode.Programmatic
        };
        _grid.Columns.Add(activeCol);

        // Архивные строки — серым + курсивом
        _grid.RowPrePaint += (_, e) =>
        {
            if (_grid.Rows[e.RowIndex].DataBoundItem is ClientDto c && !c.IsActive)
            {
                _grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Gray;
                _grid.Rows[e.RowIndex].DefaultCellStyle.Font = new Font(_grid.Font, FontStyle.Italic);
            }
        };

        _grid.ColumnHeaderMouseClick += (_, e) => SortClients(e.ColumnIndex);

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(6, 6, 6, 4),
            WrapContents = true
        };
        toolbar.Controls.Add(_search);
        toolbar.Controls.Add(_searchBtn);
        toolbar.Controls.Add(_showArchived);
        toolbar.Controls.Add(_addBtn);
        toolbar.Controls.Add(_deleteBtn);

        _searchBtn.Click += async (_, _) => await LoadAsync();
        _addBtn.Click += async (_, _) => await AddAsync();
        _deleteBtn.Click += async (_, _) => await DeleteAsync();
        _showArchived.CheckedChanged += async (_, _) => await LoadAsync();
        _search.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await LoadAsync(); } };

        Controls.Add(_grid);
        Controls.Add(toolbar);
        Load += async (_, _) => await LoadAsync();
    }

    private bool _clientAscending = true;
    private string _clientLastSorted = "";

    private async Task LoadAsync()
    {
        try
        {
            var resp = await _api.SendAsync<GetClientsResponse>(
                CommandNames.GetClients,
                new GetClientsRequest(
                    string.IsNullOrWhiteSpace(_search.Text) ? null : _search.Text.Trim(),
                    _showArchived.Checked,
                    1000));
            _grid.DataSource = resp.Clients.ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SortClients(int columnIndex)
    {
        if (_grid.DataSource is not List<ClientDto> list) return;
        var colName = _grid.Columns[columnIndex].DataPropertyName;
        if (string.IsNullOrEmpty(colName)) return;

        if (_clientLastSorted == colName)
            _clientAscending = !_clientAscending;
        else
        {
            _clientLastSorted = colName;
            _clientAscending = true;
        }

        var sorted = _clientAscending
            ? list.OrderBy(c => GetClientSortKey(c, colName)).ToList()
            : list.OrderByDescending(c => GetClientSortKey(c, colName)).ToList();

        _grid.DataSource = sorted;
    }

    private object GetClientSortKey(ClientDto c, string colName) => colName switch
    {
        nameof(ClientDto.Id) => c.Id,
        nameof(ClientDto.FullName) => c.FullName,
        nameof(ClientDto.Passport) => c.Passport ?? "",
        nameof(ClientDto.Phone) => c.Phone ?? "",
        nameof(ClientDto.Email) => c.Email ?? "",
        nameof(ClientDto.CreatedAt) => c.CreatedAt,
        nameof(ClientDto.IsActive) => c.IsActive,
        _ => ""
    };

    private async Task AddAsync()
    {
        using var dlg = new CreateClientForm(_api);
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await LoadAsync();
    }

    private async Task DeleteAsync()
    {
        if (_grid.CurrentRow?.DataBoundItem is not ClientDto client) return;
        if (!client.IsActive)
        {
            MessageBox.Show(this, "Клиент уже находится в архиве.", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var answer = MessageBox.Show(this,
            $"Переместить клиента «{client.FullName}» в архив?\n\n" +
            "Клиент не будет отображаться в списках выбора при создании операции,\n" +
            "но все его прошлые операции сохранятся в журнале.\n\n" +
            "Отменить это действие невозможно.",
            "Подтверждение архивирования",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

        if (answer != DialogResult.Yes) return;

        _deleteBtn.Enabled = false;
        try
        {
            await _api.SendNoResultAsync(CommandNames.DeleteClient, new DeleteClientRequest(client.Id));
            await LoadAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _deleteBtn.Enabled = true;
        }
    }
}
