<!-- Generated file — do not edit; regenerated with the SDK. -->

# StaffApi — operations

Accessor: `client.StaffApi` · Source: `src/MindbodyPublicApi/Api/StaffApi.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddStaff

- **Auth**: `options.ApiKey`
- **Signature**: `AddStaff(AddStaffOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AddStaffResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddStaffOperationRequest` | `src/MindbodyPublicApi/Requests/StaffApi/AddStaffOperationRequest.cs` |
| `AddStaffRequest` | `src/MindbodyPublicApi/Models/AddStaffRequest.cs` |
| `AddStaffResponse` | `src/MindbodyPublicApi/Models/AddStaffResponse.cs` |

### AddStaffAvailability

- **Auth**: `options.ApiKey`
- **Signature**: `AddStaffAvailability(AddStaffAvailabilityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddStaffAvailabilityOperationRequest` | `src/MindbodyPublicApi/Requests/StaffApi/AddStaffAvailabilityOperationRequest.cs` |
| `AddStaffAvailabilityRequest` | `src/MindbodyPublicApi/Models/AddStaffAvailabilityRequest.cs` |

### AssignStaffSessionType

- **Auth**: `options.ApiKey`
- **Signature**: `AssignStaffSessionType(AssignStaffSessionTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AssignStaffSessionTypeResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AssignStaffSessionTypeOperationRequest` | `src/MindbodyPublicApi/Requests/StaffApi/AssignStaffSessionTypeOperationRequest.cs` |
| `AssignStaffSessionTypeRequest` | `src/MindbodyPublicApi/Models/AssignStaffSessionTypeRequest.cs` |
| `AssignStaffSessionTypeResponse` | `src/MindbodyPublicApi/Models/AssignStaffSessionTypeResponse.cs` |

### GetSalesReps

- **Auth**: `options.ApiKey`
- **Signature**: `GetSalesReps(GetSalesRepsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.activeOnly` ← `RequestActiveOnly`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.salesRepNumbers` ← `RequestSalesRepNumbers`
- **Returns**: `GetSalesRepsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetSalesRepsOperationRequest` | `src/MindbodyPublicApi/Requests/StaffApi/GetSalesRepsOperationRequest.cs` |
| `GetSalesRepsResponse` | `src/MindbodyPublicApi/Models/GetSalesRepsResponse.cs` |

### GetStaff

- **Auth**: `options.ApiKey`
- **Signature**: `GetStaff(GetStaffOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.filters` ← `RequestFilters`, `request.includeInactive` ← `RequestIncludeInactive`, `request.limit` ← `RequestLimit`, `request.locationId` ← `RequestLocationId`, `request.offset` ← `RequestOffset`, `request.sessionTypeId` ← `RequestSessionTypeId`, `request.staffIds` ← `RequestStaffIds`, `request.startDateTime` ← `RequestStartDateTime`
- **Returns**: `GetStaffResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetStaffOperationRequest` | `src/MindbodyPublicApi/Requests/StaffApi/GetStaffOperationRequest.cs` |
| `GetStaffResponse` | `src/MindbodyPublicApi/Models/GetStaffResponse.cs` |

### GetStaffImageUrl

- **Auth**: `options.ApiKey`
- **Signature**: `GetStaffImageUrl(GetStaffImageUrlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.staffId` ← `RequestStaffId`
- **Returns**: `GetStaffImageUrlResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetStaffImageUrlOperationRequest` | `src/MindbodyPublicApi/Requests/StaffApi/GetStaffImageUrlOperationRequest.cs` |
| `GetStaffImageUrlResponse` | `src/MindbodyPublicApi/Models/GetStaffImageUrlResponse.cs` |

### GetStaffPermissions

- **Auth**: `options.ApiKey`
- **Signature**: `GetStaffPermissions(GetStaffPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestStaffId`
- **Query params (wire ← C#)**: `request.staffId` ← `RequestStaffId`
- **Returns**: `GetStaffPermissionsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetStaffPermissionsOperationRequest` | `src/MindbodyPublicApi/Requests/StaffApi/GetStaffPermissionsOperationRequest.cs` |
| `GetStaffPermissionsResponse` | `src/MindbodyPublicApi/Models/GetStaffPermissionsResponse.cs` |

### GetStaffSessionTypes

- **Auth**: `options.ApiKey`
- **Signature**: `GetStaffSessionTypes(GetStaffSessionTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestStaffId`
- **Query params (wire ← C#)**: `request.staffId` ← `RequestStaffId`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.onlineOnly` ← `RequestOnlineOnly`, `request.programIds` ← `RequestProgramIds`
- **Returns**: `GetStaffSessionTypesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetStaffSessionTypesOperationRequest` | `src/MindbodyPublicApi/Requests/StaffApi/GetStaffSessionTypesOperationRequest.cs` |
| `GetStaffSessionTypesResponse` | `src/MindbodyPublicApi/Models/GetStaffSessionTypesResponse.cs` |

### UpdateStaff

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateStaff(UpdateStaffOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `UpdateStaffResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateStaffOperationRequest` | `src/MindbodyPublicApi/Requests/StaffApi/UpdateStaffOperationRequest.cs` |
| `UpdateStaffRequest` | `src/MindbodyPublicApi/Models/UpdateStaffRequest.cs` |
| `UpdateStaffResponse` | `src/MindbodyPublicApi/Models/UpdateStaffResponse.cs` |

### UpdateStaffPermissions

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateStaffPermissions(UpdateStaffPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `UpdateStaffPermissionsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateStaffPermissionsOperationRequest` | `src/MindbodyPublicApi/Requests/StaffApi/UpdateStaffPermissionsOperationRequest.cs` |
| `UpdateStaffPermissionsRequest` | `src/MindbodyPublicApi/Models/UpdateStaffPermissionsRequest.cs` |
| `UpdateStaffPermissionsResponse` | `src/MindbodyPublicApi/Models/UpdateStaffPermissionsResponse.cs` |

