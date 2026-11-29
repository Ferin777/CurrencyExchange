namespace CurrencyExchange.Shared.Requests;

public sealed record GetClientsRequest(
    string? Search,
    bool IncludeArchived = false,
    int Limit = 500);
