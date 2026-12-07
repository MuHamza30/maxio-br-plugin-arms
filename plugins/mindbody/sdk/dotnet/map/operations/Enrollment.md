<!-- Generated file — do not edit; regenerated with the SDK. -->

# Enrollment — operations

Accessor: `client.Enrollment` · Source: `src/MindbodyPublicApi/Api/Enrollment.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddClientToEnrollment

- **Auth**: `options.ApiKey`
- **Signature**: `AddClientToEnrollment(AddClientToEnrollmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ClassSchedule`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddClientToEnrollmentOperationRequest` | `src/MindbodyPublicApi/Requests/Enrollment/AddClientToEnrollmentOperationRequest.cs` |
| `AddClientToEnrollmentRequest` | `src/MindbodyPublicApi/Models/AddClientToEnrollmentRequest.cs` |
| `ClassSchedule` | `src/MindbodyPublicApi/Models/ClassSchedule.cs` |

### AddEnrollmentSchedule

- **Auth**: `options.ApiKey`
- **Signature**: `AddEnrollmentSchedule(AddEnrollmentScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `WrittenClassSchedulesInfo`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddEnrollmentScheduleRequest` | `src/MindbodyPublicApi/Requests/Enrollment/AddEnrollmentScheduleRequest.cs` |
| `AddClassEnrollmentScheduleRequest` | `src/MindbodyPublicApi/Models/AddClassEnrollmentScheduleRequest.cs` |
| `WrittenClassSchedulesInfo` | `src/MindbodyPublicApi/Models/WrittenClassSchedulesInfo.cs` |

### GetEnrollments

- **Auth**: `options.ApiKey`
- **Signature**: `GetEnrollments(GetEnrollmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.classScheduleIds` ← `RequestClassScheduleIds`, `request.endDate` ← `RequestEndDate`, `request.limit` ← `RequestLimit`, `request.locationIds` ← `RequestLocationIds`, `request.offset` ← `RequestOffset`, `request.programIds` ← `RequestProgramIds`, `request.sessionTypeIds` ← `RequestSessionTypeIds`, `request.staffIds` ← `RequestStaffIds`, `request.startDate` ← `RequestStartDate`
- **Returns**: `GetEnrollmentsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetEnrollmentsOperationRequest` | `src/MindbodyPublicApi/Requests/Enrollment/GetEnrollmentsOperationRequest.cs` |
| `GetEnrollmentsResponse` | `src/MindbodyPublicApi/Models/GetEnrollmentsResponse.cs` |

### UpdateEnrollmentSchedule

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateEnrollmentSchedule(UpdateEnrollmentScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `WrittenClassSchedulesInfo`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateEnrollmentScheduleRequest` | `src/MindbodyPublicApi/Requests/Enrollment/UpdateEnrollmentScheduleRequest.cs` |
| `UpdateClassEnrollmentScheduleRequest` | `src/MindbodyPublicApi/Models/UpdateClassEnrollmentScheduleRequest.cs` |
| `WrittenClassSchedulesInfo` | `src/MindbodyPublicApi/Models/WrittenClassSchedulesInfo.cs` |

