using CurrencyExchange.Server.Services;
using CurrencyExchange.Shared.Protocol;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Net.Sockets;

namespace CurrencyExchange.Server.Networking;

public sealed class ClientSession
{
    private readonly TcpClient _tcp;
    private readonly NetworkStream _stream;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly SessionManager _sessions;
    private readonly ILogger _log;

    public ClientSession(
        TcpClient tcp,
        IServiceScopeFactory scopeFactory,
        SessionManager sessions,
        ILogger log)
    {
        _tcp = tcp;
        _stream = tcp.GetStream();
        _scopeFactory = scopeFactory;
        _sessions = sessions;
        _log = log;
    }

    public async Task RunAsync(CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested)
            {
                RequestEnvelope request;
                try
                {
                    request = await FrameProtocol.ReadAsync<RequestEnvelope>(_stream, ct);
                }
                catch (EndOfStreamException)
                {
                    return;
                }

                var response = await HandleAsync(request, ct);
                await FrameProtocol.WriteAsync(_stream, response, ct);
            }
        }
        catch (OperationCanceledException) { }
        catch (IOException) { }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "Session terminated with error.");
        }
        finally
        {
            try { _stream.Close(); } catch { }
            try { _tcp.Close(); } catch { }
        }
    }

    private async Task<ResponseEnvelope> HandleAsync(RequestEnvelope request, CancellationToken ct)
    {
        Session? session = null;

        if (CommandDispatcher.RequiresAuth(request.Command))
        {
            if (string.IsNullOrEmpty(request.Token))
                return ResponseEnvelope.Fail(request.RequestId, "UNAUTHORIZED", "Требуется авторизация.");

            session = _sessions.Get(request.Token);
            if (session is null)
                return ResponseEnvelope.Fail(request.RequestId, "UNAUTHORIZED", "Сессия истекла или не найдена.");
        }

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var dispatcher = scope.ServiceProvider.GetRequiredService<CommandDispatcher>();
            return await dispatcher.DispatchAsync(request, session, ct);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Dispatch failed for {Command}", request.Command);
            return ResponseEnvelope.Fail(request.RequestId, "INTERNAL", "Внутренняя ошибка сервера.");
        }
    }
}
