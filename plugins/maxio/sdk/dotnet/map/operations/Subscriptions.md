<!-- Generated file — do not edit; regenerated with the SDK. -->

# Subscriptions — operations

Accessor: `client.Subscriptions` · Source: `src/MaxioAdvancedBilling/Api/Subscriptions.cs` · 12 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActivateSubscription

- **Auth**: `options.BasicAuth`
- **Signature**: `ActivateSubscription(ActivateSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `SubscriptionResponse`
- **Result**: `Task<ApiResult<SubscriptionResponse, ActivateSubscriptionError>> ActivateSubscriptionAsResult(ActivateSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ActivateSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorArrayMapResponseModel([NotNullWhen(true)] out ErrorArrayMapResponseModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivateSubscriptionOperationRequest` | `src/MaxioAdvancedBilling/Requests/Subscriptions/ActivateSubscriptionOperationRequest.cs` |
| `ActivateSubscriptionRequest` | `src/MaxioAdvancedBilling/Models/ActivateSubscriptionRequest.cs` |
| `SubscriptionResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionResponse.cs` |
| `ActivateSubscriptionError` | `src/MaxioAdvancedBilling/Errors/ActivateSubscriptionError.cs` |
| `ErrorArrayMapResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorArrayMapResponseModel.cs` |

### ApplyCouponsToSubscription

- **Auth**: `options.BasicAuth`
- **Signature**: `ApplyCouponsToSubscription(ApplyCouponsToSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Query params (wire ← C#)**: `code` ← `Code`
- **Returns**: `SubscriptionResponse`
- **Result**: `Task<ApiResult<SubscriptionResponse, ApplyCouponsToSubscriptionError>> ApplyCouponsToSubscriptionAsResult(ApplyCouponsToSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ApplyCouponsToSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionAddCouponErrorApplyCouponsToSubscription([NotNullWhen(true)] out SubscriptionAddCouponErrorApplyCouponsToSubscription? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApplyCouponsToSubscriptionRequest` | `src/MaxioAdvancedBilling/Requests/Subscriptions/ApplyCouponsToSubscriptionRequest.cs` |
| `AddCouponsRequest` | `src/MaxioAdvancedBilling/Models/AddCouponsRequest.cs` |
| `SubscriptionResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionResponse.cs` |
| `ApplyCouponsToSubscriptionError` | `src/MaxioAdvancedBilling/Errors/ApplyCouponsToSubscriptionError.cs` |
| `SubscriptionAddCouponErrorApplyCouponsToSubscription` | `src/MaxioAdvancedBilling/Models/SubscriptionAddCouponErrorApplyCouponsToSubscription.cs` |

### CreateSubscription

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateSubscription(CreateSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SubscriptionResponse`
- **Result**: `Task<ApiResult<SubscriptionResponse, CreateSubscriptionError>> CreateSubscriptionAsResult(CreateSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubscriptionOperationRequest` | `src/MaxioAdvancedBilling/Requests/Subscriptions/CreateSubscriptionOperationRequest.cs` |
| `CreateSubscriptionRequest` | `src/MaxioAdvancedBilling/Models/CreateSubscriptionRequest.cs` |
| `SubscriptionResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionResponse.cs` |
| `CreateSubscriptionError` | `src/MaxioAdvancedBilling/Errors/CreateSubscriptionError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### FindSubscription

- **Auth**: `options.BasicAuth`
- **Signature**: `FindSubscription(FindSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `reference` ← `Reference`
- **Returns**: `SubscriptionResponse`
- **Result**: `Task<ApiResult<SubscriptionResponse, FindSubscriptionError>> FindSubscriptionAsResult(FindSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<FindSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FindSubscriptionRequest` | `src/MaxioAdvancedBilling/Requests/Subscriptions/FindSubscriptionRequest.cs` |
| `SubscriptionResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionResponse.cs` |
| `FindSubscriptionError` | `src/MaxioAdvancedBilling/Errors/FindSubscriptionError.cs` |

### ListSubscriptions

- **Auth**: `options.BasicAuth`
- **Signature**: `ListSubscriptions(ListSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `sort` ← `Sort`, `direction` ← `Direction`, `state` ← `State`, `product` ← `Product`, `q` ← `Q`, `q_scope` ← `QScope`, `customer_id` ← `CustomerId`, `product_price_point_id` ← `ProductPricePointId`, `coupon` ← `Coupon`, `coupon_code` ← `CouponCode`, `collection_method` ← `CollectionMethod`, `branding_theme_id` ← `BrandingThemeId`, `date_field` ← `DateField`, `start_date` ← `StartDate`, `end_date` ← `EndDate`, `start_datetime` ← `StartDatetime`, `end_datetime` ← `EndDatetime`, `metadata` ← `Metadata`, `group_status` ← `GroupStatus`, `dunning_exemption` ← `DunningExemption`, `payment_gateways` ← `PaymentGateways`, `currencies` ← `Currencies`, `include` ← `Include`
- **Returns**: `IReadOnlyList<SubscriptionResponse>`
- **Result**: `Task<ApiResult<IReadOnlyList<SubscriptionResponse>, RawError>> ListSubscriptionsAsResult(ListSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSubscriptionsRequest` | `src/MaxioAdvancedBilling/Requests/Subscriptions/ListSubscriptionsRequest.cs` |
| `SubscriptionSort` | `src/MaxioAdvancedBilling/Models/Enums/SubscriptionSort.cs` |
| `SortingDirection` | `src/MaxioAdvancedBilling/Models/Enums/SortingDirection.cs` |
| `SubscriptionStateFilter` | `src/MaxioAdvancedBilling/Models/Enums/SubscriptionStateFilter.cs` |
| `ProductListSubscriptions` | `src/MaxioAdvancedBilling/Models/AnyOf/ProductListSubscriptions.cs` |
| `QScope` | `src/MaxioAdvancedBilling/Models/Enums/QScope.cs` |
| `CollectionMethodListSubscriptions` | `src/MaxioAdvancedBilling/Models/Enums/CollectionMethodListSubscriptions.cs` |
| `SubscriptionDateField` | `src/MaxioAdvancedBilling/Models/Enums/SubscriptionDateField.cs` |
| `GroupStatus` | `src/MaxioAdvancedBilling/Models/Enums/GroupStatus.cs` |
| `SubscriptionListInclude` | `src/MaxioAdvancedBilling/Models/Enums/SubscriptionListInclude.cs` |
| `SubscriptionResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionResponse.cs` |

### OverrideSubscription

- **Auth**: `options.BasicAuth`
- **Signature**: `OverrideSubscription(OverrideSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, OverrideSubscriptionError>> OverrideSubscriptionAsResult(OverrideSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<OverrideSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSingleErrorResponseModel([NotNullWhen(true)] out SingleErrorResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OverrideSubscriptionOperationRequest` | `src/MaxioAdvancedBilling/Requests/Subscriptions/OverrideSubscriptionOperationRequest.cs` |
| `OverrideSubscriptionRequest` | `src/MaxioAdvancedBilling/Models/OverrideSubscriptionRequest.cs` |
| `OverrideSubscriptionError` | `src/MaxioAdvancedBilling/Errors/OverrideSubscriptionError.cs` |
| `SingleErrorResponseModel` | `src/MaxioAdvancedBilling/Models/SingleErrorResponseModel.cs` |

### PreviewSubscription

- **Auth**: `options.BasicAuth`
- **Signature**: `PreviewSubscription(PreviewSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SubscriptionPreviewResponse`
- **Result**: `Task<ApiResult<SubscriptionPreviewResponse, RawError>> PreviewSubscriptionAsResult(PreviewSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PreviewSubscriptionRequest` | `src/MaxioAdvancedBilling/Requests/Subscriptions/PreviewSubscriptionRequest.cs` |
| `CreateSubscriptionRequest` | `src/MaxioAdvancedBilling/Models/CreateSubscriptionRequest.cs` |
| `SubscriptionPreviewResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionPreviewResponse.cs` |

### PurgeSubscription

- **Auth**: `options.BasicAuth`
- **Signature**: `PurgeSubscription(PurgeSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `Ack`
- **Query params (wire ← C#)**: `ack` ← `Ack`, `cascade` ← `Cascade`
- **Returns**: `SubscriptionResponse`
- **Result**: `Task<ApiResult<SubscriptionResponse, PurgeSubscriptionError>> PurgeSubscriptionAsResult(PurgeSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PurgeSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionResponse([NotNullWhen(true)] out SubscriptionResponse? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PurgeSubscriptionRequest` | `src/MaxioAdvancedBilling/Requests/Subscriptions/PurgeSubscriptionRequest.cs` |
| `SubscriptionPurgeType` | `src/MaxioAdvancedBilling/Models/Enums/SubscriptionPurgeType.cs` |
| `SubscriptionResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionResponse.cs` |
| `PurgeSubscriptionError` | `src/MaxioAdvancedBilling/Errors/PurgeSubscriptionError.cs` |

### ReadSubscription

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadSubscription(ReadSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `SubscriptionResponse`
- **Result**: `Task<ApiResult<SubscriptionResponse, RawError>> ReadSubscriptionAsResult(ReadSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ReadSubscriptionRequest` | `src/MaxioAdvancedBilling/Requests/Subscriptions/ReadSubscriptionRequest.cs` |
| `SubscriptionInclude` | `src/MaxioAdvancedBilling/Models/Enums/SubscriptionInclude.cs` |
| `SubscriptionResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionResponse.cs` |

### RemoveCouponFromSubscription

- **Auth**: `options.BasicAuth`
- **Signature**: `RemoveCouponFromSubscription(RemoveCouponFromSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Query params (wire ← C#)**: `coupon_code` ← `CouponCode`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, RemoveCouponFromSubscriptionError>> RemoveCouponFromSubscriptionAsResult(RemoveCouponFromSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveCouponFromSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionRemoveCouponErrorsRemoveCouponFromSubscription([NotNullWhen(true)] out SubscriptionRemoveCouponErrorsRemoveCouponFromSubscription? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveCouponFromSubscriptionRequest` | `src/MaxioAdvancedBilling/Requests/Subscriptions/RemoveCouponFromSubscriptionRequest.cs` |
| `RemoveCouponFromSubscriptionError` | `src/MaxioAdvancedBilling/Errors/RemoveCouponFromSubscriptionError.cs` |
| `SubscriptionRemoveCouponErrorsRemoveCouponFromSubscription` | `src/MaxioAdvancedBilling/Models/SubscriptionRemoveCouponErrorsRemoveCouponFromSubscription.cs` |

### UpdatePrepaidSubscriptionConfiguration

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdatePrepaidSubscriptionConfiguration(UpdatePrepaidSubscriptionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `PrepaidConfigurationResponse`
- **Result**: `Task<ApiResult<PrepaidConfigurationResponse, UpdatePrepaidSubscriptionConfigurationError>> UpdatePrepaidSubscriptionConfigurationAsResult(UpdatePrepaidSubscriptionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePrepaidSubscriptionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetPrepaidConfigurationErrorResponse([NotNullWhen(true)] out PrepaidConfigurationErrorResponse? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePrepaidSubscriptionConfigurationRequest` | `src/MaxioAdvancedBilling/Requests/Subscriptions/UpdatePrepaidSubscriptionConfigurationRequest.cs` |
| `UpsertPrepaidConfigurationRequest` | `src/MaxioAdvancedBilling/Models/UpsertPrepaidConfigurationRequest.cs` |
| `PrepaidConfigurationResponse` | `src/MaxioAdvancedBilling/Models/PrepaidConfigurationResponse.cs` |
| `UpdatePrepaidSubscriptionConfigurationError` | `src/MaxioAdvancedBilling/Errors/UpdatePrepaidSubscriptionConfigurationError.cs` |
| `PrepaidConfigurationErrorResponse` | `src/MaxioAdvancedBilling/Models/AnyOf/PrepaidConfigurationErrorResponse.cs` |

### UpdateSubscription

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateSubscription(UpdateSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `SubscriptionResponse`
- **Result**: `Task<ApiResult<SubscriptionResponse, UpdateSubscriptionError>> UpdateSubscriptionAsResult(UpdateSubscriptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSubscriptionOperationRequest` | `src/MaxioAdvancedBilling/Requests/Subscriptions/UpdateSubscriptionOperationRequest.cs` |
| `UpdateSubscriptionRequest` | `src/MaxioAdvancedBilling/Models/UpdateSubscriptionRequest.cs` |
| `SubscriptionResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionResponse.cs` |
| `UpdateSubscriptionError` | `src/MaxioAdvancedBilling/Errors/UpdateSubscriptionError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

