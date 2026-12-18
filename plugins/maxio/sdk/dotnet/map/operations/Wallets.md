<!-- Generated file — do not edit; regenerated with the SDK. -->

# Wallets — operations

Accessor: `client.Wallets` · Source: `src/MaxioAdvancedBilling/Api/Wallets.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ArchiveWallet

- **Auth**: `options.BasicAuth`
- **Signature**: `ArchiveWallet(ArchiveWalletRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `WalletResponse`
- **Result**: `Task<ApiResult<WalletResponse, ArchiveWalletError>> ArchiveWalletAsResult(ArchiveWalletRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ArchiveWalletError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetWalletErrorResponseModel([NotNullWhen(true)] out WalletErrorResponseModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArchiveWalletRequest` | `src/MaxioAdvancedBilling/Requests/Wallets/ArchiveWalletRequest.cs` |
| `WalletResponse` | `src/MaxioAdvancedBilling/Models/WalletResponse.cs` |
| `ArchiveWalletError` | `src/MaxioAdvancedBilling/Errors/ArchiveWalletError.cs` |
| `WalletErrorResponseModel` | `src/MaxioAdvancedBilling/Models/WalletErrorResponseModel.cs` |

### CreateWallet

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateWallet(CreateWalletOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `WalletResponse`
- **Result**: `Task<ApiResult<WalletResponse, CreateWalletError>> CreateWalletAsResult(CreateWalletOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWalletError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetWalletErrorResponseModel([NotNullWhen(true)] out WalletErrorResponseModel? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWalletOperationRequest` | `src/MaxioAdvancedBilling/Requests/Wallets/CreateWalletOperationRequest.cs` |
| `CreateWalletRequest` | `src/MaxioAdvancedBilling/Models/CreateWalletRequest.cs` |
| `WalletResponse` | `src/MaxioAdvancedBilling/Models/WalletResponse.cs` |
| `CreateWalletError` | `src/MaxioAdvancedBilling/Errors/CreateWalletError.cs` |
| `WalletErrorResponseModel` | `src/MaxioAdvancedBilling/Models/WalletErrorResponseModel.cs` |

### ListWallets

- **Auth**: `options.BasicAuth`
- **Signature**: `ListWallets(ListWalletsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `subscription_id` ← `SubscriptionId`, `status` ← `Status`
- **Returns**: `WalletsListResponse`
- **Result**: `Task<ApiResult<WalletsListResponse, ListWalletsError>> ListWalletsAsResult(ListWalletsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWalletsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetWalletErrorResponseModel([NotNullWhen(true)] out WalletErrorResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWalletsRequest` | `src/MaxioAdvancedBilling/Requests/Wallets/ListWalletsRequest.cs` |
| `StatusListWallets` | `src/MaxioAdvancedBilling/Models/Enums/StatusListWallets.cs` |
| `WalletsListResponse` | `src/MaxioAdvancedBilling/Models/WalletsListResponse.cs` |
| `ListWalletsError` | `src/MaxioAdvancedBilling/Errors/ListWalletsError.cs` |
| `WalletErrorResponseModel` | `src/MaxioAdvancedBilling/Models/WalletErrorResponseModel.cs` |

### ReadWallet

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadWallet(ReadWalletRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `WalletResponse`
- **Result**: `Task<ApiResult<WalletResponse, ReadWalletError>> ReadWalletAsResult(ReadWalletRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReadWalletError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetWalletErrorResponseModel([NotNullWhen(true)] out WalletErrorResponseModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReadWalletRequest` | `src/MaxioAdvancedBilling/Requests/Wallets/ReadWalletRequest.cs` |
| `WalletResponse` | `src/MaxioAdvancedBilling/Models/WalletResponse.cs` |
| `ReadWalletError` | `src/MaxioAdvancedBilling/Errors/ReadWalletError.cs` |
| `WalletErrorResponseModel` | `src/MaxioAdvancedBilling/Models/WalletErrorResponseModel.cs` |

### UpdateWallet

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateWallet(UpdateWalletOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `WalletResponse`
- **Result**: `Task<ApiResult<WalletResponse, UpdateWalletError>> UpdateWalletAsResult(UpdateWalletOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWalletError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetWalletErrorResponseModel([NotNullWhen(true)] out WalletErrorResponseModel? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWalletOperationRequest` | `src/MaxioAdvancedBilling/Requests/Wallets/UpdateWalletOperationRequest.cs` |
| `UpdateWalletRequest` | `src/MaxioAdvancedBilling/Models/UpdateWalletRequest.cs` |
| `WalletResponse` | `src/MaxioAdvancedBilling/Models/WalletResponse.cs` |
| `UpdateWalletError` | `src/MaxioAdvancedBilling/Errors/UpdateWalletError.cs` |
| `WalletErrorResponseModel` | `src/MaxioAdvancedBilling/Models/WalletErrorResponseModel.cs` |

