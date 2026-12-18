<!-- Generated file — do not edit; regenerated with the SDK. -->

# Offers — operations

Accessor: `client.Offers` · Source: `src/MaxioAdvancedBilling/Api/Offers.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ArchiveOffer

- **Auth**: `options.BasicAuth`
- **Signature**: `ArchiveOffer(ArchiveOfferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OfferId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> ArchiveOfferAsResult(ArchiveOfferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ArchiveOfferRequest` | `src/MaxioAdvancedBilling/Requests/Offers/ArchiveOfferRequest.cs` |

### CreateOffer

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateOffer(CreateOfferOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `OfferResponse`
- **Result**: `Task<ApiResult<OfferResponse, CreateOfferError>> CreateOfferAsResult(CreateOfferOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateOfferError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorArrayMapResponseModel([NotNullWhen(true)] out ErrorArrayMapResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOfferOperationRequest` | `src/MaxioAdvancedBilling/Requests/Offers/CreateOfferOperationRequest.cs` |
| `CreateOfferRequest` | `src/MaxioAdvancedBilling/Models/CreateOfferRequest.cs` |
| `OfferResponse` | `src/MaxioAdvancedBilling/Models/OfferResponse.cs` |
| `CreateOfferError` | `src/MaxioAdvancedBilling/Errors/CreateOfferError.cs` |
| `ErrorArrayMapResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorArrayMapResponseModel.cs` |

### ListOffers

- **Auth**: `options.BasicAuth`
- **Signature**: `ListOffers(ListOffersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `include_archived` ← `IncludeArchived`
- **Returns**: `ListOffersResponse`
- **Result**: `Task<ApiResult<ListOffersResponse, ListOffersError>> ListOffersAsResult(ListOffersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListOffersError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOffersRequest` | `src/MaxioAdvancedBilling/Requests/Offers/ListOffersRequest.cs` |
| `ListOffersResponse` | `src/MaxioAdvancedBilling/Models/ListOffersResponse.cs` |
| `ListOffersError` | `src/MaxioAdvancedBilling/Errors/ListOffersError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ReadOffer

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadOffer(ReadOfferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OfferId`
- **Returns**: `OfferResponse`
- **Result**: `Task<ApiResult<OfferResponse, RawError>> ReadOfferAsResult(ReadOfferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ReadOfferRequest` | `src/MaxioAdvancedBilling/Requests/Offers/ReadOfferRequest.cs` |
| `OfferResponse` | `src/MaxioAdvancedBilling/Models/OfferResponse.cs` |

### UnarchiveOffer

- **Auth**: `options.BasicAuth`
- **Signature**: `UnarchiveOffer(UnarchiveOfferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OfferId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> UnarchiveOfferAsResult(UnarchiveOfferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UnarchiveOfferRequest` | `src/MaxioAdvancedBilling/Requests/Offers/UnarchiveOfferRequest.cs` |

