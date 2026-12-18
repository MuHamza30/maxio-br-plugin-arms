<!-- Generated file — do not edit; regenerated with the SDK. -->

# EventsBasedBillingSegments — operations

Accessor: `client.EventsBasedBillingSegments` · Source: `src/MaxioAdvancedBilling/Api/EventsBasedBillingSegments.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BulkCreateSegments

- **Auth**: `options.BasicAuth`
- **Signature**: `BulkCreateSegments(BulkCreateSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComponentId`, `PricePointId`
- **Returns**: `ListSegmentsResponse`
- **Result**: `Task<ApiResult<ListSegmentsResponse, BulkCreateSegmentsError>> BulkCreateSegmentsAsResult(BulkCreateSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BulkCreateSegmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetEventBasedBillingSegmentModel([NotNullWhen(true)] out EventBasedBillingSegmentModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BulkCreateSegmentsRequest` | `src/MaxioAdvancedBilling/Requests/EventsBasedBillingSegments/BulkCreateSegmentsRequest.cs` |
| `BulkCreateSegments` | `src/MaxioAdvancedBilling/Models/BulkCreateSegments.cs` |
| `ListSegmentsResponse` | `src/MaxioAdvancedBilling/Models/ListSegmentsResponse.cs` |
| `BulkCreateSegmentsError` | `src/MaxioAdvancedBilling/Errors/BulkCreateSegmentsError.cs` |
| `EventBasedBillingSegmentModel` | `src/MaxioAdvancedBilling/Models/EventBasedBillingSegmentModel.cs` |

### BulkUpdateSegments

- **Auth**: `options.BasicAuth`
- **Signature**: `BulkUpdateSegments(BulkUpdateSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComponentId`, `PricePointId`
- **Returns**: `ListSegmentsResponse`
- **Result**: `Task<ApiResult<ListSegmentsResponse, BulkUpdateSegmentsError>> BulkUpdateSegmentsAsResult(BulkUpdateSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BulkUpdateSegmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetEventBasedBillingSegmentModel([NotNullWhen(true)] out EventBasedBillingSegmentModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BulkUpdateSegmentsRequest` | `src/MaxioAdvancedBilling/Requests/EventsBasedBillingSegments/BulkUpdateSegmentsRequest.cs` |
| `BulkUpdateSegments` | `src/MaxioAdvancedBilling/Models/BulkUpdateSegments.cs` |
| `ListSegmentsResponse` | `src/MaxioAdvancedBilling/Models/ListSegmentsResponse.cs` |
| `BulkUpdateSegmentsError` | `src/MaxioAdvancedBilling/Errors/BulkUpdateSegmentsError.cs` |
| `EventBasedBillingSegmentModel` | `src/MaxioAdvancedBilling/Models/EventBasedBillingSegmentModel.cs` |

### CreateSegment

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateSegment(CreateSegmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComponentId`, `PricePointId`
- **Returns**: `SegmentResponse`
- **Result**: `Task<ApiResult<SegmentResponse, CreateSegmentError>> CreateSegmentAsResult(CreateSegmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSegmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetEventBasedBillingSegmentErrorsModel([NotNullWhen(true)] out EventBasedBillingSegmentErrorsModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSegmentOperationRequest` | `src/MaxioAdvancedBilling/Requests/EventsBasedBillingSegments/CreateSegmentOperationRequest.cs` |
| `CreateSegmentRequest` | `src/MaxioAdvancedBilling/Models/CreateSegmentRequest.cs` |
| `SegmentResponse` | `src/MaxioAdvancedBilling/Models/SegmentResponse.cs` |
| `CreateSegmentError` | `src/MaxioAdvancedBilling/Errors/CreateSegmentError.cs` |
| `EventBasedBillingSegmentErrorsModel` | `src/MaxioAdvancedBilling/Models/EventBasedBillingSegmentErrorsModel.cs` |

### DeleteSegment

- **Auth**: `options.BasicAuth`
- **Signature**: `DeleteSegment(DeleteSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComponentId`, `PricePointId`, `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteSegmentError>> DeleteSegmentAsResult(DeleteSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSegmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSegmentRequest` | `src/MaxioAdvancedBilling/Requests/EventsBasedBillingSegments/DeleteSegmentRequest.cs` |
| `DeleteSegmentError` | `src/MaxioAdvancedBilling/Errors/DeleteSegmentError.cs` |

### ListSegmentsForPricePoint

- **Auth**: `options.BasicAuth`
- **Signature**: `ListSegmentsForPricePoint(ListSegmentsForPricePointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComponentId`, `PricePointId`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `filter` ← `Filter`
- **Returns**: `ListSegmentsResponse`
- **Result**: `Task<ApiResult<ListSegmentsResponse, ListSegmentsForPricePointError>> ListSegmentsForPricePointAsResult(ListSegmentsForPricePointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSegmentsForPricePointError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetEventBasedBillingListSegmentsErrorsListSegmentsForPricePoint([NotNullWhen(true)] out EventBasedBillingListSegmentsErrorsListSegmentsForPricePoint? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSegmentsForPricePointRequest` | `src/MaxioAdvancedBilling/Requests/EventsBasedBillingSegments/ListSegmentsForPricePointRequest.cs` |
| `ListSegmentsFilter` | `src/MaxioAdvancedBilling/Models/ListSegmentsFilter.cs` |
| `ListSegmentsResponse` | `src/MaxioAdvancedBilling/Models/ListSegmentsResponse.cs` |
| `ListSegmentsForPricePointError` | `src/MaxioAdvancedBilling/Errors/ListSegmentsForPricePointError.cs` |
| `EventBasedBillingListSegmentsErrorsListSegmentsForPricePoint` | `src/MaxioAdvancedBilling/Models/EventBasedBillingListSegmentsErrorsListSegmentsForPricePoint.cs` |

### UpdateSegment

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateSegment(UpdateSegmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ComponentId`, `PricePointId`, `Id`
- **Returns**: `SegmentResponse`
- **Result**: `Task<ApiResult<SegmentResponse, UpdateSegmentError>> UpdateSegmentAsResult(UpdateSegmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSegmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetEventBasedBillingSegmentErrorsModel([NotNullWhen(true)] out EventBasedBillingSegmentErrorsModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSegmentOperationRequest` | `src/MaxioAdvancedBilling/Requests/EventsBasedBillingSegments/UpdateSegmentOperationRequest.cs` |
| `UpdateSegmentRequest` | `src/MaxioAdvancedBilling/Models/UpdateSegmentRequest.cs` |
| `SegmentResponse` | `src/MaxioAdvancedBilling/Models/SegmentResponse.cs` |
| `UpdateSegmentError` | `src/MaxioAdvancedBilling/Errors/UpdateSegmentError.cs` |
| `EventBasedBillingSegmentErrorsModel` | `src/MaxioAdvancedBilling/Models/EventBasedBillingSegmentErrorsModel.cs` |

