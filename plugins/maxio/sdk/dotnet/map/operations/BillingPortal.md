<!-- Generated file — do not edit; regenerated with the SDK. -->

# BillingPortal — operations

Accessor: `client.BillingPortal` · Source: `src/MaxioAdvancedBilling/Api/BillingPortal.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### EnableBillingPortalForCustomer

- **Auth**: `options.BasicAuth`
- **Signature**: `EnableBillingPortalForCustomer(EnableBillingPortalForCustomerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerId`
- **Query params (wire ← C#)**: `auto_invite` ← `AutoInvite`
- **Returns**: `CustomerResponse`
- **Result**: `Task<ApiResult<CustomerResponse, EnableBillingPortalForCustomerError>> EnableBillingPortalForCustomerAsResult(EnableBillingPortalForCustomerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableBillingPortalForCustomerError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableBillingPortalForCustomerRequest` | `src/MaxioAdvancedBilling/Requests/BillingPortal/EnableBillingPortalForCustomerRequest.cs` |
| `AutoInvite` | `src/MaxioAdvancedBilling/Models/Enums/AutoInvite.cs` |
| `CustomerResponse` | `src/MaxioAdvancedBilling/Models/CustomerResponse.cs` |
| `EnableBillingPortalForCustomerError` | `src/MaxioAdvancedBilling/Errors/EnableBillingPortalForCustomerError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ReadBillingPortalLink

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadBillingPortalLink(ReadBillingPortalLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerId`
- **Returns**: `PortalManagementLink`
- **Result**: `Task<ApiResult<PortalManagementLink, ReadBillingPortalLinkError>> ReadBillingPortalLinkAsResult(ReadBillingPortalLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReadBillingPortalLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetTooManyManagementLinkRequestsErrorReadBillingPortalLink([NotNullWhen(true)] out TooManyManagementLinkRequestsErrorReadBillingPortalLink? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReadBillingPortalLinkRequest` | `src/MaxioAdvancedBilling/Requests/BillingPortal/ReadBillingPortalLinkRequest.cs` |
| `PortalManagementLink` | `src/MaxioAdvancedBilling/Models/PortalManagementLink.cs` |
| `ReadBillingPortalLinkError` | `src/MaxioAdvancedBilling/Errors/ReadBillingPortalLinkError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |
| `TooManyManagementLinkRequestsErrorReadBillingPortalLink` | `src/MaxioAdvancedBilling/Models/TooManyManagementLinkRequestsErrorReadBillingPortalLink.cs` |

### ResendBillingPortalInvitation

- **Auth**: `options.BasicAuth`
- **Signature**: `ResendBillingPortalInvitation(ResendBillingPortalInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerId`
- **Returns**: `ResentInvitation`
- **Result**: `Task<ApiResult<ResentInvitation, ResendBillingPortalInvitationError>> ResendBillingPortalInvitationAsResult(ResendBillingPortalInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResendBillingPortalInvitationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResendBillingPortalInvitationRequest` | `src/MaxioAdvancedBilling/Requests/BillingPortal/ResendBillingPortalInvitationRequest.cs` |
| `ResentInvitation` | `src/MaxioAdvancedBilling/Models/ResentInvitation.cs` |
| `ResendBillingPortalInvitationError` | `src/MaxioAdvancedBilling/Errors/ResendBillingPortalInvitationError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### RevokeBillingPortalAccess

- **Auth**: `options.BasicAuth`
- **Signature**: `RevokeBillingPortalAccess(RevokeBillingPortalAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerId`
- **Returns**: `RevokedInvitation`
- **Result**: `Task<ApiResult<RevokedInvitation, RawError>> RevokeBillingPortalAccessAsResult(RevokeBillingPortalAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RevokeBillingPortalAccessRequest` | `src/MaxioAdvancedBilling/Requests/BillingPortal/RevokeBillingPortalAccessRequest.cs` |
| `RevokedInvitation` | `src/MaxioAdvancedBilling/Models/RevokedInvitation.cs` |

