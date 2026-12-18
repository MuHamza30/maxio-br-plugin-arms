<!-- Generated file — do not edit; regenerated with the SDK. -->

# SubscriptionGroupInvoiceAccount — operations

Accessor: `client.SubscriptionGroupInvoiceAccount` · Source: `src/MaxioAdvancedBilling/Api/SubscriptionGroupInvoiceAccount.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSubscriptionGroupPrepayment

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateSubscriptionGroupPrepayment(CreateSubscriptionGroupPrepaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `SubscriptionGroupPrepaymentResponse`
- **Result**: `Task<ApiResult<SubscriptionGroupPrepaymentResponse, CreateSubscriptionGroupPrepaymentError>> CreateSubscriptionGroupPrepaymentAsResult(CreateSubscriptionGroupPrepaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSubscriptionGroupPrepaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubscriptionGroupPrepaymentRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionGroupInvoiceAccount/CreateSubscriptionGroupPrepaymentRequest.cs` |
| `SubscriptionGroupPrepaymentRequest` | `src/MaxioAdvancedBilling/Models/SubscriptionGroupPrepaymentRequest.cs` |
| `SubscriptionGroupPrepaymentResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionGroupPrepaymentResponse.cs` |
| `CreateSubscriptionGroupPrepaymentError` | `src/MaxioAdvancedBilling/Errors/CreateSubscriptionGroupPrepaymentError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### DeductSubscriptionGroupServiceCredit

- **Auth**: `options.BasicAuth`
- **Signature**: `DeductSubscriptionGroupServiceCredit(DeductSubscriptionGroupServiceCreditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `ServiceCredit`
- **Result**: `Task<ApiResult<ServiceCredit, DeductSubscriptionGroupServiceCreditError>> DeductSubscriptionGroupServiceCreditAsResult(DeductSubscriptionGroupServiceCreditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeductSubscriptionGroupServiceCreditError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeductSubscriptionGroupServiceCreditRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionGroupInvoiceAccount/DeductSubscriptionGroupServiceCreditRequest.cs` |
| `DeductServiceCreditRequest` | `src/MaxioAdvancedBilling/Models/DeductServiceCreditRequest.cs` |
| `ServiceCredit` | `src/MaxioAdvancedBilling/Models/ServiceCredit.cs` |
| `DeductSubscriptionGroupServiceCreditError` | `src/MaxioAdvancedBilling/Errors/DeductSubscriptionGroupServiceCreditError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### IssueSubscriptionGroupServiceCredit

- **Auth**: `options.BasicAuth`
- **Signature**: `IssueSubscriptionGroupServiceCredit(IssueSubscriptionGroupServiceCreditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `ServiceCreditResponse`
- **Result**: `Task<ApiResult<ServiceCreditResponse, IssueSubscriptionGroupServiceCreditError>> IssueSubscriptionGroupServiceCreditAsResult(IssueSubscriptionGroupServiceCreditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<IssueSubscriptionGroupServiceCreditError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IssueSubscriptionGroupServiceCreditRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionGroupInvoiceAccount/IssueSubscriptionGroupServiceCreditRequest.cs` |
| `IssueServiceCreditRequest` | `src/MaxioAdvancedBilling/Models/IssueServiceCreditRequest.cs` |
| `ServiceCreditResponse` | `src/MaxioAdvancedBilling/Models/ServiceCreditResponse.cs` |
| `IssueSubscriptionGroupServiceCreditError` | `src/MaxioAdvancedBilling/Errors/IssueSubscriptionGroupServiceCreditError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ListPrepaymentsForSubscriptionGroup

- **Auth**: `options.BasicAuth`
- **Signature**: `ListPrepaymentsForSubscriptionGroup(ListPrepaymentsForSubscriptionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `filter` ← `Filter`
- **Returns**: `ListSubscriptionGroupPrepaymentResponse`
- **Result**: `Task<ApiResult<ListSubscriptionGroupPrepaymentResponse, ListPrepaymentsForSubscriptionGroupError>> ListPrepaymentsForSubscriptionGroupAsResult(ListPrepaymentsForSubscriptionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPrepaymentsForSubscriptionGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPrepaymentsForSubscriptionGroupRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionGroupInvoiceAccount/ListPrepaymentsForSubscriptionGroupRequest.cs` |
| `ListPrepaymentsFilter` | `src/MaxioAdvancedBilling/Models/ListPrepaymentsFilter.cs` |
| `ListSubscriptionGroupPrepaymentResponse` | `src/MaxioAdvancedBilling/Models/ListSubscriptionGroupPrepaymentResponse.cs` |
| `ListPrepaymentsForSubscriptionGroupError` | `src/MaxioAdvancedBilling/Errors/ListPrepaymentsForSubscriptionGroupError.cs` |

