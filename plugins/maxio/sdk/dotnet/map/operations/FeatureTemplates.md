<!-- Generated file — do not edit; regenerated with the SDK. -->

# FeatureTemplates — operations

Accessor: `client.FeatureTemplates` · Source: `src/MaxioAdvancedBilling/Api/FeatureTemplates.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ArchiveFeatureTemplate

- **Auth**: `options.BasicAuth`
- **Signature**: `ArchiveFeatureTemplate(ArchiveFeatureTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `remove_from_catalog` ← `RemoveFromCatalog`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ArchiveFeatureTemplateError>> ArchiveFeatureTemplateAsResult(ArchiveFeatureTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ArchiveFeatureTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArchiveFeatureTemplateRequest` | `src/MaxioAdvancedBilling/Requests/FeatureTemplates/ArchiveFeatureTemplateRequest.cs` |
| `ArchiveFeatureTemplateError` | `src/MaxioAdvancedBilling/Errors/ArchiveFeatureTemplateError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### CreateFeatureTemplate

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateFeatureTemplate(CreateFeatureTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `FeatureTemplateResponse`
- **Result**: `Task<ApiResult<FeatureTemplateResponse, CreateFeatureTemplateError>> CreateFeatureTemplateAsResult(CreateFeatureTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFeatureTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFeatureTemplateOperationRequest` | `src/MaxioAdvancedBilling/Requests/FeatureTemplates/CreateFeatureTemplateOperationRequest.cs` |
| `CreateFeatureTemplateRequest` | `src/MaxioAdvancedBilling/Models/CreateFeatureTemplateRequest.cs` |
| `FeatureTemplateResponse` | `src/MaxioAdvancedBilling/Models/FeatureTemplateResponse.cs` |
| `CreateFeatureTemplateError` | `src/MaxioAdvancedBilling/Errors/CreateFeatureTemplateError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ListFeatureTemplates

- **Auth**: `options.BasicAuth`
- **Signature**: `ListFeatureTemplates(ListFeatureTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `status` ← `Status`, `q` ← `Q`, `kind` ← `Kind`, `updated_from` ← `UpdatedFrom`, `updated_to` ← `UpdatedTo`, `sort_by` ← `SortBy`, `sort_direction` ← `SortDirection`
- **Returns**: `FeatureTemplatesListResponse`
- **Result**: `Task<ApiResult<FeatureTemplatesListResponse, ListFeatureTemplatesError>> ListFeatureTemplatesAsResult(ListFeatureTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFeatureTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFeatureTemplatesRequest` | `src/MaxioAdvancedBilling/Requests/FeatureTemplates/ListFeatureTemplatesRequest.cs` |
| `StatusArchived` | `src/MaxioAdvancedBilling/Models/Enums/StatusArchived.cs` |
| `Kind` | `src/MaxioAdvancedBilling/Models/Enums/Kind.cs` |
| `SortBy` | `src/MaxioAdvancedBilling/Models/Enums/SortBy.cs` |
| `SortDirection` | `src/MaxioAdvancedBilling/Models/Enums/SortDirection.cs` |
| `FeatureTemplatesListResponse` | `src/MaxioAdvancedBilling/Models/FeatureTemplatesListResponse.cs` |
| `ListFeatureTemplatesError` | `src/MaxioAdvancedBilling/Errors/ListFeatureTemplatesError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ReadFeatureTemplate

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadFeatureTemplate(ReadFeatureTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FeatureTemplateResponse`
- **Result**: `Task<ApiResult<FeatureTemplateResponse, ReadFeatureTemplateError>> ReadFeatureTemplateAsResult(ReadFeatureTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReadFeatureTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReadFeatureTemplateRequest` | `src/MaxioAdvancedBilling/Requests/FeatureTemplates/ReadFeatureTemplateRequest.cs` |
| `FeatureTemplateResponse` | `src/MaxioAdvancedBilling/Models/FeatureTemplateResponse.cs` |
| `ReadFeatureTemplateError` | `src/MaxioAdvancedBilling/Errors/ReadFeatureTemplateError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### RestoreFeatureTemplate

- **Auth**: `options.BasicAuth`
- **Signature**: `RestoreFeatureTemplate(RestoreFeatureTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FeatureTemplateResponse`
- **Result**: `Task<ApiResult<FeatureTemplateResponse, RestoreFeatureTemplateError>> RestoreFeatureTemplateAsResult(RestoreFeatureTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RestoreFeatureTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreFeatureTemplateRequest` | `src/MaxioAdvancedBilling/Requests/FeatureTemplates/RestoreFeatureTemplateRequest.cs` |
| `FeatureTemplateResponse` | `src/MaxioAdvancedBilling/Models/FeatureTemplateResponse.cs` |
| `RestoreFeatureTemplateError` | `src/MaxioAdvancedBilling/Errors/RestoreFeatureTemplateError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### UpdateFeatureTemplate

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateFeatureTemplate(UpdateFeatureTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FeatureTemplateResponse`
- **Result**: `Task<ApiResult<FeatureTemplateResponse, UpdateFeatureTemplateError>> UpdateFeatureTemplateAsResult(UpdateFeatureTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFeatureTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFeatureTemplateOperationRequest` | `src/MaxioAdvancedBilling/Requests/FeatureTemplates/UpdateFeatureTemplateOperationRequest.cs` |
| `UpdateFeatureTemplateRequest` | `src/MaxioAdvancedBilling/Models/UpdateFeatureTemplateRequest.cs` |
| `FeatureTemplateResponse` | `src/MaxioAdvancedBilling/Models/FeatureTemplateResponse.cs` |
| `UpdateFeatureTemplateError` | `src/MaxioAdvancedBilling/Errors/UpdateFeatureTemplateError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

