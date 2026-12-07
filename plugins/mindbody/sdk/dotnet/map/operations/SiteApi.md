<!-- Generated file — do not edit; regenerated with the SDK. -->

# SiteApi — operations

Accessor: `client.SiteApi` · Source: `src/MindbodyPublicApi/Api/SiteApi.cs` · 20 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddClientIndex

- **Auth**: `options.ApiKey`
- **Signature**: `AddClientIndex(AddClientIndexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AddSiteClientIndexResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddClientIndexRequest` | `src/MindbodyPublicApi/Requests/SiteApi/AddClientIndexRequest.cs` |
| `AddSiteClientIndexRequest` | `src/MindbodyPublicApi/Models/AddSiteClientIndexRequest.cs` |
| `AddSiteClientIndexResponse` | `src/MindbodyPublicApi/Models/AddSiteClientIndexResponse.cs` |

### AddPromoCode

- **Auth**: `options.ApiKey`
- **Signature**: `AddPromoCode(AddPromoCodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AddPromoCodeResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddPromoCodeOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/AddPromoCodeOperationRequest.cs` |
| `AddPromoCodeRequest` | `src/MindbodyPublicApi/Models/AddPromoCodeRequest.cs` |
| `AddPromoCodeResponse` | `src/MindbodyPublicApi/Models/AddPromoCodeResponse.cs` |

### DeactivatePromoCode

- **Auth**: `options.ApiKey`
- **Signature**: `DeactivatePromoCode(DeactivatePromoCodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeactivatePromoCodeOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/DeactivatePromoCodeOperationRequest.cs` |
| `DeactivatePromoCodeRequest` | `src/MindbodyPublicApi/Models/DeactivatePromoCodeRequest.cs` |

### GetActivationCode

- **Auth**: `options.ApiKey`
- **Signature**: `GetActivationCode(GetActivationCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetActivationCodeResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetActivationCodeRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetActivationCodeRequest.cs` |
| `GetActivationCodeResponse` | `src/MindbodyPublicApi/Models/GetActivationCodeResponse.cs` |

### GetCategories

