<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomFields — operations

Accessor: `client.CustomFields` · Source: `src/MaxioAdvancedBilling/Api/CustomFields.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMetadata

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateMetadata(CreateMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`, `ResourceId`
- **Returns**: `IReadOnlyList<Metadata>`
- **Result**: `Task<ApiResult<IReadOnlyList<Metadata>, CreateMetadataError>> CreateMetadataAsResult(CreateMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetSingleErrorResponseModel([NotNullWhen(true)] out SingleErrorResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMetadataOperationRequest` | `src/MaxioAdvancedBilling/Requests/CustomFields/CreateMetadataOperationRequest.cs` |
| `ResourceType` | `src/MaxioAdvancedBilling/Models/Enums/ResourceType.cs` |
| `CreateMetadataRequest` | `src/MaxioAdvancedBilling/Models/CreateMetadataRequest.cs` |
| `Metadata` | `src/MaxioAdvancedBilling/Models/Metadata.cs` |
| `CreateMetadataError` | `src/MaxioAdvancedBilling/Errors/CreateMetadataError.cs` |
| `SingleErrorResponseModel` | `src/MaxioAdvancedBilling/Models/SingleErrorResponseModel.cs` |

### CreateMetafields

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateMetafields(CreateMetafieldsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`
- **Returns**: `IReadOnlyList<Metafield>`
- **Result**: `Task<ApiResult<IReadOnlyList<Metafield>, CreateMetafieldsError>> CreateMetafieldsAsResult(CreateMetafieldsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMetafieldsError>` — **Case A (typed)**
- **Error accessors**: `TryGetSingleErrorResponseModel([NotNullWhen(true)] out SingleErrorResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMetafieldsOperationRequest` | `src/MaxioAdvancedBilling/Requests/CustomFields/CreateMetafieldsOperationRequest.cs` |
| `ResourceType` | `src/MaxioAdvancedBilling/Models/Enums/ResourceType.cs` |
| `CreateMetafieldsRequest` | `src/MaxioAdvancedBilling/Models/CreateMetafieldsRequest.cs` |
| `Metafield` | `src/MaxioAdvancedBilling/Models/Metafield.cs` |
| `CreateMetafieldsError` | `src/MaxioAdvancedBilling/Errors/CreateMetafieldsError.cs` |
| `SingleErrorResponseModel` | `src/MaxioAdvancedBilling/Models/SingleErrorResponseModel.cs` |

### DeleteMetadata

- **Auth**: `options.BasicAuth`
- **Signature**: `DeleteMetadata(DeleteMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`, `ResourceId`
- **Query params (wire ← C#)**: `name` ← `Name`, `names` ← `Names`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteMetadataError>> DeleteMetadataAsResult(DeleteMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMetadataRequest` | `src/MaxioAdvancedBilling/Requests/CustomFields/DeleteMetadataRequest.cs` |
| `ResourceType` | `src/MaxioAdvancedBilling/Models/Enums/ResourceType.cs` |
| `DeleteMetadataError` | `src/MaxioAdvancedBilling/Errors/DeleteMetadataError.cs` |

### DeleteMetafield

- **Auth**: `options.BasicAuth`
- **Signature**: `DeleteMetafield(DeleteMetafieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`
- **Query params (wire ← C#)**: `name` ← `Name`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteMetafieldError>> DeleteMetafieldAsResult(DeleteMetafieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMetafieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMetafieldRequest` | `src/MaxioAdvancedBilling/Requests/CustomFields/DeleteMetafieldRequest.cs` |
| `ResourceType` | `src/MaxioAdvancedBilling/Models/Enums/ResourceType.cs` |
| `DeleteMetafieldError` | `src/MaxioAdvancedBilling/Errors/DeleteMetafieldError.cs` |

### ListMetadata

- **Auth**: `options.BasicAuth`
- **Signature**: `ListMetadata(ListMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`, `ResourceId`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`
- **Returns**: `PaginatedMetadata`
- **Result**: `Task<ApiResult<PaginatedMetadata, RawError>> ListMetadataAsResult(ListMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListMetadataRequest` | `src/MaxioAdvancedBilling/Requests/CustomFields/ListMetadataRequest.cs` |
| `ResourceType` | `src/MaxioAdvancedBilling/Models/Enums/ResourceType.cs` |
| `PaginatedMetadata` | `src/MaxioAdvancedBilling/Models/PaginatedMetadata.cs` |

### ListMetadataForResourceType

- **Auth**: `options.BasicAuth`
- **Signature**: `ListMetadataForResourceType(ListMetadataForResourceTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `date_field` ← `DateField`, `start_date` ← `StartDate`, `end_date` ← `EndDate`, `start_datetime` ← `StartDatetime`, `end_datetime` ← `EndDatetime`, `with_deleted` ← `WithDeleted`, `resource_ids` ← `ResourceIds`, `direction` ← `Direction`
- **Returns**: `PaginatedMetadata`
- **Result**: `Task<ApiResult<PaginatedMetadata, RawError>> ListMetadataForResourceTypeAsResult(ListMetadataForResourceTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListMetadataForResourceTypeRequest` | `src/MaxioAdvancedBilling/Requests/CustomFields/ListMetadataForResourceTypeRequest.cs` |
| `ResourceType` | `src/MaxioAdvancedBilling/Models/Enums/ResourceType.cs` |
| `BasicDateField` | `src/MaxioAdvancedBilling/Models/Enums/BasicDateField.cs` |
| `SortingDirection` | `src/MaxioAdvancedBilling/Models/Enums/SortingDirection.cs` |
| `PaginatedMetadata` | `src/MaxioAdvancedBilling/Models/PaginatedMetadata.cs` |

### ListMetafields

- **Auth**: `options.BasicAuth`
- **Signature**: `ListMetafields(ListMetafieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`
- **Query params (wire ← C#)**: `name` ← `Name`, `page` ← `Page`, `per_page` ← `PerPage`, `direction` ← `Direction`
- **Returns**: `ListMetafieldsResponse`
- **Result**: `Task<ApiResult<ListMetafieldsResponse, RawError>> ListMetafieldsAsResult(ListMetafieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListMetafieldsRequest` | `src/MaxioAdvancedBilling/Requests/CustomFields/ListMetafieldsRequest.cs` |
| `ResourceType` | `src/MaxioAdvancedBilling/Models/Enums/ResourceType.cs` |
| `SortingDirection` | `src/MaxioAdvancedBilling/Models/Enums/SortingDirection.cs` |
| `ListMetafieldsResponse` | `src/MaxioAdvancedBilling/Models/ListMetafieldsResponse.cs` |

### UpdateMetadata

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateMetadata(UpdateMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`, `ResourceId`
- **Returns**: `IReadOnlyList<Metadata>`
- **Result**: `Task<ApiResult<IReadOnlyList<Metadata>, UpdateMetadataError>> UpdateMetadataAsResult(UpdateMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetSingleErrorResponseModel([NotNullWhen(true)] out SingleErrorResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMetadataOperationRequest` | `src/MaxioAdvancedBilling/Requests/CustomFields/UpdateMetadataOperationRequest.cs` |
| `ResourceType` | `src/MaxioAdvancedBilling/Models/Enums/ResourceType.cs` |
| `UpdateMetadataRequest` | `src/MaxioAdvancedBilling/Models/UpdateMetadataRequest.cs` |
| `Metadata` | `src/MaxioAdvancedBilling/Models/Metadata.cs` |
| `UpdateMetadataError` | `src/MaxioAdvancedBilling/Errors/UpdateMetadataError.cs` |
| `SingleErrorResponseModel` | `src/MaxioAdvancedBilling/Models/SingleErrorResponseModel.cs` |

### UpdateMetafield

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateMetafield(UpdateMetafieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceType`
- **Returns**: `IReadOnlyList<Metafield>`
- **Result**: `Task<ApiResult<IReadOnlyList<Metafield>, UpdateMetafieldError>> UpdateMetafieldAsResult(UpdateMetafieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMetafieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetSingleErrorResponseModel([NotNullWhen(true)] out SingleErrorResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMetafieldRequest` | `src/MaxioAdvancedBilling/Requests/CustomFields/UpdateMetafieldRequest.cs` |
| `ResourceType` | `src/MaxioAdvancedBilling/Models/Enums/ResourceType.cs` |
| `UpdateMetafieldsRequest` | `src/MaxioAdvancedBilling/Models/UpdateMetafieldsRequest.cs` |
| `Metafield` | `src/MaxioAdvancedBilling/Models/Metafield.cs` |
| `UpdateMetafieldError` | `src/MaxioAdvancedBilling/Errors/UpdateMetafieldError.cs` |
| `SingleErrorResponseModel` | `src/MaxioAdvancedBilling/Models/SingleErrorResponseModel.cs` |

