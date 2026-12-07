using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using MaxioAdvancedBilling.Core.ErrorResponse;
using MaxioAdvancedBilling.Core.Models;
using MaxioAdvancedBilling.Models;

namespace MaxioAdvancedBilling.Errors;

public sealed class CreateWalletTransactionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<WalletErrorResponseModel> _walletErrorResponseModelValue;

    private CreateWalletTransactionError(Optional<RawError> noContentValue,
        Optional<WalletErrorResponseModel> walletErrorResponseModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
        _walletErrorResponseModelValue = walletErrorResponseModelValue;
    }

    private static CreateWalletTransactionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default, default);

    private static CreateWalletTransactionError AsWalletErrorResponseModel(WalletErrorResponseModel value) =>
        new(default, Optional<WalletErrorResponseModel>.Some(value), default);

    private static CreateWalletTransactionError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetWalletErrorResponseModel([NotNullWhen(true)] out WalletErrorResponseModel? value) =>
        _walletErrorResponseModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent,
        Func<WalletErrorResponseModel, TResult> onWalletErrorResponseModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetWalletErrorResponseModel(out var walletErrorResponseModelValue) => onWalletErrorResponseModel(
                walletErrorResponseModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateWalletTransactionError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent,
        Action<WalletErrorResponseModel> onWalletErrorResponseModel,
        Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetWalletErrorResponseModel(out var walletErrorResponseModelValue)) onWalletErrorResponseModel(
            walletErrorResponseModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateWalletTransactionError)} holds no value.");
    }

    private static Task<CreateWalletTransactionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            403 => response.RawBody().As(AsNoContent),
            404 or 422 or 500 or 503 => response.Json<WalletErrorResponseModel>().As(AsWalletErrorResponseModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateWalletTransactionError> Response { get; } = new(Create);
}
