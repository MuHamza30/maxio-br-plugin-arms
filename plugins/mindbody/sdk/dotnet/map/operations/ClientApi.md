<!-- Generated file — do not edit; regenerated with the SDK. -->

# ClientApi — operations

Accessor: `client.ClientApi` · Source: `src/MindbodyPublicApi/Api/ClientApi.cs` · 43 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptLiabilityWaiver

- **Auth**: `options.ApiKey`
- **Signature**: `AcceptLiabilityWaiver(AcceptLiabilityWaiverOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AcceptLiabilityWaiverResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AcceptLiabilityWaiverOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/AcceptLiabilityWaiverOperationRequest.cs` |
| `AcceptLiabilityWaiverRequest` | `src/MindbodyPublicApi/Models/AcceptLiabilityWaiverRequest.cs` |
| `AcceptLiabilityWaiverResponse` | `src/MindbodyPublicApi/Models/AcceptLiabilityWaiverResponse.cs` |

### AddArrival

- **Auth**: `options.ApiKey`
- **Signature**: `AddArrival(AddArrivalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AddArrivalResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddArrivalOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/AddArrivalOperationRequest.cs` |
| `AddArrivalRequest` | `src/MindbodyPublicApi/Models/AddArrivalRequest.cs` |
| `AddArrivalResponse` | `src/MindbodyPublicApi/Models/AddArrivalResponse.cs` |

### AddClient

- **Auth**: `options.ApiKey`
- **Signature**: `AddClient(AddClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AddClientResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddClientOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/AddClientOperationRequest.cs` |
| `AddClientRequest` | `src/MindbodyPublicApi/Models/AddClientRequest.cs` |
| `AddClientResponse` | `src/MindbodyPublicApi/Models/AddClientResponse.cs` |

### AddClientDirectDebitInfo

- **Auth**: `options.ApiKey`
- **Signature**: `AddClientDirectDebitInfo(AddClientDirectDebitInfoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AddClientDirectDebitInfoResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddClientDirectDebitInfoOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/AddClientDirectDebitInfoOperationRequest.cs` |
| `AddClientDirectDebitInfoRequest` | `src/MindbodyPublicApi/Models/AddClientDirectDebitInfoRequest.cs` |
| `AddClientDirectDebitInfoResponse` | `src/MindbodyPublicApi/Models/AddClientDirectDebitInfoResponse.cs` |

### AddContactLog

