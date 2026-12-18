<!-- Generated file — do not edit; regenerated with the SDK. -->

# WalletProducts — operations

Accessor: `client.WalletProducts` · Source: `src/MaxioAdvancedBilling/Api/WalletProducts.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ArchiveWalletProduct

- **Auth**: `options.BasicAuth`
- **Signature**: `ArchiveWalletProduct(ArchiveWalletProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `WalletProductResponse`
- **Result**: `Task<ApiResult<WalletProductResponse, ArchiveWalletProductError>> ArchiveWalletProductAsResult(ArchiveWalletProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ArchiveWalletProductError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetWalletErrorResponseModel([NotNullWhen(true)] out WalletErrorResponseModel? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArchiveWalletProductRequest` | `src/MaxioAdvancedBilling/Requests/WalletProducts/ArchiveWalletProductRequest.cs` |
| `WalletProductResponse` | `src/MaxioAdvancedBilling/Models/WalletProductResponse.cs` |
| `ArchiveWalletProductError` | `src/MaxioAdvancedBilling/Errors/ArchiveWalletProductError.cs` |
| `WalletErrorResponseModel` | `src/MaxioAdvancedBilling/Models/WalletErrorResponseModel.cs` |

### CreateWalletProduct

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateWalletProduct(CreateWalletProductOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `WalletProductResponse`
- **Result**: `Task<ApiResult<WalletProductResponse, CreateWalletProductError>> CreateWalletProductAsResult(CreateWalletProductOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWalletProductError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetWalletErrorResponseModel([NotNullWhen(true)] out WalletErrorResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWalletProductOperationRequest` | `src/MaxioAdvancedBilling/Requests/WalletProducts/CreateWalletProductOperationRequest.cs` |
| `CreateWalletProductRequest` | `src/MaxioAdvancedBilling/Models/CreateWalletProductRequest.cs` |
| `WalletProductResponse` | `src/MaxioAdvancedBilling/Models/WalletProductResponse.cs` |
| `CreateWalletProductError` | `src/MaxioAdvancedBilling/Errors/CreateWalletProductError.cs` |
| `WalletErrorResponseModel` | `src/MaxioAdvancedBilling/Models/WalletErrorResponseModel.cs` |

### ListWalletProducts

- **Auth**: `options.BasicAuth`
- **Signature**: `ListWalletProducts(ListWalletProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `include_archived` ← `IncludeArchived`, `status` ← `Status`, `q` ← `Q`, `sort_by` ← `SortBy`, `sort_direction` ← `SortDirection`, `page` ← `Page`, `per_page` ← `PerPage`
- **Returns**: `WalletProductsListResponse`
- **Result**: `Task<ApiResult<WalletProductsListResponse, ListWalletProductsError>> ListWalletProductsAsResult(ListWalletProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWalletProductsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWalletProductsRequest` | `src/MaxioAdvancedBilling/Requests/WalletProducts/ListWalletProductsRequest.cs` |
| `StatusArchived` | `src/MaxioAdvancedBilling/Models/Enums/StatusArchived.cs` |
| `SortByListWalletProducts` | `src/MaxioAdvancedBilling/Models/Enums/SortByListWalletProducts.cs` |
| `SortDirection` | `src/MaxioAdvancedBilling/Models/Enums/SortDirection.cs` |
| `WalletProductsListResponse` | `src/MaxioAdvancedBilling/Models/WalletProductsListResponse.cs` |
| `ListWalletProductsError` | `src/MaxioAdvancedBilling/Errors/ListWalletProductsError.cs` |

### ReadWalletProduct

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadWalletProduct(ReadWalletProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `WalletProductResponse`
- **Result**: `Task<ApiResult<WalletProductResponse, ReadWalletProductError>> ReadWalletProductAsResult(ReadWalletProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReadWalletProductError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetWalletErrorResponseModel([NotNullWhen(true)] out WalletErrorResponseModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReadWalletProductRequest` | `src/MaxioAdvancedBilling/Requests/WalletProducts/ReadWalletProductRequest.cs` |
| `WalletProductResponse` | `src/MaxioAdvancedBilling/Models/WalletProductResponse.cs` |
| `ReadWalletProductError` | `src/MaxioAdvancedBilling/Errors/ReadWalletProductError.cs` |
| `WalletErrorResponseModel` | `src/MaxioAdvancedBilling/Models/WalletErrorResponseModel.cs` |

### ReadWalletProductUsage

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadWalletProductUsage(ReadWalletProductUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `WalletProductUsageResponse`
- **Result**: `Task<ApiResult<WalletProductUsageResponse, ReadWalletProductUsageError>> ReadWalletProductUsageAsResult(ReadWalletProductUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReadWalletProductUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetWalletErrorResponseModel([NotNullWhen(true)] out WalletErrorResponseModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReadWalletProductUsageRequest` | `src/MaxioAdvancedBilling/Requests/WalletProducts/ReadWalletProductUsageRequest.cs` |
| `WalletProductUsageResponse` | `src/MaxioAdvancedBilling/Models/WalletProductUsageResponse.cs` |
| `ReadWalletProductUsageError` | `src/MaxioAdvancedBilling/Errors/ReadWalletProductUsageError.cs` |
| `WalletErrorResponseModel` | `src/MaxioAdvancedBilling/Models/WalletErrorResponseModel.cs` |

### UnarchiveWalletProduct

- **Auth**: `options.BasicAuth`
- **Signature**: `UnarchiveWalletProduct(UnarchiveWalletProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `WalletProductResponse`
- **Result**: `Task<ApiResult<WalletProductResponse, UnarchiveWalletProductError>> UnarchiveWalletProductAsResult(UnarchiveWalletProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UnarchiveWalletProductError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetWalletErrorResponseModel([NotNullWhen(true)] out WalletErrorResponseModel? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnarchiveWalletProductRequest` | `src/MaxioAdvancedBilling/Requests/WalletProducts/UnarchiveWalletProductRequest.cs` |
| `WalletProductResponse` | `src/MaxioAdvancedBilling/Models/WalletProductResponse.cs` |
| `UnarchiveWalletProductError` | `src/MaxioAdvancedBilling/Errors/UnarchiveWalletProductError.cs` |
| `WalletErrorResponseModel` | `src/MaxioAdvancedBilling/Models/WalletErrorResponseModel.cs` |

### UpdateWalletProduct

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateWalletProduct(UpdateWalletProductOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `WalletProductResponse`
- **Result**: `Task<ApiResult<WalletProductResponse, UpdateWalletProductError>> UpdateWalletProductAsResult(UpdateWalletProductOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWalletProductError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403] · `TryGetWalletErrorResponseModel([NotNullWhen(true)] out WalletErrorResponseModel? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWalletProductOperationRequest` | `src/MaxioAdvancedBilling/Requests/WalletProducts/UpdateWalletProductOperationRequest.cs` |
| `UpdateWalletProductRequest` | `src/MaxioAdvancedBilling/Models/UpdateWalletProductRequest.cs` |
| `WalletProductResponse` | `src/MaxioAdvancedBilling/Models/WalletProductResponse.cs` |
| `UpdateWalletProductError` | `src/MaxioAdvancedBilling/Errors/UpdateWalletProductError.cs` |
| `WalletErrorResponseModel` | `src/MaxioAdvancedBilling/Models/WalletErrorResponseModel.cs` |

