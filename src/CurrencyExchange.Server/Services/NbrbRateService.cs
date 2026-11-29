using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

namespace CurrencyExchange.Server.Services;

public sealed class NbrbRateDto
{
    [JsonPropertyName("Cur_ID")]          public int Cur_ID { get; set; }
    [JsonPropertyName("Date")]            public DateTime Date { get; set; }
    [JsonPropertyName("Cur_Abbreviation")] public string Cur_Abbreviation { get; set; } = "";
    [JsonPropertyName("Cur_Scale")]       public int Cur_Scale { get; set; }
    [JsonPropertyName("Cur_Name")]        public string Cur_Name { get; set; } = "";
    [JsonPropertyName("Cur_OfficialRate")] public decimal Cur_OfficialRate { get; set; }
}

public sealed class NbrbRateService
{
    private const string Url = "https://api.nbrb.by/exrates/rates?periodicity=0";
    private readonly HttpClient _http;
    private readonly ILogger<NbrbRateService> _log;

    public NbrbRateService(HttpClient http, ILogger<NbrbRateService> log)
    {
        _http = http;
        _http.Timeout = TimeSpan.FromSeconds(15);
        _log = log;
    }

    public async Task<IReadOnlyList<NbrbRateDto>> GetRatesAsync(CancellationToken ct)
    {
        try
        {
            var list = await _http.GetFromJsonAsync<List<NbrbRateDto>>(Url, ct);
            if (list is null || list.Count == 0)
                throw new InvalidOperationException("NBRB returned empty response.");

            _log.LogInformation("Fetched {Count} rates from NBRB.", list.Count);
            return list;
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Failed to fetch NBRB rates.");
            throw;
        }
    }
}
