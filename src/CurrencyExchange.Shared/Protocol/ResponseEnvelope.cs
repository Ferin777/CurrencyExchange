using System.Text.Json;

namespace CurrencyExchange.Shared.Protocol;

public sealed class ResponseEnvelope
{
    public Guid RequestId { get; set; }
    public bool Success { get; set; }
    public string? ErrorCode { get; set; }
    public string? Message { get; set; }
    public JsonElement? Payload { get; set; }

    public static ResponseEnvelope Ok(Guid id, object? payload = null) => new()
    {
        RequestId = id,
        Success = true,
        Payload = payload is null ? null : ToElement(payload)
    };

    public static ResponseEnvelope Fail(Guid id, string errorCode, string message) => new()
    {
        RequestId = id,
        Success = false,
        ErrorCode = errorCode,
        Message = message
    };

    private static JsonElement ToElement(object payload) =>
        JsonSerializer.SerializeToElement(payload, JsonDefaults.Options);
}
