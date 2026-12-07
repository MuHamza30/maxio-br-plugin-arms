# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [MindbodyPublicApiClient](src/MindbodyPublicApi/MindbodyPublicApiClient.cs)

## AppointmentApi

> Source: [AppointmentApi](src/MindbodyPublicApi/Api/AppointmentApi.cs)

<details>
<summary><code>Task&lt;AddMultipleAppointmentsResponse&gt; AddMultipleAppointments(AddMultipleAppointmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This route has been deprecated and is no longer available for use. Please switch to the AddAppointment endpoint, which is the supported method for booking individual appointments

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppointmentApi.AddMultipleAppointments(new AddMultipleAppointmentsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddMultipleAppointmentsRequest(),
    });
    // TODO: Handle 'response' of type AddMultipleAppointmentsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddMultipleAppointmentsOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/AddMultipleAppointmentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddMultipleAppointmentsResponse](src/MindbodyPublicApi/Models/AddMultipleAppointmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddAppointmentResponse&gt; AddAppointment(AddAppointmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A user token is required for this endpoint. To book an appointment, you must use a location ID, staff ID, client ID, session type ID, and the StartDateTime of the appointment. You can get most of this information using GET BookableItems.

Note: Request deduplication is enabled for this endpoint. More information can be found in the [Request Deduplication Page](https://developers.mindbodyonline.com/ui/documentation/public-api#/net-standard-library/mindbody-public-api-v6-0/request-deduplication).
Use the `X-RequestDeduplication-Skip` header to bypass deduplication if necessary. This may be useful in scenarios where you want to ensure a new appointment is created regardless of previous identical requests.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppointmentApi.AddAppointment(new AddAppointmentOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddAppointmentRequest { ClientId = "some example string", LocationId = 1 },
    });
    // TODO: Handle 'response' of type AddAppointmentResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddAppointmentOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/AddAppointmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddAppointmentResponse](src/MindbodyPublicApi/Models/AddAppointmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddAppointmentAddOnResponse&gt; AddAppointmentAddOn(AddAppointmentAddOnOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint books an add-on on top of an existing, regular appointment. To book an add-on, you must use an existing appointment ID and session type ID. You can get a session type ID using `GET AppointmentAddOns`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppointmentApi.AddAppointmentAddOn(new AddAppointmentAddOnOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddAppointmentAddOnRequest(),
    });
    // TODO: Handle 'response' of type AddAppointmentAddOnResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddAppointmentAddOnOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/AddAppointmentAddOnOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddAppointmentAddOnResponse](src/MindbodyPublicApi/Models/AddAppointmentAddOnResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddAvailabilitiesResponse&gt; AddAvailabilities(AddAvailabilitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add availabilities and unavailabilities for a staff member.<br />
