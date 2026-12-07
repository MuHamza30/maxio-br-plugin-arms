<!-- Generated file — do not edit; regenerated with the SDK. -->

# ClassApi — operations

Accessor: `client.ClassApi` · Source: `src/MindbodyPublicApi/Api/ClassApi.cs` · 17 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddClassSchedule

- **Auth**: `options.ApiKey`
- **Signature**: `AddClassSchedule(AddClassScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `WrittenClassSchedulesInfo`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddClassScheduleRequest` | `src/MindbodyPublicApi/Requests/ClassApi/AddClassScheduleRequest.cs` |
| `AddClassEnrollmentScheduleRequest` | `src/MindbodyPublicApi/Models/AddClassEnrollmentScheduleRequest.cs` |
| `WrittenClassSchedulesInfo` | `src/MindbodyPublicApi/Models/WrittenClassSchedulesInfo.cs` |

### AddClientToClass

- **Auth**: `options.ApiKey`
- **Signature**: `AddClientToClass(AddClientToClassOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AddClientToClassResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddClientToClassOperationRequest` | `src/MindbodyPublicApi/Requests/ClassApi/AddClientToClassOperationRequest.cs` |
| `AddClientToClassRequest` | `src/MindbodyPublicApi/Models/AddClientToClassRequest.cs` |
| `AddClientToClassResponse` | `src/MindbodyPublicApi/Models/AddClientToClassResponse.cs` |

### CancelSingleClass

- **Auth**: `options.ApiKey`
- **Signature**: `CancelSingleClass(CancelSingleClassOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CancelSingleClassResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CancelSingleClassOperationRequest` | `src/MindbodyPublicApi/Requests/ClassApi/CancelSingleClassOperationRequest.cs` |
| `CancelSingleClassRequest` | `src/MindbodyPublicApi/Models/CancelSingleClassRequest.cs` |
| `CancelSingleClassResponse` | `src/MindbodyPublicApi/Models/CancelSingleClassResponse.cs` |

### GetClassDescriptions

- **Auth**: `options.ApiKey`
- **Signature**: `GetClassDescriptions(GetClassDescriptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.classDescriptionId` ← `RequestClassDescriptionId`, `request.endClassDateTime` ← `RequestEndClassDateTime`, `request.includeInactive` ← `RequestIncludeInactive`, `request.limit` ← `RequestLimit`, `request.locationId` ← `RequestLocationId`, `request.offset` ← `RequestOffset`, `request.programIds` ← `RequestProgramIds`, `request.staffId` ← `RequestStaffId`, `request.startClassDateTime` ← `RequestStartClassDateTime`
- **Returns**: `GetClassDescriptionsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClassDescriptionsOperationRequest` | `src/MindbodyPublicApi/Requests/ClassApi/GetClassDescriptionsOperationRequest.cs` |
| `GetClassDescriptionsResponse` | `src/MindbodyPublicApi/Models/GetClassDescriptionsResponse.cs` |

### GetClassSchedules

- **Auth**: `options.ApiKey`
- **Signature**: `GetClassSchedules(GetClassSchedulesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.classScheduleIds` ← `RequestClassScheduleIds`, `request.endDate` ← `RequestEndDate`, `request.limit` ← `RequestLimit`, `request.locationIds` ← `RequestLocationIds`, `request.offset` ← `RequestOffset`, `request.programIds` ← `RequestProgramIds`, `request.sessionTypeIds` ← `RequestSessionTypeIds`, `request.staffIds` ← `RequestStaffIds`, `request.startDate` ← `RequestStartDate`
- **Returns**: `GetClassSchedulesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClassSchedulesOperationRequest` | `src/MindbodyPublicApi/Requests/ClassApi/GetClassSchedulesOperationRequest.cs` |
| `GetClassSchedulesResponse` | `src/MindbodyPublicApi/Models/GetClassSchedulesResponse.cs` |

### GetClassVisits

