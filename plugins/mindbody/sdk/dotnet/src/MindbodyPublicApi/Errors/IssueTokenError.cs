using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using MindbodyPublicApi.Core.ErrorResponse;
using MindbodyPublicApi.Core.Models;
using MindbodyPublicApi.Models;

namespace MindbodyPublicApi.Errors;

public sealed class IssueTokenError : ApiError
{
    private readonly Optional<ApiErrorResponseModel> _apiErrorResponseModelValue;

    private IssueTokenError(Optional<ApiErrorResponseModel> apiErrorResponseModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiErrorResponseModelValue = apiErrorResponseModelValue;
    }

    private static IssueTokenError AsApiErrorResponseModel(ApiErrorResponseModel value) =>
        new(Optional<ApiErrorResponseModel>.Some(value), default);

    private static IssueTokenError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value) =>
        _apiErrorResponseModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiErrorResponseModel, TResult> onApiErrorResponseModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiErrorResponseModel(out var apiErrorResponseModelValue) => onApiErrorResponseModel(
                apiErrorResponseModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(IssueTokenError)} holds no value.")
        };

    public void Match(Action<ApiErrorResponseModel> onApiErrorResponseModel, Action<RawError> otherwise)
    {
        if (TryGetApiErrorResponseModel(out var apiErrorResponseModelValue)) onApiErrorResponseModel(
            apiErrorResponseModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(IssueTokenError)} holds no value.");
    }

    private static Task<IssueTokenError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 403 => response.Json<ApiErrorResponseModel>().As(AsApiErrorResponseModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<IssueTokenError> Response { get; } = new(Create);
}
