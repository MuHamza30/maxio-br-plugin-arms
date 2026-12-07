<!-- Generated file — do not edit; regenerated with the SDK. -->

# Payroll — operations

Accessor: `client.Payroll` · Source: `src/MindbodyPublicApi/Api/Payroll.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCommissions

- **Auth**: `options.ApiKey`
- **Signature**: `GetCommissions(GetCommissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.endDateTime` ← `RequestEndDateTime`, `request.limit` ← `RequestLimit`, `request.locationId` ← `RequestLocationId`, `request.offset` ← `RequestOffset`, `request.staffId` ← `RequestStaffId`, `request.startDateTime` ← `RequestStartDateTime`
- **Returns**: `GetCommissionsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetCommissionsOperationRequest` | `src/MindbodyPublicApi/Requests/Payroll/GetCommissionsOperationRequest.cs` |
| `GetCommissionsResponse` | `src/MindbodyPublicApi/Models/GetCommissionsResponse.cs` |

### GetScheduledServiceEarnings

- **Auth**: `options.ApiKey`
- **Signature**: `GetScheduledServiceEarnings(GetScheduledServiceEarningsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.endDateTime` ← `RequestEndDateTime`, `request.limit` ← `RequestLimit`, `request.locationId` ← `RequestLocationId`, `request.offset` ← `RequestOffset`, `request.scheduledServiceId` ← `RequestScheduledServiceId`, `request.scheduledServiceType` ← `RequestScheduledServiceType`, `request.staffId` ← `RequestStaffId`, `request.startDateTime` ← `RequestStartDateTime`
- **Returns**: `GetScheduledServiceEarningsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetScheduledServiceEarningsOperationRequest` | `src/MindbodyPublicApi/Requests/Payroll/GetScheduledServiceEarningsOperationRequest.cs` |
| `GetScheduledServiceEarningsResponse` | `src/MindbodyPublicApi/Models/GetScheduledServiceEarningsResponse.cs` |

### GetTimeCards

- **Auth**: `options.ApiKey`
- **Signature**: `GetTimeCards(GetTimeCardsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.endDateTime` ← `RequestEndDateTime`, `request.limit` ← `RequestLimit`, `request.locationId` ← `RequestLocationId`, `request.offset` ← `RequestOffset`, `request.staffId` ← `RequestStaffId`, `request.startDateTime` ← `RequestStartDateTime`
- **Returns**: `GetTimeCardsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetTimeCardsOperationRequest` | `src/MindbodyPublicApi/Requests/Payroll/GetTimeCardsOperationRequest.cs` |
| `GetTimeCardsResponse` | `src/MindbodyPublicApi/Models/GetTimeCardsResponse.cs` |

### GetTips

- **Auth**: `options.ApiKey`
- **Signature**: `GetTips(GetTipsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.endDateTime` ← `RequestEndDateTime`, `request.limit` ← `RequestLimit`, `request.locationId` ← `RequestLocationId`, `request.offset` ← `RequestOffset`, `request.staffId` ← `RequestStaffId`, `request.startDateTime` ← `RequestStartDateTime`
- **Returns**: `GetTipsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetTipsOperationRequest` | `src/MindbodyPublicApi/Requests/Payroll/GetTipsOperationRequest.cs` |
| `GetTipsResponse` | `src/MindbodyPublicApi/Models/GetTipsResponse.cs` |

