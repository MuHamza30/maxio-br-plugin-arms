<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProductPricePoints — operations

Accessor: `client.ProductPricePoints` · Source: `src/MaxioAdvancedBilling/Api/ProductPricePoints.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ArchiveProductPricePoint

- **Auth**: `options.BasicAuth`
- **Signature**: `ArchiveProductPricePoint(ArchiveProductPricePointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`, `PricePointId`
- **Returns**: `ProductPricePointResponse`
- **Result**: `Task<ApiResult<ProductPricePointResponse, ArchiveProductPricePointError>> ArchiveProductPricePointAsResult(ArchiveProductPricePointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ArchiveProductPricePointError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArchiveProductPricePointRequest` | `src/MaxioAdvancedBilling/Requests/ProductPricePoints/ArchiveProductPricePointRequest.cs` |
| `ProductId` | `src/MaxioAdvancedBilling/Models/AnyOf/ProductId.cs` |
| `PricePointIdCloneComponentPricePoint` | `src/MaxioAdvancedBilling/Models/AnyOf/PricePointIdCloneComponentPricePoint.cs` |
| `ProductPricePointResponse` | `src/MaxioAdvancedBilling/Models/ProductPricePointResponse.cs` |
| `ArchiveProductPricePointError` | `src/MaxioAdvancedBilling/Errors/ArchiveProductPricePointError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### BulkCreateProductPricePoints

- **Auth**: `options.BasicAuth`
- **Signature**: `BulkCreateProductPricePoints(BulkCreateProductPricePointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`
- **Returns**: `BulkCreateProductPricePointsResponse`
- **Result**: `Task<ApiResult<BulkCreateProductPricePointsResponse, BulkCreateProductPricePointsError>> BulkCreateProductPricePointsAsResult(BulkCreateProductPricePointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BulkCreateProductPricePointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BulkCreateProductPricePointsOperationRequest` | `src/MaxioAdvancedBilling/Requests/ProductPricePoints/BulkCreateProductPricePointsOperationRequest.cs` |
| `BulkCreateProductPricePointsRequest` | `src/MaxioAdvancedBilling/Models/BulkCreateProductPricePointsRequest.cs` |
| `BulkCreateProductPricePointsResponse` | `src/MaxioAdvancedBilling/Models/BulkCreateProductPricePointsResponse.cs` |
| `BulkCreateProductPricePointsError` | `src/MaxioAdvancedBilling/Errors/BulkCreateProductPricePointsError.cs` |

### CreateProductCurrencyPrices

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateProductCurrencyPrices(CreateProductCurrencyPricesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductPricePointId`
- **Returns**: `CurrencyPricesResponse`
- **Result**: `Task<ApiResult<CurrencyPricesResponse, CreateProductCurrencyPricesError>> CreateProductCurrencyPricesAsResult(CreateProductCurrencyPricesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateProductCurrencyPricesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorArrayMapResponseModel([NotNullWhen(true)] out ErrorArrayMapResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProductCurrencyPricesOperationRequest` | `src/MaxioAdvancedBilling/Requests/ProductPricePoints/CreateProductCurrencyPricesOperationRequest.cs` |
| `CreateProductCurrencyPricesRequest` | `src/MaxioAdvancedBilling/Models/CreateProductCurrencyPricesRequest.cs` |
| `CurrencyPricesResponse` | `src/MaxioAdvancedBilling/Models/CurrencyPricesResponse.cs` |
| `CreateProductCurrencyPricesError` | `src/MaxioAdvancedBilling/Errors/CreateProductCurrencyPricesError.cs` |
| `ErrorArrayMapResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorArrayMapResponseModel.cs` |

### CreateProductPricePoint

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateProductPricePoint(CreateProductPricePointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`
- **Returns**: `ProductPricePointResponse`
- **Result**: `Task<ApiResult<ProductPricePointResponse, CreateProductPricePointError>> CreateProductPricePointAsResult(CreateProductPricePointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateProductPricePointError>` — **Case A (typed)**
- **Error accessors**: `TryGetProductPricePointErrorResponseCreateProductPricePoint([NotNullWhen(true)] out ProductPricePointErrorResponseCreateProductPricePoint? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProductPricePointOperationRequest` | `src/MaxioAdvancedBilling/Requests/ProductPricePoints/CreateProductPricePointOperationRequest.cs` |
| `ProductId` | `src/MaxioAdvancedBilling/Models/AnyOf/ProductId.cs` |
| `CreateProductPricePointRequest` | `src/MaxioAdvancedBilling/Models/CreateProductPricePointRequest.cs` |
| `ProductPricePointResponse` | `src/MaxioAdvancedBilling/Models/ProductPricePointResponse.cs` |
| `CreateProductPricePointError` | `src/MaxioAdvancedBilling/Errors/CreateProductPricePointError.cs` |
| `ProductPricePointErrorResponseCreateProductPricePoint` | `src/MaxioAdvancedBilling/Models/ProductPricePointErrorResponseCreateProductPricePoint.cs` |

### ListAllProductPricePoints

- **Auth**: `options.BasicAuth`
- **Signature**: `ListAllProductPricePoints(ListAllProductPricePointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `direction` ← `Direction`, `filter` ← `Filter`, `include` ← `Include`, `page` ← `Page`, `per_page` ← `PerPage`
- **Returns**: `ListProductPricePointsResponse`
- **Result**: `Task<ApiResult<ListProductPricePointsResponse, ListAllProductPricePointsError>> ListAllProductPricePointsAsResult(ListAllProductPricePointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAllProductPricePointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllProductPricePointsRequest` | `src/MaxioAdvancedBilling/Requests/ProductPricePoints/ListAllProductPricePointsRequest.cs` |
| `SortingDirection` | `src/MaxioAdvancedBilling/Models/Enums/SortingDirection.cs` |
| `ListPricePointsFilter` | `src/MaxioAdvancedBilling/Models/ListPricePointsFilter.cs` |
| `ListProductsPricePointsInclude` | `src/MaxioAdvancedBilling/Models/Enums/ListProductsPricePointsInclude.cs` |
| `ListProductPricePointsResponse` | `src/MaxioAdvancedBilling/Models/ListProductPricePointsResponse.cs` |
| `ListAllProductPricePointsError` | `src/MaxioAdvancedBilling/Errors/ListAllProductPricePointsError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ListProductPricePoints

- **Auth**: `options.BasicAuth`
- **Signature**: `ListProductPricePoints(ListProductPricePointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `currency_prices` ← `CurrencyPrices`, `filter[type]` ← `FilterType` (comma-separated), `archived` ← `Archived`
- **Returns**: `ListProductPricePointsResponse`
- **Result**: `Task<ApiResult<ListProductPricePointsResponse, RawError>> ListProductPricePointsAsResult(ListProductPricePointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListProductPricePointsRequest` | `src/MaxioAdvancedBilling/Requests/ProductPricePoints/ListProductPricePointsRequest.cs` |
| `ProductId` | `src/MaxioAdvancedBilling/Models/AnyOf/ProductId.cs` |
| `PricePointType` | `src/MaxioAdvancedBilling/Models/Enums/PricePointType.cs` |
| `ListProductPricePointsResponse` | `src/MaxioAdvancedBilling/Models/ListProductPricePointsResponse.cs` |

### PromoteProductPricePointToDefault

- **Auth**: `options.BasicAuth`
- **Signature**: `PromoteProductPricePointToDefault(PromoteProductPricePointToDefaultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`, `PricePointId`
- **Returns**: `ProductResponse`
- **Result**: `Task<ApiResult<ProductResponse, RawError>> PromoteProductPricePointToDefaultAsResult(PromoteProductPricePointToDefaultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PromoteProductPricePointToDefaultRequest` | `src/MaxioAdvancedBilling/Requests/ProductPricePoints/PromoteProductPricePointToDefaultRequest.cs` |
| `ProductResponse` | `src/MaxioAdvancedBilling/Models/ProductResponse.cs` |

### ReadProductPricePoint

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadProductPricePoint(ReadProductPricePointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`, `PricePointId`
- **Query params (wire ← C#)**: `currency_prices` ← `CurrencyPrices`
- **Returns**: `ProductPricePointResponse`
- **Result**: `Task<ApiResult<ProductPricePointResponse, RawError>> ReadProductPricePointAsResult(ReadProductPricePointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ReadProductPricePointRequest` | `src/MaxioAdvancedBilling/Requests/ProductPricePoints/ReadProductPricePointRequest.cs` |
| `ProductId` | `src/MaxioAdvancedBilling/Models/AnyOf/ProductId.cs` |
| `PricePointIdCloneComponentPricePoint` | `src/MaxioAdvancedBilling/Models/AnyOf/PricePointIdCloneComponentPricePoint.cs` |
| `ProductPricePointResponse` | `src/MaxioAdvancedBilling/Models/ProductPricePointResponse.cs` |

### UnarchiveProductPricePoint

- **Auth**: `options.BasicAuth`
- **Signature**: `UnarchiveProductPricePoint(UnarchiveProductPricePointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`, `PricePointId`
- **Returns**: `ProductPricePointResponse`
- **Result**: `Task<ApiResult<ProductPricePointResponse, RawError>> UnarchiveProductPricePointAsResult(UnarchiveProductPricePointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UnarchiveProductPricePointRequest` | `src/MaxioAdvancedBilling/Requests/ProductPricePoints/UnarchiveProductPricePointRequest.cs` |
| `ProductPricePointResponse` | `src/MaxioAdvancedBilling/Models/ProductPricePointResponse.cs` |

### UpdateProductCurrencyPrices

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateProductCurrencyPrices(UpdateProductCurrencyPricesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductPricePointId`
- **Returns**: `CurrencyPricesResponse`
- **Result**: `Task<ApiResult<CurrencyPricesResponse, UpdateProductCurrencyPricesError>> UpdateProductCurrencyPricesAsResult(UpdateProductCurrencyPricesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateProductCurrencyPricesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorArrayMapResponseModel([NotNullWhen(true)] out ErrorArrayMapResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProductCurrencyPricesRequest` | `src/MaxioAdvancedBilling/Requests/ProductPricePoints/UpdateProductCurrencyPricesRequest.cs` |
| `UpdateCurrencyPricesRequest` | `src/MaxioAdvancedBilling/Models/UpdateCurrencyPricesRequest.cs` |
| `CurrencyPricesResponse` | `src/MaxioAdvancedBilling/Models/CurrencyPricesResponse.cs` |
| `UpdateProductCurrencyPricesError` | `src/MaxioAdvancedBilling/Errors/UpdateProductCurrencyPricesError.cs` |
| `ErrorArrayMapResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorArrayMapResponseModel.cs` |

### UpdateProductPricePoint

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateProductPricePoint(UpdateProductPricePointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`, `PricePointId`
- **Returns**: `ProductPricePointResponse`
- **Result**: `Task<ApiResult<ProductPricePointResponse, RawError>> UpdateProductPricePointAsResult(UpdateProductPricePointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateProductPricePointOperationRequest` | `src/MaxioAdvancedBilling/Requests/ProductPricePoints/UpdateProductPricePointOperationRequest.cs` |
| `ProductId` | `src/MaxioAdvancedBilling/Models/AnyOf/ProductId.cs` |
| `PricePointIdCloneComponentPricePoint` | `src/MaxioAdvancedBilling/Models/AnyOf/PricePointIdCloneComponentPricePoint.cs` |
| `UpdateProductPricePointRequest` | `src/MaxioAdvancedBilling/Models/UpdateProductPricePointRequest.cs` |
| `ProductPricePointResponse` | `src/MaxioAdvancedBilling/Models/ProductPricePointResponse.cs` |

