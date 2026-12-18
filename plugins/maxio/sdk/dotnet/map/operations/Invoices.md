<!-- Generated file — do not edit; regenerated with the SDK. -->

# Invoices — operations

Accessor: `client.Invoices` · Source: `src/MaxioAdvancedBilling/Api/Invoices.cs` · 19 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInvoice

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateInvoice(CreateInvoiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `InvoiceResponse`
- **Result**: `Task<ApiResult<InvoiceResponse, CreateInvoiceError>> CreateInvoiceAsResult(CreateInvoiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateInvoiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorArrayMapResponseModel([NotNullWhen(true)] out ErrorArrayMapResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateInvoiceOperationRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/CreateInvoiceOperationRequest.cs` |
| `CreateInvoiceRequest` | `src/MaxioAdvancedBilling/Models/CreateInvoiceRequest.cs` |
| `InvoiceResponse` | `src/MaxioAdvancedBilling/Models/InvoiceResponse.cs` |
| `CreateInvoiceError` | `src/MaxioAdvancedBilling/Errors/CreateInvoiceError.cs` |
| `ErrorArrayMapResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorArrayMapResponseModel.cs` |

### DeleteInvoice

- **Auth**: `options.BasicAuth`
- **Signature**: `DeleteInvoice(DeleteInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `Uid`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteInvoiceError>> DeleteInvoiceAsResult(DeleteInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteInvoiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInvoiceRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/DeleteInvoiceRequest.cs` |
| `DeleteInvoiceError` | `src/MaxioAdvancedBilling/Errors/DeleteInvoiceError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### IssueInvoice

- **Auth**: `options.BasicAuth`
- **Signature**: `IssueInvoice(IssueInvoiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `Invoice`
- **Result**: `Task<ApiResult<Invoice, IssueInvoiceError>> IssueInvoiceAsResult(IssueInvoiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<IssueInvoiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IssueInvoiceOperationRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/IssueInvoiceOperationRequest.cs` |
| `IssueInvoiceRequest` | `src/MaxioAdvancedBilling/Models/IssueInvoiceRequest.cs` |
| `Invoice` | `src/MaxioAdvancedBilling/Models/Invoice.cs` |
| `IssueInvoiceError` | `src/MaxioAdvancedBilling/Errors/IssueInvoiceError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ListConsolidatedInvoiceSegments

- **Auth**: `options.BasicAuth`
- **Signature**: `ListConsolidatedInvoiceSegments(ListConsolidatedInvoiceSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InvoiceUid`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `direction` ← `Direction`
- **Returns**: `ConsolidatedInvoice`
- **Result**: `Task<ApiResult<ConsolidatedInvoice, RawError>> ListConsolidatedInvoiceSegmentsAsResult(ListConsolidatedInvoiceSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConsolidatedInvoiceSegmentsRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/ListConsolidatedInvoiceSegmentsRequest.cs` |
| `Direction` | `src/MaxioAdvancedBilling/Models/Enums/Direction.cs` |
| `ConsolidatedInvoice` | `src/MaxioAdvancedBilling/Models/ConsolidatedInvoice.cs` |

### ListCreditNotes

- **Auth**: `options.BasicAuth`
- **Signature**: `ListCreditNotes(ListCreditNotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `subscription_id` ← `SubscriptionId`, `date_field` ← `DateField`, `start_date` ← `StartDate`, `end_date` ← `EndDate`, `start_datetime` ← `StartDatetime`, `end_datetime` ← `EndDatetime`, `page` ← `Page`, `per_page` ← `PerPage`, `direction` ← `Direction`, `line_items` ← `LineItems`, `discounts` ← `Discounts`, `taxes` ← `Taxes`, `refunds` ← `Refunds`, `applications` ← `Applications`
- **Returns**: `ListCreditNotesResponse`
- **Result**: `Task<ApiResult<ListCreditNotesResponse, RawError>> ListCreditNotesAsResult(ListCreditNotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCreditNotesRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/ListCreditNotesRequest.cs` |
| `CreditNoteDateField` | `src/MaxioAdvancedBilling/Models/Enums/CreditNoteDateField.cs` |
| `Direction` | `src/MaxioAdvancedBilling/Models/Enums/Direction.cs` |
| `ListCreditNotesResponse` | `src/MaxioAdvancedBilling/Models/ListCreditNotesResponse.cs` |

### ListInvoiceEvents

- **Auth**: `options.BasicAuth`
- **Signature**: `ListInvoiceEvents(ListInvoiceEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `since_date` ← `SinceDate`, `since_id` ← `SinceId`, `page` ← `Page`, `per_page` ← `PerPage`, `invoice_uid` ← `InvoiceUid`, `with_change_invoice_status` ← `WithChangeInvoiceStatus`, `event_types` ← `EventTypes` (comma-separated)
- **Returns**: `ListInvoiceEventsResponse`
- **Result**: `Task<ApiResult<ListInvoiceEventsResponse, RawError>> ListInvoiceEventsAsResult(ListInvoiceEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListInvoiceEventsRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/ListInvoiceEventsRequest.cs` |
| `InvoiceEventType` | `src/MaxioAdvancedBilling/Models/Enums/InvoiceEventType.cs` |
| `ListInvoiceEventsResponse` | `src/MaxioAdvancedBilling/Models/ListInvoiceEventsResponse.cs` |

### ListInvoices

- **Auth**: `options.BasicAuth`
- **Signature**: `ListInvoices(ListInvoicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `start_date` ← `StartDate`, `end_date` ← `EndDate`, `status` ← `Status`, `subscription_id` ← `SubscriptionId`, `subscription_group_uid` ← `SubscriptionGroupUid`, `consolidation_level` ← `ConsolidationLevel`, `page` ← `Page`, `per_page` ← `PerPage`, `direction` ← `Direction`, `line_items` ← `LineItems`, `discounts` ← `Discounts`, `taxes` ← `Taxes`, `credits` ← `Credits`, `payments` ← `Payments`, `custom_fields` ← `CustomFields`, `refunds` ← `Refunds`, `date_field` ← `DateField`, `start_datetime` ← `StartDatetime`, `end_datetime` ← `EndDatetime`, `customer_ids` ← `CustomerIds` (comma-separated), `number` ← `Number` (comma-separated), `product_ids` ← `ProductIds` (comma-separated), `sort` ← `Sort`
- **Returns**: `ListInvoicesResponse`
- **Result**: `Task<ApiResult<ListInvoicesResponse, RawError>> ListInvoicesAsResult(ListInvoicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListInvoicesRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/ListInvoicesRequest.cs` |
| `InvoiceStatus` | `src/MaxioAdvancedBilling/Models/Enums/InvoiceStatus.cs` |
| `Direction` | `src/MaxioAdvancedBilling/Models/Enums/Direction.cs` |
| `InvoiceDateField` | `src/MaxioAdvancedBilling/Models/Enums/InvoiceDateField.cs` |
| `InvoiceSortField` | `src/MaxioAdvancedBilling/Models/Enums/InvoiceSortField.cs` |
| `ListInvoicesResponse` | `src/MaxioAdvancedBilling/Models/ListInvoicesResponse.cs` |

### PreviewCustomerInformationChanges

- **Auth**: `options.BasicAuth`
- **Signature**: `PreviewCustomerInformationChanges(PreviewCustomerInformationChangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `CustomerChangesPreviewResponse`
- **Result**: `Task<ApiResult<CustomerChangesPreviewResponse, PreviewCustomerInformationChangesError>> PreviewCustomerInformationChangesAsResult(PreviewCustomerInformationChangesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PreviewCustomerInformationChangesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PreviewCustomerInformationChangesRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/PreviewCustomerInformationChangesRequest.cs` |
| `CustomerChangesPreviewResponse` | `src/MaxioAdvancedBilling/Models/CustomerChangesPreviewResponse.cs` |
| `PreviewCustomerInformationChangesError` | `src/MaxioAdvancedBilling/Errors/PreviewCustomerInformationChangesError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ReadCreditNote

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadCreditNote(ReadCreditNoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `CreditNote`
- **Result**: `Task<ApiResult<CreditNote, RawError>> ReadCreditNoteAsResult(ReadCreditNoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ReadCreditNoteRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/ReadCreditNoteRequest.cs` |
| `CreditNote` | `src/MaxioAdvancedBilling/Models/CreditNote.cs` |

### ReadInvoice

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadInvoice(ReadInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `Invoice`
- **Result**: `Task<ApiResult<Invoice, RawError>> ReadInvoiceAsResult(ReadInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ReadInvoiceRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/ReadInvoiceRequest.cs` |
| `Invoice` | `src/MaxioAdvancedBilling/Models/Invoice.cs` |

### RecordPaymentForInvoice

- **Auth**: `options.BasicAuth`
- **Signature**: `RecordPaymentForInvoice(RecordPaymentForInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `Invoice`
- **Result**: `Task<ApiResult<Invoice, RecordPaymentForInvoiceError>> RecordPaymentForInvoiceAsResult(RecordPaymentForInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RecordPaymentForInvoiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RecordPaymentForInvoiceRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/RecordPaymentForInvoiceRequest.cs` |
| `CreateInvoicePaymentRequest` | `src/MaxioAdvancedBilling/Models/CreateInvoicePaymentRequest.cs` |
| `Invoice` | `src/MaxioAdvancedBilling/Models/Invoice.cs` |
| `RecordPaymentForInvoiceError` | `src/MaxioAdvancedBilling/Errors/RecordPaymentForInvoiceError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### RecordPaymentForMultipleInvoices

- **Auth**: `options.BasicAuth`
- **Signature**: `RecordPaymentForMultipleInvoices(RecordPaymentForMultipleInvoicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `MultiInvoicePaymentResponse`
- **Result**: `Task<ApiResult<MultiInvoicePaymentResponse, RecordPaymentForMultipleInvoicesError>> RecordPaymentForMultipleInvoicesAsResult(RecordPaymentForMultipleInvoicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RecordPaymentForMultipleInvoicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RecordPaymentForMultipleInvoicesRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/RecordPaymentForMultipleInvoicesRequest.cs` |
| `CreateMultiInvoicePaymentRequest` | `src/MaxioAdvancedBilling/Models/CreateMultiInvoicePaymentRequest.cs` |
| `MultiInvoicePaymentResponse` | `src/MaxioAdvancedBilling/Models/MultiInvoicePaymentResponse.cs` |
| `RecordPaymentForMultipleInvoicesError` | `src/MaxioAdvancedBilling/Errors/RecordPaymentForMultipleInvoicesError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### RecordPaymentForSubscription

- **Auth**: `options.BasicAuth`
- **Signature**: `RecordPaymentForSubscription(RecordPaymentForSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `RecordPaymentResponse`
- **Result**: `Task<ApiResult<RecordPaymentResponse, RecordPaymentForSubscriptionError>> RecordPaymentForSubscriptionAsResult(RecordPaymentForSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RecordPaymentForSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RecordPaymentForSubscriptionRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/RecordPaymentForSubscriptionRequest.cs` |
| `RecordPaymentRequest` | `src/MaxioAdvancedBilling/Models/RecordPaymentRequest.cs` |
| `RecordPaymentResponse` | `src/MaxioAdvancedBilling/Models/RecordPaymentResponse.cs` |
| `RecordPaymentForSubscriptionError` | `src/MaxioAdvancedBilling/Errors/RecordPaymentForSubscriptionError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### RefundInvoice

- **Auth**: `options.BasicAuth`
- **Signature**: `RefundInvoice(RefundInvoiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `Invoice`
- **Result**: `Task<ApiResult<Invoice, RefundInvoiceError>> RefundInvoiceAsResult(RefundInvoiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RefundInvoiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RefundInvoiceOperationRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/RefundInvoiceOperationRequest.cs` |
| `RefundInvoiceRequest` | `src/MaxioAdvancedBilling/Models/RefundInvoiceRequest.cs` |
| `Invoice` | `src/MaxioAdvancedBilling/Models/Invoice.cs` |
| `RefundInvoiceError` | `src/MaxioAdvancedBilling/Errors/RefundInvoiceError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ReopenInvoice

- **Auth**: `options.BasicAuth`
- **Signature**: `ReopenInvoice(ReopenInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `Invoice`
- **Result**: `Task<ApiResult<Invoice, ReopenInvoiceError>> ReopenInvoiceAsResult(ReopenInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReopenInvoiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetObject(out object? value)` [404] · `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReopenInvoiceRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/ReopenInvoiceRequest.cs` |
| `Invoice` | `src/MaxioAdvancedBilling/Models/Invoice.cs` |
| `ReopenInvoiceError` | `src/MaxioAdvancedBilling/Errors/ReopenInvoiceError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### SendInvoice

- **Auth**: `options.BasicAuth`
- **Signature**: `SendInvoice(SendInvoiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SendInvoiceError>> SendInvoiceAsResult(SendInvoiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendInvoiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendInvoiceOperationRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/SendInvoiceOperationRequest.cs` |
| `SendInvoiceRequest` | `src/MaxioAdvancedBilling/Models/SendInvoiceRequest.cs` |
| `SendInvoiceError` | `src/MaxioAdvancedBilling/Errors/SendInvoiceError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### UpdateCustomerInformation

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateCustomerInformation(UpdateCustomerInformationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `Invoice`
- **Result**: `Task<ApiResult<Invoice, UpdateCustomerInformationError>> UpdateCustomerInformationAsResult(UpdateCustomerInformationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCustomerInformationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCustomerInformationRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/UpdateCustomerInformationRequest.cs` |
| `Invoice` | `src/MaxioAdvancedBilling/Models/Invoice.cs` |
| `UpdateCustomerInformationError` | `src/MaxioAdvancedBilling/Errors/UpdateCustomerInformationError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### UpdateInvoice

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateInvoice(UpdateInvoiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `Uid`
- **Returns**: `InvoiceResponse`
- **Result**: `Task<ApiResult<InvoiceResponse, UpdateInvoiceError>> UpdateInvoiceAsResult(UpdateInvoiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateInvoiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [404] · `TryGetErrorArrayMapResponseModel([NotNullWhen(true)] out ErrorArrayMapResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateInvoiceOperationRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/UpdateInvoiceOperationRequest.cs` |
| `UpdateInvoiceRequest` | `src/MaxioAdvancedBilling/Models/UpdateInvoiceRequest.cs` |
| `InvoiceResponse` | `src/MaxioAdvancedBilling/Models/InvoiceResponse.cs` |
| `UpdateInvoiceError` | `src/MaxioAdvancedBilling/Errors/UpdateInvoiceError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |
| `ErrorArrayMapResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorArrayMapResponseModel.cs` |

### VoidInvoice

- **Auth**: `options.BasicAuth`
- **Signature**: `VoidInvoice(VoidInvoiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `Invoice`
- **Result**: `Task<ApiResult<Invoice, VoidInvoiceError>> VoidInvoiceAsResult(VoidInvoiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<VoidInvoiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetObject(out object? value)` [404] · `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VoidInvoiceOperationRequest` | `src/MaxioAdvancedBilling/Requests/Invoices/VoidInvoiceOperationRequest.cs` |
| `VoidInvoiceRequest` | `src/MaxioAdvancedBilling/Models/VoidInvoiceRequest.cs` |
| `Invoice` | `src/MaxioAdvancedBilling/Models/Invoice.cs` |
| `VoidInvoiceError` | `src/MaxioAdvancedBilling/Errors/VoidInvoiceError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