- **Auth**: `options.ApiKey`
- **Signature**: `GetCategories(GetCategoriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.active` ← `RequestActive`, `request.categoryIds` ← `RequestCategoryIds`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.service` ← `RequestService`, `request.subCategoryIds` ← `RequestSubCategoryIds`
- **Returns**: `GetCategoriesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetCategoriesOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetCategoriesOperationRequest.cs` |
| `GetCategoriesResponse` | `src/MindbodyPublicApi/Models/GetCategoriesResponse.cs` |

### GetGenders

- **Auth**: `options.ApiKey`
- **Signature**: `GetGenders(GetGendersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetGendersResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetGendersRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetGendersRequest.cs` |
| `GetGendersResponse` | `src/MindbodyPublicApi/Models/GetGendersResponse.cs` |

### GetLiabilityWaiver

- **Auth**: `options.ApiKey`
- **Signature**: `GetLiabilityWaiver(GetLiabilityWaiverRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetLiabilityWaiverResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetLiabilityWaiverRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetLiabilityWaiverRequest.cs` |
| `GetLiabilityWaiverResponse` | `src/MindbodyPublicApi/Models/GetLiabilityWaiverResponse.cs` |

### GetLocations

- **Auth**: `options.ApiKey`
- **Signature**: `GetLocations(GetLocationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`
- **Returns**: `GetLocationsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetLocationsOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetLocationsOperationRequest.cs` |
| `GetLocationsResponse` | `src/MindbodyPublicApi/Models/GetLocationsResponse.cs` |

### GetMemberships

- **Auth**: `options.ApiKey`
- **Signature**: `GetMemberships(GetMembershipsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.membershipIds` ← `RequestMembershipIds`
- **Returns**: `GetMembershipsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetMembershipsOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetMembershipsOperationRequest.cs` |
| `GetMembershipsResponse` | `src/MindbodyPublicApi/Models/GetMembershipsResponse.cs` |

### GetMobileProviders

- **Auth**: `options.ApiKey`
- **Signature**: `GetMobileProviders(GetMobileProvidersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.active` ← `RequestActive`
- **Returns**: `GetMobileProvidersResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetMobileProvidersOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetMobileProvidersOperationRequest.cs` |
| `GetMobileProvidersResponse` | `src/MindbodyPublicApi/Models/GetMobileProvidersResponse.cs` |

### GetPaymentTypes

- **Auth**: `options.ApiKey`
- **Signature**: `GetPaymentTypes(GetPaymentTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.active` ← `RequestActive`
- **Returns**: `GetPaymentTypesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetPaymentTypesOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetPaymentTypesOperationRequest.cs` |
| `GetPaymentTypesResponse` | `src/MindbodyPublicApi/Models/GetPaymentTypesResponse.cs` |

### GetPrograms

- **Auth**: `options.ApiKey`
- **Signature**: `GetPrograms(GetProgramsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.onlineOnly` ← `RequestOnlineOnly`, `request.programIds` ← `RequestProgramIds`, `request.scheduleType` ← `RequestScheduleType`
- **Returns**: `GetProgramsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetProgramsOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetProgramsOperationRequest.cs` |
| `RequestScheduleType` | `src/MindbodyPublicApi/Models/Enums/RequestScheduleType.cs` |
| `GetProgramsResponse` | `src/MindbodyPublicApi/Models/GetProgramsResponse.cs` |

### GetPromoCodes

- **Auth**: `options.ApiKey`
- **Signature**: `GetPromoCodes(GetPromoCodesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.activeOnly` ← `RequestActiveOnly`, `request.endDate` ← `RequestEndDate`, `request.lastModifiedDate` ← `RequestLastModifiedDate`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.onlineOnly` ← `RequestOnlineOnly`, `request.startDate` ← `RequestStartDate`
- **Returns**: `GetPromoCodesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetPromoCodesOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetPromoCodesOperationRequest.cs` |
| `GetPromoCodesResponse` | `src/MindbodyPublicApi/Models/GetPromoCodesResponse.cs` |

### GetProspectStages

- **Auth**: `options.ApiKey`
- **Signature**: `GetProspectStages(GetProspectStagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.active` ← `RequestActive`
- **Returns**: `GetProspectStagesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetProspectStagesOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetProspectStagesOperationRequest.cs` |
| `GetProspectStagesResponse` | `src/MindbodyPublicApi/Models/GetProspectStagesResponse.cs` |

### GetRelationships

- **Auth**: `options.ApiKey`
- **Signature**: `GetRelationships(GetRelationshipsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.active` ← `RequestActive`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`
- **Returns**: `GetRelationshipsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetRelationshipsOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetRelationshipsOperationRequest.cs` |
| `GetRelationshipsResponse` | `src/MindbodyPublicApi/Models/GetRelationshipsResponse.cs` |

### GetResourceAvailabilities

- **Auth**: `options.ApiKey`
- **Signature**: `GetResourceAvailabilities(GetResourceAvailabilitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.endDate` ← `RequestEndDate`, `request.limit` ← `RequestLimit`, `request.locationIds` ← `RequestLocationIds`, `request.offset` ← `RequestOffset`, `request.programIds` ← `RequestProgramIds`, `request.resourceIds` ← `RequestResourceIds`, `request.scheduleTypes` ← `RequestScheduleTypes`, `request.startDate` ← `RequestStartDate`
- **Returns**: `GetResourceAvailabilitiesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetResourceAvailabilitiesOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetResourceAvailabilitiesOperationRequest.cs` |
| `RequestScheduleType` | `src/MindbodyPublicApi/Models/Enums/RequestScheduleType.cs` |
| `GetResourceAvailabilitiesResponse` | `src/MindbodyPublicApi/Models/GetResourceAvailabilitiesResponse.cs` |

### GetResources

- **Auth**: `options.ApiKey`
- **Signature**: `GetResources(GetResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.includeInactive` ← `RequestIncludeInactive`, `request.limit` ← `RequestLimit`, `request.locationIds` ← `RequestLocationIds`, `request.offset` ← `RequestOffset`, `request.programIds` ← `RequestProgramIds`, `request.resourceIds` ← `RequestResourceIds`, `request.scheduleTypes` ← `RequestScheduleTypes`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetResourcesOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetResourcesOperationRequest.cs` |
| `RequestScheduleType` | `src/MindbodyPublicApi/Models/Enums/RequestScheduleType.cs` |

### GetSessionTypes

- **Auth**: `options.ApiKey`
- **Signature**: `GetSessionTypes(GetSessionTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.onlineOnly` ← `RequestOnlineOnly`, `request.programIDs` ← `RequestProgramIDs`
- **Returns**: `GetSessionTypesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetSessionTypesOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetSessionTypesOperationRequest.cs` |
| `GetSessionTypesResponse` | `src/MindbodyPublicApi/Models/GetSessionTypesResponse.cs` |

### GetSites

- **Auth**: `options.ApiKey`
- **Signature**: `GetSites(GetSitesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.includeLeadChannels` ← `RequestIncludeLeadChannels`, `request.includePerStaffPricing` ← `RequestIncludePerStaffPricing`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.siteIds` ← `RequestSiteIds`
- **Returns**: `GetSitesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetSitesOperationRequest` | `src/MindbodyPublicApi/Requests/SiteApi/GetSitesOperationRequest.cs` |
| `GetSitesResponse` | `src/MindbodyPublicApi/Models/GetSitesResponse.cs` |

### UpdateClientIndex

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateClientIndex(UpdateClientIndexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `UpdateSiteClientIndexResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateClientIndexRequest` | `src/MindbodyPublicApi/Requests/SiteApi/UpdateClientIndexRequest.cs` |
| `UpdateSiteClientIndexRequest` | `src/MindbodyPublicApi/Models/UpdateSiteClientIndexRequest.cs` |
| `UpdateSiteClientIndexResponse` | `src/MindbodyPublicApi/Models/UpdateSiteClientIndexResponse.cs` |

