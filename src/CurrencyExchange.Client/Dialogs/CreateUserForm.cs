using CurrencyExchange.Client.Networking;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;

namespace CurrencyExchange.Client.Dialogs;

public sealed class CreateUserForm : Form
{
    private readonly ApiClient _api;
    private readonly TextBox _login = new();
    private readonly TextBox _password = new() { UseSystemPasswordChar = true };
    private readonly TextBox _fullName = new();
    private readonly ComboBox _role = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _save = new() { Text = "Создать" };
    private List<RoleDto> _roles = new();

    public CreateUserForm(ApiClient api)
    {
        _api = api;
        Text = "Новый пользователь";
        ClientSize = new Size(400, 260);
        MinimumSize = new Size(400, 260);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5, Padding = new Padding(16) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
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

        Row(0, "Логин*:", _login);
        Row(1, "Пароль*:", _password);
        Row(2, "ФИО*:", _fullName);
        Row(3, "Роль:", _role);
        _save.Dock = DockStyle.Fill;
        layout.Controls.Add(_save, 1, 4);

        _save.Click += async (_, _) => await SaveAsync();
        Controls.Add(layout);
        AcceptButton = _save;
        Load += async (_, _) => await LoadRolesAsync();
    }

    private async Task LoadRolesAsync()
    {
        try
        {
            _roles = (await _api.SendAsync<GetRolesResponse>(CommandNames.GetRoles, null)).Roles.ToList();
            _role.Items.Clear();
            foreach (var r in _roles) _role.Items.Add(r.Name);
            if (_roles.Count > 0) _role.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(_login.Text) || string.IsNullOrEmpty(_password.Text) || string.IsNullOrWhiteSpace(_fullName.Text))
        {
            MessageBox.Show(this, "Заполните логин, пароль и ФИО.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _save.Enabled = false;
        try
        {
            var roleId = _roles[_role.SelectedIndex].Id;
            await _api.SendAsync<UserDto>(
                CommandNames.CreateUser,
                new CreateUserRequest(_login.Text, _password.Text, _fullName.Text, roleId));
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
