<!-- Generated file — do not edit; regenerated with the SDK. -->

# ComponentFeatures — operations

Accessor: `client.ComponentFeatures` · Source: `src/MaxioAdvancedBilling/Api/ComponentFeatures.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateComponentFeature

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateComponentFeature(CreateComponentFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComponentId`
- **Returns**: `FeatureCatalogItemResponse`
- **Result**: `Task<ApiResult<FeatureCatalogItemResponse, CreateComponentFeatureError>> CreateComponentFeatureAsResult(CreateComponentFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateComponentFeatureError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateComponentFeatureRequest` | `src/MaxioAdvancedBilling/Requests/ComponentFeatures/CreateComponentFeatureRequest.cs` |
| `CreateFeatureCatalogItemRequest` | `src/MaxioAdvancedBilling/Models/CreateFeatureCatalogItemRequest.cs` |
| `FeatureCatalogItemResponse` | `src/MaxioAdvancedBilling/Models/FeatureCatalogItemResponse.cs` |
| `CreateComponentFeatureError` | `src/MaxioAdvancedBilling/Errors/CreateComponentFeatureError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ListComponentFeatures

- **Auth**: `options.BasicAuth`
- **Signature**: `ListComponentFeatures(ListComponentFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComponentId`
- **Returns**: `FeatureCatalogItemsListResponse`
- **Result**: `Task<ApiResult<FeatureCatalogItemsListResponse, ListComponentFeaturesError>> ListComponentFeaturesAsResult(ListComponentFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListComponentFeaturesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListComponentFeaturesRequest` | `src/MaxioAdvancedBilling/Requests/ComponentFeatures/ListComponentFeaturesRequest.cs` |
| `FeatureCatalogItemsListResponse` | `src/MaxioAdvancedBilling/Models/FeatureCatalogItemsListResponse.cs` |
| `ListComponentFeaturesError` | `src/MaxioAdvancedBilling/Errors/ListComponentFeaturesError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ReadComponentFeature

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadComponentFeature(ReadComponentFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComponentId`, `Id`
- **Returns**: `FeatureCatalogItemResponse`
- **Result**: `Task<ApiResult<FeatureCatalogItemResponse, ReadComponentFeatureError>> ReadComponentFeatureAsResult(ReadComponentFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReadComponentFeatureError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReadComponentFeatureRequest` | `src/MaxioAdvancedBilling/Requests/ComponentFeatures/ReadComponentFeatureRequest.cs` |
| `FeatureCatalogItemResponse` | `src/MaxioAdvancedBilling/Models/FeatureCatalogItemResponse.cs` |
| `ReadComponentFeatureError` | `src/MaxioAdvancedBilling/Errors/ReadComponentFeatureError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### RemoveComponentFeature

- **Auth**: `options.BasicAuth`
- **Signature**: `RemoveComponentFeature(RemoveComponentFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComponentId`, `Id`
- **Query params (wire ← C#)**: `destroy_entitlements` ← `DestroyEntitlements`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveComponentFeatureError>> RemoveComponentFeatureAsResult(RemoveComponentFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveComponentFeatureError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveComponentFeatureRequest` | `src/MaxioAdvancedBilling/Requests/ComponentFeatures/RemoveComponentFeatureRequest.cs` |
| `RemoveComponentFeatureError` | `src/MaxioAdvancedBilling/Errors/RemoveComponentFeatureError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### RestoreComponentFeature

- **Auth**: `options.BasicAuth`
- **Signature**: `RestoreComponentFeature(RestoreComponentFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComponentId`, `Id`
- **Returns**: `FeatureCatalogItemResponse`
- **Result**: `Task<ApiResult<FeatureCatalogItemResponse, RestoreComponentFeatureError>> RestoreComponentFeatureAsResult(RestoreComponentFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RestoreComponentFeatureError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreComponentFeatureRequest` | `src/MaxioAdvancedBilling/Requests/ComponentFeatures/RestoreComponentFeatureRequest.cs` |
| `FeatureCatalogItemResponse` | `src/MaxioAdvancedBilling/Models/FeatureCatalogItemResponse.cs` |
| `RestoreComponentFeatureError` | `src/MaxioAdvancedBilling/Errors/RestoreComponentFeatureError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### UpdateComponentFeature

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateComponentFeature(UpdateComponentFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComponentId`, `Id`
- **Returns**: `FeatureCatalogItemResponse`
- **Result**: `Task<ApiResult<FeatureCatalogItemResponse, UpdateComponentFeatureError>> UpdateComponentFeatureAsResult(UpdateComponentFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateComponentFeatureError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateComponentFeatureRequest` | `src/MaxioAdvancedBilling/Requests/ComponentFeatures/UpdateComponentFeatureRequest.cs` |
| `UpdateFeatureCatalogItemRequest` | `src/MaxioAdvancedBilling/Models/UpdateFeatureCatalogItemRequest.cs` |
| `FeatureCatalogItemResponse` | `src/MaxioAdvancedBilling/Models/FeatureCatalogItemResponse.cs` |
| `UpdateComponentFeatureError` | `src/MaxioAdvancedBilling/Errors/UpdateComponentFeatureError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

