using System.Text.Json;

namespace CurrencyExchange.Shared.Protocol;

public sealed class RequestEnvelope
{
    public Guid RequestId { get; set; } = Guid.NewGuid();
    public string Command { get; set; } = string.Empty;
    public string? Token { get; set; }
    public JsonElement? Payload { get; set; }
}
