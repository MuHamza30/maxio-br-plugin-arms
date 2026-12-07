<!-- Generated file — do not edit; regenerated with the SDK. -->

# PaymentProfiles — operations

Accessor: `client.PaymentProfiles` · Source: `src/MaxioAdvancedBilling/Api/PaymentProfiles.cs` · 12 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ChangeSubscriptionDefaultPaymentProfile

- **Auth**: `options.BasicAuth`
- **Signature**: `ChangeSubscriptionDefaultPaymentProfile(ChangeSubscriptionDefaultPaymentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `PaymentProfileId`
- **Returns**: `PaymentProfileResponse`
- **Error**: `ApiException<ChangeSubscriptionDefaultPaymentProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ChangeSubscriptionDefaultPaymentProfileRequest` | `src/MaxioAdvancedBilling/Requests/PaymentProfiles/ChangeSubscriptionDefaultPaymentProfileRequest.cs` |
| `PaymentProfileResponse` | `src/MaxioAdvancedBilling/Models/PaymentProfileResponse.cs` |
| `ChangeSubscriptionDefaultPaymentProfileError` | `src/MaxioAdvancedBilling/Errors/ChangeSubscriptionDefaultPaymentProfileError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ChangeSubscriptionGroupDefaultPaymentProfile

- **Auth**: `options.BasicAuth`
- **Signature**: `ChangeSubscriptionGroupDefaultPaymentProfile(ChangeSubscriptionGroupDefaultPaymentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`, `PaymentProfileId`
- **Returns**: `PaymentProfileResponse`
- **Error**: `ApiException<ChangeSubscriptionGroupDefaultPaymentProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ChangeSubscriptionGroupDefaultPaymentProfileRequest` | `src/MaxioAdvancedBilling/Requests/PaymentProfiles/ChangeSubscriptionGroupDefaultPaymentProfileRequest.cs` |
| `PaymentProfileResponse` | `src/MaxioAdvancedBilling/Models/PaymentProfileResponse.cs` |
| `ChangeSubscriptionGroupDefaultPaymentProfileError` | `src/MaxioAdvancedBilling/Errors/ChangeSubscriptionGroupDefaultPaymentProfileError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### CreatePaymentProfile

- **Auth**: `options.BasicAuth`
- **Signature**: `CreatePaymentProfile(CreatePaymentProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PaymentProfileResponse`
- **Error**: `ApiException<CreatePaymentProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePaymentProfileOperationRequest` | `src/MaxioAdvancedBilling/Requests/PaymentProfiles/CreatePaymentProfileOperationRequest.cs` |
| `CreatePaymentProfileRequest` | `src/MaxioAdvancedBilling/Models/CreatePaymentProfileRequest.cs` |
| `PaymentProfileResponse` | `src/MaxioAdvancedBilling/Models/PaymentProfileResponse.cs` |
| `CreatePaymentProfileError` | `src/MaxioAdvancedBilling/Errors/CreatePaymentProfileError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### DeleteSubscriptionGroupPaymentProfile

- **Auth**: `options.BasicAuth`
- **Signature**: `DeleteSubscriptionGroupPaymentProfile(DeleteSubscriptionGroupPaymentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`, `PaymentProfileId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSubscriptionGroupPaymentProfileRequest` | `src/MaxioAdvancedBilling/Requests/PaymentProfiles/DeleteSubscriptionGroupPaymentProfileRequest.cs` |

### DeleteSubscriptionsPaymentProfile

- **Auth**: `options.BasicAuth`
- **Signature**: `DeleteSubscriptionsPaymentProfile(DeleteSubscriptionsPaymentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `PaymentProfileId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSubscriptionsPaymentProfileRequest` | `src/MaxioAdvancedBilling/Requests/PaymentProfiles/DeleteSubscriptionsPaymentProfileRequest.cs` |

### DeleteUnusedPaymentProfile

- **Auth**: `options.BasicAuth`
- **Signature**: `DeleteUnusedPaymentProfile(DeleteUnusedPaymentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentProfileId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteUnusedPaymentProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUnusedPaymentProfileRequest` | `src/MaxioAdvancedBilling/Requests/PaymentProfiles/DeleteUnusedPaymentProfileRequest.cs` |
| `DeleteUnusedPaymentProfileError` | `src/MaxioAdvancedBilling/Errors/DeleteUnusedPaymentProfileError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ListPaymentProfiles

- **Auth**: `options.BasicAuth`
- **Signature**: `ListPaymentProfiles(ListPaymentProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `customer_id` ← `CustomerId`
- **Returns**: `IReadOnlyList<PaymentProfileResponse>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListPaymentProfilesRequest` | `src/MaxioAdvancedBilling/Requests/PaymentProfiles/ListPaymentProfilesRequest.cs` |
| `PaymentProfileResponse` | `src/MaxioAdvancedBilling/Models/PaymentProfileResponse.cs` |

### ReadOneTimeToken

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadOneTimeToken(ReadOneTimeTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChargifyToken`
- **Returns**: `GetOneTimeTokenRequest`
- **Error**: `ApiException<ReadOneTimeTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReadOneTimeTokenRequest` | `src/MaxioAdvancedBilling/Requests/PaymentProfiles/ReadOneTimeTokenRequest.cs` |
| `GetOneTimeTokenRequest` | `src/MaxioAdvancedBilling/Models/GetOneTimeTokenRequest.cs` |
| `ReadOneTimeTokenError` | `src/MaxioAdvancedBilling/Errors/ReadOneTimeTokenError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ReadPaymentProfile

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadPaymentProfile(ReadPaymentProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentProfileId`
- **Returns**: `PaymentProfileResponse`
- **Error**: `ApiException<ReadPaymentProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReadPaymentProfileRequest` | `src/MaxioAdvancedBilling/Requests/PaymentProfiles/ReadPaymentProfileRequest.cs` |
| `PaymentProfileResponse` | `src/MaxioAdvancedBilling/Models/PaymentProfileResponse.cs` |
| `ReadPaymentProfileError` | `src/MaxioAdvancedBilling/Errors/ReadPaymentProfileError.cs` |

### SendRequestUpdatePaymentEmail

- **Auth**: `options.BasicAuth`
- **Signature**: `SendRequestUpdatePaymentEmail(SendRequestUpdatePaymentEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SendRequestUpdatePaymentEmailError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendRequestUpdatePaymentEmailRequest` | `src/MaxioAdvancedBilling/Requests/PaymentProfiles/SendRequestUpdatePaymentEmailRequest.cs` |
| `SendRequestUpdatePaymentEmailError` | `src/MaxioAdvancedBilling/Errors/SendRequestUpdatePaymentEmailError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### UpdatePaymentProfile

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdatePaymentProfile(UpdatePaymentProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentProfileId`
- **Returns**: `PaymentProfileResponse`
- **Error**: `ApiException<UpdatePaymentProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetErrorStringMapResponseModel([NotNullWhen(true)] out ErrorStringMapResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePaymentProfileOperationRequest` | `src/MaxioAdvancedBilling/Requests/PaymentProfiles/UpdatePaymentProfileOperationRequest.cs` |
| `UpdatePaymentProfileRequest` | `src/MaxioAdvancedBilling/Models/UpdatePaymentProfileRequest.cs` |
| `PaymentProfileResponse` | `src/MaxioAdvancedBilling/Models/PaymentProfileResponse.cs` |
| `UpdatePaymentProfileError` | `src/MaxioAdvancedBilling/Errors/UpdatePaymentProfileError.cs` |
| `ErrorStringMapResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorStringMapResponseModel.cs` |

### VerifyBankAccount

- **Auth**: `options.BasicAuth`
- **Signature**: `VerifyBankAccount(VerifyBankAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BankAccountId`
- **Returns**: `BankAccountResponse`
- **Error**: `ApiException<VerifyBankAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifyBankAccountRequest` | `src/MaxioAdvancedBilling/Requests/PaymentProfiles/VerifyBankAccountRequest.cs` |
| `BankAccountVerificationRequest` | `src/MaxioAdvancedBilling/Models/BankAccountVerificationRequest.cs` |
| `BankAccountResponse` | `src/MaxioAdvancedBilling/Models/BankAccountResponse.cs` |
| `VerifyBankAccountError` | `src/MaxioAdvancedBilling/Errors/VerifyBankAccountError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

