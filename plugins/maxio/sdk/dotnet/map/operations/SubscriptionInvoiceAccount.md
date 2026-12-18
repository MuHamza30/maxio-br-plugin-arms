<!-- Generated file — do not edit; regenerated with the SDK. -->

# SubscriptionInvoiceAccount — operations

Accessor: `client.SubscriptionInvoiceAccount` · Source: `src/MaxioAdvancedBilling/Api/SubscriptionInvoiceAccount.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePrepayment

- **Auth**: `options.BasicAuth`
- **Signature**: `CreatePrepayment(CreatePrepaymentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `CreatePrepaymentResponse`
- **Result**: `Task<ApiResult<CreatePrepaymentResponse, CreatePrepaymentError>> CreatePrepaymentAsResult(CreatePrepaymentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePrepaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetCreatePrepaymentErrorResponse([NotNullWhen(true)] out CreatePrepaymentErrorResponse? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePrepaymentOperationRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionInvoiceAccount/CreatePrepaymentOperationRequest.cs` |
| `CreatePrepaymentRequest` | `src/MaxioAdvancedBilling/Models/CreatePrepaymentRequest.cs` |
| `CreatePrepaymentResponse` | `src/MaxioAdvancedBilling/Models/CreatePrepaymentResponse.cs` |
| `CreatePrepaymentError` | `src/MaxioAdvancedBilling/Errors/CreatePrepaymentError.cs` |
| `CreatePrepaymentErrorResponse` | `src/MaxioAdvancedBilling/Models/AnyOf/CreatePrepaymentErrorResponse.cs` |

### DeductServiceCredit

- **Auth**: `options.BasicAuth`
- **Signature**: `DeductServiceCredit(DeductServiceCreditOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeductServiceCreditError>> DeductServiceCreditAsResult(DeductServiceCreditOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeductServiceCreditError>` — **Case A (typed)**
- **Error accessors**: `TryGetDeductServiceCreditErrorResponse([NotNullWhen(true)] out DeductServiceCreditErrorResponse? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeductServiceCreditOperationRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionInvoiceAccount/DeductServiceCreditOperationRequest.cs` |
| `DeductServiceCreditRequest` | `src/MaxioAdvancedBilling/Models/DeductServiceCreditRequest.cs` |
| `DeductServiceCreditError` | `src/MaxioAdvancedBilling/Errors/DeductServiceCreditError.cs` |
| `DeductServiceCreditErrorResponse` | `src/MaxioAdvancedBilling/Models/AnyOf/DeductServiceCreditErrorResponse.cs` |

### IssueServiceCredit

- **Auth**: `options.BasicAuth`
- **Signature**: `IssueServiceCredit(IssueServiceCreditOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `ServiceCredit`
- **Result**: `Task<ApiResult<ServiceCredit, IssueServiceCreditError>> IssueServiceCreditAsResult(IssueServiceCreditOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<IssueServiceCreditError>` — **Case A (typed)**
- **Error accessors**: `TryGetIssueServiceCreditErrorResponse([NotNullWhen(true)] out IssueServiceCreditErrorResponse? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IssueServiceCreditOperationRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionInvoiceAccount/IssueServiceCreditOperationRequest.cs` |
| `IssueServiceCreditRequest` | `src/MaxioAdvancedBilling/Models/IssueServiceCreditRequest.cs` |
| `ServiceCredit` | `src/MaxioAdvancedBilling/Models/ServiceCredit.cs` |
| `IssueServiceCreditError` | `src/MaxioAdvancedBilling/Errors/IssueServiceCreditError.cs` |
| `IssueServiceCreditErrorResponse` | `src/MaxioAdvancedBilling/Models/AnyOf/IssueServiceCreditErrorResponse.cs` |

### ListPrepayments

- **Auth**: `options.BasicAuth`
- **Signature**: `ListPrepayments(ListPrepaymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `filter` ← `Filter`
- **Returns**: `PrepaymentsResponse`
- **Result**: `Task<ApiResult<PrepaymentsResponse, ListPrepaymentsError>> ListPrepaymentsAsResult(ListPrepaymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPrepaymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPrepaymentsRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionInvoiceAccount/ListPrepaymentsRequest.cs` |
| `ListPrepaymentsFilter` | `src/MaxioAdvancedBilling/Models/ListPrepaymentsFilter.cs` |
| `PrepaymentsResponse` | `src/MaxioAdvancedBilling/Models/PrepaymentsResponse.cs` |
| `ListPrepaymentsError` | `src/MaxioAdvancedBilling/Errors/ListPrepaymentsError.cs` |

### ListServiceCredits

- **Auth**: `options.BasicAuth`
- **Signature**: `ListServiceCredits(ListServiceCreditsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `direction` ← `Direction`
- **Returns**: `ListServiceCreditsResponse`
- **Result**: `Task<ApiResult<ListServiceCreditsResponse, ListServiceCreditsError>> ListServiceCreditsAsResult(ListServiceCreditsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServiceCreditsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServiceCreditsRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionInvoiceAccount/ListServiceCreditsRequest.cs` |
| `SortingDirection` | `src/MaxioAdvancedBilling/Models/Enums/SortingDirection.cs` |
| `ListServiceCreditsResponse` | `src/MaxioAdvancedBilling/Models/ListServiceCreditsResponse.cs` |
| `ListServiceCreditsError` | `src/MaxioAdvancedBilling/Errors/ListServiceCreditsError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ReadAccountBalances

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadAccountBalances(ReadAccountBalancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `AccountBalances`
- **Result**: `Task<ApiResult<AccountBalances, RawError>> ReadAccountBalancesAsResult(ReadAccountBalancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ReadAccountBalancesRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionInvoiceAccount/ReadAccountBalancesRequest.cs` |
| `AccountBalances` | `src/MaxioAdvancedBilling/Models/AccountBalances.cs` |

### RefundPrepayment

- **Auth**: `options.BasicAuth`
- **Signature**: `RefundPrepayment(RefundPrepaymentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `PrepaymentId`
- **Returns**: `PrepaymentResponse`
- **Result**: `Task<ApiResult<PrepaymentResponse, RefundPrepaymentError>> RefundPrepaymentAsResult(RefundPrepaymentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RefundPrepaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetRefundPrepaymentBaseErrorsResponseRefundPrepayment([NotNullWhen(true)] out RefundPrepaymentBaseErrorsResponseRefundPrepayment? value)` [400] · `TryGetString([NotNullWhen(true)] out string? value)` [404] · `TryGetRefundPrepaymentErrorResponse([NotNullWhen(true)] out RefundPrepaymentErrorResponse? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RefundPrepaymentOperationRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionInvoiceAccount/RefundPrepaymentOperationRequest.cs` |
| `RefundPrepaymentRequest` | `src/MaxioAdvancedBilling/Models/RefundPrepaymentRequest.cs` |
| `PrepaymentResponse` | `src/MaxioAdvancedBilling/Models/PrepaymentResponse.cs` |
| `RefundPrepaymentError` | `src/MaxioAdvancedBilling/Errors/RefundPrepaymentError.cs` |
| `RefundPrepaymentBaseErrorsResponseRefundPrepayment` | `src/MaxioAdvancedBilling/Models/RefundPrepaymentBaseErrorsResponseRefundPrepayment.cs` |
| `RefundPrepaymentErrorResponse` | `src/MaxioAdvancedBilling/Models/AnyOf/RefundPrepaymentErrorResponse.cs` |

