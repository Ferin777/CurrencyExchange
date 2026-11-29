using System.Buffers.Binary;
using System.Text.Json;

namespace CurrencyExchange.Shared.Protocol;

public static class FrameProtocol
{
    public const int MaxFrameBytes = 4 * 1024 * 1024;

    public static async Task WriteAsync(Stream stream, object message, CancellationToken ct = default)
    {
        var json = JsonSerializer.SerializeToUtf8Bytes(message, JsonDefaults.Options);
        if (json.Length <= 0 || json.Length > MaxFrameBytes)
            throw new InvalidOperationException($"Invalid frame size: {json.Length}.");

        var header = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(header, json.Length);

        await stream.WriteAsync(header, ct);
        await stream.WriteAsync(json, ct);
        await stream.FlushAsync(ct);
    }

    public static async Task<T> ReadAsync<T>(Stream stream, CancellationToken ct = default)
    {
        var header = new byte[4];
        await ReadExactlyAsync(stream, header, ct);

        var length = BinaryPrimitives.ReadInt32BigEndian(header);
        if (length <= 0 || length > MaxFrameBytes)
            throw new InvalidOperationException($"Invalid frame length: {length}.");

        var body = new byte[length];
        await ReadExactlyAsync(stream, body, ct);

        var msg = JsonSerializer.Deserialize<T>(body, JsonDefaults.Options);
        return msg ?? throw new InvalidOperationException("Empty frame payload.");
    }

    private static async Task ReadExactlyAsync(Stream stream, Memory<byte> buffer, CancellationToken ct)
    {
        var total = 0;
        while (total < buffer.Length)
        {
            var n = await stream.ReadAsync(buffer[total..], ct);
            if (n == 0) throw new EndOfStreamException("Connection closed by remote host.");
            total += n;
        }
    }
}
