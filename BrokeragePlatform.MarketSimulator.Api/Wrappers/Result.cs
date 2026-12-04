using System.Net;

namespace BrokeragePlatform.MarketSimulator.Api.Wrappers;

public record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NullValue = new("Error.Nullable", "A null value was encountered");
    public static readonly Error InvestorNotFound = new("Investor.NotFound", "Investor was not found");
    public static readonly Error PortfolioNotFound = new("Portfolio.NotFound", "Portfolio was not found");
    public static readonly Error InevstorNotActive = new("Investor.NotActive", "Investor was not Active");
    public static readonly Error SymbolNotActive = new("Symbol.NotActive", "Symbol was not Active");
    public static readonly Error SymbolNotBetweenRange = new("Symbol.NotBetweenRange", "Symbol was Not Between Range");
    public static readonly Error WalletNotActive = new("Wallet.NotActive", "Wallet was not Active");
    public static readonly Error SymbolNotFound = new("Symbol.NotFound", "Symbol was not NotFound");
    public static readonly Error MarketNotFound = new("Market.NotFound", "Market was not NotFound");
}

public class Result
{
    public bool IsSuccess { get; init; }
    public bool IsFailure => !IsSuccess;
    public string? Message { get; init; }
    public HttpStatusCode Status { get; init; }
    public Error? Error { get; init; }

    protected Result(bool isSuccess, Error? error, HttpStatusCode status = HttpStatusCode.OK, string? message = null)
    {
        if (isSuccess && error != null && error != Error.None)
            throw new InvalidOperationException("Success result must not contain an error.");

        if (!isSuccess && (error is null || error == Error.None))
            throw new InvalidOperationException("Failure result must have an error.");

        IsSuccess = isSuccess;
        Error = error;
        Status = status;
        Message = message;
    }

    public static Result Success(HttpStatusCode status = HttpStatusCode.OK, string? message = null) =>
        new(true, Error.None, status, message);

    public static Result Failure(Error error, HttpStatusCode status = HttpStatusCode.InternalServerError, string? message = null) =>
        new(false, error, status, message);

    public static Result<T> Success<T>(T data, HttpStatusCode status = HttpStatusCode.OK, string? message = null) =>
        new(data, true, Error.None, status, message);

    public static Result<T> Failure<T>(Error error, HttpStatusCode status = HttpStatusCode.InternalServerError, string? message = null) =>
        new(default, false, error, status, message);

    public static Result<T> Create<T>(T? value) =>
        value is not null
            ? Success(value)
            : Failure<T>(Error.NullValue, HttpStatusCode.NotFound);

    public override string ToString() =>
        IsSuccess ? $"Success ({(int)Status})" : $"Failure: [{Error?.Code}] {Error?.Message} ({(int)Status})";

}

public class Result<T> : Result
{
    public T? Data { get; init; }

    internal Result(T? data, bool isSuccess, Error? error, HttpStatusCode status, string? message = null)
        : base(isSuccess, error, status, message)
    {
        Data = data;
    }
}
