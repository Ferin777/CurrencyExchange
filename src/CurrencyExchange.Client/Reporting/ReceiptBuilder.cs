using CurrencyExchange.Client.Branding;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Enums;
using System.Text;

namespace CurrencyExchange.Client.Reporting;

public static class ReceiptBuilder
{
    public static string Build(OperationDto op)
    {
        var sb = new StringBuilder();
        var line = new string('─', 46);

        sb.AppendLine(Line("КАССОВЫЙ ЧЕК", true));
        sb.AppendLine(Line("О ВАЛЮТНО-ОБМЕННОЙ ОПЕРАЦИИ", true));
        sb.AppendLine();
        sb.AppendLine(AppBrand.BankFullName);
        sb.AppendLine(AppBrand.BankAddress);
        sb.AppendLine($"УНП {AppBrand.BankUNP.Replace("УНП ", "")}");
        sb.AppendLine(AppBrand.BankLicense);
        sb.AppendLine(line);
        sb.AppendLine($"ОПЕРАЦИЯ № {op.OperationNumber}");
        sb.AppendLine($"ДАТА:      {op.CreatedAt.ToLocalTime():dd.MM.yyyy}");
        sb.AppendLine($"ВРЕМЯ:     {op.CreatedAt.ToLocalTime():HH:mm:ss}");
        sb.AppendLine(line);
        sb.AppendLine($"ВИД:       {(op.Type == OperationType.Buy ? "ПОКУПКА ВАЛЮТЫ" : "ПРОДАЖА ВАЛЮТЫ")}");
        if (!string.IsNullOrEmpty(op.ClientFullName))
            sb.AppendLine($"КЛИЕНТ:    {op.ClientFullName}");
        sb.AppendLine(line);
        sb.AppendLine($"СУММА:     {op.Amount:N2} {op.CurrencyCode}");
        sb.AppendLine($"КУРС:      {op.Rate:N4} BYN за 1 {op.CurrencyCode}");
        sb.AppendLine($"К ОПЛАТЕ:  {op.AmountByn:N2} BYN");
        sb.AppendLine(line);
        sb.AppendLine($"КАССИР:    {op.UserLogin}");

        if (!string.IsNullOrEmpty(op.Comment))
            sb.AppendLine($"КОММЕНТ.:  {op.Comment}");

        sb.AppendLine();
        sb.AppendLine($"Сформирован автоматически системой");
        sb.AppendLine($"«{AppBrand.ProductName}» v{AppBrand.ProductVersion}");
        sb.AppendLine($"© {DateTime.Now.Year} {AppBrand.BankShortName}");
        sb.AppendLine();
        sb.AppendLine("Подпись клиента: _____________________");
        sb.AppendLine();
        sb.AppendLine("С правилами проведения валютно-обменных");
        sb.AppendLine("операций ознакомлен(а).");

        return sb.ToString();
    }

    private static string Line(string text, bool center = false)
    {
        if (!center) return text;
        var pad = Math.Max(0, (46 - text.Length) / 2);
        return new string(' ', pad) + text;
    }
}
