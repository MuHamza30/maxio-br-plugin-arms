<!-- Generated file — do not edit; regenerated with the SDK. -->

# AppointmentApi — operations

Accessor: `client.AppointmentApi` · Source: `src/MindbodyPublicApi/Api/AppointmentApi.cs` · 17 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddAppointment

- **Auth**: `options.ApiKey`
- **Signature**: `AddAppointment(AddAppointmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AddAppointmentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddAppointmentOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/AddAppointmentOperationRequest.cs` |
| `AddAppointmentRequest` | `src/MindbodyPublicApi/Models/AddAppointmentRequest.cs` |
| `AddAppointmentResponse` | `src/MindbodyPublicApi/Models/AddAppointmentResponse.cs` |

### AddAppointmentAddOn

- **Auth**: `options.ApiKey`
- **Signature**: `AddAppointmentAddOn(AddAppointmentAddOnOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AddAppointmentAddOnResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddAppointmentAddOnOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/AddAppointmentAddOnOperationRequest.cs` |
| `AddAppointmentAddOnRequest` | `src/MindbodyPublicApi/Models/AddAppointmentAddOnRequest.cs` |
| `AddAppointmentAddOnResponse` | `src/MindbodyPublicApi/Models/AddAppointmentAddOnResponse.cs` |

### AddAvailabilities

- **Auth**: `options.ApiKey`
- **Signature**: `AddAvailabilities(AddAvailabilitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AddAvailabilitiesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddAvailabilitiesOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/AddAvailabilitiesOperationRequest.cs` |
| `AddAvailabilitiesRequest` | `src/MindbodyPublicApi/Models/AddAvailabilitiesRequest.cs` |
| `AddAvailabilitiesResponse` | `src/MindbodyPublicApi/Models/AddAvailabilitiesResponse.cs` |

### AddMultipleAppointments

- **Auth**: `options.ApiKey`
- **Signature**: `AddMultipleAppointments(AddMultipleAppointmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AddMultipleAppointmentsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddMultipleAppointmentsOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/AddMultipleAppointmentsOperationRequest.cs` |
| `AddMultipleAppointmentsRequest` | `src/MindbodyPublicApi/Models/AddMultipleAppointmentsRequest.cs` |
| `AddMultipleAppointmentsResponse` | `src/MindbodyPublicApi/Models/AddMultipleAppointmentsResponse.cs` |

### DeleteAppointmentAddOn

