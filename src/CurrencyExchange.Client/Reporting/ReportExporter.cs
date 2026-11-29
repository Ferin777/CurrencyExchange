using ClosedXML.Excel;
using CurrencyExchange.Client.Branding;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Responses;

namespace CurrencyExchange.Client.Reporting;

public static class ReportExporter
{
    public static void ExportToTxt(
        string path, GetReportResponse report,
        DateTime from, DateTime to, UserDto user, string? currencyFilter)
    {
        using var w = new StreamWriter(path);
        w.WriteLine(AppBrand.BankFullName);
        w.WriteLine(AppBrand.BankAddress);
        w.WriteLine($"Тел.: {AppBrand.BankPhone}   E-mail: {AppBrand.BankEmail}");
        w.WriteLine(AppBrand.BankLicense);
        w.WriteLine(new string('=', 74));
        w.WriteLine("ОТЧЁТ ПО ВАЛЮТНО-ОБМЕННЫМ ОПЕРАЦИЯМ");
        w.WriteLine(new string('=', 74));
        w.WriteLine($"Период:            {from:dd.MM.yyyy} — {to:dd.MM.yyyy}");
        w.WriteLine($"Сформировал:       {user.FullName} ({user.RoleDisplayName})");
        w.WriteLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        if (!string.IsNullOrEmpty(currencyFilter))
            w.WriteLine($"Валюта:            {currencyFilter}");
        w.WriteLine(new string('-', 74));
        w.WriteLine($"{"Валюта",-10}{"Сумма в валюте",22}{"Сумма BYN",20}{"Кол-во",12}");
        w.WriteLine(new string('-', 74));

        foreach (var t in report.Totals)
            w.WriteLine($"{t.CurrencyCode,-10}{t.TotalAmount,22:N2}{t.TotalAmountByn,20:N2}{t.OperationCount,12}");

        w.WriteLine(new string('-', 74));
        w.WriteLine($"Всего операций за период: {report.TotalOperationCount}");
        w.WriteLine();
        w.WriteLine("Аннулированные операции в отчёт не включены.");
        w.WriteLine($"Отчёт сформирован автоматически системой «{AppBrand.ProductName}» v{AppBrand.ProductVersion}.");
        w.WriteLine($"© {DateTime.Now.Year} {AppBrand.BankFullName}");
    }

    public static void ExportToXlsx(
        string path, GetReportResponse report,
        DateTime from, DateTime to, UserDto user, string? currencyFilter)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Отчёт");

        ws.Cell(1, 1).Value = AppBrand.BankFullName;
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Range(1, 1, 1, 4).Merge();

        ws.Cell(2, 1).Value = AppBrand.BankAddress;
        ws.Cell(2, 1).Style.Font.FontSize = 9;
        ws.Cell(2, 1).Style.Font.FontColor = XLColor.Gray;
        ws.Range(2, 1, 2, 4).Merge();

        ws.Cell(3, 1).Value = "ОТЧЁТ ПО ВАЛЮТНО-ОБМЕННЫМ ОПЕРАЦИЯМ";
        ws.Cell(3, 1).Style.Font.Bold = true;
        ws.Cell(3, 1).Style.Font.FontSize = 13;
        ws.Range(3, 1, 3, 4).Merge();
        ws.Range(3, 1, 3, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        var metaRow = 5;
        void Meta(string label, string value)
        {
            ws.Cell(metaRow, 1).Value = label;
            ws.Cell(metaRow, 1).Style.Font.Bold = true;
            ws.Cell(metaRow, 2).Value = value;
            ws.Range(metaRow, 2, metaRow, 4).Merge();
            metaRow++;
        }

        Meta("Период:", $"{from:dd.MM.yyyy} — {to:dd.MM.yyyy}");
        Meta("Сформировал:", $"{user.FullName} ({user.RoleDisplayName})");
        Meta("Дата формирования:", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
        if (!string.IsNullOrEmpty(currencyFilter))
            Meta("Валюта:", currencyFilter);

        var headerRow = metaRow + 1;
        ws.Cell(headerRow, 1).Value = "Валюта";
        ws.Cell(headerRow, 2).Value = "Сумма в валюте";
        ws.Cell(headerRow, 3).Value = "Сумма BYN";
        ws.Cell(headerRow, 4).Value = "Кол-во операций";

        var hr = ws.Range(headerRow, 1, headerRow, 4);
        hr.Style.Font.Bold = true;
        hr.Style.Fill.BackgroundColor = XLColor.LightGray;
        hr.Style.Border.TopBorder = XLBorderStyleValues.Thin;
        hr.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
        hr.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        var row = headerRow + 1;
        foreach (var t in report.Totals)
        {
            ws.Cell(row, 1).Value = t.CurrencyCode;
            ws.Cell(row, 2).Value = t.TotalAmount;
            ws.Cell(row, 2).Style.NumberFormat.Format = "#,##0.00";
            ws.Cell(row, 3).Value = t.TotalAmountByn;
            ws.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";
            ws.Cell(row, 4).Value = t.OperationCount;
            ws.Row(row).Style.Border.BottomBorder = XLBorderStyleValues.Dotted;
            row++;
        }

        row++;
        ws.Cell(row, 1).Value = $"Всего операций за период: {report.TotalOperationCount}";
        ws.Cell(row, 1).Style.Font.Bold = true;
        ws.Range(row, 1, row, 4).Merge();

        row += 2;
        ws.Cell(row, 1).Value = "Аннулированные операции в отчёт не включены.";
        ws.Cell(row, 1).Style.Font.FontSize = 9;
        ws.Cell(row, 1).Style.Font.FontColor = XLColor.Gray;
        ws.Range(row, 1, row, 4).Merge();

        row++;
        ws.Cell(row, 1).Value =
            $"Отчёт сформирован автоматически системой «{AppBrand.ProductName}» v{AppBrand.ProductVersion}. © {DateTime.Now.Year} {AppBrand.BankFullName}";
        ws.Cell(row, 1).Style.Font.FontSize = 9;
        ws.Cell(row, 1).Style.Font.FontColor = XLColor.Gray;
        ws.Range(row, 1, row, 4).Merge();

        ws.Columns().AdjustToContents();
        ws.Column(1).Width = Math.Max(ws.Column(1).Width, 12);
        ws.Column(2).Width = Math.Max(ws.Column(2).Width, 20);
        ws.Column(3).Width = Math.Max(ws.Column(3).Width, 20);
        ws.Column(4).Width = Math.Max(ws.Column(4).Width, 18);

        wb.SaveAs(path);
    }
}
