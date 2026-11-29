using System.Text.Json;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Requests;
using Microsoft.Extensions.Logging;

namespace CurrencyExchange.Server.Services;

public sealed class CommandDispatcher
{
    private readonly AuthService _auth;
    private readonly RateService _rates;
    private readonly ClientService _clients;
    private readonly OperationService _ops;
    private readonly UserService _users;
    private readonly ReportService _reports;
    private readonly ILogger<CommandDispatcher> _log;

    public CommandDispatcher(
        AuthService auth, RateService rates, ClientService clients,
        OperationService ops, UserService users, ReportService reports,
        ILogger<CommandDispatcher> log)
    {
        _auth = auth; _rates = rates; _clients = clients;
        _ops = ops; _users = users; _reports = reports; _log = log;
    }

    public static bool RequiresAuth(string command) =>
        command != CommandNames.Ping &&
        command != CommandNames.Login &&
        command != CommandNames.GetPublicRates;

    public async Task<ResponseEnvelope> DispatchAsync(
        RequestEnvelope request, Session? session, CancellationToken ct)
    {
        try
        {
            object? result = request.Command switch
            {
                CommandNames.Ping => new { pong = true, utc = DateTime.UtcNow },

                CommandNames.Login => await _auth.LoginAsync(Deserialize<LoginRequest>(request), ct),
                CommandNames.Logout => HandleLogout(session),
                CommandNames.GetCurrentUser => session!.User,

                CommandNames.GetPublicRates => await _rates.GetPublicRatesAsync(ct),
                CommandNames.GetCurrencies => await _rates.GetCurrenciesAsync(ct),
                CommandNames.GetRates => await _rates.GetRatesAsync(ct),
                CommandNames.UpdateRate => await _rates.UpdateRateAsync(
                    Deserialize<UpdateRateRequest>(request), session!.User, ct),
                CommandNames.RecalculateRates => await _rates.RecalculateAsync(session!.User, ct),

                CommandNames.GetClients => await _clients.GetAsync(
                    Deserialize<GetClientsRequest>(request), ct),
                CommandNames.CreateClient => await _clients.CreateAsync(
                    Deserialize<CreateClientRequest>(request), ct),
                CommandNames.DeleteClient => await HandleDeleteClientAsync(request, ct),

                CommandNames.CreateOperation => await _ops.CreateAsync(
                    Deserialize<CreateOperationRequest>(request), session!.User, ct),
                CommandNames.GetOperations => await _ops.GetAsync(
                    Deserialize<GetOperationsRequest>(request), ct),
                CommandNames.VoidOperation => await _ops.VoidAsync(
                    Deserialize<VoidOperationRequest>(request), session!.User, ct),

                CommandNames.GetReport => await _reports.GetAsync(
                    Deserialize<GetReportRequest>(request), session!.User, ct),

                CommandNames.GetRoles => await _users.GetRolesAsync(ct),
                CommandNames.GetUsers => await _users.GetUsersAsync(session!.User, ct),
                CommandNames.CreateUser => await _users.CreateAsync(
                    Deserialize<CreateUserRequest>(request), session!.User, ct),
                CommandNames.SetUserActive => await _users.SetActiveAsync(
                    Deserialize<SetUserActiveRequest>(request), session!.User, ct),

                _ => throw new DomainException("UNKNOWN_COMMAND", $"Неизвестная команда: {request.Command}")
            };

            return ResponseEnvelope.Ok(request.RequestId, result);
        }
        catch (DomainException ex)
        {
            return ResponseEnvelope.Fail(request.RequestId, ex.Code, ex.Message);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Unhandled error in command {Command}", request.Command);
            return ResponseEnvelope.Fail(request.RequestId, "INTERNAL", "Внутренняя ошибка сервера.");
        }
    }

    private async Task<object?> HandleDeleteClientAsync(RequestEnvelope request, CancellationToken ct)
    {
        await _clients.DeleteAsync(Deserialize<DeleteClientRequest>(request), ct);
        return new { ok = true };
    }

    private object? HandleLogout(Session? session)
    {
        if (session is not null) _auth.Logout(session.Token);
        return new { ok = true };
    }

    private static T Deserialize<T>(RequestEnvelope request)
    {
        if (request.Payload is null)
            throw new DomainException("BAD_REQUEST", "Отсутствует тело запроса.");

        var obj = request.Payload.Value.Deserialize<T>(JsonDefaults.Options);
        return obj ?? throw new DomainException("BAD_REQUEST", "Некорректное тело запроса.");
    }
}
