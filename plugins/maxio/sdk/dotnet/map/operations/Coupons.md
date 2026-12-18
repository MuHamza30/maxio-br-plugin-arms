<!-- Generated file — do not edit; regenerated with the SDK. -->

# Coupons — operations

Accessor: `client.Coupons` · Source: `src/MaxioAdvancedBilling/Api/Coupons.cs` · 14 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ArchiveCoupon

- **Auth**: `options.BasicAuth`
- **Signature**: `ArchiveCoupon(ArchiveCouponRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductFamilyId`, `CouponId`
- **Returns**: `CouponResponse`
- **Result**: `Task<ApiResult<CouponResponse, RawError>> ArchiveCouponAsResult(ArchiveCouponRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ArchiveCouponRequest` | `src/MaxioAdvancedBilling/Requests/Coupons/ArchiveCouponRequest.cs` |
| `CouponResponse` | `src/MaxioAdvancedBilling/Models/CouponResponse.cs` |

### CreateCoupon

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateCoupon(CreateCouponRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductFamilyId`
- **Returns**: `CouponResponse`
- **Result**: `Task<ApiResult<CouponResponse, CreateCouponError>> CreateCouponAsResult(CreateCouponRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCouponError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCouponRequest` | `src/MaxioAdvancedBilling/Requests/Coupons/CreateCouponRequest.cs` |
| `CouponRequest` | `src/MaxioAdvancedBilling/Models/CouponRequest.cs` |
| `CouponResponse` | `src/MaxioAdvancedBilling/Models/CouponResponse.cs` |
| `CreateCouponError` | `src/MaxioAdvancedBilling/Errors/CreateCouponError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### CreateCouponSubcodes

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateCouponSubcodes(CreateCouponSubcodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CouponId`
- **Returns**: `CouponSubcodesResponse`
- **Result**: `Task<ApiResult<CouponSubcodesResponse, RawError>> CreateCouponSubcodesAsResult(CreateCouponSubcodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCouponSubcodesRequest` | `src/MaxioAdvancedBilling/Requests/Coupons/CreateCouponSubcodesRequest.cs` |
| `CouponSubcodes` | `src/MaxioAdvancedBilling/Models/CouponSubcodes.cs` |
| `CouponSubcodesResponse` | `src/MaxioAdvancedBilling/Models/CouponSubcodesResponse.cs` |

### CreateOrUpdateCouponCurrencyPrices

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateOrUpdateCouponCurrencyPrices(CreateOrUpdateCouponCurrencyPricesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CouponId`
- **Returns**: `CouponCurrencyResponse`
- **Result**: `Task<ApiResult<CouponCurrencyResponse, CreateOrUpdateCouponCurrencyPricesError>> CreateOrUpdateCouponCurrencyPricesAsResult(CreateOrUpdateCouponCurrencyPricesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateOrUpdateCouponCurrencyPricesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorStringMapResponseModel([NotNullWhen(true)] out ErrorStringMapResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOrUpdateCouponCurrencyPricesRequest` | `src/MaxioAdvancedBilling/Requests/Coupons/CreateOrUpdateCouponCurrencyPricesRequest.cs` |
| `CouponCurrencyRequest` | `src/MaxioAdvancedBilling/Models/CouponCurrencyRequest.cs` |
| `CouponCurrencyResponse` | `src/MaxioAdvancedBilling/Models/CouponCurrencyResponse.cs` |
| `CreateOrUpdateCouponCurrencyPricesError` | `src/MaxioAdvancedBilling/Errors/CreateOrUpdateCouponCurrencyPricesError.cs` |
| `ErrorStringMapResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorStringMapResponseModel.cs` |

### DeleteCouponSubcode

- **Auth**: `options.BasicAuth`
- **Signature**: `DeleteCouponSubcode(DeleteCouponSubcodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CouponId`, `Subcode`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteCouponSubcodeError>> DeleteCouponSubcodeAsResult(DeleteCouponSubcodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCouponSubcodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCouponSubcodeRequest` | `src/MaxioAdvancedBilling/Requests/Coupons/DeleteCouponSubcodeRequest.cs` |
| `DeleteCouponSubcodeError` | `src/MaxioAdvancedBilling/Errors/DeleteCouponSubcodeError.cs` |

### FindCoupon

- **Auth**: `options.BasicAuth`
- **Signature**: `FindCoupon(FindCouponRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `product_family_id` ← `ProductFamilyId`, `code` ← `Code`, `currency_prices` ← `CurrencyPrices`
- **Returns**: `CouponResponse`
- **Result**: `Task<ApiResult<CouponResponse, RawError>> FindCouponAsResult(FindCouponRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FindCouponRequest` | `src/MaxioAdvancedBilling/Requests/Coupons/FindCouponRequest.cs` |
| `CouponResponse` | `src/MaxioAdvancedBilling/Models/CouponResponse.cs` |

### ListCouponSubcodes

- **Auth**: `options.BasicAuth`
- **Signature**: `ListCouponSubcodes(ListCouponSubcodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CouponId`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`
- **Returns**: `CouponSubcodes`
- **Result**: `Task<ApiResult<CouponSubcodes, RawError>> ListCouponSubcodesAsResult(ListCouponSubcodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCouponSubcodesRequest` | `src/MaxioAdvancedBilling/Requests/Coupons/ListCouponSubcodesRequest.cs` |
| `CouponSubcodes` | `src/MaxioAdvancedBilling/Models/CouponSubcodes.cs` |

### ListCoupons

- **Auth**: `options.BasicAuth`
- **Signature**: `ListCoupons(ListCouponsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `filter` ← `Filter`, `currency_prices` ← `CurrencyPrices`
- **Returns**: `IReadOnlyList<CouponResponse>`
- **Result**: `Task<ApiResult<IReadOnlyList<CouponResponse>, RawError>> ListCouponsAsResult(ListCouponsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCouponsRequest` | `src/MaxioAdvancedBilling/Requests/Coupons/ListCouponsRequest.cs` |
| `ListCouponsFilter` | `src/MaxioAdvancedBilling/Models/ListCouponsFilter.cs` |
| `CouponResponse` | `src/MaxioAdvancedBilling/Models/CouponResponse.cs` |

### ListCouponsForProductFamily

- **Auth**: `options.BasicAuth`
- **Signature**: `ListCouponsForProductFamily(ListCouponsForProductFamilyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductFamilyId`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `filter` ← `Filter`, `currency_prices` ← `CurrencyPrices`
- **Returns**: `IReadOnlyList<CouponResponse>`
- **Result**: `Task<ApiResult<IReadOnlyList<CouponResponse>, RawError>> ListCouponsForProductFamilyAsResult(ListCouponsForProductFamilyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCouponsForProductFamilyRequest` | `src/MaxioAdvancedBilling/Requests/Coupons/ListCouponsForProductFamilyRequest.cs` |
| `ListCouponsFilter` | `src/MaxioAdvancedBilling/Models/ListCouponsFilter.cs` |
| `CouponResponse` | `src/MaxioAdvancedBilling/Models/CouponResponse.cs` |

### ReadCoupon

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadCoupon(ReadCouponRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductFamilyId`, `CouponId`
- **Query params (wire ← C#)**: `currency_prices` ← `CurrencyPrices`
- **Returns**: `CouponResponse`
- **Result**: `Task<ApiResult<CouponResponse, RawError>> ReadCouponAsResult(ReadCouponRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ReadCouponRequest` | `src/MaxioAdvancedBilling/Requests/Coupons/ReadCouponRequest.cs` |
| `CouponResponse` | `src/MaxioAdvancedBilling/Models/CouponResponse.cs` |

### ReadCouponUsage

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadCouponUsage(ReadCouponUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductFamilyId`, `CouponId`
- **Returns**: `IReadOnlyList<CouponUsage>`
- **Result**: `Task<ApiResult<IReadOnlyList<CouponUsage>, RawError>> ReadCouponUsageAsResult(ReadCouponUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ReadCouponUsageRequest` | `src/MaxioAdvancedBilling/Requests/Coupons/ReadCouponUsageRequest.cs` |
| `CouponUsage` | `src/MaxioAdvancedBilling/Models/CouponUsage.cs` |

### UpdateCoupon

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateCoupon(UpdateCouponRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductFamilyId`, `CouponId`
- **Returns**: `CouponResponse`
- **Result**: `Task<ApiResult<CouponResponse, UpdateCouponError>> UpdateCouponAsResult(UpdateCouponRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCouponError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCouponRequest` | `src/MaxioAdvancedBilling/Requests/Coupons/UpdateCouponRequest.cs` |
| `CouponRequest` | `src/MaxioAdvancedBilling/Models/CouponRequest.cs` |
| `CouponResponse` | `src/MaxioAdvancedBilling/Models/CouponResponse.cs` |
| `UpdateCouponError` | `src/MaxioAdvancedBilling/Errors/UpdateCouponError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### UpdateCouponSubcodes

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateCouponSubcodes(UpdateCouponSubcodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CouponId`
- **Returns**: `CouponSubcodesResponse`
- **Result**: `Task<ApiResult<CouponSubcodesResponse, RawError>> UpdateCouponSubcodesAsResult(UpdateCouponSubcodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateCouponSubcodesRequest` | `src/MaxioAdvancedBilling/Requests/Coupons/UpdateCouponSubcodesRequest.cs` |
| `CouponSubcodes` | `src/MaxioAdvancedBilling/Models/CouponSubcodes.cs` |
| `CouponSubcodesResponse` | `src/MaxioAdvancedBilling/Models/CouponSubcodesResponse.cs` |

### ValidateCoupon

- **Auth**: `options.BasicAuth`
- **Signature**: `ValidateCoupon(ValidateCouponRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Code`
- **Query params (wire ← C#)**: `code` ← `Code`, `product_family_id` ← `ProductFamilyId`
- **Returns**: `CouponResponse`
- **Result**: `Task<ApiResult<CouponResponse, ValidateCouponError>> ValidateCouponAsResult(ValidateCouponRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ValidateCouponError>` — **Case A (typed)**
- **Error accessors**: `TryGetSingleStringErrorResponseModel([NotNullWhen(true)] out SingleStringErrorResponseModel? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ValidateCouponRequest` | `src/MaxioAdvancedBilling/Requests/Coupons/ValidateCouponRequest.cs` |
| `CouponResponse` | `src/MaxioAdvancedBilling/Models/CouponResponse.cs` |
| `ValidateCouponError` | `src/MaxioAdvancedBilling/Errors/ValidateCouponError.cs` |
| `SingleStringErrorResponseModel` | `src/MaxioAdvancedBilling/Models/SingleStringErrorResponseModel.cs` |

