<!-- Generated file — do not edit; regenerated with the SDK. -->

# AdvanceInvoice — operations

Accessor: `client.AdvanceInvoice` · Source: `src/MaxioAdvancedBilling/Api/AdvanceInvoice.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### IssueAdvanceInvoice

- **Auth**: `options.BasicAuth`
- **Signature**: `IssueAdvanceInvoice(IssueAdvanceInvoiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `Invoice`
- **Result**: `Task<ApiResult<Invoice, IssueAdvanceInvoiceError>> IssueAdvanceInvoiceAsResult(IssueAdvanceInvoiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<IssueAdvanceInvoiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IssueAdvanceInvoiceOperationRequest` | `src/MaxioAdvancedBilling/Requests/AdvanceInvoice/IssueAdvanceInvoiceOperationRequest.cs` |
| `IssueAdvanceInvoiceRequest` | `src/MaxioAdvancedBilling/Models/IssueAdvanceInvoiceRequest.cs` |
| `Invoice` | `src/MaxioAdvancedBilling/Models/Invoice.cs` |
| `IssueAdvanceInvoiceError` | `src/MaxioAdvancedBilling/Errors/IssueAdvanceInvoiceError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ReadAdvanceInvoice

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadAdvanceInvoice(ReadAdvanceInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `Invoice`
- **Result**: `Task<ApiResult<Invoice, ReadAdvanceInvoiceError>> ReadAdvanceInvoiceAsResult(ReadAdvanceInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReadAdvanceInvoiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReadAdvanceInvoiceRequest` | `src/MaxioAdvancedBilling/Requests/AdvanceInvoice/ReadAdvanceInvoiceRequest.cs` |
| `Invoice` | `src/MaxioAdvancedBilling/Models/Invoice.cs` |
| `ReadAdvanceInvoiceError` | `src/MaxioAdvancedBilling/Errors/ReadAdvanceInvoiceError.cs` |

### VoidAdvanceInvoice

- **Auth**: `options.BasicAuth`
- **Signature**: `VoidAdvanceInvoice(VoidAdvanceInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `Invoice`
- **Result**: `Task<ApiResult<Invoice, VoidAdvanceInvoiceError>> VoidAdvanceInvoiceAsResult(VoidAdvanceInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<VoidAdvanceInvoiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VoidAdvanceInvoiceRequest` | `src/MaxioAdvancedBilling/Requests/AdvanceInvoice/VoidAdvanceInvoiceRequest.cs` |
| `VoidInvoiceRequest` | `src/MaxioAdvancedBilling/Models/VoidInvoiceRequest.cs` |
| `Invoice` | `src/MaxioAdvancedBilling/Models/Invoice.cs` |
| `VoidAdvanceInvoiceError` | `src/MaxioAdvancedBilling/Errors/VoidAdvanceInvoiceError.cs` |