- **Auth**: `options.ApiKey`
- **Signature**: `AddContactLog(AddContactLogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ContactLog`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddContactLogOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/AddContactLogOperationRequest.cs` |
| `AddContactLogRequest` | `src/MindbodyPublicApi/Models/AddContactLogRequest.cs` |
| `ContactLog` | `src/MindbodyPublicApi/Models/ContactLog.cs` |

### AddFormulaNote

- **Auth**: `options.ApiKey`
- **Signature**: `AddFormulaNote(AddFormulaNoteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `FormulaNoteResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddFormulaNoteOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/AddFormulaNoteOperationRequest.cs` |
| `AddFormulaNoteRequest` | `src/MindbodyPublicApi/Models/AddFormulaNoteRequest.cs` |
| `FormulaNoteResponse` | `src/MindbodyPublicApi/Models/FormulaNoteResponse.cs` |

### DeleteClientFormulaNote

- **Auth**: `options.ApiKey`
- **Signature**: `DeleteClientFormulaNote(DeleteClientFormulaNoteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestClientId`, `RequestFormulaNoteId`
- **Query params (wire ← C#)**: `request.clientId` ← `RequestClientId`, `request.formulaNoteId` ← `RequestFormulaNoteId`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteClientFormulaNoteOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/DeleteClientFormulaNoteOperationRequest.cs` |

### DeleteContactLog

- **Auth**: `options.ApiKey`
- **Signature**: `DeleteContactLog(DeleteContactLogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestClientId`, `RequestContactLogId`
- **Query params (wire ← C#)**: `request.clientId` ← `RequestClientId`, `request.contactLogId` ← `RequestContactLogId`, `request.test` ← `RequestTest`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteContactLogOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/DeleteContactLogOperationRequest.cs` |

### DeleteDirectDebitInfo

- **Auth**: `options.ApiKey`
- **Signature**: `DeleteDirectDebitInfo(DeleteDirectDebitInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `clientId` ← `ClientId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteDirectDebitInfoRequest` | `src/MindbodyPublicApi/Requests/ClientApi/DeleteDirectDebitInfoRequest.cs` |

### GetActiveClientMemberships

- **Auth**: `options.ApiKey`
- **Signature**: `GetActiveClientMemberships(GetActiveClientMembershipsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestClientId`
- **Query params (wire ← C#)**: `request.clientId` ← `RequestClientId`, `request.clientAssociatedSitesOffset` ← `RequestClientAssociatedSitesOffset`, `request.crossRegionalLookup` ← `RequestCrossRegionalLookup`, `request.limit` ← `RequestLimit`, `request.locationId` ← `RequestLocationId`, `request.offset` ← `RequestOffset`, `request.uniqueClientId` ← `RequestUniqueClientId`
- **Returns**: `GetActiveClientMembershipsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetActiveClientMembershipsOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetActiveClientMembershipsOperationRequest.cs` |
| `GetActiveClientMembershipsResponse` | `src/MindbodyPublicApi/Models/GetActiveClientMembershipsResponse.cs` |

### GetActiveClientsMemberships

- **Auth**: `options.ApiKey`
- **Signature**: `GetActiveClientsMemberships(GetActiveClientsMembershipsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestClientIds`
- **Query params (wire ← C#)**: `request.clientIds` ← `RequestClientIds`, `request.clientAssociatedSitesOffset` ← `RequestClientAssociatedSitesOffset`, `request.crossRegionalLookup` ← `RequestCrossRegionalLookup`, `request.limit` ← `RequestLimit`, `request.locationId` ← `RequestLocationId`, `request.offset` ← `RequestOffset`
- **Returns**: `GetActiveClientsMembershipsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetActiveClientsMembershipsOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetActiveClientsMembershipsOperationRequest.cs` |
| `GetActiveClientsMembershipsResponse` | `src/MindbodyPublicApi/Models/GetActiveClientsMembershipsResponse.cs` |

### GetClientAccountBalances

- **Auth**: `options.ApiKey`
- **Signature**: `GetClientAccountBalances(GetClientAccountBalancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestClientIds`
- **Query params (wire ← C#)**: `request.clientIds` ← `RequestClientIds`, `request.balanceDate` ← `RequestBalanceDate`, `request.classId` ← `RequestClassId`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`
- **Returns**: `GetClientAccountBalancesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClientAccountBalancesOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetClientAccountBalancesOperationRequest.cs` |
| `GetClientAccountBalancesResponse` | `src/MindbodyPublicApi/Models/GetClientAccountBalancesResponse.cs` |

### GetClientCompleteInfo

- **Auth**: `options.ApiKey`
- **Signature**: `GetClientCompleteInfo(GetClientCompleteInfoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestClientId`
- **Query params (wire ← C#)**: `request.clientId` ← `RequestClientId`, `request.clientAssociatedSitesOffset` ← `RequestClientAssociatedSitesOffset`, `request.crossRegionalLookup` ← `RequestCrossRegionalLookup`, `request.endDate` ← `RequestEndDate`, `request.excludeInactiveSites` ← `RequestExcludeInactiveSites`, `request.requiredClientData` ← `RequestRequiredClientData`, `request.showActiveOnly` ← `RequestShowActiveOnly`, `request.startDate` ← `RequestStartDate`, `request.uniqueClientId` ← `RequestUniqueClientId`, `request.useActivateDate` ← `RequestUseActivateDate`
- **Returns**: `GetClientCompleteInfoResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClientCompleteInfoOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetClientCompleteInfoOperationRequest.cs` |
| `GetClientCompleteInfoResponse` | `src/MindbodyPublicApi/Models/GetClientCompleteInfoResponse.cs` |

### GetClientContracts

- **Auth**: `options.ApiKey`
- **Signature**: `GetClientContracts(GetClientContractsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestClientId`
- **Query params (wire ← C#)**: `request.clientId` ← `RequestClientId`, `request.clientAssociatedSitesOffset` ← `RequestClientAssociatedSitesOffset`, `request.crossRegionalLookup` ← `RequestCrossRegionalLookup`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.uniqueClientId` ← `RequestUniqueClientId`
- **Returns**: `GetClientContractsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClientContractsOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetClientContractsOperationRequest.cs` |
| `GetClientContractsResponse` | `src/MindbodyPublicApi/Models/GetClientContractsResponse.cs` |

### GetClientDuplicates

- **Auth**: `options.ApiKey`
- **Signature**: `GetClientDuplicates(GetClientDuplicatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.email` ← `RequestEmail`, `request.firstName` ← `RequestFirstName`, `request.lastName` ← `RequestLastName`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`
- **Returns**: `GetClientDuplicatesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClientDuplicatesOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetClientDuplicatesOperationRequest.cs` |
| `GetClientDuplicatesResponse` | `src/MindbodyPublicApi/Models/GetClientDuplicatesResponse.cs` |

### GetClientFormulaNotes

- **Auth**: `options.ApiKey`
- **Signature**: `GetClientFormulaNotes(GetClientFormulaNotesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.appointmentId` ← `RequestAppointmentId`, `request.clientId` ← `RequestClientId`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`
- **Returns**: `GetClientFormulaNotesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClientFormulaNotesOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetClientFormulaNotesOperationRequest.cs` |
| `GetClientFormulaNotesResponse` | `src/MindbodyPublicApi/Models/GetClientFormulaNotesResponse.cs` |

### GetClientIndexes

- **Auth**: `options.ApiKey`
- **Signature**: `GetClientIndexes(GetClientIndexesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.requiredOnly` ← `RequestRequiredOnly`
- **Returns**: `GetClientIndexesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClientIndexesOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetClientIndexesOperationRequest.cs` |
| `GetClientIndexesResponse` | `src/MindbodyPublicApi/Models/GetClientIndexesResponse.cs` |

### GetClientPurchases

- **Auth**: `options.ApiKey`
- **Signature**: `GetClientPurchases(GetClientPurchasesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestClientId`
- **Query params (wire ← C#)**: `request.clientId` ← `RequestClientId`, `request.endDate` ← `RequestEndDate`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.saleId` ← `RequestSaleId`, `request.startDate` ← `RequestStartDate`, `request.uniqueClientId` ← `RequestUniqueClientId`
- **Returns**: `GetClientPurchasesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClientPurchasesOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetClientPurchasesOperationRequest.cs` |
| `GetClientPurchasesResponse` | `src/MindbodyPublicApi/Models/GetClientPurchasesResponse.cs` |

### GetClientReferralTypes

- **Auth**: `options.ApiKey`
- **Signature**: `GetClientReferralTypes(GetClientReferralTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.includeInactive` ← `RequestIncludeInactive`
- **Returns**: `GetClientReferralTypesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClientReferralTypesOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetClientReferralTypesOperationRequest.cs` |
| `GetClientReferralTypesResponse` | `src/MindbodyPublicApi/Models/GetClientReferralTypesResponse.cs` |

### GetClientRewards

- **Auth**: `options.ApiKey`
- **Signature**: `GetClientRewards(GetClientRewardsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestClientId`
- **Query params (wire ← C#)**: `request.clientId` ← `RequestClientId`, `request.endDate` ← `RequestEndDate`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.startDate` ← `RequestStartDate`
- **Returns**: `GetClientRewardsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClientRewardsOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetClientRewardsOperationRequest.cs` |
| `GetClientRewardsResponse` | `src/MindbodyPublicApi/Models/GetClientRewardsResponse.cs` |

### GetClientSchedule

- **Auth**: `options.ApiKey`
- **Signature**: `GetClientSchedule(GetClientScheduleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.clientAssociatedSitesOffset` ← `RequestClientAssociatedSitesOffset`, `request.clientId` ← `RequestClientId`, `request.crossRegionalLookup` ← `RequestCrossRegionalLookup`, `request.endDate` ← `RequestEndDate`, `request.includeWaitlistEntries` ← `RequestIncludeWaitlistEntries`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.startDate` ← `RequestStartDate`, `request.uniqueClientId` ← `RequestUniqueClientId`
- **Returns**: `GetClientScheduleResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClientScheduleOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetClientScheduleOperationRequest.cs` |
| `GetClientScheduleResponse` | `src/MindbodyPublicApi/Models/GetClientScheduleResponse.cs` |

### GetClientServices

- **Auth**: `options.ApiKey`
- **Signature**: `GetClientServices(GetClientServicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.classId` ← `RequestClassId`, `request.classScheduleID` ← `RequestClassScheduleId`, `request.clientAssociatedSitesOffset` ← `RequestClientAssociatedSitesOffset`, `request.clientId` ← `RequestClientId`, `request.clientIds` ← `RequestClientIds`, `request.crossRegionalLookup` ← `RequestCrossRegionalLookup`, `request.endDate` ← `RequestEndDate`, `request.excludeInactiveSites` ← `RequestExcludeInactiveSites`, `request.ignoreCrossRegionalSiteLimit` ← `RequestIgnoreCrossRegionalSiteLimit`, `request.limit` ← `RequestLimit`, `request.locationIds` ← `RequestLocationIds`, `request.offset` ← `RequestOffset`, `request.programIds` ← `RequestProgramIds`, `request.sessionTypeId` ← `RequestSessionTypeId`, `request.showActiveOnly` ← `RequestShowActiveOnly`, `request.startDate` ← `RequestStartDate`, `request.uniqueClientId` ← `RequestUniqueClientId`, `request.uniqueClientIds` ← `RequestUniqueClientIds`, `request.useActivateDate` ← `RequestUseActivateDate`, `request.visitCount` ← `RequestVisitCount`
- **Returns**: `GetClientServicesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClientServicesOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetClientServicesOperationRequest.cs` |
| `GetClientServicesResponse` | `src/MindbodyPublicApi/Models/GetClientServicesResponse.cs` |

### GetClientVisits

- **Auth**: `options.ApiKey`
- **Signature**: `GetClientVisits(GetClientVisitsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.clientAssociatedSitesOffset` ← `RequestClientAssociatedSitesOffset`, `request.clientId` ← `RequestClientId`, `request.crossRegionalLookup` ← `RequestCrossRegionalLookup`, `request.endDate` ← `RequestEndDate`, `request.excludeTypeTakenDescriptions` ← `RequestExcludeTypeTakenDescriptions`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.order` ← `RequestOrder`, `request.startDate` ← `RequestStartDate`, `request.uniqueClientId` ← `RequestUniqueClientId`, `request.unpaidsOnly` ← `RequestUnpaidsOnly`
- **Returns**: `GetClientVisitsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClientVisitsOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetClientVisitsOperationRequest.cs` |
| `GetClientVisitsResponse` | `src/MindbodyPublicApi/Models/GetClientVisitsResponse.cs` |

### GetClients

- **Auth**: `options.ApiKey`
- **Signature**: `GetClients(GetClientsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.clientIDs` ← `RequestClientIDs`, `request.includeInactive` ← `RequestIncludeInactive`, `request.isProspect` ← `RequestIsProspect`, `request.lastModifiedDate` ← `RequestLastModifiedDate`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.searchText` ← `RequestSearchText`, `request.uniqueIds` ← `RequestUniqueIds`
- **Returns**: `GetClientsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClientsOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetClientsOperationRequest.cs` |
| `GetClientsResponse` | `src/MindbodyPublicApi/Models/GetClientsResponse.cs` |

### GetContactLogTypes

- **Auth**: `options.ApiKey`
- **Signature**: `GetContactLogTypes(GetContactLogTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.contactLogTypeId` ← `RequestContactLogTypeId`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`
- **Returns**: `GetContactLogTypesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetContactLogTypesOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetContactLogTypesOperationRequest.cs` |
| `GetContactLogTypesResponse` | `src/MindbodyPublicApi/Models/GetContactLogTypesResponse.cs` |

### GetContactLogs

- **Auth**: `options.ApiKey`
- **Signature**: `GetContactLogs(GetContactLogsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestClientId`
- **Query params (wire ← C#)**: `request.clientId` ← `RequestClientId`, `request.endDate` ← `RequestEndDate`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.showSystemGenerated` ← `RequestShowSystemGenerated`, `request.staffIds` ← `RequestStaffIds`, `request.startDate` ← `RequestStartDate`, `request.subtypeIds` ← `RequestSubtypeIds`, `request.typeIds` ← `RequestTypeIds`
- **Returns**: `GetContactLogsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetContactLogsOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetContactLogsOperationRequest.cs` |
| `GetContactLogsResponse` | `src/MindbodyPublicApi/Models/GetContactLogsResponse.cs` |

### GetCrossRegionalClientAssociations

- **Auth**: `options.ApiKey`
- **Signature**: `GetCrossRegionalClientAssociations(GetCrossRegionalClientAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.clientId` ← `RequestClientId`, `request.email` ← `RequestEmail`, `request.excludeInactiveSites` ← `RequestExcludeInactiveSites`, `request.firstName` ← `RequestFirstName`, `request.lastName` ← `RequestLastName`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.uniqueClientId` ← `RequestUniqueClientId`, `request.v2` ← `RequestV2`
- **Returns**: `GetCrossRegionalClientAssociationsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetCrossRegionalClientAssociationsOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetCrossRegionalClientAssociationsOperationRequest.cs` |
| `GetCrossRegionalClientAssociationsResponse` | `src/MindbodyPublicApi/Models/GetCrossRegionalClientAssociationsResponse.cs` |

### GetCustomClientFields

- **Auth**: `options.ApiKey`
- **Signature**: `GetCustomClientFields(GetCustomClientFieldsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`
- **Returns**: `GetCustomClientFieldsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetCustomClientFieldsOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetCustomClientFieldsOperationRequest.cs` |
| `GetCustomClientFieldsResponse` | `src/MindbodyPublicApi/Models/GetCustomClientFieldsResponse.cs` |

### GetDirectDebitInfo

- **Auth**: `options.ApiKey`
- **Signature**: `GetDirectDebitInfo(GetDirectDebitInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `clientId` ← `ClientId`
- **Returns**: `DirectDebitInfo`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetDirectDebitInfoRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetDirectDebitInfoRequest.cs` |
| `DirectDebitInfo` | `src/MindbodyPublicApi/Models/DirectDebitInfo.cs` |

### GetRequiredClientFields

- **Auth**: `options.ApiKey`
- **Signature**: `GetRequiredClientFields(GetRequiredClientFieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetRequiredClientFieldsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetRequiredClientFieldsRequest` | `src/MindbodyPublicApi/Requests/ClientApi/GetRequiredClientFieldsRequest.cs` |
| `GetRequiredClientFieldsResponse` | `src/MindbodyPublicApi/Models/GetRequiredClientFieldsResponse.cs` |

### MergeClient

- **Auth**: `options.ApiKey`
- **Signature**: `MergeClient(MergeClientRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `MergeClientRequest` | `src/MindbodyPublicApi/Requests/ClientApi/MergeClientRequest.cs` |
| `MergeClientsRequest` | `src/MindbodyPublicApi/Models/MergeClientsRequest.cs` |

### SendAutoEmail

- **Auth**: `options.ApiKey`
- **Signature**: `SendAutoEmail(SendAutoEmailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SendAutoEmailOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/SendAutoEmailOperationRequest.cs` |
| `SendAutoEmailRequest` | `src/MindbodyPublicApi/Models/SendAutoEmailRequest.cs` |

### SendPasswordResetEmail

- **Auth**: `options.ApiKey`
- **Signature**: `SendPasswordResetEmail(SendPasswordResetEmailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SendPasswordResetEmailOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/SendPasswordResetEmailOperationRequest.cs` |
| `SendPasswordResetEmailRequest` | `src/MindbodyPublicApi/Models/SendPasswordResetEmailRequest.cs` |

### SuspendContract

- **Auth**: `options.ApiKey`
- **Signature**: `SuspendContract(SuspendContractOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SuspendContractResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SuspendContractOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/SuspendContractOperationRequest.cs` |
| `SuspendContractRequest` | `src/MindbodyPublicApi/Models/SuspendContractRequest.cs` |
| `SuspendContractResponse` | `src/MindbodyPublicApi/Models/SuspendContractResponse.cs` |

### TerminateContract

- **Auth**: `options.ApiKey`
- **Signature**: `TerminateContract(TerminateContractOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `TerminateContractResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `TerminateContractOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/TerminateContractOperationRequest.cs` |
| `TerminateContractRequest` | `src/MindbodyPublicApi/Models/TerminateContractRequest.cs` |
| `TerminateContractResponse` | `src/MindbodyPublicApi/Models/TerminateContractResponse.cs` |

### UpdateClient

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateClient(UpdateClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `UpdateClientResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateClientOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/UpdateClientOperationRequest.cs` |
| `UpdateClientRequest` | `src/MindbodyPublicApi/Models/UpdateClientRequest.cs` |
| `UpdateClientResponse` | `src/MindbodyPublicApi/Models/UpdateClientResponse.cs` |

### UpdateClientContractAutopays

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateClientContractAutopays(UpdateClientContractAutopaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Contract`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateClientContractAutopaysOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/UpdateClientContractAutopaysOperationRequest.cs` |
| `UpdateClientContractAutopaysRequest` | `src/MindbodyPublicApi/Models/UpdateClientContractAutopaysRequest.cs` |
| `Contract` | `src/MindbodyPublicApi/Models/Contract.cs` |

### UpdateClientRewards

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateClientRewards(UpdateClientRewardsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GetClientRewardsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateClientRewardsOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/UpdateClientRewardsOperationRequest.cs` |
| `UpdateClientRewardsRequest` | `src/MindbodyPublicApi/Models/UpdateClientRewardsRequest.cs` |
| `GetClientRewardsResponse` | `src/MindbodyPublicApi/Models/GetClientRewardsResponse.cs` |

### UpdateClientService

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateClientService(UpdateClientServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `UpdateClientServiceResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateClientServiceOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/UpdateClientServiceOperationRequest.cs` |
| `UpdateClientServiceRequest` | `src/MindbodyPublicApi/Models/UpdateClientServiceRequest.cs` |
| `UpdateClientServiceResponse` | `src/MindbodyPublicApi/Models/UpdateClientServiceResponse.cs` |

### UpdateClientVisit

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateClientVisit(UpdateClientVisitOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `UpdateClientVisitResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateClientVisitOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/UpdateClientVisitOperationRequest.cs` |
| `UpdateClientVisitRequest` | `src/MindbodyPublicApi/Models/UpdateClientVisitRequest.cs` |
| `UpdateClientVisitResponse` | `src/MindbodyPublicApi/Models/UpdateClientVisitResponse.cs` |

### UpdateContactLog

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateContactLog(UpdateContactLogOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ContactLog`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateContactLogOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/UpdateContactLogOperationRequest.cs` |
| `UpdateContactLogRequest` | `src/MindbodyPublicApi/Models/UpdateContactLogRequest.cs` |
| `ContactLog` | `src/MindbodyPublicApi/Models/ContactLog.cs` |

### UploadClientDocument

- **Auth**: `options.ApiKey`
- **Signature**: `UploadClientDocument(UploadClientDocumentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `UploadClientDocumentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UploadClientDocumentOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/UploadClientDocumentOperationRequest.cs` |
| `UploadClientDocumentRequest` | `src/MindbodyPublicApi/Models/UploadClientDocumentRequest.cs` |
| `UploadClientDocumentResponse` | `src/MindbodyPublicApi/Models/UploadClientDocumentResponse.cs` |

### UploadClientPhoto

- **Auth**: `options.ApiKey`
- **Signature**: `UploadClientPhoto(UploadClientPhotoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `UploadClientPhotoResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UploadClientPhotoOperationRequest` | `src/MindbodyPublicApi/Requests/ClientApi/UploadClientPhotoOperationRequest.cs` |
| `UploadClientPhotoRequest` | `src/MindbodyPublicApi/Models/UploadClientPhotoRequest.cs` |
| `UploadClientPhotoResponse` | `src/MindbodyPublicApi/Models/UploadClientPhotoResponse.cs` |