- **Auth**: `options.ApiKey`
- **Signature**: `DeleteAppointmentAddOn(DeleteAppointmentAddOnRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `id` ← `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteAppointmentAddOnRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/DeleteAppointmentAddOnRequest.cs` |

### DeleteAvailability

- **Auth**: `options.ApiKey`
- **Signature**: `DeleteAvailability(DeleteAvailabilityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `deleteAvailabilityRequest.availabilityId` ← `DeleteAvailabilityRequestAvailabilityId`, `deleteAvailabilityRequest.test` ← `DeleteAvailabilityRequestTest`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteAvailabilityOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/DeleteAvailabilityOperationRequest.cs` |

### GetActiveSessionTimes

- **Auth**: `options.ApiKey`
- **Signature**: `GetActiveSessionTimes(GetActiveSessionTimesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.endTime` ← `RequestEndTime`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.scheduleType` ← `RequestScheduleType`, `request.sessionTypeIds` ← `RequestSessionTypeIds`, `request.startTime` ← `RequestStartTime`
- **Returns**: `GetActiveSessionTimesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetActiveSessionTimesOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/GetActiveSessionTimesOperationRequest.cs` |
| `RequestScheduleType` | `src/MindbodyPublicApi/Models/Enums/RequestScheduleType.cs` |
| `GetActiveSessionTimesResponse` | `src/MindbodyPublicApi/Models/GetActiveSessionTimesResponse.cs` |

### GetAddOns

- **Auth**: `options.ApiKey`
- **Signature**: `GetAddOns(GetAddOnsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.staffId` ← `RequestStaffId`
- **Returns**: `GetAddOnsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAddOnsOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/GetAddOnsOperationRequest.cs` |
| `GetAddOnsResponse` | `src/MindbodyPublicApi/Models/GetAddOnsResponse.cs` |

### GetAppointmentOptions

- **Auth**: `options.ApiKey`
- **Signature**: `GetAppointmentOptions(GetAppointmentOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetAppointmentOptionsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAppointmentOptionsRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/GetAppointmentOptionsRequest.cs` |
| `GetAppointmentOptionsResponse` | `src/MindbodyPublicApi/Models/GetAppointmentOptionsResponse.cs` |

### GetAvailableDates

- **Auth**: `options.ApiKey`
- **Signature**: `GetAvailableDates(GetAvailableDatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestSessionTypeId`
- **Query params (wire ← C#)**: `request.sessionTypeId` ← `RequestSessionTypeId`, `request.endDate` ← `RequestEndDate`, `request.locationId` ← `RequestLocationId`, `request.staffId` ← `RequestStaffId`, `request.startDate` ← `RequestStartDate`
- **Returns**: `GetAvailableDatesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAvailableDatesOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/GetAvailableDatesOperationRequest.cs` |
| `GetAvailableDatesResponse` | `src/MindbodyPublicApi/Models/GetAvailableDatesResponse.cs` |

### GetBookableItems

- **Auth**: `options.ApiKey`
- **Signature**: `GetBookableItems(GetBookableItemsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestSessionTypeIds`
- **Query params (wire ← C#)**: `request.sessionTypeIds` ← `RequestSessionTypeIds`, `request.appointmentId` ← `RequestAppointmentId`, `request.endDate` ← `RequestEndDate`, `request.ignoreDefaultSessionLength` ← `RequestIgnoreDefaultSessionLength`, `request.includeResourceAvailability` ← `RequestIncludeResourceAvailability`, `request.limit` ← `RequestLimit`, `request.locationIds` ← `RequestLocationIds`, `request.offset` ← `RequestOffset`, `request.staffIds` ← `RequestStaffIds`, `request.startDate` ← `RequestStartDate`
- **Returns**: `GetBookableItemsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetBookableItemsOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/GetBookableItemsOperationRequest.cs` |
| `GetBookableItemsResponse` | `src/MindbodyPublicApi/Models/GetBookableItemsResponse.cs` |

### GetScheduleItems

- **Auth**: `options.ApiKey`
- **Signature**: `GetScheduleItems(GetScheduleItemsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.endDate` ← `RequestEndDate`, `request.ignorePrepFinishTimes` ← `RequestIgnorePrepFinishTimes`, `request.limit` ← `RequestLimit`, `request.locationIds` ← `RequestLocationIds`, `request.offset` ← `RequestOffset`, `request.staffIds` ← `RequestStaffIds`, `request.startDate` ← `RequestStartDate`
- **Returns**: `GetScheduleItemsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetScheduleItemsOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/GetScheduleItemsOperationRequest.cs` |
| `GetScheduleItemsResponse` | `src/MindbodyPublicApi/Models/GetScheduleItemsResponse.cs` |

### GetStaffAppointments

- **Auth**: `options.ApiKey`
- **Signature**: `GetStaffAppointments(GetStaffAppointmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.appointmentIds` ← `RequestAppointmentIds`, `request.clientId` ← `RequestClientId`, `request.endDate` ← `RequestEndDate`, `request.limit` ← `RequestLimit`, `request.locationIds` ← `RequestLocationIds`, `request.offset` ← `RequestOffset`, `request.staffIds` ← `RequestStaffIds`, `request.startDate` ← `RequestStartDate`, `request.useSiteSettingsStaffName` ← `RequestUseSiteSettingsStaffName`
- **Returns**: `GetStaffAppointmentsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetStaffAppointmentsOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/GetStaffAppointmentsOperationRequest.cs` |
| `GetStaffAppointmentsResponse` | `src/MindbodyPublicApi/Models/GetStaffAppointmentsResponse.cs` |

### GetUnavailabilities

- **Auth**: `options.ApiKey`
- **Signature**: `GetUnavailabilities(GetUnavailabilitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.endDate` ← `RequestEndDate`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.staffIds` ← `RequestStaffIds`, `request.startDate` ← `RequestStartDate`
- **Returns**: `GetUnavailabilitiesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetUnavailabilitiesOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/GetUnavailabilitiesOperationRequest.cs` |
| `GetUnavailabilitiesResponse` | `src/MindbodyPublicApi/Models/GetUnavailabilitiesResponse.cs` |

### RemoveFromWaitlist

- **Auth**: `options.ApiKey`
- **Signature**: `RemoveFromWaitlist(RemoveFromWaitlistOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestWaitlistEntryIds`
- **Query params (wire ← C#)**: `request.waitlistEntryIds` ← `RequestWaitlistEntryIds`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RemoveFromWaitlistOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/RemoveFromWaitlistOperationRequest.cs` |

### UpdateAppointment

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateAppointment(UpdateAppointmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `UpdateAppointmentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateAppointmentOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/UpdateAppointmentOperationRequest.cs` |
| `UpdateAppointmentRequest` | `src/MindbodyPublicApi/Models/UpdateAppointmentRequest.cs` |
| `UpdateAppointmentResponse` | `src/MindbodyPublicApi/Models/UpdateAppointmentResponse.cs` |

### UpdateAvailability

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateAvailability(UpdateAvailabilityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `UpdateAvailabilityResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateAvailabilityOperationRequest` | `src/MindbodyPublicApi/Requests/AppointmentApi/UpdateAvailabilityOperationRequest.cs` |
| `UpdateAvailabilityRequest` | `src/MindbodyPublicApi/Models/UpdateAvailabilityRequest.cs` |
| `UpdateAvailabilityResponse` | `src/MindbodyPublicApi/Models/UpdateAvailabilityResponse.cs` |

