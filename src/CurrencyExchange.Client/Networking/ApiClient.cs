using CurrencyExchange.Shared.Protocol;
using System.Net.Sockets;
using System.Text.Json;

namespace CurrencyExchange.Client.Networking;

public sealed class ApiException : Exception
{
    public string Code { get; }
    public ApiException(string code, string message) : base(message) => Code = code;
}

public sealed class ApiClient : IDisposable
{
    private TcpClient? _tcp;
    private NetworkStream? _stream;
    private readonly SemaphoreSlim _ioLock = new(1, 1);
    private string? _token;

    public bool IsConnected => _tcp?.Connected == true;

    public async Task ConnectAsync(string host, int port, CancellationToken ct = default)
    {
        Disconnect();
        _tcp = new TcpClient();
        await _tcp.ConnectAsync(host, port, ct);
        _stream = _tcp.GetStream();
    }

    public void SetToken(string? token) => _token = token;

    public async Task<TResponse> SendAsync<TResponse>(
        string command, object? payload, CancellationToken ct = default)
    {
        if (_stream is null) throw new InvalidOperationException("Клиент не подключён.");

        await _ioLock.WaitAsync(ct);
        try
        {
            var request = new RequestEnvelope
            {
                Command = command,
                Token = _token,
                Payload = payload is null
                    ? null
                    : JsonSerializer.SerializeToElement(payload, JsonDefaults.Options)
            };

            await FrameProtocol.WriteAsync(_stream, request, ct);
            var response = await FrameProtocol.ReadAsync<ResponseEnvelope>(_stream, ct);

            if (!response.Success)
                throw new ApiException(response.ErrorCode ?? "UNKNOWN", response.Message ?? "Ошибка сервера.");

            if (response.Payload is null) return default!;
            return response.Payload.Value.Deserialize<TResponse>(JsonDefaults.Options)!;
        }
        finally
        {
            _ioLock.Release();
        }
    }

    public async Task SendNoResultAsync(string command, object? payload, CancellationToken ct = default)
    {
        if (_stream is null) throw new InvalidOperationException("Клиент не подключён.");

        await _ioLock.WaitAsync(ct);
        try
        {
            var request = new RequestEnvelope
            {
                Command = command,
                Token = _token,
                Payload = payload is null
                    ? null
                    : JsonSerializer.SerializeToElement(payload, JsonDefaults.Options)
            };

            await FrameProtocol.WriteAsync(_stream, request, ct);
            var response = await FrameProtocol.ReadAsync<ResponseEnvelope>(_stream, ct);
            if (!response.Success)
                throw new ApiException(response.ErrorCode ?? "UNKNOWN", response.Message ?? "Ошибка сервера.");
        }
        finally
        {
            _ioLock.Release();
        }
    }

    public void Disconnect()
    {
        try { _stream?.Close(); } catch { }
        try { _tcp?.Close(); } catch { }
        _stream = null;
        _tcp = null;
        _token = null;
    }

    public void Dispose()
    {
        Disconnect();
        _ioLock.Dispose();
    }
}
