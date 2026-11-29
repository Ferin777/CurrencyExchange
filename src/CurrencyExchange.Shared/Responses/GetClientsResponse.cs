using CurrencyExchange.Shared.DTOs;

namespace CurrencyExchange.Shared.Responses;

public sealed record GetClientsResponse(IReadOnlyList<ClientDto> Clients);