- **Auth**: `options.ApiKey`
- **Signature**: `GetClassVisits(GetClassVisitsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestClassId`
- **Query params (wire ← C#)**: `request.classID` ← `RequestClassId`, `request.lastModifiedDate` ← `RequestLastModifiedDate`, `request.useSiteSettingsStaffName` ← `RequestUseSiteSettingsStaffName`
- **Returns**: `GetClassVisitsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClassVisitsOperationRequest` | `src/MindbodyPublicApi/Requests/ClassApi/GetClassVisitsOperationRequest.cs` |
| `GetClassVisitsResponse` | `src/MindbodyPublicApi/Models/GetClassVisitsResponse.cs` |

### GetClasses

- **Auth**: `options.ApiKey`
- **Signature**: `GetClasses(GetClassesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.classDescriptionIds` ← `RequestClassDescriptionIds`, `request.classIds` ← `RequestClassIds`, `request.classScheduleIds` ← `RequestClassScheduleIds`, `request.clientId` ← `RequestClientId`, `request.endDateTime` ← `RequestEndDateTime`, `request.hideCanceledClasses` ← `RequestHideCanceledClasses`, `request.lastModifiedDate` ← `RequestLastModifiedDate`, `request.limit` ← `RequestLimit`, `request.locationIds` ← `RequestLocationIds`, `request.offset` ← `RequestOffset`, `request.programIds` ← `RequestProgramIds`, `request.schedulingWindow` ← `RequestSchedulingWindow`, `request.semesterIds` ← `RequestSemesterIds`, `request.sessionTypeIds` ← `RequestSessionTypeIds`, `request.staffIds` ← `RequestStaffIds`, `request.startDateTime` ← `RequestStartDateTime`, `request.uniqueClientId` ← `RequestUniqueClientId`
- **Returns**: `GetClassesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClassesOperationRequest` | `src/MindbodyPublicApi/Requests/ClassApi/GetClassesOperationRequest.cs` |
| `GetClassesResponse` | `src/MindbodyPublicApi/Models/GetClassesResponse.cs` |

### GetCourses

- **Auth**: `options.ApiKey`
- **Signature**: `GetCourses(GetCoursesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `getCoursesRequest.courseIDs` ← `GetCoursesRequestCourseIDs`, `getCoursesRequest.endDate` ← `GetCoursesRequestEndDate`, `getCoursesRequest.limit` ← `GetCoursesRequestLimit`, `getCoursesRequest.locationIDs` ← `GetCoursesRequestLocationIDs`, `getCoursesRequest.offset` ← `GetCoursesRequestOffset`, `getCoursesRequest.programIDs` ← `GetCoursesRequestProgramIDs`, `getCoursesRequest.semesterIDs` ← `GetCoursesRequestSemesterIDs`, `getCoursesRequest.staffIDs` ← `GetCoursesRequestStaffIDs`, `getCoursesRequest.startDate` ← `GetCoursesRequestStartDate`
- **Returns**: `GetCoursesReponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetCoursesOperationRequest` | `src/MindbodyPublicApi/Requests/ClassApi/GetCoursesOperationRequest.cs` |
| `GetCoursesReponse` | `src/MindbodyPublicApi/Models/GetCoursesReponse.cs` |

### GetSemesters

- **Auth**: `options.ApiKey`
- **Signature**: `GetSemesters(GetSemestersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.active` ← `RequestActive`, `request.endDate` ← `RequestEndDate`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.semesterIDs` ← `RequestSemesterIDs`, `request.startDate` ← `RequestStartDate`
- **Returns**: `GetSemestersResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetSemestersOperationRequest` | `src/MindbodyPublicApi/Requests/ClassApi/GetSemestersOperationRequest.cs` |
| `GetSemestersResponse` | `src/MindbodyPublicApi/Models/GetSemestersResponse.cs` |

### GetWaitlistEntries

- **Auth**: `options.ApiKey`
- **Signature**: `GetWaitlistEntries(GetWaitlistEntriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.classIds` ← `RequestClassIds`, `request.classScheduleIds` ← `RequestClassScheduleIds`, `request.clientIds` ← `RequestClientIds`, `request.hidePastEntries` ← `RequestHidePastEntries`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.waitlistEntryIds` ← `RequestWaitlistEntryIds`
- **Returns**: `GetWaitlistEntriesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetWaitlistEntriesOperationRequest` | `src/MindbodyPublicApi/Requests/ClassApi/GetWaitlistEntriesOperationRequest.cs` |
| `GetWaitlistEntriesResponse` | `src/MindbodyPublicApi/Models/GetWaitlistEntriesResponse.cs` |

### RemoveClientFromClass

- **Auth**: `options.ApiKey`
- **Signature**: `RemoveClientFromClass(RemoveClientFromClassOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `RemoveClientFromClassResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RemoveClientFromClassOperationRequest` | `src/MindbodyPublicApi/Requests/ClassApi/RemoveClientFromClassOperationRequest.cs` |
| `RemoveClientFromClassRequest` | `src/MindbodyPublicApi/Models/RemoveClientFromClassRequest.cs` |
| `RemoveClientFromClassResponse` | `src/MindbodyPublicApi/Models/RemoveClientFromClassResponse.cs` |

### RemoveClientsFromClasses

- **Auth**: `options.ApiKey`
- **Signature**: `RemoveClientsFromClasses(RemoveClientsFromClassesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `RemoveClientsFromClassesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RemoveClientsFromClassesOperationRequest` | `src/MindbodyPublicApi/Requests/ClassApi/RemoveClientsFromClassesOperationRequest.cs` |
| `RemoveClientsFromClassesRequest` | `src/MindbodyPublicApi/Models/RemoveClientsFromClassesRequest.cs` |
| `RemoveClientsFromClassesResponse` | `src/MindbodyPublicApi/Models/RemoveClientsFromClassesResponse.cs` |

### RemoveFromWaitlist2

- **Auth**: `options.ApiKey`
- **Signature**: `RemoveFromWaitlist2(RemoveFromWaitlist2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestWaitlistEntryIds`
- **Query params (wire ← C#)**: `request.waitlistEntryIds` ← `RequestWaitlistEntryIds`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RemoveFromWaitlist2Request` | `src/MindbodyPublicApi/Requests/ClassApi/RemoveFromWaitlist2Request.cs` |

### SubstituteClassTeacher

- **Auth**: `options.ApiKey`
- **Signature**: `SubstituteClassTeacher(SubstituteClassTeacherOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SubstituteClassTeacherResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SubstituteClassTeacherOperationRequest` | `src/MindbodyPublicApi/Requests/ClassApi/SubstituteClassTeacherOperationRequest.cs` |
| `SubstituteClassTeacherRequest` | `src/MindbodyPublicApi/Models/SubstituteClassTeacherRequest.cs` |
| `SubstituteClassTeacherResponse` | `src/MindbodyPublicApi/Models/SubstituteClassTeacherResponse.cs` |

### UpdateClass

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateClass(UpdateClassOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateClassOperationRequest` | `src/MindbodyPublicApi/Requests/ClassApi/UpdateClassOperationRequest.cs` |
| `UpdateClassRequest` | `src/MindbodyPublicApi/Models/UpdateClassRequest.cs` |

### UpdateClassSchedule

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateClassSchedule(UpdateClassScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `WrittenClassSchedulesInfo`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateClassScheduleRequest` | `src/MindbodyPublicApi/Requests/ClassApi/UpdateClassScheduleRequest.cs` |
| `UpdateClassEnrollmentScheduleRequest` | `src/MindbodyPublicApi/Models/UpdateClassEnrollmentScheduleRequest.cs` |
| `WrittenClassSchedulesInfo` | `src/MindbodyPublicApi/Models/WrittenClassSchedulesInfo.cs` |

### UpdateClassScheduleNotes

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateClassScheduleNotes(UpdateClassScheduleNotesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClassScheduleId`, `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateClassScheduleNotesOperationRequest` | `src/MindbodyPublicApi/Requests/ClassApi/UpdateClassScheduleNotesOperationRequest.cs` |
| `UpdateClassScheduleNotesRequest` | `src/MindbodyPublicApi/Models/UpdateClassScheduleNotesRequest.cs` |

