using System.Drawing.Printing;
using CurrencyExchange.Client.Reporting;
using CurrencyExchange.Shared.DTOs;

namespace CurrencyExchange.Client.Forms;

public sealed class ReceiptForm : Form
{
    private readonly string _receiptText;
    private readonly PrintDocument _printDoc = new();

    public ReceiptForm(OperationDto op)
    {
        _receiptText = ReceiptBuilder.Build(op);

        Text = $"Квитанция по операции {op.OperationNumber}";
        Width = 620;
        Height = 640;
        MinimumSize = new Size(560, 560);
        StartPosition = FormStartPosition.CenterParent;

        var preview = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 10),
            BackColor = Color.White,
            Text = _receiptText,
            WordWrap = false
        };

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(8)
        };
        var printBtn = new Button { Text = "Печать", AutoSize = true, MinimumSize = new Size(120, 36) };
        var copyBtn  = new Button { Text = "Скопировать в буфер", AutoSize = true, MinimumSize = new Size(180, 36) };
        var closeBtn = new Button { Text = "Закрыть", AutoSize = true, MinimumSize = new Size(100, 36) };
        toolbar.Controls.Add(printBtn);
        toolbar.Controls.Add(copyBtn);
        toolbar.Controls.Add(closeBtn);

        printBtn.Click += (_, _) => PrintReceipt();
        copyBtn.Click  += (_, _) =>
        {
            Clipboard.SetText(_receiptText);
            MessageBox.Show(this, "Текст квитанции скопирован в буфер обмена.",
                "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
        closeBtn.Click += (_, _) => Close();

        _printDoc.DocumentName = $"Квитанция_{op.OperationNumber}";
        _printDoc.PrintPage += PrintDocument_PrintPage;

        Controls.Add(preview);
        Controls.Add(toolbar);
    }

    private void PrintReceipt()
    {
        using var dlg = new PrintDialog { Document = _printDoc };
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            try { _printDoc.Print(); }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось отправить на печать:\n" + ex.Message,
                    "Ошибка печати", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
    {
        using var font = new Font("Consolas", 10);
        var y = e.MarginBounds.Top;
        foreach (var rawLine in _receiptText.Split('\n'))
        {
            var line = rawLine.TrimEnd('\r');
            e.Graphics!.DrawString(line, font, Brushes.Black, e.MarginBounds.Left, y);
            y += (int)font.GetHeight(e.Graphics) + 1;
            if (y > e.MarginBounds.Bottom - font.Height) break;
        }
    }
}
