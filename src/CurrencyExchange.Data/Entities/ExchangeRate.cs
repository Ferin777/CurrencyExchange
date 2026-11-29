namespace CurrencyExchange.Data.Entities;

public class ExchangeRate
{
    public int Id { get; set; }
    public int CurrencyId { get; set; }
    public Currency Currency { get; set; } = null!;

    /// <summary>Официальный курс НБРБ, приведённый к 1 единице валюты.</summary>
    public decimal NbrbRate { get; set; }

    /// <summary>Дата, на которую НБРБ установил официальный курс.</summary>
    public DateTime? NbrbRateDate { get; set; }

    /// <summary>Маржа банка на покупку (доля, например, 0.015 для 1.5%).</summary>
    public decimal BuyMargin { get; set; }

    /// <summary>Маржа банка на продажу (доля, например, 0.015 для 1.5%).</summary>
    public decimal SellMargin { get; set; }

    /// <summary>Курс покупки (за 1 единицу валюты).</summary>
    public decimal BuyRate { get; set; }

    /// <summary>Курс продажи (за 1 единицу валюты).</summary>
    public decimal SellRate { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>null — курс обновлён автоматически из НБРБ.</summary>
    public int? UpdatedByUserId { get; set; }
    public User? UpdatedByUser { get; set; }

    /// <summary>Признак автоматического обновления.</summary>
    public bool IsAutoUpdated => UpdatedByUserId is null;
}
