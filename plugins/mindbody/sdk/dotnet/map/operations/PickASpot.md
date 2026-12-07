<!-- Generated file — do not edit; regenerated with the SDK. -->

# PickASpot — operations

Accessor: `client.PickASpot` · Source: `src/MindbodyPublicApi/Api/PickASpot.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateReservation

- **Auth**: `options.ApiKey`
- **Signature**: `CreateReservation(CreateReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PathInfo`
- **Returns**: `CreateReservationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateReservationRequest` | `src/MindbodyPublicApi/Requests/PickASpot/CreateReservationRequest.cs` |
| `CreateReservationResponse` | `src/MindbodyPublicApi/Models/CreateReservationResponse.cs` |

### DeleteReservation

- **Auth**: `options.ApiKey`
- **Signature**: `DeleteReservation(DeleteReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PathInfo`
- **Returns**: `HttpContentModel`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteReservationRequest` | `src/MindbodyPublicApi/Requests/PickASpot/DeleteReservationRequest.cs` |
| `HttpContentModel` | `src/MindbodyPublicApi/Models/HttpContentModel.cs` |

### GetClass

- **Auth**: `options.ApiKey`
- **Signature**: `GetClass(GetClassRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClassId`
- **Returns**: `GetPickASpotClassResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClassRequest` | `src/MindbodyPublicApi/Requests/PickASpot/GetClassRequest.cs` |
| `GetPickASpotClassResponse` | `src/MindbodyPublicApi/Models/GetPickASpotClassResponse.cs` |

### GetClassList

- **Auth**: `options.ApiKey`
- **Signature**: `GetClassList(GetClassListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetPickASpotClassResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClassListRequest` | `src/MindbodyPublicApi/Requests/PickASpot/GetClassListRequest.cs` |
| `GetPickASpotClassResponse` | `src/MindbodyPublicApi/Models/GetPickASpotClassResponse.cs` |

### GetReservation

- **Auth**: `options.ApiKey`
- **Signature**: `GetReservation(GetReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PathInfo`
- **Returns**: `GetReservationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetReservationRequest` | `src/MindbodyPublicApi/Requests/PickASpot/GetReservationRequest.cs` |
| `GetReservationResponse` | `src/MindbodyPublicApi/Models/GetReservationResponse.cs` |

### UpdateReservation

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateReservation(UpdateReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PathInfo`
- **Returns**: `UpdateReservationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateReservationRequest` | `src/MindbodyPublicApi/Requests/PickASpot/UpdateReservationRequest.cs` |
| `UpdateReservationResponse` | `src/MindbodyPublicApi/Models/UpdateReservationResponse.cs` |

