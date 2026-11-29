namespace CurrencyExchange.Shared.Protocol;

public static class CommandNames
{
    public const string Ping = "Ping";
    public const string Login = "Login";
    public const string Logout = "Logout";
    public const string GetCurrentUser = "GetCurrentUser";

    public const string GetCurrencies = "GetCurrencies";
    public const string GetRates = "GetRates";
    public const string UpdateRate = "UpdateRate";

    public const string GetClients = "GetClients";
    public const string CreateClient = "CreateClient";
    public const string UpdateClient = "UpdateClient";
    public const string DeleteClient = "DeleteClient";

    public const string CreateOperation = "CreateOperation";
    public const string GetOperations = "GetOperations";
    public const string GetReport = "GetReport";
    public const string VoidOperation = "VoidOperation";

    public const string GetUsers = "GetUsers";
    public const string CreateUser = "CreateUser";
    public const string SetUserActive = "SetUserActive";
    public const string GetRoles = "GetRoles";

    public const string GetPublicRates = "GetPublicRates";
    public const string RecalculateRates = "RecalculateRates";
}
