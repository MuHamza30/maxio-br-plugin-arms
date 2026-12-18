<!-- Generated file — do not edit; regenerated with the SDK. -->

# ReferralCodes — operations

Accessor: `client.ReferralCodes` · Source: `src/MaxioAdvancedBilling/Api/ReferralCodes.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ValidateReferralCode

- **Auth**: `options.BasicAuth`
- **Signature**: `ValidateReferralCode(ValidateReferralCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Code`
- **Query params (wire ← C#)**: `code` ← `Code`
- **Returns**: `ReferralValidationResponse`
- **Result**: `Task<ApiResult<ReferralValidationResponse, ValidateReferralCodeError>> ValidateReferralCodeAsResult(ValidateReferralCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ValidateReferralCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetSingleStringErrorResponseModel([NotNullWhen(true)] out SingleStringErrorResponseModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ValidateReferralCodeRequest` | `src/MaxioAdvancedBilling/Requests/ReferralCodes/ValidateReferralCodeRequest.cs` |
| `ReferralValidationResponse` | `src/MaxioAdvancedBilling/Models/ReferralValidationResponse.cs` |
| `ValidateReferralCodeError` | `src/MaxioAdvancedBilling/Errors/ValidateReferralCodeError.cs` |
| `SingleStringErrorResponseModel` | `src/MaxioAdvancedBilling/Models/SingleStringErrorResponseModel.cs` |

