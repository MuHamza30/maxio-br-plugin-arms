<!-- Generated file — do not edit; regenerated with the SDK. -->

# ApiExports — operations

Accessor: `client.ApiExports` · Source: `src/MaxioAdvancedBilling/Api/ApiExports.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ExportInvoices

- **Auth**: `options.BasicAuth`
- **Signature**: `ExportInvoices(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchJobResponse`
- **Result**: `Task<ApiResult<BatchJobResponse, ExportInvoicesError>> ExportInvoicesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExportInvoicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetSingleErrorResponseModel([NotNullWhen(true)] out SingleErrorResponseModel? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchJobResponse` | `src/MaxioAdvancedBilling/Models/BatchJobResponse.cs` |
| `ExportInvoicesError` | `src/MaxioAdvancedBilling/Errors/ExportInvoicesError.cs` |
| `SingleErrorResponseModel` | `src/MaxioAdvancedBilling/Models/SingleErrorResponseModel.cs` |

### ExportProformaInvoices

- **Auth**: `options.BasicAuth`
- **Signature**: `ExportProformaInvoices(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchJobResponse`
- **Result**: `Task<ApiResult<BatchJobResponse, ExportProformaInvoicesError>> ExportProformaInvoicesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExportProformaInvoicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetSingleErrorResponseModel([NotNullWhen(true)] out SingleErrorResponseModel? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchJobResponse` | `src/MaxioAdvancedBilling/Models/BatchJobResponse.cs` |
| `ExportProformaInvoicesError` | `src/MaxioAdvancedBilling/Errors/ExportProformaInvoicesError.cs` |
| `SingleErrorResponseModel` | `src/MaxioAdvancedBilling/Models/SingleErrorResponseModel.cs` |

### ExportSubscriptions

- **Auth**: `options.BasicAuth`
- **Signature**: `ExportSubscriptions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchJobResponse`
- **Result**: `Task<ApiResult<BatchJobResponse, ExportSubscriptionsError>> ExportSubscriptionsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExportSubscriptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetSingleErrorResponseModel([NotNullWhen(true)] out SingleErrorResponseModel? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchJobResponse` | `src/MaxioAdvancedBilling/Models/BatchJobResponse.cs` |
| `ExportSubscriptionsError` | `src/MaxioAdvancedBilling/Errors/ExportSubscriptionsError.cs` |
| `SingleErrorResponseModel` | `src/MaxioAdvancedBilling/Models/SingleErrorResponseModel.cs` |

### ListExportedInvoices

- **Auth**: `options.BasicAuth`
- **Signature**: `ListExportedInvoices(ListExportedInvoicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BatchId`
- **Query params (wire ← C#)**: `per_page` ← `PerPage`, `page` ← `Page`
- **Returns**: `IReadOnlyList<Invoice>`
- **Result**: `Task<ApiResult<IReadOnlyList<Invoice>, ListExportedInvoicesError>> ListExportedInvoicesAsResult(ListExportedInvoicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListExportedInvoicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListExportedInvoicesRequest` | `src/MaxioAdvancedBilling/Requests/ApiExports/ListExportedInvoicesRequest.cs` |
| `Invoice` | `src/MaxioAdvancedBilling/Models/Invoice.cs` |
| `ListExportedInvoicesError` | `src/MaxioAdvancedBilling/Errors/ListExportedInvoicesError.cs` |

### ListExportedProformaInvoices

- **Auth**: `options.BasicAuth`
- **Signature**: `ListExportedProformaInvoices(ListExportedProformaInvoicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BatchId`
- **Query params (wire ← C#)**: `per_page` ← `PerPage`, `page` ← `Page`
- **Returns**: `IReadOnlyList<ProformaInvoice>`
- **Result**: `Task<ApiResult<IReadOnlyList<ProformaInvoice>, ListExportedProformaInvoicesError>> ListExportedProformaInvoicesAsResult(ListExportedProformaInvoicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListExportedProformaInvoicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListExportedProformaInvoicesRequest` | `src/MaxioAdvancedBilling/Requests/ApiExports/ListExportedProformaInvoicesRequest.cs` |
| `ProformaInvoice` | `src/MaxioAdvancedBilling/Models/ProformaInvoice.cs` |
| `ListExportedProformaInvoicesError` | `src/MaxioAdvancedBilling/Errors/ListExportedProformaInvoicesError.cs` |

### ListExportedSubscriptions

- **Auth**: `options.BasicAuth`
- **Signature**: `ListExportedSubscriptions(ListExportedSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BatchId`
- **Query params (wire ← C#)**: `per_page` ← `PerPage`, `page` ← `Page`
- **Returns**: `IReadOnlyList<Subscription>`
- **Result**: `Task<ApiResult<IReadOnlyList<Subscription>, ListExportedSubscriptionsError>> ListExportedSubscriptionsAsResult(ListExportedSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListExportedSubscriptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListExportedSubscriptionsRequest` | `src/MaxioAdvancedBilling/Requests/ApiExports/ListExportedSubscriptionsRequest.cs` |
| `Subscription` | `src/MaxioAdvancedBilling/Models/Subscription.cs` |
| `ListExportedSubscriptionsError` | `src/MaxioAdvancedBilling/Errors/ListExportedSubscriptionsError.cs` |

### ReadInvoicesExport

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadInvoicesExport(ReadInvoicesExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BatchId`
- **Returns**: `BatchJobResponse`
- **Result**: `Task<ApiResult<BatchJobResponse, ReadInvoicesExportError>> ReadInvoicesExportAsResult(ReadInvoicesExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReadInvoicesExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReadInvoicesExportRequest` | `src/MaxioAdvancedBilling/Requests/ApiExports/ReadInvoicesExportRequest.cs` |
| `BatchJobResponse` | `src/MaxioAdvancedBilling/Models/BatchJobResponse.cs` |
| `ReadInvoicesExportError` | `src/MaxioAdvancedBilling/Errors/ReadInvoicesExportError.cs` |

### ReadProformaInvoicesExport

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadProformaInvoicesExport(ReadProformaInvoicesExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BatchId`
- **Returns**: `BatchJobResponse`
- **Result**: `Task<ApiResult<BatchJobResponse, ReadProformaInvoicesExportError>> ReadProformaInvoicesExportAsResult(ReadProformaInvoicesExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReadProformaInvoicesExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReadProformaInvoicesExportRequest` | `src/MaxioAdvancedBilling/Requests/ApiExports/ReadProformaInvoicesExportRequest.cs` |
| `BatchJobResponse` | `src/MaxioAdvancedBilling/Models/BatchJobResponse.cs` |
| `ReadProformaInvoicesExportError` | `src/MaxioAdvancedBilling/Errors/ReadProformaInvoicesExportError.cs` |

### ReadSubscriptionsExport

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadSubscriptionsExport(ReadSubscriptionsExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BatchId`
- **Returns**: `BatchJobResponse`
- **Result**: `Task<ApiResult<BatchJobResponse, ReadSubscriptionsExportError>> ReadSubscriptionsExportAsResult(ReadSubscriptionsExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReadSubscriptionsExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReadSubscriptionsExportRequest` | `src/MaxioAdvancedBilling/Requests/ApiExports/ReadSubscriptionsExportRequest.cs` |
| `BatchJobResponse` | `src/MaxioAdvancedBilling/Models/BatchJobResponse.cs` |
| `ReadSubscriptionsExportError` | `src/MaxioAdvancedBilling/Errors/ReadSubscriptionsExportError.cs` |