Note: You must have a staff user token with the required permissions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppointmentApi.AddAvailabilities(new AddAvailabilitiesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddAvailabilitiesRequest(),
    });
    // TODO: Handle 'response' of type AddAvailabilitiesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddAvailabilitiesOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/AddAvailabilitiesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddAvailabilitiesResponse](src/MindbodyPublicApi/Models/AddAvailabilitiesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAppointmentAddOn(DeleteAppointmentAddOnRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint can be used to early-cancel a booked appointment add-on.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AppointmentApi.DeleteAppointmentAddOn(new DeleteAppointmentAddOnRequest
    {
        Version = "6",
        Id = 1L,
        SiteId = "-99",
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAppointmentAddOnRequest](src/MindbodyPublicApi/Requests/AppointmentApi/DeleteAppointmentAddOnRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAvailability(DeleteAvailabilityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint deletes the availability or unavailability.
Note: You must have a staff user token with the required permissions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AppointmentApi.DeleteAvailability(new DeleteAvailabilityOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAvailabilityOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/DeleteAvailabilityOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetActiveSessionTimesResponse&gt; GetActiveSessionTimes(GetActiveSessionTimesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is not appointment availability but rather the active business hours for studios and which increments services can be booked at. See BookableItems for appointment availability.
`ActiveSessionTimes` is the distinct union of those increments. When `SessionTypeIds` is supplied, `SessionTypeActiveSessionTimes` lists the increments for each requested session type. Pagination applies to `ActiveSessionTimes` only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppointmentApi.GetActiveSessionTimes(new GetActiveSessionTimesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetActiveSessionTimesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetActiveSessionTimesOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/GetActiveSessionTimesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetActiveSessionTimesResponse](src/MindbodyPublicApi/Models/GetActiveSessionTimesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAddOnsResponse&gt; GetAddOns(GetAddOnsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get active appointment add-ons.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppointmentApi.GetAddOns(new GetAddOnsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetAddOnsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAddOnsOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/GetAddOnsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAddOnsResponse](src/MindbodyPublicApi/Models/GetAddOnsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAppointmentOptionsResponse&gt; GetAppointmentOptions(GetAppointmentOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint has no query parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppointmentApi.GetAppointmentOptions(new GetAppointmentOptionsRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetAppointmentOptionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAppointmentOptionsRequest](src/MindbodyPublicApi/Requests/AppointmentApi/GetAppointmentOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAppointmentOptionsResponse](src/MindbodyPublicApi/Models/GetAppointmentOptionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAvailableDatesResponse&gt; GetAvailableDates(GetAvailableDatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of dates to narrow down staff availability when booking. Dates are those which staff are scheduled to work and do not guarantee booking availabilities. After this call is made, use GET BookableItems to retrieve availabilities for specific dates before booking.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppointmentApi.GetAvailableDates(new GetAvailableDatesOperationRequest
    {
        Version = "6",
        RequestSessionTypeId = 1,
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetAvailableDatesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAvailableDatesOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/GetAvailableDatesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAvailableDatesResponse](src/MindbodyPublicApi/Models/GetAvailableDatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBookableItemsResponse&gt; GetBookableItems(GetBookableItemsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of availabilities with the information needed to book appointments. Availabilities include information such as the location and its amenities, staff members, programs, and session types. Recommended to use with GET AvailableDates to see what dates the staff is scheduled to work and narrow down the dates searched. Recommended to use with GET ActiveSessionTimes to see which increments each business allows for booking appointments.
Notes: 
- With a wider range of dates, this call may take longer to return results. 
- With a higher number of request.sessionTypeIds, this call may take longer to return results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppointmentApi.GetBookableItems(new GetBookableItemsOperationRequest
    {
        Version = "6",
        RequestSessionTypeIds = [1],
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetBookableItemsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBookableItemsOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/GetBookableItemsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBookableItemsResponse](src/MindbodyPublicApi/Models/GetBookableItemsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetScheduleItemsResponse&gt; GetScheduleItems(GetScheduleItemsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of schedule items, including appointments, availabilities, and unavailabilities. Unavailabilities are the times at which appointments cannot be booked, for example, on holidays or after hours when the business is closed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppointmentApi.GetScheduleItems(new GetScheduleItemsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetScheduleItemsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetScheduleItemsOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/GetScheduleItemsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetScheduleItemsResponse](src/MindbodyPublicApi/Models/GetScheduleItemsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStaffAppointmentsResponse&gt; GetStaffAppointments(GetStaffAppointmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of appointments by staff member.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppointmentApi.GetStaffAppointments(new GetStaffAppointmentsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetStaffAppointmentsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStaffAppointmentsOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/GetStaffAppointmentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStaffAppointmentsResponse](src/MindbodyPublicApi/Models/GetStaffAppointmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetUnavailabilitiesResponse&gt; GetUnavailabilities(GetUnavailabilitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of unavailabilities. Unavailabilities are the times at which appointments cannot be booked, for example, on holidays or after hours when the business is closed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppointmentApi.GetUnavailabilities(new GetUnavailabilitiesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetUnavailabilitiesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUnavailabilitiesOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/GetUnavailabilitiesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetUnavailabilitiesResponse](src/MindbodyPublicApi/Models/GetUnavailabilitiesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveFromWaitlist(RemoveFromWaitlistOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove an appointment from waitlist

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AppointmentApi.RemoveFromWaitlist(new RemoveFromWaitlistOperationRequest
    {
        Version = "6",
        RequestWaitlistEntryIds = [1],
        SiteId = "-99",
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveFromWaitlistOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/RemoveFromWaitlistOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAppointmentResponse&gt; UpdateAppointment(UpdateAppointmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To update the information for a specific appointment, you must have a staff user token with the proper permissions. Note that you can only update the appointment’s `StartDateTime`, `EndDateTime`, `StaffId`, `Notes`, and `SessionTypeId`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppointmentApi.UpdateAppointment(new UpdateAppointmentOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateAppointmentRequest { AppointmentId = 1L },
    });
    // TODO: Handle 'response' of type UpdateAppointmentResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAppointmentOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/UpdateAppointmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAppointmentResponse](src/MindbodyPublicApi/Models/UpdateAppointmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAvailabilityResponse&gt; UpdateAvailability(UpdateAvailabilityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To update the information for a specific availability or unavailability of the staff.<br />
Note: You must have a staff user token with the required permissions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppointmentApi.UpdateAvailability(new UpdateAvailabilityOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateAvailabilityRequest(),
    });
    // TODO: Handle 'response' of type UpdateAvailabilityResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAvailabilityOperationRequest](src/MindbodyPublicApi/Requests/AppointmentApi/UpdateAvailabilityOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAvailabilityResponse](src/MindbodyPublicApi/Models/UpdateAvailabilityResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ClassApi

> Source: [ClassApi](src/MindbodyPublicApi/Api/ClassApi.cs)

<details>
<summary><code>Task&lt;WrittenClassSchedulesInfo&gt; AddClassSchedule(AddClassScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint adds a class schedule. For a single day schedule, the EndDate parameter can be omitted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.AddClassSchedule(new AddClassScheduleRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddClassEnrollmentScheduleRequest(),
    });
    // TODO: Handle 'response' of type WrittenClassSchedulesInfo
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddClassScheduleRequest](src/MindbodyPublicApi/Requests/ClassApi/AddClassScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WrittenClassSchedulesInfo](src/MindbodyPublicApi/Models/WrittenClassSchedulesInfo.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddClientToClassResponse&gt; AddClientToClass(AddClientToClassOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint adds a client to a class or to a class waiting list. To prevent overbooking a class or booking outside the schedule windows set forth by the business, it is necessary to first check the capacity level of the class (‘MaxCapacity’ and 'TotalBooked’) and the 'IsAvailable’ parameter by running the GetClasses REQUEST. It is helpful to use this endpoint in the following situations:
* Use after calling `GET Clients` and `GET Classes` so that you are sure which client to book in which class.
* If adding a client to a class from a waiting list, use this call after you call `GET WaitlistEntries` and determine the ID of the waiting list from which you are moving the client.
* If adding a client to a class and using a pricing option that the client has already purchased, use this call after you call `GET ClientServices` to determine the ID of the pricing option that the client wants to use.

If you add a client to a class and the client purchases a new pricing option, use `GET Services`, `GET Classes`, and then `POST CheckoutShoppingCart` in place of this call.

This endpoint also supports cross-regional class bookings. If you want to perform a cross-regional class booking, set `CrossRegionalBooking` to `true`. This endpoint does not support adding a user to a waiting list using a cross-regional client pricing option(service). Cross-regional booking workflows do not support client service scheduling restrictions.

When performing a cross-regional class booking, this endpoint loops through the first ten sites that the client is associated with, looks for client pricing options at each of those sites, and then uses the oldest client pricing option found.It is important to note that this endpoint only loops through a maximum of ten associated client sites. If a `ClientID` is associated with more than ten sites in an organization, this endpoint only loops through the first ten.If you know that a client has a client service at another site, you can specify that site using the `CrossRegionalBookingClientServiceSiteId` query parameter.

If you perform a cross-regional booking, two additional fields are included in the `SessionType` object of the response:
* `SiteID`, which specifies where the client service is coming from
* `CrossRegionalBookingPerformed`, a Boolean field that is set to `true`

As a prerequisite to using this endpoint, your `SourceName` must have been granted access to the organization to which the site belongs.
            
Note: Request deduplication is enabled for this endpoint. More information can be found in the [Request Deduplication Page](https://developers.mindbodyonline.com/ui/documentation/public-api#/net-standard-library/mindbody-public-api-v6-0/request-deduplication).
Use the `X-RequestDeduplication-Skip` header to bypass deduplication if necessary. This may be useful in scenarios where you want to ensure a new appointment is created regardless of previous identical requests.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.AddClientToClass(new AddClientToClassOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddClientToClassRequest { ClientId = "some example string", ClassId = 1 },
    });
    // TODO: Handle 'response' of type AddClientToClassResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddClientToClassOperationRequest](src/MindbodyPublicApi/Requests/ClassApi/AddClientToClassOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddClientToClassResponse](src/MindbodyPublicApi/Models/AddClientToClassResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CancelSingleClassResponse&gt; CancelSingleClass(CancelSingleClassOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint will cancel a single class from studio.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.CancelSingleClass(new CancelSingleClassOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new CancelSingleClassRequest(),
    });
    // TODO: Handle 'response' of type CancelSingleClassResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelSingleClassOperationRequest](src/MindbodyPublicApi/Requests/ClassApi/CancelSingleClassOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelSingleClassResponse](src/MindbodyPublicApi/Models/CancelSingleClassResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClassDescriptionsResponse&gt; GetClassDescriptions(GetClassDescriptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

To find class descriptions associated with **scheduled classes**, pass `StaffId`, `StartClassDateTime`, `EndClassDateTime`, or `LocationId` in the request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.GetClassDescriptions(new GetClassDescriptionsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClassDescriptionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClassDescriptionsOperationRequest](src/MindbodyPublicApi/Requests/ClassApi/GetClassDescriptionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClassDescriptionsResponse](src/MindbodyPublicApi/Models/GetClassDescriptionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClassSchedulesResponse&gt; GetClassSchedules(GetClassSchedulesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get class schedules.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.GetClassSchedules(new GetClassSchedulesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClassSchedulesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClassSchedulesOperationRequest](src/MindbodyPublicApi/Requests/ClassApi/GetClassSchedulesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClassSchedulesResponse](src/MindbodyPublicApi/Models/GetClassSchedulesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClassVisitsResponse&gt; GetClassVisits(GetClassVisitsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of visits that contain information for a specified class. On success, this request returns the class object in the response with a list of visits.
If an invalid date is provided through the attribute LastModifiedDate the attribute will default to null

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.GetClassVisits(new GetClassVisitsOperationRequest
    {
        Version = "6",
        RequestClassId = 1L,
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClassVisitsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClassVisitsOperationRequest](src/MindbodyPublicApi/Requests/ClassApi/GetClassVisitsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClassVisitsResponse](src/MindbodyPublicApi/Models/GetClassVisitsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClassesResponse&gt; GetClasses(GetClassesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get scheduled classes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.GetClasses(new GetClassesOperationRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type GetClassesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClassesOperationRequest](src/MindbodyPublicApi/Requests/ClassApi/GetClassesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClassesResponse](src/MindbodyPublicApi/Models/GetClassesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCoursesReponse&gt; GetCourses(GetCoursesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint will provide all the data related to courses depending on the access level.<br />
Note: The Authorization is an optional header.If Authorization header is not passed, the response will be masked else full response will be provided.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.GetCourses(new GetCoursesOperationRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type GetCoursesReponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCoursesOperationRequest](src/MindbodyPublicApi/Requests/ClassApi/GetCoursesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCoursesReponse](src/MindbodyPublicApi/Models/GetCoursesReponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSemestersResponse&gt; GetSemesters(GetSemestersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint retrieves the business class semesters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.GetSemesters(new GetSemestersOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetSemestersResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSemestersOperationRequest](src/MindbodyPublicApi/Requests/ClassApi/GetSemestersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSemestersResponse](src/MindbodyPublicApi/Models/GetSemestersResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWaitlistEntriesResponse&gt; GetWaitlistEntries(GetWaitlistEntriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of waiting list entries for a specified class schedule or class. The request requires staff credentials and either a class schedule ID or class ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.GetWaitlistEntries(new GetWaitlistEntriesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetWaitlistEntriesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWaitlistEntriesOperationRequest](src/MindbodyPublicApi/Requests/ClassApi/GetWaitlistEntriesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWaitlistEntriesResponse](src/MindbodyPublicApi/Models/GetWaitlistEntriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveClientFromClassResponse&gt; RemoveClientFromClass(RemoveClientFromClassOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove a client from a class.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.RemoveClientFromClass(new RemoveClientFromClassOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new RemoveClientFromClassRequest { ClassId = 1 },
    });
    // TODO: Handle 'response' of type RemoveClientFromClassResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveClientFromClassOperationRequest](src/MindbodyPublicApi/Requests/ClassApi/RemoveClientFromClassOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveClientFromClassResponse](src/MindbodyPublicApi/Models/RemoveClientFromClassResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveClientsFromClassesResponse&gt; RemoveClientsFromClasses(RemoveClientsFromClassesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint can be utilized for removing multiple clients from multiple classes in one request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.RemoveClientsFromClasses(new RemoveClientsFromClassesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new RemoveClientsFromClassesRequest(),
    });
    // TODO: Handle 'response' of type RemoveClientsFromClassesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveClientsFromClassesOperationRequest](src/MindbodyPublicApi/Requests/ClassApi/RemoveClientsFromClassesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveClientsFromClassesResponse](src/MindbodyPublicApi/Models/RemoveClientsFromClassesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveFromWaitlist2(RemoveFromWaitlist2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint does not return a response. If a call to this endpoint results in a 200 OK HTTP status code, then the call was successful.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.RemoveFromWaitlist2(new RemoveFromWaitlist2Request
    {
        Version = "6",
        RequestWaitlistEntryIds = [1],
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveFromWaitlist2Request](src/MindbodyPublicApi/Requests/ClassApi/RemoveFromWaitlist2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubstituteClassTeacherResponse&gt; SubstituteClassTeacher(SubstituteClassTeacherOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Substitute a class teacher.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.SubstituteClassTeacher(new SubstituteClassTeacherOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new SubstituteClassTeacherRequest { ClassId = 1, StaffId = 1L },
    });
    // TODO: Handle 'response' of type SubstituteClassTeacherResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubstituteClassTeacherOperationRequest](src/MindbodyPublicApi/Requests/ClassApi/SubstituteClassTeacherOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubstituteClassTeacherResponse](src/MindbodyPublicApi/Models/SubstituteClassTeacherResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateClass(UpdateClassOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint updates one or more editable properties of a class identified by the provided ClassId.
Supported properties include class-level attributes such as the theme name and other configurable values
supplied in the request payload.

It is recommended to use this endpoint in the following scenarios:
* When an existing class needs to be updated without creating a new class.
* When modifying class metadata that affects how the class is displayed or categorized.

The request must include a valid ClassId. If the ClassId is missing or less than or equal to zero,
the request is rejected with a validation error.

The request body is mapped into an internal update model and processed by the class engine. Only the properties
provided in the request are updated. All other class attributes remain unchanged, subject to business rules
and validation constraints.

A successful request returns HTTP 202 Accepted, indicating that the update request has been accepted
for processing. No response body is returned.

As a prerequisite to calling this endpoint, the caller’s SourceName must be authorized to update class
data for the site associated with the specified class.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ClassApi.UpdateClass(new UpdateClassOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateClassRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClassOperationRequest](src/MindbodyPublicApi/Requests/ClassApi/UpdateClassOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WrittenClassSchedulesInfo&gt; UpdateClassSchedule(UpdateClassScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint updates a class schedule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClassApi.UpdateClassSchedule(new UpdateClassScheduleRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateClassEnrollmentScheduleRequest(),
    });
    // TODO: Handle 'response' of type WrittenClassSchedulesInfo
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClassScheduleRequest](src/MindbodyPublicApi/Requests/ClassApi/UpdateClassScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WrittenClassSchedulesInfo](src/MindbodyPublicApi/Models/WrittenClassSchedulesInfo.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateClassScheduleNotes(UpdateClassScheduleNotesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint updates the notes of class instances based on the schedule's schedule ID.
Note: Every coming class instance for the given ScheduleID will have the notes updated the same way.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ClassApi.UpdateClassScheduleNotes(new UpdateClassScheduleNotesOperationRequest
    {
        Version = "6",
        ClassScheduleId = 1,
        SiteId = "-99",
        Body = new UpdateClassScheduleNotesRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClassScheduleNotesOperationRequest](src/MindbodyPublicApi/Requests/ClassApi/UpdateClassScheduleNotesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ClientApi

> Source: [ClientApi](src/MindbodyPublicApi/Api/ClientApi.cs)

<details>
<summary><code>Task&lt;AcceptLiabilityWaiverResponse&gt; AcceptLiabilityWaiver(AcceptLiabilityWaiverOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Records that the client accepted the business's current liability waiver, the same release that `UpdateClient` makes with `LiabilityRelease` set to `true`.
This endpoint requires staff user credentials.

* The agreement date is set by the server to the current business time. `ReleasedBy` is `0` for owner and admin credentials and the staff ID for staff credentials.
* Only the client at the current business is released, the request is never propagated cross-regionally. The client's other profile fields, including `Active`, are not changed.
* When the client already accepted the current waiver text (`LiabilityRelease` is `true` and the agreement date is not older than the waiver's last modification), nothing is changed and the current release is returned. The request is safe to retry.
* A client who never accepted, whose acceptance expired, or who accepted an older text is released again.

Errors:
* `400 WaiverDisabled`: the business does not require a liability waiver or the waiver has no text.
* `400 MissingRequiredFields`: `ClientId` is missing.
* `404 ClientNotFound`: no client with this ID at the business.
* `409 WaiverVersionOutdated`: the waiver changed after `WaiverVersionDateTime`. `Error.ModifiedDateTime` carries the current waiver's modification date in UTC. Get the current waiver with `GET site/liabilitywaiver` and ask the client to accept it again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.AcceptLiabilityWaiver(new AcceptLiabilityWaiverOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AcceptLiabilityWaiverRequest { ClientId = "some example string" },
    });
    // TODO: Handle 'response' of type AcceptLiabilityWaiverResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptLiabilityWaiverOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/AcceptLiabilityWaiverOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AcceptLiabilityWaiverResponse](src/MindbodyPublicApi/Models/AcceptLiabilityWaiverResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddArrivalResponse&gt; AddArrival(AddArrivalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Marks a client as arrived for a specified location. A staff user token must be included with staff assigned the LaunchSignInScreen permission.
            
When used on a site that is part of a region, the following additional logic will apply:
            
* When a client exists within the region but not at the studio where the arrival is being logged, a local client record will be automatically created.
* If the local client does not have an applicable local membership or pricing option, a membership or pricing option will be automatically used if it exists elsewhere within the region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.AddArrival(new AddArrivalOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddArrivalRequest { ClientId = "some example string", LocationId = 1 },
    });
    // TODO: Handle 'response' of type AddArrivalResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddArrivalOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/AddArrivalOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddArrivalResponse](src/MindbodyPublicApi/Models/AddArrivalResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddClientResponse&gt; AddClient(AddClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starting the week of May 11th, 2020 all versions of the Public API will no longer allow duplicate clients to be created. This applies to both adding a client and updating a client record. A duplicate client is created when two profiles have the same first name, last name and email.<br />
Creates a new client record at the specified business. Passing a User Token as Authorization will create a client and respect Business Mode required fields. Omitting the token will create a client and respect Consumer Mode required fields. To make sure you are collecting all required pieces of information, first run GetRequired ClientFields.<br />
If you have purchased an Ultimate tier then this endpoint will automatically start showing new opportunity on Sales Pipeline.
<br />
The response status can be "Success" or "PartialSuccess". When "PartialSuccess" is returned, only retry the failed non-critical operations, not the client creation itself.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.AddClient(new AddClientOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddClientRequest { FirstName = "some example string", LastName = "some example string" },
    });
    // TODO: Handle 'response' of type AddClientResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddClientOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/AddClientOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddClientResponse](src/MindbodyPublicApi/Models/AddClientResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddClientDirectDebitInfoResponse&gt; AddClientDirectDebitInfo(AddClientDirectDebitInfoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint adds direct debit info to a client’s account. This endpoint requires staff user credentials.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.AddClientDirectDebitInfo(new AddClientDirectDebitInfoOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddClientDirectDebitInfoRequest(),
    });
    // TODO: Handle 'response' of type AddClientDirectDebitInfoResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddClientDirectDebitInfoOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/AddClientDirectDebitInfoOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddClientDirectDebitInfoResponse](src/MindbodyPublicApi/Models/AddClientDirectDebitInfoResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactLog&gt; AddContactLog(AddContactLogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add a contact log to a client's account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.AddContactLog(new AddContactLogOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddContactLogRequest { ClientId = "some example string", ContactMethod = "some example string" },
    });
    // TODO: Handle 'response' of type ContactLog
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddContactLogOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/AddContactLogOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactLog](src/MindbodyPublicApi/Models/ContactLog.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FormulaNoteResponse&gt; AddFormulaNote(AddFormulaNoteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint adds a formula note for a specified client or specified client appointment. A staff user token must be included with staff assigned permission to view client profile or have both ViewAppointmentDetails and ModifyAppointment permissions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.AddFormulaNote(new AddFormulaNoteOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddFormulaNoteRequest { ClientId = "some example string", Note = "some example string" },
    });
    // TODO: Handle 'response' of type FormulaNoteResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddFormulaNoteOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/AddFormulaNoteOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FormulaNoteResponse](src/MindbodyPublicApi/Models/FormulaNoteResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteClientFormulaNote(DeleteClientFormulaNoteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint deletes an existing formula note. A staff user token must be included with staff assigned permission to view client profile or have both ViewAppointmentDetails and ModifyAppointment permissions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ClientApi.DeleteClientFormulaNote(new DeleteClientFormulaNoteOperationRequest
    {
        Version = "6",
        RequestClientId = "some example string",
        RequestFormulaNoteId = 1L,
        SiteId = "-99",
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteClientFormulaNoteOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/DeleteClientFormulaNoteOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteContactLog(DeleteContactLogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint deletes contactlog of client. This endpoint requires staff user credentials.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.DeleteContactLog(new DeleteContactLogOperationRequest
    {
        Version = "6",
        RequestClientId = "some example string",
        RequestContactLogId = 1L,
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteContactLogOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/DeleteContactLogOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDirectDebitInfo(DeleteDirectDebitInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint deletes direct debit info from a client’s account. This endpoint requires staff user credentials.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.DeleteDirectDebitInfo(new DeleteDirectDebitInfoRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDirectDebitInfoRequest](src/MindbodyPublicApi/Requests/ClientApi/DeleteDirectDebitInfoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetActiveClientMembershipsResponse&gt; GetActiveClientMemberships(GetActiveClientMembershipsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Please note that client memberships with location restrictions can only be used to pay for scheduled services at the site to which they belong. Memberships with location restrictions can not be used to pay for scheduled services at other sites within an organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetActiveClientMemberships(new GetActiveClientMembershipsOperationRequest
    {
        Version = "6",
        RequestClientId = "some example string",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetActiveClientMembershipsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetActiveClientMembershipsOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetActiveClientMembershipsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetActiveClientMembershipsResponse](src/MindbodyPublicApi/Models/GetActiveClientMembershipsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetActiveClientsMembershipsResponse&gt; GetActiveClientsMemberships(GetActiveClientsMembershipsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The endpoint returns a list of memberships for multiple clients we pass in query parameter. Please note that clients memberships with location restrictions can only be used to pay for scheduled services at the site to which they belong. Memberships with location restrictions can not be used to pay for scheduled services at other sites within an organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetActiveClientsMemberships(new GetActiveClientsMembershipsOperationRequest
    {
        Version = "6",
        RequestClientIds = ["some example string"],
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetActiveClientsMembershipsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetActiveClientsMembershipsOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetActiveClientsMembershipsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetActiveClientsMembershipsResponse](src/MindbodyPublicApi/Models/GetActiveClientsMembershipsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClientAccountBalancesResponse&gt; GetClientAccountBalances(GetClientAccountBalancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get account balance information for one or more client(s).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetClientAccountBalances(new GetClientAccountBalancesOperationRequest
    {
        Version = "6",
        RequestClientIds = ["some example string"],
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClientAccountBalancesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientAccountBalancesOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetClientAccountBalancesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClientAccountBalancesResponse](src/MindbodyPublicApi/Models/GetClientAccountBalancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClientCompleteInfoResponse&gt; GetClientCompleteInfo(GetClientCompleteInfoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint returns complete client information along with list of purchased services, contract details, membership details and arrival programs for a specific client.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetClientCompleteInfo(new GetClientCompleteInfoOperationRequest
    {
        Version = "6",
        RequestClientId = "some example string",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClientCompleteInfoResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientCompleteInfoOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetClientCompleteInfoOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClientCompleteInfoResponse](src/MindbodyPublicApi/Models/GetClientCompleteInfoResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClientContractsResponse&gt; GetClientContracts(GetClientContractsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get contracts that a client has purchased.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetClientContracts(new GetClientContractsOperationRequest
    {
        Version = "6",
        RequestClientId = "some example string",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClientContractsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientContractsOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetClientContractsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClientContractsResponse](src/MindbodyPublicApi/Models/GetClientContractsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClientDuplicatesResponse&gt; GetClientDuplicates(GetClientDuplicatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint gets client records that would be considered duplicates based on case-insensitive matching of the client's first name, last name, and email. For there to be results, all three parameters must match a client record. This endpoint requires staff user credentials.
            
An empty `ClientDuplicates` object in the response from this endpoint indicates that there were no client records found that match the first name, last name, and email fields passed in.
            
If one client record is returned, it is not a duplicate itself, but no other client record can be created or updated that would match this client's first name, last name, and email combination.
            
If more than one client record is returned, these clients are duplicates of each other.We recommend discussing with the business how they would like to resolve duplicate records in the event the response contains more than one client record.Businesses can use the Merge Duplicate Clients tool in the Core Business Mode software to resolve the duplicate client records.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetClientDuplicates(new GetClientDuplicatesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClientDuplicatesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientDuplicatesOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetClientDuplicatesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClientDuplicatesResponse](src/MindbodyPublicApi/Models/GetClientDuplicatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClientFormulaNotesResponse&gt; GetClientFormulaNotes(GetClientFormulaNotesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

***QueryParams***: Enables to retrieve cross regional formula notes for a client, or for a specific appointment. The two parameters are optional, however at least one must be provided. This endpoint supports pagination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetClientFormulaNotes(new GetClientFormulaNotesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClientFormulaNotesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientFormulaNotesOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetClientFormulaNotesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClientFormulaNotesResponse](src/MindbodyPublicApi/Models/GetClientFormulaNotesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClientIndexesResponse&gt; GetClientIndexes(GetClientIndexesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Client indexes are used to analyze client demographics. A business owner can set up different categories with sets of values which they can assign to each client. Client indexes are used in client searches, for tagging clients so that the owner can send mass emails to similar groups, and for many reports.

For more information, see Client Indexes and [Client Index Values (video tutorial)](https://support.mindbodyonline.com/s/article/203261653-Client-indexes-and-client-index-values-video-tutorial?language=en_USclient).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetClientIndexes(new GetClientIndexesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClientIndexesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientIndexesOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetClientIndexesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClientIndexesResponse](src/MindbodyPublicApi/Models/GetClientIndexesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClientPurchasesResponse&gt; GetClientPurchases(GetClientPurchasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of purchases made by a specific client.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetClientPurchases(new GetClientPurchasesOperationRequest
    {
        Version = "6",
        RequestClientId = "some example string",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClientPurchasesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientPurchasesOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetClientPurchasesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClientPurchasesResponse](src/MindbodyPublicApi/Models/GetClientPurchasesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClientReferralTypesResponse&gt; GetClientReferralTypes(GetClientReferralTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of referral types. Referral types are options that new clients can choose to identify how they learned about the business. Referral types are typically used for the sign-up process.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetClientReferralTypes(new GetClientReferralTypesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClientReferralTypesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientReferralTypesOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetClientReferralTypesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClientReferralTypesResponse](src/MindbodyPublicApi/Models/GetClientReferralTypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClientRewardsResponse&gt; GetClientRewards(GetClientRewardsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the client rewards.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetClientRewards(new GetClientRewardsOperationRequest
    {
        Version = "6",
        RequestClientId = "some example string",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClientRewardsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientRewardsOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetClientRewardsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClientRewardsResponse](src/MindbodyPublicApi/Models/GetClientRewardsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClientScheduleResponse&gt; GetClientSchedule(GetClientScheduleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint can be utilized to retrieve scheduled visits which is associated with the requested client.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetClientSchedule(new GetClientScheduleOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClientScheduleResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientScheduleOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetClientScheduleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClientScheduleResponse](src/MindbodyPublicApi/Models/GetClientScheduleResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClientServicesResponse&gt; GetClientServices(GetClientServicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get pricing options that a client has purchased.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetClientServices(new GetClientServicesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClientServicesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientServicesOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetClientServicesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClientServicesResponse](src/MindbodyPublicApi/Models/GetClientServicesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClientVisitsResponse&gt; GetClientVisits(GetClientVisitsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the Client Visits for a specific client.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetClientVisits(new GetClientVisitsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetClientVisitsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientVisitsOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetClientVisitsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClientVisitsResponse](src/MindbodyPublicApi/Models/GetClientVisitsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClientsResponse&gt; GetClients(GetClientsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint requires staff user credentials. This endpoint supports pagination. See Pagination for a description of the Pagination information.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetClients(new GetClientsOperationRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type GetClientsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientsOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetClientsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClientsResponse](src/MindbodyPublicApi/Models/GetClientsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetContactLogTypesResponse&gt; GetContactLogTypes(GetContactLogTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint contains a variety of filters that can return not just all contact logs, but also system-generated contact logs, contact logs assigned to specific staff members, and contact logs of specific types or subtypes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetContactLogTypes(new GetContactLogTypesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetContactLogTypesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactLogTypesOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetContactLogTypesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetContactLogTypesResponse](src/MindbodyPublicApi/Models/GetContactLogTypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetContactLogsResponse&gt; GetContactLogs(GetContactLogsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint contains a variety of filters that can return not just all contact logs, but also system-generated contact logs, contact logs assigned to specific staff members, and contact logs of specific types or subtypes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetContactLogs(new GetContactLogsOperationRequest
    {
        Version = "6",
        RequestClientId = "some example string",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetContactLogsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactLogsOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetContactLogsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetContactLogsResponse](src/MindbodyPublicApi/Models/GetContactLogsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCrossRegionalClientAssociationsResponse&gt; GetCrossRegionalClientAssociations(GetCrossRegionalClientAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of sites that a particular client ID (also referred to as an RSSID) or a client email address is associated with in a cross-regional organization. Either the `ClientID` or `Email` parameter is required. If both are provided, the `ClientID` is used.

Use this endpoint to retrieve information for other Public API endpoints, about the same client at multiple sites within an organization. To use this endpoint, your developer account must have been granted permission to the site's entire organization.

Note that this endpoint does not work on the Developer Sandbox site, as it is not set up for cross-regional use cases.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetCrossRegionalClientAssociations(
        new GetCrossRegionalClientAssociationsOperationRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type GetCrossRegionalClientAssociationsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCrossRegionalClientAssociationsOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetCrossRegionalClientAssociationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCrossRegionalClientAssociationsResponse](src/MindbodyPublicApi/Models/GetCrossRegionalClientAssociationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCustomClientFieldsResponse&gt; GetCustomClientFields(GetCustomClientFieldsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a site's configured custom client fields.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetCustomClientFields(new GetCustomClientFieldsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetCustomClientFieldsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCustomClientFieldsOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/GetCustomClientFieldsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCustomClientFieldsResponse](src/MindbodyPublicApi/Models/GetCustomClientFieldsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DirectDebitInfo&gt; GetDirectDebitInfo(GetDirectDebitInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint returns direct debit info stored on a client's account. This endpoint requires staff user credentials.
            
A null response from this endpoint indicates that the client has no usable direct debit information on their account.Use the POST AddClientDirectDebitInfo endpoint to add direct debit information to a client’s account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetDirectDebitInfo(new GetDirectDebitInfoRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type DirectDebitInfo
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDirectDebitInfoRequest](src/MindbodyPublicApi/Requests/ClientApi/GetDirectDebitInfoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DirectDebitInfo](src/MindbodyPublicApi/Models/DirectDebitInfo.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRequiredClientFieldsResponse&gt; GetRequiredClientFields(GetRequiredClientFieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the list of fields that a new client has to fill out in business mode, specifically for the sign-up process. `AddClient` and `UpdateClient` validate against these fields.

This endpoint has no query parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.GetRequiredClientFields(new GetRequiredClientFieldsRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetRequiredClientFieldsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRequiredClientFieldsRequest](src/MindbodyPublicApi/Requests/ClientApi/GetRequiredClientFieldsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRequiredClientFieldsResponse](src/MindbodyPublicApi/Models/GetRequiredClientFieldsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; MergeClient(MergeClientRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint helps to merge clients.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.MergeClient(new MergeClientRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new MergeClientsRequest(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MergeClientRequest](src/MindbodyPublicApi/Requests/ClientApi/MergeClientRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SendAutoEmail(SendAutoEmailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint requires staff user credentials.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.SendAutoEmail(new SendAutoEmailOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new SendAutoEmailRequest { ClientId = "some example string", EmailType = "some example string" },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendAutoEmailOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/SendAutoEmailOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SendPasswordResetEmail(SendPasswordResetEmailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Send a password reset email to a client.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.SendPasswordResetEmail(new SendPasswordResetEmailOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new SendPasswordResetEmailRequest
        {
            UserEmail = "some example string",
            UserFirstName = "some example string",
            UserLastName = "some example string",
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendPasswordResetEmailOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/SendPasswordResetEmailOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuspendContractResponse&gt; SuspendContract(SuspendContractOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Suspend client contract

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.SuspendContract(new SuspendContractOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new SuspendContractRequest { ClientId = "some example string", ClientContractId = 1 },
    });
    // TODO: Handle 'response' of type SuspendContractResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SuspendContractOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/SuspendContractOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuspendContractResponse](src/MindbodyPublicApi/Models/SuspendContractResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TerminateContractResponse&gt; TerminateContract(TerminateContractOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint terminates a client contract. This endpoint requires staff user credentials with TerminateClientContract permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.TerminateContract(new TerminateContractOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new TerminateContractRequest
        {
            ClientId = "some example string",
            ClientContractId = 1,
            TerminationDate = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        },
    });
    // TODO: Handle 'response' of type TerminateContractResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TerminateContractOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/TerminateContractOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TerminateContractResponse](src/MindbodyPublicApi/Models/TerminateContractResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateClientResponse&gt; UpdateClient(UpdateClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starting the week of May 11th, 2020 all versions of the Public API will no longer allow duplicate clients to be created. This applies to both adding a client and updating a client record. A duplicate client is created when two profiles have the same first name, last name and email.<br />
Updates an existing client for a specific subscriber.Passing a User Token as Authorization respects Business Mode required fields.Omitting the token respects Consumer Mode required fields.To make sure you are collecting all required pieces of information, first run GetRequiredClientFields.
<br />.
Use this endpoint as follows:
* If you need to update the `ReferredBy` parameter, use this endpoint after calling `GET ClientReferralTypes`.
* When updating a client's home location, use after calling `GET Locations`.
* If you are updating a client's stored credit card, use after calling `GET AcceptedCardTypes` so that you can make sure the card is a type that is accepted at the subscriber.
* If this endpoint is used on a cross-regional site, passing in a client's RSSID and email address creates a cross-regional link. This means that the client is created in cross-regional sites where the client does not exist and `GET CrossRegionalClientAssociations` returns all appropriate cross-regional sites. 
* When `CrossRegionalUpdate` is omitted or set to `true`, the client's updated information is propagated to all of the region's sites. If `CrossRegionalUpdate` is set to `false`, only the local client is updated.
* Important: Starting in June 2025, the fields RSSID, Prefix, Name, Email, Birthday, Phone, and Address will automatically update cross-regionally when changed, regardless of the CrossRegionalUpdate setting. The update is rolling out on a per customer basis and is expected to complete to all customers by September 2025.

Note that the following items cannot be updated for a cross-regional client:
* `ClientCreditCard`.`CardId`
* `ClientIndexes`
* `ClientRelationships`
* `CustomClientFields`
* `SalesReps`
* `SendAccountEmails`
* `SendAccountTexts`
* `SendPromotionalEmails`
* `SendPromotionalTexts`
* `SendScheduleEmails`
* `SendScheduleTexts`
* `Gender` (for site custom values)

Custom client Gender options can only be created with non-cross-regional requests.
            
### Updating a stored credit card with `CardId`
            
`ClientCreditCard` accepts an optional `CardId`: the ID of a card already held in Mindbody's payment vault, as returned when that card was collected. Supplying it makes that card the client's card on file without sending the card number again. Card metafields (expiration, last four, card type) are resolved from the identified card when it is stored — not from the card that was previously on file.
            
This is only available when the feature has been enabled for your business or integration. If it has not been, a request containing `CardId` is rejected; it is never treated as a raw-card update and the `CardId` is never ignored.
            
When using `CardId`:
* `CrossRegionalUpdate` must be set to `false`. `CardId` updates the local site only, so it is listed alongside the other fields that cannot be updated across a region: a cross-regional request that supplies it is rejected with `ValidationFailed` and asks you to make the update at each individual site. Note that `CrossRegionalUpdate` defaults to `true` when omitted, so it must be sent explicitly.
* The following fields describe the card itself and must be omitted, because the card is already stored. Sending any of them alongside `CardId` returns an error naming the fields that conflicted, and nothing is written:
  * `CardHolder`
  * `CardNumber`
  * `ExpMonth`
  * `ExpYear`
  * `LastFour`
  * `PostalCode`
  * `CardType`
* `Address`, `City` and `State` may be supplied and are applied to the stored card. Any billing detail you do not supply keeps the value it already had.
* If the client has no card on file, the request adds one rather than returning an error.
* A `CardId` request never deletes the card on file. Omitting `CardNumber` deletes the stored card only on the existing raw-card flow; when `CardId` is present it is read as a request to attach the identified card.
* `CardId` is request-only and is never returned on the response. The response `ClientCreditCard` describes the card on file (masked number, last four, expiry, brand, billing address) without echoing the vault id.
            
Requests that do not contain a `CardId` are unaffected by all of the above and behave exactly as they did before.
            
If you have purchased an Ultimate tier then this endpoint will automatically start showing a new opportunity on Sales Pipeline.It will create a new opportunity if the current request modify the contact as follows::
            
* You need to update the `IsProspect` parameter, to `true`.
* You need to update the `ProspectStage`.`Description parameter`, to `New Lead`.<br />

Updates made to any inactive clients will automatically reactivate the client unless the `Acive` property is explicitly set to `false` in the request body.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.UpdateClient(new UpdateClientOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateClientRequest { Client = new ClientWithSuspensionInfo() },
    });
    // TODO: Handle 'response' of type UpdateClientResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClientOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/UpdateClientOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateClientResponse](src/MindbodyPublicApi/Models/UpdateClientResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Contract&gt; UpdateClientContractAutopays(UpdateClientContractAutopaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint can be used to update the amount and/or the item of a client’s autopay schedule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.UpdateClientContractAutopays(new UpdateClientContractAutopaysOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateClientContractAutopaysRequest(),
    });
    // TODO: Handle 'response' of type Contract
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClientContractAutopaysOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/UpdateClientContractAutopaysOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Contract](src/MindbodyPublicApi/Models/Contract.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClientRewardsResponse&gt; UpdateClientRewards(UpdateClientRewardsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Earns or redeems rewards points for a given client, based on site settings. Cross regional rewards are not supported at this time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.UpdateClientRewards(new UpdateClientRewardsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateClientRewardsRequest
        {
            ClientId = "some example string",
            Points = 1L,
            Action = "some example string",
        },
    });
    // TODO: Handle 'response' of type GetClientRewardsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClientRewardsOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/UpdateClientRewardsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClientRewardsResponse](src/MindbodyPublicApi/Models/GetClientRewardsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateClientServiceResponse&gt; UpdateClientService(UpdateClientServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the active date and/or expiration date of a client pricing option. This request requires staff user credentials. If the active date is modified, the expiration date is also modified accordingly. If the expiration date is modified, the active date is unchanged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.UpdateClientService(new UpdateClientServiceOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateClientServiceRequest { ServiceId = 1 },
    });
    // TODO: Handle 'response' of type UpdateClientServiceResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClientServiceOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/UpdateClientServiceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateClientServiceResponse](src/MindbodyPublicApi/Models/UpdateClientServiceResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateClientVisitResponse&gt; UpdateClientVisit(UpdateClientVisitOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status of the specified visit.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.UpdateClientVisit(new UpdateClientVisitOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateClientVisitRequest { VisitId = 1 },
    });
    // TODO: Handle 'response' of type UpdateClientVisitResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClientVisitOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/UpdateClientVisitOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateClientVisitResponse](src/MindbodyPublicApi/Models/UpdateClientVisitResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ContactLog&gt; UpdateContactLog(UpdateContactLogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a contact log on a client's account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.UpdateContactLog(new UpdateContactLogOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateContactLogRequest(),
    });
    // TODO: Handle 'response' of type ContactLog
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateContactLogOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/UpdateContactLogOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ContactLog](src/MindbodyPublicApi/Models/ContactLog.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UploadClientDocumentResponse&gt; UploadClientDocument(UploadClientDocumentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Uploads a document file for a specific client. Returns a string representation of the image byte array. The maximum size file that can be uploaded is **4MB**.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.UploadClientDocument(new UploadClientDocumentOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UploadClientDocumentRequest
        {
            ClientId = "some example string",
            File = new ClientDocument
            {
                FileName = "some example string",
                MediaType = "some example string",
                Buffer = "some example string",
            },
        },
    });
    // TODO: Handle 'response' of type UploadClientDocumentResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadClientDocumentOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/UploadClientDocumentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UploadClientDocumentResponse](src/MindbodyPublicApi/Models/UploadClientDocumentResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UploadClientPhotoResponse&gt; UploadClientPhoto(UploadClientPhotoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Uploads a client’s profile photo. The maximum file size is 4 MB and acceptable file types are:
* bmp
* jpeg
* gif
* tiff
* png

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClientApi.UploadClientPhoto(new UploadClientPhotoOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UploadClientPhotoRequest { Bytes = "some example string", ClientId = "some example string" },
    });
    // TODO: Handle 'response' of type UploadClientPhotoResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadClientPhotoOperationRequest](src/MindbodyPublicApi/Requests/ClientApi/UploadClientPhotoOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UploadClientPhotoResponse](src/MindbodyPublicApi/Models/UploadClientPhotoResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CrossSite

> Source: [CrossSite](src/MindbodyPublicApi/Api/CrossSite.cs)

<details>
<summary><code>Task&lt;CopyCreditCardResponse&gt; CopyCreditCard(CopyCreditCardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Copies the credit card information from one client to another, regardless of site.
The source and target clients must have the same email address.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CrossSite.CopyCreditCard(new CopyCreditCardOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new CopyCreditCardRequest(),
    });
    // TODO: Handle 'response' of type CopyCreditCardResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CopyCreditCardOperationRequest](src/MindbodyPublicApi/Requests/CrossSite/CopyCreditCardOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CopyCreditCardResponse](src/MindbodyPublicApi/Models/CopyCreditCardResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Enrollment

> Source: [Enrollment](src/MindbodyPublicApi/Api/Enrollment.cs)

<details>
<summary><code>Task&lt;ClassSchedule&gt; AddClientToEnrollment(AddClientToEnrollmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Book a client into an enrollment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Enrollment.AddClientToEnrollment(new AddClientToEnrollmentOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddClientToEnrollmentRequest { ClientId = "some example string", ClassScheduleId = 1 },
    });
    // TODO: Handle 'response' of type ClassSchedule
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddClientToEnrollmentOperationRequest](src/MindbodyPublicApi/Requests/Enrollment/AddClientToEnrollmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ClassSchedule](src/MindbodyPublicApi/Models/ClassSchedule.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WrittenClassSchedulesInfo&gt; AddEnrollmentSchedule(AddEnrollmentScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint adds a enrollment schedule. You can require clients to sign up for the entire enrollment schedule or allow them to pick specific sessions using the AllowOpenEnrollment parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Enrollment.AddEnrollmentSchedule(new AddEnrollmentScheduleRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddClassEnrollmentScheduleRequest(),
    });
    // TODO: Handle 'response' of type WrittenClassSchedulesInfo
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddEnrollmentScheduleRequest](src/MindbodyPublicApi/Requests/Enrollment/AddEnrollmentScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WrittenClassSchedulesInfo](src/MindbodyPublicApi/Models/WrittenClassSchedulesInfo.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEnrollmentsResponse&gt; GetEnrollments(GetEnrollmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of enrollments. An enrollment is a service, such as a workshop or an event, that a staff member offers to multiple students, who commit to coming to all or most of the scheduled sessions. Enrollments typically run for a limited time only.
            
When a user token is not passed with the request or the passed user token has insufficient viewing permissions, only the following staff data is returned in the response:
            
* FirstName
* LastName
* Id
* Bio
* DisplayName
* ImageUrl

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Enrollment.GetEnrollments(new GetEnrollmentsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetEnrollmentsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEnrollmentsOperationRequest](src/MindbodyPublicApi/Requests/Enrollment/GetEnrollmentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEnrollmentsResponse](src/MindbodyPublicApi/Models/GetEnrollmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WrittenClassSchedulesInfo&gt; UpdateEnrollmentSchedule(UpdateEnrollmentScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint update a enrollment schedule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Enrollment.UpdateEnrollmentSchedule(new UpdateEnrollmentScheduleRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateClassEnrollmentScheduleRequest(),
    });
    // TODO: Handle 'response' of type WrittenClassSchedulesInfo
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEnrollmentScheduleRequest](src/MindbodyPublicApi/Requests/Enrollment/UpdateEnrollmentScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WrittenClassSchedulesInfo](src/MindbodyPublicApi/Models/WrittenClassSchedulesInfo.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Payroll

> Source: [Payroll](src/MindbodyPublicApi/Api/Payroll.cs)

<details>
<summary><code>Task&lt;GetCommissionsResponse&gt; GetCommissions(GetCommissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A staff authorization token is not required for this endpoint, but if one is passed, its permissions are honored. Depending on the access permissions configured for the staff member whose token is passed, 
the endpoint returns either only the payroll information for that staff member or it returns the payroll information for all staff members.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payroll.GetCommissions(new GetCommissionsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetCommissionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCommissionsOperationRequest](src/MindbodyPublicApi/Requests/Payroll/GetCommissionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCommissionsResponse](src/MindbodyPublicApi/Models/GetCommissionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetScheduledServiceEarningsResponse&gt; GetScheduledServiceEarnings(GetScheduledServiceEarningsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A staff authorization token is not required for this endpoint, but if one is passed, its permissions are honored. Depending on the access permissions configured for the staff member whose token is passed, the endpoint returns either only the payroll information for that staff member or it returns the payroll information for all staff members.

Note that if a staff member is not paid for a class, earnings of zero are returned by this endpoint.

Note that this endpoint calculates both bonus and no-reg rates for assistants.These rates are not supported by the Payroll report in the web interface.

Note that this endpoint returns both the teacher’s adjusted rate and the assistant’s pay rate when the assistant is paid by the teacher.The Payroll report in the web interface only returns the teacher’s adjusted rate.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payroll.GetScheduledServiceEarnings(new GetScheduledServiceEarningsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetScheduledServiceEarningsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetScheduledServiceEarningsOperationRequest](src/MindbodyPublicApi/Requests/Payroll/GetScheduledServiceEarningsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetScheduledServiceEarningsResponse](src/MindbodyPublicApi/Models/GetScheduledServiceEarningsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTimeCardsResponse&gt; GetTimeCards(GetTimeCardsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint returns information for all locations. The **View reports for all locations permission **is not supported for staff auth tokens.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payroll.GetTimeCards(new GetTimeCardsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetTimeCardsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTimeCardsOperationRequest](src/MindbodyPublicApi/Requests/Payroll/GetTimeCardsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTimeCardsResponse](src/MindbodyPublicApi/Models/GetTimeCardsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTipsResponse&gt; GetTips(GetTipsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A staff authorization token is not required for this endpoint, but if one is passed, its permissions are honored. Depending on the access permissions configured for the staff member whose token is passed, 
the endpoint returns either only the payroll information for that staff member or it returns the payroll information for all staff members.
This endpoint returns information for all locations.The** View reports for all locations **permission is not supported for staff auth tokens.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payroll.GetTips(new GetTipsOperationRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type GetTipsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTipsOperationRequest](src/MindbodyPublicApi/Requests/Payroll/GetTipsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTipsResponse](src/MindbodyPublicApi/Models/GetTipsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PickASpot

> Source: [PickASpot](src/MindbodyPublicApi/Api/PickASpot.cs)

<details>
<summary><code>Task&lt;CreateReservationResponse&gt; CreateReservation(CreateReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a spot reservation for a given pick-a-spot class. The actual class visit must be created prior to calling this endpoint.
A user token is required for this endpoint.
            
Sample request:
            
    POST /pickaspot/v1/reservation
    {
        "SiteId": -1147483363,
        "LocationId": 1,
        "ClassId": "64b14ac8c20ae8f0afd2d409",
        "ReservationExternalId": "44724", // this is a Visit.Id and should be linked to a specific class visit
        "MemberExternalId": "100000136", // this is Client's UniqueId
        "SpotNumber": "5",
        "ReservationDisplayName": "ReservationDisplayName", // optional
        "ReservationType": "Member", // optional. Can be Member, Guest, Instructor, FamilyMember,
        "AutoConfirm": false, // optional. Default: false
        "AutoAssignSpot": false // optional. It will override the "SpotNumber" passed and auto assign one. Default: false
    }

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PickASpot.CreateReservation(new CreateReservationRequest
    {
        Version = "6",
        PathInfo = "some example string",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type CreateReservationResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReservationRequest](src/MindbodyPublicApi/Requests/PickASpot/CreateReservationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateReservationResponse](src/MindbodyPublicApi/Models/CreateReservationResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;HttpContentModel&gt; DeleteReservation(DeleteReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A user token is required for this endpoint.
This endpoint deletes a single reservation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PickASpot.DeleteReservation(new DeleteReservationRequest
    {
        Version = "6",
        PathInfo = "some example string",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type HttpContentModel
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReservationRequest](src/MindbodyPublicApi/Requests/PickASpot/DeleteReservationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[HttpContentModel](src/MindbodyPublicApi/Models/HttpContentModel.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPickASpotClassResponse&gt; GetClass(GetClassRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a class filtered by classId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PickASpot.GetClass(new GetClassRequest
    {
        Version = "6",
        ClassId = "some example string",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetPickASpotClassResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClassRequest](src/MindbodyPublicApi/Requests/PickASpot/GetClassRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPickASpotClassResponse](src/MindbodyPublicApi/Models/GetPickASpotClassResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPickASpotClassResponse&gt; GetClassList(GetClassListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint supports pagination. See Pagination object for a description.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PickASpot.GetClassList(new GetClassListRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type GetPickASpotClassResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClassListRequest](src/MindbodyPublicApi/Requests/PickASpot/GetClassListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPickASpotClassResponse](src/MindbodyPublicApi/Models/GetPickASpotClassResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetReservationResponse&gt; GetReservation(GetReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves reservation for Pick a Spot.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PickASpot.GetReservation(new GetReservationRequest
    {
        Version = "6",
        PathInfo = "some example string",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetReservationResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReservationRequest](src/MindbodyPublicApi/Requests/PickASpot/GetReservationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetReservationResponse](src/MindbodyPublicApi/Models/GetReservationResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateReservationResponse&gt; UpdateReservation(UpdateReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A user token is required for this endpoint.
This endpoint updates a single reservation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PickASpot.UpdateReservation(new UpdateReservationRequest
    {
        Version = "6",
        PathInfo = "some example string",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type UpdateReservationResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateReservationRequest](src/MindbodyPublicApi/Requests/PickASpot/UpdateReservationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateReservationResponse](src/MindbodyPublicApi/Models/UpdateReservationResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PricingOption

> Source: [PricingOption](src/MindbodyPublicApi/Api/PricingOption.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdatePricingOption(UpdatePricingOptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update Pricing Option data such as name, details, price, discontinued using PricingOptionId(product id)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PricingOption.UpdatePricingOption(new UpdatePricingOptionOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdatePricingOptionRequest { ProductId = 1.5d },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePricingOptionOperationRequest](src/MindbodyPublicApi/Requests/PricingOption/UpdatePricingOptionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SaleApi

> Source: [SaleApi](src/MindbodyPublicApi/Api/SaleApi.cs)

<details>
<summary><code>Task&lt;CheckoutShoppingCartResponse&gt; CheckoutShoppingCart(CheckoutShoppingCartOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint provides a wide range of functionality. For example, you can use it when a client purchases new pricing options, retail products, packages, and tips. You can also combine purchasing a new pricing option and many other functions, such as booking a client into a class, booking a new appointment for a client, enrolling a client into an enrollment or course, or reconciling an unpaid, already booked appointment or class. Use this call when a client purchases:
* a pricing option, after calling `GET Services` and choosing a specific pricing option’s ID
* a retail product, after calling `GET Products` and choosing a specific retail product’s ID
* a package, after calling `GET Packages` and choosing a specific package’s ID
* a tip to give to a staff member, after calling `GET Staff` and choosing a specific staff member ID, and the amount that the client wants to tip
The documentation provides explanations of the request body and response, as well as the cart item metadata, payment item metadata, and purchased cart items.
This endpoint had been updated to support Strong Customer Authentication (SCA).
**Note :**
Protect yourself from processor fees and credit card fraud.Remember to always protect your web forms that leverage POST CheckoutShoppingCart, POST PurchaseContract or POST PurchaseGiftCard with a CAPTCHA!

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.CheckoutShoppingCart(new CheckoutShoppingCartOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new CheckoutShoppingCartRequest
        {
            Items = [new CheckoutItemWrapper()],
            Payments = [new CheckoutPaymentInfo()],
        },
    });
    // TODO: Handle 'response' of type CheckoutShoppingCartResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CheckoutShoppingCartOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/CheckoutShoppingCartOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CheckoutShoppingCartResponse](src/MindbodyPublicApi/Models/CheckoutShoppingCartResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CheckoutShoppingCartResponse&gt; CompleteCheckoutShoppingCartUsingAlternativePayments(CompleteCheckoutShoppingCartUsingAlternativePaymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint complements the InitiateCheckoutShoppintCart endpoint. Please visit its documentation to understand further.

The currently supported alternative payments are:
- iDEAL | Wero
- Apple Pay
- Bancontact
- Google Pay

**How to use :**
InitiateCheckoutShoppingCart and CompleteCheckoutShoppingCart endpoints work together. InitiateCheckoutShoppingCart endpoint will capture the intent to perform a checkout, and return a redirect URL for the end user to make the payment. Once the payment concludes, the end user will be redirected back to the PaymentAuthenticationCallbackUrl, which was provided while invoking the InitiateCheckoutShoppingCart endpoint. You can then invoke the CompleteCheckoutShoppingCart endpoint to complete the remaining checkout activities and obtain the CheckoutShoppingCartResponse.

**For a comprehensive guide, follow this tutorial:** [Checkout Shopping Cart Using Alternative Payments](https://developers.mindbodyonline.com/ui/documentation/public-api#/http/tutorials/checkout-shopping-cart-using-alternative-payments)

**Notes:**
- This endpoint is only available for Studios on MBPS (Mindbody Payments) with Stripe payment processor.
- Protect yourself from processor fees. Remember to always protect your web forms that leverage POST InitiateCheckoutShoppingCart or POST CompleteCheckoutShoppingCart with a CAPTCHA!

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.CompleteCheckoutShoppingCartUsingAlternativePayments(
        new CompleteCheckoutShoppingCartUsingAlternativePaymentsOperationRequest
        {
            Version = "6",
            SiteId = "-99",
            Body = new CompleteCheckoutShoppingCartUsingAlternativePaymentsRequest
            {
                AccessToken = "some example string",
                ClientId = "some example string",
            },
        });
    // TODO: Handle 'response' of type CheckoutShoppingCartResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompleteCheckoutShoppingCartUsingAlternativePaymentsOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/CompleteCheckoutShoppingCartUsingAlternativePaymentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CheckoutShoppingCartResponse](src/MindbodyPublicApi/Models/CheckoutShoppingCartResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;string&gt;&gt; GetAcceptedCardTypes(GetAcceptedCardTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of card types that the site accepts. You can also use `GET Sites` to return the Site object, which contains individual accepted card types for requested sites.

This endpoint has no query parameters.The response returns a list of strings. Possible values are:
* Visa
* MasterCard
* Discover
* AMEX

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.GetAcceptedCardTypes(new GetAcceptedCardTypesRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type IReadOnlyList<string>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAcceptedCardTypesRequest](src/MindbodyPublicApi/Requests/SaleApi/GetAcceptedCardTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;string&gt;</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAlternativePaymentMethodsResponse&gt; GetAlternativePaymentMethods(GetAlternativePaymentMethodsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get alternative and local payment methods that are allowed for a site.
These payment methods can later be used in `Initiate Checkout Shopping Cart Using Alternative Payments` 
and `Initiate Purchase Contract Using Alternative Payments` to make the payment.
            
The currently supported alternative payments are:
- iDEAL | Wero
- Apple Pay
- Bancontact
- Google Pay

**Notes:**
- This endpoint is only available for Studios on MBPS (Mindbody Payments) with Stripe payment processor.
- This endpoint only supports the online store location (LocationId = 98). If LocationId is not provided, it will default to 98.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.GetAlternativePaymentMethods(new GetAlternativePaymentMethodsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetAlternativePaymentMethodsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAlternativePaymentMethodsOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/GetAlternativePaymentMethodsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAlternativePaymentMethodsResponse](src/MindbodyPublicApi/Models/GetAlternativePaymentMethodsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetContractsResponse&gt; GetContracts(GetContractsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the contracts and autopay options that are available on a location-by-location basis. Depending on the configurations established by the site, this endpoint returns options that can be used to sign up clients for recurring payments for services offered by the business.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.GetContracts(new GetContractsOperationRequest
    {
        Version = "6",
        RequestLocationId = 1,
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetContractsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContractsOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/GetContractsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetContractsResponse](src/MindbodyPublicApi/Models/GetContractsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCustomPaymentMethodsResponse&gt; GetCustomPaymentMethods(GetCustomPaymentMethodsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get payment methods that can be used to pay for sales at a site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.GetCustomPaymentMethods(new GetCustomPaymentMethodsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetCustomPaymentMethodsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCustomPaymentMethodsOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/GetCustomPaymentMethodsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCustomPaymentMethodsResponse](src/MindbodyPublicApi/Models/GetCustomPaymentMethodsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGiftCardBalanceResponse&gt; GetGiftCardBalance(GetGiftCardBalanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a gift card’s remaining balance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.GetGiftCardBalance(new GetGiftCardBalanceRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetGiftCardBalanceResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGiftCardBalanceRequest](src/MindbodyPublicApi/Requests/SaleApi/GetGiftCardBalanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGiftCardBalanceResponse](src/MindbodyPublicApi/Models/GetGiftCardBalanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGiftCardResponse&gt; GetGiftCards(GetGiftCardsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about gift cards that can be purchased.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.GetGiftCards(new GetGiftCardsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetGiftCardResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGiftCardsOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/GetGiftCardsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGiftCardResponse](src/MindbodyPublicApi/Models/GetGiftCardResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPackagesResponse&gt; GetPackages(GetPackagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A package is typically used to combine multiple services and/or products into a single offering. Staff members can check out multiple appointments while selling the package, and can discount the items included. For example, a spa might bundle a massage, a pedicure, a manicure, a facial, and a few selected beauty products into a package.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.GetPackages(new GetPackagesOperationRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type GetPackagesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPackagesOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/GetPackagesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPackagesResponse](src/MindbodyPublicApi/Models/GetPackagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetProductsResponse&gt; GetProducts(GetProductsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get retail products available for purchase at a site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.GetProducts(new GetProductsOperationRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type GetProductsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProductsOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/GetProductsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetProductsResponse](src/MindbodyPublicApi/Models/GetProductsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetProductsInventoryResponse&gt; GetProductsInventory(GetProductsInventoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get retail products inventory data available at a site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.GetProductsInventory(new GetProductsInventoryOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetProductsInventoryResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProductsInventoryOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/GetProductsInventoryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetProductsInventoryResponse](src/MindbodyPublicApi/Models/GetProductsInventoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PurchaseContractResponse&gt; GetPurchaseContractStatus(GetPurchaseContractStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches the status of an initiate purchase contract given accessToken.
This endpoint complements the `Initiate Purchase Contract Using Alternative Payments` endpoint. `Initiate Purchase Contract Using Alternative Payments` endpoint will capture the intent to purchase a contract, and return a redirect URL for the end user to make the payment. Once the payment concludes, the end user will be redirected back to the PaymentAuthenticationCallbackUrl, which was provided while invoking the `Initiate Purchase Contract Using Alternative Payments` endpoint. You can then invoke this endpoint to obtain the `PurchaseContractResponse`.
            
**For a comprehensive guide, follow this tutorial:** [Purchase a Contract](https://developers.mindbodyonline.com/ui/documentation/public-api#/http/tutorials/purchase-a-contract)
            
The currently supported alternative payments are:
- iDEAL | Wero
- Apple Pay
- Bancontact
- Google Pay

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.GetPurchaseContractStatus(new GetPurchaseContractStatusRequest
    {
        Version = "6",
        AccessToken = "some example string",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type PurchaseContractResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPurchaseContractStatusRequest](src/MindbodyPublicApi/Requests/SaleApi/GetPurchaseContractStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PurchaseContractResponse](src/MindbodyPublicApi/Models/PurchaseContractResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSalesResponse&gt; GetSales(GetSalesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get sales completed at a site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.GetSales(new GetSalesOperationRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type GetSalesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSalesOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/GetSalesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSalesResponse](src/MindbodyPublicApi/Models/GetSalesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetServicesResponse&gt; GetServices(GetServicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get pricing options available for purchase at a site

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.GetServices(new GetServicesOperationRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type GetServicesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServicesOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/GetServicesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetServicesResponse](src/MindbodyPublicApi/Models/GetServicesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTransactionsResponse&gt; GetTransactions(GetTransactionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint returns a list of transaction details of processed sales.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.GetTransactions(new GetTransactionsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetTransactionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTransactionsOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/GetTransactionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTransactionsResponse](src/MindbodyPublicApi/Models/GetTransactionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; InitiateCheckoutShoppingCartUsingAlternativePayments(InitiateCheckoutShoppingCartUsingAlternativePaymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint provides a wide range of functionality. For example, you can use it when a client purchases new pricing options, retail products, packages, and tips. You can also combine purchasing a new pricing option and many other functions, such as booking a client into a class, booking a new appointment for a client, enrolling a client into an enrollment or course, or reconciling an unpaid, already booked appointment or class. Use this call when a client purchases:
* a pricing option, after calling `GET Services` and choosing a specific pricing option’s ID
* a retail product, after calling `GET Products` and choosing a specific retail product’s ID
* a package, after calling `GET Packages` and choosing a specific package’s ID
* a tip to give to a staff member, after calling `GET Staff` and choosing a specific staff member ID, and the amount that the client wants to tip
The documentation provides explanations of the request body and response, as well as the cart item metadata, payment item metadata, and purchased cart items.

The currently supported alternative payments are:
- iDEAL | Wero
- Apple Pay
- Bancontact
- Google Pay
            
**How to use :**
InitiateCheckoutShoppingCart and CompleteCheckoutShoppingCart endpoints work together. InitiateCheckoutShoppingCart endpoint will capture the intent to perform a checkout, and return a redirect URL for the end user to make the payment. Once the payment concludes, the end user will be redirected back to the PaymentAuthenticationCallbackUrl, which was provided while invoking the InitiateCheckoutShoppingCart endpoint. You can then invoke the CompleteCheckoutShoppingCart endpoint to complete the remaining checkout activities and obtain the CheckoutShoppingCartResponse.

**For a comprehensive guide, follow this tutorial:** [Checkout Shopping Cart Using Alternative Payments](https://developers.mindbodyonline.com/ui/documentation/public-api#/http/tutorials/checkout-shopping-cart-using-alternative-payments)

**Notes:**
- This endpoint is only available for Studios on MBPS (Mindbody Payments) with Stripe payment processor.
- This endpoint only supports the online store location (LocationId = 98). If LocationId is not provided, it will default to 98.
- Product purchases are currently not supported on the online store location.
- This endpoint only supports those payment methods as obtained from the GetAlternativePaymentMethods endpoint.
- Protect yourself from processor fees. Remember to always protect your web forms that leverage POST InitiateCheckoutShoppingCart or POST CompleteCheckoutShoppingCart with a CAPTCHA!

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.InitiateCheckoutShoppingCartUsingAlternativePayments(
        new InitiateCheckoutShoppingCartUsingAlternativePaymentsOperationRequest
        {
            Version = "6",
            SiteId = "-99",
            Body = new InitiateCheckoutShoppingCartUsingAlternativePaymentsRequest
            {
                ClientId = "some example string",
                Items = [new CheckoutItemWrapper()],
                Payments = [new CheckoutAlternativePaymentInfo { PaymentMethodId = 1, Amount = 1.5d }],
                PaymentAuthenticationCallbackUrl = "some example string",
            },
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InitiateCheckoutShoppingCartUsingAlternativePaymentsOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/InitiateCheckoutShoppingCartUsingAlternativePaymentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; InitiatePurchaseContractUsingAlternativePayments(InitiatePurchaseContractUsingAlternativePaymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows a client to sign up for a contract or autopay using the information returned from the `GET Contracts` endpoint. The client can pay with allowed alternative and local payment methods returned from `Get Alternative Payment Method`. The client must exist at the site specified before this call is made.
            
The currently supported alternative payments are:
- iDEAL | Wero
- Apple Pay
- Bancontact
- Google Pay
            
**For a comprehensive guide, follow this tutorial:** [Purchase a Contract](https://developers.mindbodyonline.com/ui/documentation/public-api#/http/tutorials/purchase-a-contract)
            
**Notes:**
- This endpoint is only available for Studios on MBPS (Mindbody Payments) with Stripe payment processor.
- This endpoint only supports the online store location (LocationId = 98). If LocationId is not provided, it will default to 98.
- This endpoint only supports those payment methods as obtained from the GetAlternativePaymentMethods endpoint.
- Protect yourself from processor fees and credit card fraud. Remember to always protect your web forms that leverage POST CheckoutShoppingCart, POST PurchaseContract or POST PurchaseGiftCard with a CAPTCHA!

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.InitiatePurchaseContractUsingAlternativePayments(
        new InitiatePurchaseContractUsingAlternativePaymentsRequest
        {
            Version = "6",
            SiteId = "-99",
            Body = new InitiatePurchaseContractRequest
            {
                ClientId = "some example string",
                ContractId = 1,
                PaymentMethodId = 1,
            },
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InitiatePurchaseContractUsingAlternativePaymentsRequest](src/MindbodyPublicApi/Requests/SaleApi/InitiatePurchaseContractUsingAlternativePaymentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PurchaseAccountCreditResponse&gt; PurchaseAccountCredit(PurchaseAccountCreditOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows a client to purchase account credit from a business.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.PurchaseAccountCredit(new PurchaseAccountCreditOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new PurchaseAccountCreditRequest { ClientId = "some example string" },
    });
    // TODO: Handle 'response' of type PurchaseAccountCreditResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PurchaseAccountCreditOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/PurchaseAccountCreditOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PurchaseAccountCreditResponse](src/MindbodyPublicApi/Models/PurchaseAccountCreditResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PurchaseContractResponse&gt; PurchaseContract(PurchaseContractOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows a client to sign up for a contract or autopay using the information returned from the `GET Contracts` endpoint. The client can pay with a new credit card or with a stored credit card. The client must exist at the site specified before this call is made.

This endpoint allows a developer to specify whether a client pays now or pays on the `StartDate`. If you are building a client-facing experience, you should talk with the business owner to understand the owner’s policies before you give clients a choice of the two payment types.
This endpoint also allows a developer to specify a `ProrateDate`. If the date is passed, the Totals returned will always include the pro-rate amount for instant payment, like:
- `FirstPaymentOccurs` = `Instant` =&gt; returns instant payment total for the contract + pro-rate amount.
- `FirstPaymentOccurs` = `StartDate` =&gt; returns pro-rate amount + contract amount requiring instant payment. The rest of the contract will be due on `StartDate`.
- Pro-rate amount payment on `StartDate` is not supported by this endpoint.
This endpoint has been updated to support Strong Customer Authentication (SCA).

**Note:**
Protect yourself from processor fees and credit card fraud. Remember to always protect your web forms that leverage POST CheckoutShoppingCart, POST PurchaseContract or POST PurchaseGiftCard with a CAPTCHA!

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.PurchaseContract(new PurchaseContractOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new PurchaseContractRequest { ContractId = 1 },
    });
    // TODO: Handle 'response' of type PurchaseContractResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PurchaseContractOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/PurchaseContractOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PurchaseContractResponse](src/MindbodyPublicApi/Models/PurchaseContractResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PurchaseGiftCardResponse&gt; PurchaseGiftCard(PurchaseGiftCardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows a client to purchase a gift card from a business in a variety of designs. The card can be emailed to the recipient on a specific day, and a card title and a personal message can be added.
 **Note**
Protect yourself from processor fees and credit card fraud.Remember to always protect your web forms that leverage POST CheckoutShoppingCart, POST PurchaseContract or POST PurchaseGiftCard with a CAPTCHA!

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.PurchaseGiftCard(new PurchaseGiftCardOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new PurchaseGiftCardRequest
        {
            LocationId = 1,
            PurchaserClientId = "some example string",
            GiftCardId = 1,
        },
    });
    // TODO: Handle 'response' of type PurchaseGiftCardResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PurchaseGiftCardOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/PurchaseGiftCardOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PurchaseGiftCardResponse](src/MindbodyPublicApi/Models/PurchaseGiftCardResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ReturnSaleResponse&gt; ReturnSale(ReturnSaleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return a comped sale for a specified sale ID in business mode. The sale is returnable only if it is a sale of a service, product or gift card and it has not been used. Currently, only the comp payment method is supported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.ReturnSale(new ReturnSaleOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new ReturnSaleRequest(),
    });
    // TODO: Handle 'response' of type ReturnSaleResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ReturnSaleOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/ReturnSaleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReturnSaleResponse](src/MindbodyPublicApi/Models/ReturnSaleResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateProductPriceResponse&gt; UpdateProductPrice(UpdateProductPriceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint updates the retail price and an online price for a product. Passing at least one of them is mandatory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.UpdateProductPrice(new UpdateProductPriceOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateProductPriceRequest(),
    });
    // TODO: Handle 'response' of type UpdateProductPriceResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProductPriceOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/UpdateProductPriceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateProductPriceResponse](src/MindbodyPublicApi/Models/UpdateProductPriceResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetProductsResponse&gt; UpdateProducts(UpdateProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update retail products available for purchase at a site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.UpdateProducts(new UpdateProductsRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = [new UpdateProductRequest()],
    });
    // TODO: Handle 'response' of type GetProductsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProductsRequest](src/MindbodyPublicApi/Requests/SaleApi/UpdateProductsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetProductsResponse](src/MindbodyPublicApi/Models/GetProductsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSaleDateResponse&gt; UpdateSaleDate(UpdateSaleDateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint updates the SaleDate and returns the details of the sale.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.UpdateSaleDate(new UpdateSaleDateOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateSaleDateRequest(),
    });
    // TODO: Handle 'response' of type UpdateSaleDateResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSaleDateOperationRequest](src/MindbodyPublicApi/Requests/SaleApi/UpdateSaleDateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSaleDateResponse](src/MindbodyPublicApi/Models/UpdateSaleDateResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateServiceResponse&gt; UpdateServices(UpdateServicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update unit price and online price of provided services.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SaleApi.UpdateServices(new UpdateServicesRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = [new UpdateServiceRequest()],
    });
    // TODO: Handle 'response' of type UpdateServiceResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateServicesRequest](src/MindbodyPublicApi/Requests/SaleApi/UpdateServicesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateServiceResponse](src/MindbodyPublicApi/Models/UpdateServiceResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SiteApi

> Source: [SiteApi](src/MindbodyPublicApi/Api/SiteApi.cs)

<details>
<summary><code>Task&lt;AddSiteClientIndexResponse&gt; AddClientIndex(AddClientIndexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new client index record at the specified business. 
This endpoint requires staff user credentials.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.AddClientIndex(new AddClientIndexRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddSiteClientIndexRequest { ClientIndexName = "some example string" },
    });
    // TODO: Handle 'response' of type AddSiteClientIndexResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddClientIndexRequest](src/MindbodyPublicApi/Requests/SiteApi/AddClientIndexRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddSiteClientIndexResponse](src/MindbodyPublicApi/Models/AddSiteClientIndexResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AddPromoCodeResponse&gt; AddPromoCode(AddPromoCodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new promocode record at the specified business. 
This endpoint requires staff user credentials. This staff memeber should have enabled the **Set up promotions / Semester discounts** staff permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.AddPromoCode(new AddPromoCodeOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddPromoCodeRequest { Code = "some example string", Name = "some example string" },
    });
    // TODO: Handle 'response' of type AddPromoCodeResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddPromoCodeOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/AddPromoCodeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddPromoCodeResponse](src/MindbodyPublicApi/Models/AddPromoCodeResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeactivatePromoCode(DeactivatePromoCodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deactivates an existing promocode record at the specified business. 
This endpoint requires staff user credentials. This staff memeber should have enabled the **Set up promotions / Semester discounts** staff permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.DeactivatePromoCode(new DeactivatePromoCodeOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new DeactivatePromoCodeRequest { PromotionId = 1 },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeactivatePromoCodeOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/DeactivatePromoCodeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetActivationCodeResponse&gt; GetActivationCode(GetActivationCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Before you can use this endpoint, MINDBODY must approve your developer account for live access. If you have finished testing in the sandbox and are ready to begin working with MINDBODY customers, log into your account and request to go live.

See [Accessing Business Data From MINDBODY](https://developers.mindbodyonline.com/PublicDocumentation/V6#accessing-business-data) for more information about the activation code and how to use it.

Once you are approved, this endpoint returns an activation code.This endpoint supports only one site per call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetActivationCode(new GetActivationCodeRequest { Version = "6" });
    // TODO: Handle 'response' of type GetActivationCodeResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetActivationCodeRequest](src/MindbodyPublicApi/Requests/SiteApi/GetActivationCodeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetActivationCodeResponse](src/MindbodyPublicApi/Models/GetActivationCodeResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCategoriesResponse&gt; GetCategories(GetCategoriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the categories.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetCategories(new GetCategoriesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetCategoriesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCategoriesOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/GetCategoriesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCategoriesResponse](src/MindbodyPublicApi/Models/GetCategoriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGendersResponse&gt; GetGenders(GetGendersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The endpoint returns a list of configured client gender options for a site. Custom gender options are assignable to client genders only. Currently, custom values returned from this endpoint cannot be used as input for other endpoints to specify the genders of staff or client preferences.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetGenders(new GetGendersRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type GetGendersResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGendersRequest](src/MindbodyPublicApi/Requests/SiteApi/GetGendersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGendersResponse](src/MindbodyPublicApi/Models/GetGendersResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLiabilityWaiverResponse&gt; GetLiabilityWaiver(GetLiabilityWaiverRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets Liability Waiver content at the specified business.
This endpoint requires staff user credentials. 

The response also includes whether the business requires clients to accept the waiver (`ShowLiability`),
when the waiver was last modified in UTC (`ModifiedDateTime`, null when unknown), and how long a client's
acceptance stays valid (`ExpireAfter` and `ExpireAfterUnit`, both null when acceptances never expire).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetLiabilityWaiver(new GetLiabilityWaiverRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetLiabilityWaiverResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLiabilityWaiverRequest](src/MindbodyPublicApi/Requests/SiteApi/GetLiabilityWaiverRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLiabilityWaiverResponse](src/MindbodyPublicApi/Models/GetLiabilityWaiverResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLocationsResponse&gt; GetLocations(GetLocationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get locations for a site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetLocations(new GetLocationsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetLocationsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLocationsOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/GetLocationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLocationsResponse](src/MindbodyPublicApi/Models/GetLocationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMembershipsResponse&gt; GetMemberships(GetMembershipsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the memberships at a site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetMemberships(new GetMembershipsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetMembershipsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMembershipsOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/GetMembershipsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMembershipsResponse](src/MindbodyPublicApi/Models/GetMembershipsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMobileProvidersResponse&gt; GetMobileProviders(GetMobileProvidersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the list of mobile providers that are supported by the business.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetMobileProviders(new GetMobileProvidersOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetMobileProvidersResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMobileProvidersOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/GetMobileProvidersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMobileProvidersResponse](src/MindbodyPublicApi/Models/GetMobileProvidersResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPaymentTypesResponse&gt; GetPaymentTypes(GetPaymentTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get payment types for a site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetPaymentTypes(new GetPaymentTypesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetPaymentTypesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPaymentTypesOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/GetPaymentTypesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPaymentTypesResponse](src/MindbodyPublicApi/Models/GetPaymentTypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetProgramsResponse&gt; GetPrograms(GetProgramsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get service categories offered at a site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetPrograms(new GetProgramsOperationRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type GetProgramsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProgramsOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/GetProgramsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetProgramsResponse](src/MindbodyPublicApi/Models/GetProgramsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPromoCodesResponse&gt; GetPromoCodes(GetPromoCodesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of promocodes at the specified business. This endpoint requires staff user credentials. 
This staff member should have enabled the Set up promotions / **Semester discounts** staff permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetPromoCodes(new GetPromoCodesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetPromoCodesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPromoCodesOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/GetPromoCodesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPromoCodesResponse](src/MindbodyPublicApi/Models/GetPromoCodesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetProspectStagesResponse&gt; GetProspectStages(GetProspectStagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the list of prospect stages that represent the prospect stage options for prospective clients.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetProspectStages(new GetProspectStagesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetProspectStagesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProspectStagesOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/GetProspectStagesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetProspectStagesResponse](src/MindbodyPublicApi/Models/GetProspectStagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRelationshipsResponse&gt; GetRelationships(GetRelationshipsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint retrieves the business site relationships.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetRelationships(new GetRelationshipsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetRelationshipsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRelationshipsOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/GetRelationshipsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRelationshipsResponse](src/MindbodyPublicApi/Models/GetRelationshipsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourceAvailabilitiesResponse&gt; GetResourceAvailabilities(GetResourceAvailabilitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get resource availabilities used at a site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetResourceAvailabilities(new GetResourceAvailabilitiesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetResourceAvailabilitiesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceAvailabilitiesOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/GetResourceAvailabilitiesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourceAvailabilitiesResponse](src/MindbodyPublicApi/Models/GetResourceAvailabilitiesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetResources(GetResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get resources used at a site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetResources(new GetResourcesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourcesOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/GetResourcesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSessionTypesResponse&gt; GetSessionTypes(GetSessionTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the session types used at a site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetSessionTypes(new GetSessionTypesOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetSessionTypesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionTypesOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/GetSessionTypesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSessionTypesResponse](src/MindbodyPublicApi/Models/GetSessionTypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSitesResponse&gt; GetSites(GetSitesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of sites that the developer has permission to view.
* Passing in no `SiteIds` returns all sites that the developer has access to.
* Passing in one `SiteIds` returns more detailed information about the specified site.

Important Behavior Notice:
When calling GetSites without specifying a SiteId, or when passing multiple SiteIds, the response will include only limited data for each site. This is expected behavior designed to help identify accessible sites without returning full site-level configuration details.
To retrieve complete information for a specific site, please make a separate GetSites request using a single SiteId.

This design helps reduce payload size for multi-site queries, but we recognize it may require additional requests when full detail is needed. If your integration depends on full site-level data, we recommend retrieving the list of site IDs first, then querying each one individually as needed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.GetSites(new GetSitesOperationRequest { Version = "6" });
    // TODO: Handle 'response' of type GetSitesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSitesOperationRequest](src/MindbodyPublicApi/Requests/SiteApi/GetSitesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSitesResponse](src/MindbodyPublicApi/Models/GetSitesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSiteClientIndexResponse&gt; UpdateClientIndex(UpdateClientIndexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an exisitng client index record at the specified business. 
This endpoint requires staff user credentials.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SiteApi.UpdateClientIndex(new UpdateClientIndexRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateSiteClientIndexRequest { ClientIndexId = 1, ClientIndexName = "some example string" },
    });
    // TODO: Handle 'response' of type UpdateSiteClientIndexResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClientIndexRequest](src/MindbodyPublicApi/Requests/SiteApi/UpdateClientIndexRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSiteClientIndexResponse](src/MindbodyPublicApi/Models/UpdateSiteClientIndexResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StaffApi

> Source: [StaffApi](src/MindbodyPublicApi/Api/StaffApi.cs)

<details>
<summary><code>Task&lt;AddStaffResponse&gt; AddStaff(AddStaffOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new staff member record at the specified business. The `FirstName` and `LastName` parameters are always required for this request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StaffApi.AddStaff(new AddStaffOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddStaffRequest { FirstName = "some example string", LastName = "some example string" },
    });
    // TODO: Handle 'response' of type AddStaffResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddStaffOperationRequest](src/MindbodyPublicApi/Requests/StaffApi/AddStaffOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddStaffResponse](src/MindbodyPublicApi/Models/AddStaffResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AddStaffAvailability(AddStaffAvailabilityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables to add staff availability or unavailability for a given staff member.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StaffApi.AddStaffAvailability(new AddStaffAvailabilityOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AddStaffAvailabilityRequest
        {
            StaffId = 1L,
            IsAvailability = true,
            DaysOfWeek = ["some example string"],
            StartTime = "some example string",
            EndTime = "some example string",
            StartDate = "some example string",
            EndDate = "some example string",
        },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddStaffAvailabilityOperationRequest](src/MindbodyPublicApi/Requests/StaffApi/AddStaffAvailabilityOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AssignStaffSessionTypeResponse&gt; AssignStaffSessionType(AssignStaffSessionTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns a staff member to an appointment session type with staff specific properties such as time length and pay rate. A staff user token must be included with staff assigned the ManageStaffPayRates permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StaffApi.AssignStaffSessionType(new AssignStaffSessionTypeOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new AssignStaffSessionTypeRequest { StaffId = 1L, SessionTypeId = 1, Active = true },
    });
    // TODO: Handle 'response' of type AssignStaffSessionTypeResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssignStaffSessionTypeOperationRequest](src/MindbodyPublicApi/Requests/StaffApi/AssignStaffSessionTypeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssignStaffSessionTypeResponse](src/MindbodyPublicApi/Models/AssignStaffSessionTypeResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSalesRepsResponse&gt; GetSalesReps(GetSalesRepsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint returns the basic details of the staffs that are marked as sales reps.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StaffApi.GetSalesReps(new GetSalesRepsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetSalesRepsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSalesRepsOperationRequest](src/MindbodyPublicApi/Requests/StaffApi/GetSalesRepsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSalesRepsResponse](src/MindbodyPublicApi/Models/GetSalesRepsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStaffResponse&gt; GetStaff(GetStaffOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

When a user token is not passed with the request or the passed user token has insufficient viewing permissions, only the following staff data is returned in the response:
            
* FirstName
* LastName
* Id
* Bio
* DisplayName
* ImageUrl
* EmpID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StaffApi.GetStaff(new GetStaffOperationRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type GetStaffResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStaffOperationRequest](src/MindbodyPublicApi/Requests/StaffApi/GetStaffOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStaffResponse](src/MindbodyPublicApi/Models/GetStaffResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStaffImageUrlResponse&gt; GetStaffImageUrl(GetStaffImageUrlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the available image URLs for a specified staff member, including desktop and mobile versions.
<br />
The resolution of these images is determined by the Mindbody product at the time the image is uploaded. Staff images are automatically resized within Core (typically around 200×151 pixels), and this endpoint surfaces only the stored versions. The API does not resize or limit the images itself .
<br />
For more information about how image sizes are managed in Mindbody product, refer to the related support article: [link here](https://support.mindbodyonline.com/s/article/203253783-Staff-profiles-Creating-logins-updating-info-and-enabling-settings?language=en_US).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StaffApi.GetStaffImageUrl(new GetStaffImageUrlOperationRequest
    {
        Version = "6",
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetStaffImageUrlResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStaffImageUrlOperationRequest](src/MindbodyPublicApi/Requests/StaffApi/GetStaffImageUrlOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStaffImageUrlResponse](src/MindbodyPublicApi/Models/GetStaffImageUrlResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStaffPermissionsResponse&gt; GetStaffPermissions(GetStaffPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get configured staff permissions for a staff member.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StaffApi.GetStaffPermissions(new GetStaffPermissionsOperationRequest
    {
        Version = "6",
        RequestStaffId = 1L,
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetStaffPermissionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStaffPermissionsOperationRequest](src/MindbodyPublicApi/Requests/StaffApi/GetStaffPermissionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStaffPermissionsResponse](src/MindbodyPublicApi/Models/GetStaffPermissionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStaffSessionTypesResponse&gt; GetStaffSessionTypes(GetStaffSessionTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of active session types for a specific staff member. A staff user token must be included with staff assigned the ManageStaffPayRates permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StaffApi.GetStaffSessionTypes(new GetStaffSessionTypesOperationRequest
    {
        Version = "6",
        RequestStaffId = 1L,
        SiteId = "-99",
    });
    // TODO: Handle 'response' of type GetStaffSessionTypesResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStaffSessionTypesOperationRequest](src/MindbodyPublicApi/Requests/StaffApi/GetStaffSessionTypesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStaffSessionTypesResponse](src/MindbodyPublicApi/Models/GetStaffSessionTypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateStaffResponse&gt; UpdateStaff(UpdateStaffOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing staff member record at the specified business. The ID is a required parameters for this request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StaffApi.UpdateStaff(new UpdateStaffOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateStaffRequest { Id = 1L },
    });
    // TODO: Handle 'response' of type UpdateStaffResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStaffOperationRequest](src/MindbodyPublicApi/Requests/StaffApi/UpdateStaffOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateStaffResponse](src/MindbodyPublicApi/Models/UpdateStaffResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateStaffPermissionsResponse&gt; UpdateStaffPermissions(UpdateStaffPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns a permission group to a staff member. A staff user token must be included with staff assigned the ManageStaffPayRates permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StaffApi.UpdateStaffPermissions(new UpdateStaffPermissionsOperationRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new UpdateStaffPermissionsRequest { StaffId = 1L, PermissionGroupName = "some example string" },
    });
    // TODO: Handle 'response' of type UpdateStaffPermissionsResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStaffPermissionsOperationRequest](src/MindbodyPublicApi/Requests/StaffApi/UpdateStaffPermissionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateStaffPermissionsResponse](src/MindbodyPublicApi/Models/UpdateStaffPermissionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UserToken

> Source: [UserToken](src/MindbodyPublicApi/Api/UserToken.cs)

<details>
<summary><code>Task&lt;IssueResponse&gt; IssueToken(IssueTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

When users interact with your Public API integration as staff members, they need to get a staff user token for authentication.
You can use the issue endpoint to get a staff user token, then pass the token in the headers for all of your requests.
            
The username and password must belong to a staff, owner, or admin user that exists on the site in the SiteId header.
If credentials are accepted but that user is not found on the site, the call returns HTTP 403 Forbidden with error code `StaffMemberNotFound`.
Do not retry this response with the same credentials and SiteId; correct the staff login or the site mapping instead.
            
Other error responses:
* 400 — `Username` or `Password` is missing.
* 403 — Invalid credentials, the user is not staff or greater, or the staff user was not found on the requested site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UserToken.IssueToken(new IssueTokenRequest
    {
        Version = "6",
        SiteId = "-99",
        Body = new IssueRequest(),
    });
    // TODO: Handle 'response' of type IssueResponse
}
catch (ApiException<IssueTokenError> ex)
{
    if (ex.Error.TryGetApiErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[IssueTokenRequest](src/MindbodyPublicApi/Requests/UserToken/IssueTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[IssueResponse](src/MindbodyPublicApi/Models/IssueResponse.cs)</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[IssueTokenError](src/MindbodyPublicApi/Errors/IssueTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RenewToken(RenewTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Renews a token. Can be used to extend the lifetime of a token.
Current lifetime expansion: 24hrs from current expiration, up to 7 renewals.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UserToken.RenewToken(new RenewTokenRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RenewTokenRequest](src/MindbodyPublicApi/Requests/UserToken/RenewTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RevokeToken(RevokeTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes the user token in the Authorization header.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UserToken.RevokeToken(new RevokeTokenRequest { Version = "6", SiteId = "-99" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokeTokenRequest](src/MindbodyPublicApi/Requests/UserToken/RevokeTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/MindbodyPublicApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/MindbodyPublicApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

