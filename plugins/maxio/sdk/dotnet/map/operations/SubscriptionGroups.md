<!-- Generated file — do not edit; regenerated with the SDK. -->

# SubscriptionGroups — operations

Accessor: `client.SubscriptionGroups` · Source: `src/MaxioAdvancedBilling/Api/SubscriptionGroups.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddSubscriptionToGroup

- **Auth**: `options.BasicAuth`
- **Signature**: `AddSubscriptionToGroup(AddSubscriptionToGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `SubscriptionGroupResponse`
- **Result**: `Task<ApiResult<SubscriptionGroupResponse, RawError>> AddSubscriptionToGroupAsResult(AddSubscriptionToGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AddSubscriptionToGroupRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionGroups/AddSubscriptionToGroupRequest.cs` |
| `AddSubscriptionToAGroup` | `src/MaxioAdvancedBilling/Models/AddSubscriptionToAGroup.cs` |
| `SubscriptionGroupResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionGroupResponse.cs` |

### CreateSubscriptionGroup

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateSubscriptionGroup(CreateSubscriptionGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SubscriptionGroupResponse`
- **Result**: `Task<ApiResult<SubscriptionGroupResponse, CreateSubscriptionGroupError>> CreateSubscriptionGroupAsResult(CreateSubscriptionGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSubscriptionGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionGroupCreateErrorResponseCreateSubscriptionGroup([NotNullWhen(true)] out SubscriptionGroupCreateErrorResponseCreateSubscriptionGroup? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubscriptionGroupOperationRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionGroups/CreateSubscriptionGroupOperationRequest.cs` |
| `CreateSubscriptionGroupRequest` | `src/MaxioAdvancedBilling/Models/CreateSubscriptionGroupRequest.cs` |
| `SubscriptionGroupResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionGroupResponse.cs` |
| `CreateSubscriptionGroupError` | `src/MaxioAdvancedBilling/Errors/CreateSubscriptionGroupError.cs` |
| `SubscriptionGroupCreateErrorResponseCreateSubscriptionGroup` | `src/MaxioAdvancedBilling/Models/SubscriptionGroupCreateErrorResponseCreateSubscriptionGroup.cs` |

### DeleteSubscriptionGroup

- **Auth**: `options.BasicAuth`
- **Signature**: `DeleteSubscriptionGroup(DeleteSubscriptionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `DeleteSubscriptionGroupResponse`
- **Result**: `Task<ApiResult<DeleteSubscriptionGroupResponse, DeleteSubscriptionGroupError>> DeleteSubscriptionGroupAsResult(DeleteSubscriptionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSubscriptionGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSubscriptionGroupRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionGroups/DeleteSubscriptionGroupRequest.cs` |
| `DeleteSubscriptionGroupResponse` | `src/MaxioAdvancedBilling/Models/DeleteSubscriptionGroupResponse.cs` |
| `DeleteSubscriptionGroupError` | `src/MaxioAdvancedBilling/Errors/DeleteSubscriptionGroupError.cs` |

### FindSubscriptionGroup

- **Auth**: `options.BasicAuth`
- **Signature**: `FindSubscriptionGroup(FindSubscriptionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Query params (wire ← C#)**: `subscription_id` ← `SubscriptionId`
- **Returns**: `FullSubscriptionGroupResponse`
- **Result**: `Task<ApiResult<FullSubscriptionGroupResponse, FindSubscriptionGroupError>> FindSubscriptionGroupAsResult(FindSubscriptionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<FindSubscriptionGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FindSubscriptionGroupRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionGroups/FindSubscriptionGroupRequest.cs` |
| `FullSubscriptionGroupResponse` | `src/MaxioAdvancedBilling/Models/FullSubscriptionGroupResponse.cs` |
| `FindSubscriptionGroupError` | `src/MaxioAdvancedBilling/Errors/FindSubscriptionGroupError.cs` |

### ListSubscriptionGroups

- **Auth**: `options.BasicAuth`
- **Signature**: `ListSubscriptionGroups(ListSubscriptionGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per_page` ← `PerPage`, `include` ← `Include`
- **Returns**: `ListSubscriptionGroupsResponse`
- **Result**: `Task<ApiResult<ListSubscriptionGroupsResponse, RawError>> ListSubscriptionGroupsAsResult(ListSubscriptionGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSubscriptionGroupsRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionGroups/ListSubscriptionGroupsRequest.cs` |
| `SubscriptionGroupsListInclude` | `src/MaxioAdvancedBilling/Models/Enums/SubscriptionGroupsListInclude.cs` |
| `ListSubscriptionGroupsResponse` | `src/MaxioAdvancedBilling/Models/ListSubscriptionGroupsResponse.cs` |

### ReadSubscriptionGroup

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadSubscriptionGroup(ReadSubscriptionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Query params (wire ← C#)**: `include` ← `Include`
- **Returns**: `FullSubscriptionGroupResponse`
- **Result**: `Task<ApiResult<FullSubscriptionGroupResponse, RawError>> ReadSubscriptionGroupAsResult(ReadSubscriptionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ReadSubscriptionGroupRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionGroups/ReadSubscriptionGroupRequest.cs` |
| `SubscriptionGroupInclude` | `src/MaxioAdvancedBilling/Models/Enums/SubscriptionGroupInclude.cs` |
| `FullSubscriptionGroupResponse` | `src/MaxioAdvancedBilling/Models/FullSubscriptionGroupResponse.cs` |

### RemoveSubscriptionFromGroup

- **Auth**: `options.BasicAuth`
- **Signature**: `RemoveSubscriptionFromGroup(RemoveSubscriptionFromGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveSubscriptionFromGroupError>> RemoveSubscriptionFromGroupAsResult(RemoveSubscriptionFromGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveSubscriptionFromGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveSubscriptionFromGroupRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionGroups/RemoveSubscriptionFromGroupRequest.cs` |
| `RemoveSubscriptionFromGroupError` | `src/MaxioAdvancedBilling/Errors/RemoveSubscriptionFromGroupError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### SignupWithSubscriptionGroup

- **Auth**: `options.BasicAuth`
- **Signature**: `SignupWithSubscriptionGroup(SignupWithSubscriptionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SubscriptionGroupSignupResponse`
- **Result**: `Task<ApiResult<SubscriptionGroupSignupResponse, SignupWithSubscriptionGroupError>> SignupWithSubscriptionGroupAsResult(SignupWithSubscriptionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SignupWithSubscriptionGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionGroupSignupErrorResponseSignupWithSubscriptionGroup([NotNullWhen(true)] out SubscriptionGroupSignupErrorResponseSignupWithSubscriptionGroup? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SignupWithSubscriptionGroupRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionGroups/SignupWithSubscriptionGroupRequest.cs` |
| `SubscriptionGroupSignupRequest` | `src/MaxioAdvancedBilling/Models/SubscriptionGroupSignupRequest.cs` |
| `SubscriptionGroupSignupResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionGroupSignupResponse.cs` |
| `SignupWithSubscriptionGroupError` | `src/MaxioAdvancedBilling/Errors/SignupWithSubscriptionGroupError.cs` |
| `SubscriptionGroupSignupErrorResponseSignupWithSubscriptionGroup` | `src/MaxioAdvancedBilling/Models/SubscriptionGroupSignupErrorResponseSignupWithSubscriptionGroup.cs` |

### UpdateSubscriptionGroupMembers

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateSubscriptionGroupMembers(UpdateSubscriptionGroupMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Uid`
- **Returns**: `SubscriptionGroupResponse`
- **Result**: `Task<ApiResult<SubscriptionGroupResponse, UpdateSubscriptionGroupMembersError>> UpdateSubscriptionGroupMembersAsResult(UpdateSubscriptionGroupMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSubscriptionGroupMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetSubscriptionGroupUpdateErrorResponseUpdateSubscriptionGroupMembers([NotNullWhen(true)] out SubscriptionGroupUpdateErrorResponseUpdateSubscriptionGroupMembers? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSubscriptionGroupMembersRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionGroups/UpdateSubscriptionGroupMembersRequest.cs` |
| `UpdateSubscriptionGroupRequest` | `src/MaxioAdvancedBilling/Models/UpdateSubscriptionGroupRequest.cs` |
| `SubscriptionGroupResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionGroupResponse.cs` |
| `UpdateSubscriptionGroupMembersError` | `src/MaxioAdvancedBilling/Errors/UpdateSubscriptionGroupMembersError.cs` |
| `SubscriptionGroupUpdateErrorResponseUpdateSubscriptionGroupMembers` | `src/MaxioAdvancedBilling/Models/SubscriptionGroupUpdateErrorResponseUpdateSubscriptionGroupMembers.cs` |

