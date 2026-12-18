<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProductFeatures — operations

Accessor: `client.ProductFeatures` · Source: `src/MaxioAdvancedBilling/Api/ProductFeatures.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateProductFeature

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateProductFeature(CreateProductFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`
- **Returns**: `FeatureCatalogItemResponse`
- **Result**: `Task<ApiResult<FeatureCatalogItemResponse, CreateProductFeatureError>> CreateProductFeatureAsResult(CreateProductFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateProductFeatureError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProductFeatureRequest` | `src/MaxioAdvancedBilling/Requests/ProductFeatures/CreateProductFeatureRequest.cs` |
| `CreateFeatureCatalogItemRequest` | `src/MaxioAdvancedBilling/Models/CreateFeatureCatalogItemRequest.cs` |
| `FeatureCatalogItemResponse` | `src/MaxioAdvancedBilling/Models/FeatureCatalogItemResponse.cs` |
| `CreateProductFeatureError` | `src/MaxioAdvancedBilling/Errors/CreateProductFeatureError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ListProductFeatures

- **Auth**: `options.BasicAuth`
- **Signature**: `ListProductFeatures(ListProductFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`
- **Returns**: `FeatureCatalogItemsListResponse`
- **Result**: `Task<ApiResult<FeatureCatalogItemsListResponse, ListProductFeaturesError>> ListProductFeaturesAsResult(ListProductFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProductFeaturesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProductFeaturesRequest` | `src/MaxioAdvancedBilling/Requests/ProductFeatures/ListProductFeaturesRequest.cs` |
| `FeatureCatalogItemsListResponse` | `src/MaxioAdvancedBilling/Models/FeatureCatalogItemsListResponse.cs` |
| `ListProductFeaturesError` | `src/MaxioAdvancedBilling/Errors/ListProductFeaturesError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ReadProductFeature

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadProductFeature(ReadProductFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`, `Id`
- **Returns**: `FeatureCatalogItemResponse`
- **Result**: `Task<ApiResult<FeatureCatalogItemResponse, ReadProductFeatureError>> ReadProductFeatureAsResult(ReadProductFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReadProductFeatureError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReadProductFeatureRequest` | `src/MaxioAdvancedBilling/Requests/ProductFeatures/ReadProductFeatureRequest.cs` |
| `FeatureCatalogItemResponse` | `src/MaxioAdvancedBilling/Models/FeatureCatalogItemResponse.cs` |
| `ReadProductFeatureError` | `src/MaxioAdvancedBilling/Errors/ReadProductFeatureError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### RemoveProductFeature

- **Auth**: `options.BasicAuth`
- **Signature**: `RemoveProductFeature(RemoveProductFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`, `Id`
- **Query params (wire ← C#)**: `destroy_entitlements` ← `DestroyEntitlements`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveProductFeatureError>> RemoveProductFeatureAsResult(RemoveProductFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveProductFeatureError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveProductFeatureRequest` | `src/MaxioAdvancedBilling/Requests/ProductFeatures/RemoveProductFeatureRequest.cs` |
| `RemoveProductFeatureError` | `src/MaxioAdvancedBilling/Errors/RemoveProductFeatureError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### RestoreProductFeature

- **Auth**: `options.BasicAuth`
- **Signature**: `RestoreProductFeature(RestoreProductFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`, `Id`
- **Returns**: `FeatureCatalogItemResponse`
- **Result**: `Task<ApiResult<FeatureCatalogItemResponse, RestoreProductFeatureError>> RestoreProductFeatureAsResult(RestoreProductFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RestoreProductFeatureError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreProductFeatureRequest` | `src/MaxioAdvancedBilling/Requests/ProductFeatures/RestoreProductFeatureRequest.cs` |
| `FeatureCatalogItemResponse` | `src/MaxioAdvancedBilling/Models/FeatureCatalogItemResponse.cs` |
| `RestoreProductFeatureError` | `src/MaxioAdvancedBilling/Errors/RestoreProductFeatureError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### UpdateProductFeature

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateProductFeature(UpdateProductFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`, `Id`
- **Returns**: `FeatureCatalogItemResponse`
- **Result**: `Task<ApiResult<FeatureCatalogItemResponse, UpdateProductFeatureError>> UpdateProductFeatureAsResult(UpdateProductFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateProductFeatureError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProductFeatureRequest` | `src/MaxioAdvancedBilling/Requests/ProductFeatures/UpdateProductFeatureRequest.cs` |
| `UpdateFeatureCatalogItemRequest` | `src/MaxioAdvancedBilling/Models/UpdateFeatureCatalogItemRequest.cs` |
| `FeatureCatalogItemResponse` | `src/MaxioAdvancedBilling/Models/FeatureCatalogItemResponse.cs` |
| `UpdateProductFeatureError` | `src/MaxioAdvancedBilling/Errors/UpdateProductFeatureError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

