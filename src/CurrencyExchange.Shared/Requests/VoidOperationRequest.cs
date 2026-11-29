namespace CurrencyExchange.Shared.Requests;

public sealed record VoidOperationRequest(int OperationId, string Reason);
