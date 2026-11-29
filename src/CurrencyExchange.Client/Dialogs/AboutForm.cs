using CurrencyExchange.Client.Branding;

namespace CurrencyExchange.Client.Dialogs;

public sealed class AboutForm : Form
{
    public AboutForm()
    {
        Text = "О программе";
        ClientSize = new Size(600, 500);
        MinimumSize = new Size(600, 500);
        FormBorderStyle = FormBorderStyle.Sizable;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            Padding = new Padding(20)
        };

        void Add(string text, Font? font = null, Color? color = null, int? height = null)
        {
            var lbl = new Label
            {
                Text = text,
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = font ?? new Font("Segoe UI", 9),
                ForeColor = color ?? SystemColors.ControlText,
                Padding = new Padding(0, 4, 0, 4)
            };
            if (height.HasValue)
            {
                lbl.AutoSize = false;
                lbl.Height = height.Value;
            }
            layout.Controls.Add(lbl);
        }

        Add(AppBrand.ProductFullName, new Font("Segoe UI", 13, FontStyle.Bold));
        Add($"Версия {AppBrand.ProductVersion}", color: Color.Gray);
        Add("");

        Add("Организация-владелец:", new Font("Segoe UI", 9, FontStyle.Bold));
        Add(AppBrand.BankFullName);
        Add(AppBrand.BankAddress);
        Add($"Телефон: {AppBrand.BankPhone}   |   E-mail: {AppBrand.BankEmail}");
        Add($"Сайт: {AppBrand.BankWebsite}");
        Add($"{AppBrand.BankLicense}");
        Add(AppBrand.BankUNP);
        Add("");

        Add("Разработано:", new Font("Segoe UI", 9, FontStyle.Bold));
        Add("УО «Полесский государственный университет»");
        Add("Дисциплина «Программирование сетевых приложений»");
        Add("Курсовой проект, 2026 г.");
        Add("");

        Add($"© {DateTime.Now.Year} {AppBrand.BankFullName}. Все права защищены.",
            color: Color.Gray, height: 24);

        var btn = new Button { Text = "Закрыть", DialogResult = DialogResult.OK, Dock = DockStyle.Bottom, Height = 40 };
        Controls.Add(layout);
        Controls.Add(btn);
        AcceptButton = btn;
        CancelButton = btn;
    }
}
