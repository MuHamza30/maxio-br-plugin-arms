<!-- Generated file — do not edit; regenerated with the SDK. -->

# UserToken — operations

Accessor: `client.UserToken` · Source: `src/MindbodyPublicApi/Api/UserToken.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### IssueToken

- **Auth**: `options.ApiKey`
- **Signature**: `IssueToken(IssueTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IssueResponse`
- **Error**: `ApiException<IssueTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorResponseModel([NotNullWhen(true)] out ApiErrorResponseModel? value)` [400, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IssueTokenRequest` | `src/MindbodyPublicApi/Requests/UserToken/IssueTokenRequest.cs` |
| `IssueRequest` | `src/MindbodyPublicApi/Models/IssueRequest.cs` |
| `IssueResponse` | `src/MindbodyPublicApi/Models/IssueResponse.cs` |
| `IssueTokenError` | `src/MindbodyPublicApi/Errors/IssueTokenError.cs` |
| `ApiErrorResponseModel` | `src/MindbodyPublicApi/Models/ApiErrorResponseModel.cs` |

### RenewToken

- **Auth**: `options.ApiKey`
- **Signature**: `RenewToken(RenewTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RenewTokenRequest` | `src/MindbodyPublicApi/Requests/UserToken/RenewTokenRequest.cs` |

### RevokeToken

- **Auth**: `options.ApiKey`
- **Signature**: `RevokeToken(RevokeTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RevokeTokenRequest` | `src/MindbodyPublicApi/Requests/UserToken/RevokeTokenRequest.cs` |

