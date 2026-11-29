using CurrencyExchange.Server.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Sockets;

namespace CurrencyExchange.Server.Networking;

public sealed class TcpServer
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly SessionManager _sessions;
    private readonly ServerOptions _options;
    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger<TcpServer> _log;

    public TcpServer(
        IServiceScopeFactory scopeFactory,
        SessionManager sessions,
        IOptions<ServerOptions> options,
        ILoggerFactory loggerFactory,
        ILogger<TcpServer> log)
    {
        _scopeFactory = scopeFactory;
        _sessions = sessions;
        _options = options.Value;
        _loggerFactory = loggerFactory;
        _log = log;
    }

    public async Task RunAsync(CancellationToken ct)
    {
        var address = IPAddress.Parse(_options.BindAddress);
        var listener = new TcpListener(address, _options.Port);
        listener.Start();
        _log.LogInformation("TCP server started on {Addr}:{Port}", _options.BindAddress, _options.Port);

        try
        {
            while (!ct.IsCancellationRequested)
            {
                TcpClient client;
                try { client = await listener.AcceptTcpClientAsync(ct); }
                catch (OperationCanceledException) { break; }

                _ = Task.Run(() => HandleClientAsync(client, ct), ct);
            }
        }
        finally
        {
            listener.Stop();
            _log.LogInformation("TCP server stopped.");
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken ct)
    {
        var endpoint = client.Client.RemoteEndPoint?.ToString() ?? "?";
        _log.LogInformation("Client connected: {Endpoint}", endpoint);

        var sessionLog = _loggerFactory.CreateLogger($"ClientSession[{endpoint}]");
        var session = new ClientSession(client, _scopeFactory, _sessions, sessionLog);
        await session.RunAsync(ct);

        _log.LogInformation("Client disconnected: {Endpoint}", endpoint);
    }
}
