namespace CurrencyExchange.Data.Entities;

public class Currency
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Symbol { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>За сколько единиц котируется валюта: 1 для USD/EUR, 100 для RUB.</summary>
    public int RatePer { get; set; } = 1;

    /// <summary>Маржа покупки в процентах (например, 1.5 = 1.5%).</summary>
    public decimal BuyMarginPercent { get; set; } = 1.5m;

    /// <summary>Маржа продажи в процентах.</summary>
    public decimal SellMarginPercent { get; set; } = 1.5m;

    public ExchangeRate? Rate { get; set; }
}
