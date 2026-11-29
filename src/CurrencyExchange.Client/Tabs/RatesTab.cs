using CurrencyExchange.Client.Dialogs;
using CurrencyExchange.Client.Networking;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Responses;

namespace CurrencyExchange.Client.Tabs;

public sealed class RatesTab : UserControl
{
    private readonly ApiClient _api;
    private readonly UserDto _user;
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
    private readonly Button _editBtn = new() { Text = "Изменить курс", AutoSize = true, MinimumSize = new Size(130, 32) };
    private readonly Button _recalcBtn = new() { Text = "Пересчитать из НБРБ", AutoSize = true, MinimumSize = new Size(180, 32) };
    private readonly Label _statusLabel = new()
    {
        Dock = DockStyle.Bottom,
        Height = 28,
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(6, 4, 0, 0),
        Font = new Font("Segoe UI", 9, FontStyle.Italic)
    };

    public RatesTab(ApiClient api, UserDto user)
    {
        _api = api;
        _user = user;

        _grid.DataError += (_, e) => { e.ThrowException = false; };

        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ExchangeRateDto.CurrencyCode), HeaderText = "Код", Width = 60 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ExchangeRateDto.CurrencyName), HeaderText = "Валюта", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "BuyDisplay", HeaderText = "Покупка", Width = 110 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "SellDisplay", HeaderText = "Продажа", Width = 110 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ExchangeRateDto.NbrbRate), HeaderText = "НБРБ (за 1)", Width = 110 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "PerLabel", HeaderText = "За", Width = 50 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ExchangeRateDto.NbrbRateDate), HeaderText = "Дата НБРБ", Width = 100 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ExchangeRateDto.UpdatedAt), HeaderText = "Обновлён", Width = 130 });
        _grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = nameof(ExchangeRateDto.IsAutoUpdated), HeaderText = "Авто", Width = 55 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ExchangeRateDto.UpdatedByLogin), HeaderText = "Кем", Width = 90 });

        _grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            if (_grid.Rows[e.RowIndex].DataBoundItem is not ExchangeRateDto r) return;

            var colName = _grid.Columns[e.ColumnIndex].Name;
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
            else if (colName == nameof(ExchangeRateDto.NbrbRate))
            {
                e.Value = r.NbrbRate.ToString("N6");
                e.FormattingApplied = true;
            }
            else if (colName == nameof(ExchangeRateDto.NbrbRateDate))
            {
                e.Value = r.NbrbRateDate.HasValue ? r.NbrbRateDate.Value.ToString("dd.MM.yyyy") : "";
                e.FormattingApplied = true;
            }
            else if (colName == nameof(ExchangeRateDto.UpdatedAt))
            {
                e.Value = r.UpdatedAt.ToString("dd.MM.yyyy HH:mm");
                e.FormattingApplied = true;
            }
        };

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(6, 6, 6, 4),
            WrapContents = true
        };
        toolbar.Controls.Add(_refreshBtn);
        toolbar.Controls.Add(_editBtn);
        toolbar.Controls.Add(_recalcBtn);

        var isAdmin = _user.RoleName == RoleNames.Administrator;
        _editBtn.Enabled = isAdmin;
        _recalcBtn.Enabled = isAdmin;

        _refreshBtn.Click += async (_, _) => await LoadAsync();
        _editBtn.Click += async (_, _) => await EditAsync();
        _recalcBtn.Click += async (_, _) => await RecalcAsync();

        Controls.Add(_grid);
        Controls.Add(_statusLabel);
        Controls.Add(toolbar);

        Load += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            var resp = await _api.SendAsync<GetRatesResponse>(CommandNames.GetRates, null);
            _grid.DataSource = resp.Rates.ToList();
            _statusLabel.Text = $"Курсы получены: {DateTime.Now:HH:mm:ss}. Источник: API НБРБ.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task EditAsync()
    {
        if (_grid.CurrentRow?.DataBoundItem is not ExchangeRateDto rate)
        {
            MessageBox.Show(this, "Выберите валюту.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new UpdateRateForm(_api, rate);
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await LoadAsync();
    }

    private async Task RecalcAsync()
    {
        _recalcBtn.Enabled = false;
        try
        {
            var resp = await _api.SendAsync<GetRatesResponse>(CommandNames.RecalculateRates, null);
            _grid.DataSource = resp.Rates.ToList();
            _statusLabel.Text = $"Курсы пересчитаны из НБРБ: {DateTime.Now:HH:mm:ss}.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _recalcBtn.Enabled = true;
        }
    }
}
