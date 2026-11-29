namespace CurrencyExchange.Client.Branding;

public static class AppBrand
{
    public const string ProductName = "ОбменПро";
    public const string ProductFullName = "ОбменПро — автоматизированная система валютно-обменных операций";
    public const string ProductVersion = "1.0.0";

    public const string BankShortName = "ОАО «ПКБ»";
    public const string BankFullName = "ОАО «Полесский коммерческий банк»";
    public const string BankAddress = "225710, Республика Беларусь, г. Пинск, ул. Днепровской флотилии, 23";
    public const string BankPhone = "+375 (165) 31-22-33";
    public const string BankEmail = "info@pcb.by";
    public const string BankWebsite = "https://pcb.by";
    public const string BankLicense = "Лицензия Национального банка Республики Беларусь № 47 от 15.03.2019";
    public const string BankUNP = "УНП 200123456";

    public static string WindowTitle(string section) => $"{ProductName} — {section} — {BankShortName}";
}
