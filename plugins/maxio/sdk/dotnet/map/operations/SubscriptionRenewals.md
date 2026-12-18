<!-- Generated file — do not edit; regenerated with the SDK. -->

# SubscriptionRenewals — operations

Accessor: `client.SubscriptionRenewals` · Source: `src/MaxioAdvancedBilling/Api/SubscriptionRenewals.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelScheduledRenewalConfiguration

- **Auth**: `options.BasicAuth`
- **Signature**: `CancelScheduledRenewalConfiguration(CancelScheduledRenewalConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `Id`
- **Returns**: `ScheduledRenewalConfigurationResponse`
- **Result**: `Task<ApiResult<ScheduledRenewalConfigurationResponse, CancelScheduledRenewalConfigurationError>> CancelScheduledRenewalConfigurationAsResult(CancelScheduledRenewalConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelScheduledRenewalConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelScheduledRenewalConfigurationRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionRenewals/CancelScheduledRenewalConfigurationRequest.cs` |
| `ScheduledRenewalConfigurationResponse` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalConfigurationResponse.cs` |
| `CancelScheduledRenewalConfigurationError` | `src/MaxioAdvancedBilling/Errors/CancelScheduledRenewalConfigurationError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### CreateScheduledRenewalConfiguration

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateScheduledRenewalConfiguration(CreateScheduledRenewalConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `ScheduledRenewalConfigurationResponse`
- **Result**: `Task<ApiResult<ScheduledRenewalConfigurationResponse, CreateScheduledRenewalConfigurationError>> CreateScheduledRenewalConfigurationAsResult(CreateScheduledRenewalConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateScheduledRenewalConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateScheduledRenewalConfigurationRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionRenewals/CreateScheduledRenewalConfigurationRequest.cs` |
| `ScheduledRenewalConfigurationRequest` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalConfigurationRequest.cs` |
| `ScheduledRenewalConfigurationResponse` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalConfigurationResponse.cs` |
| `CreateScheduledRenewalConfigurationError` | `src/MaxioAdvancedBilling/Errors/CreateScheduledRenewalConfigurationError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### CreateScheduledRenewalConfigurationItem

- **Auth**: `options.BasicAuth`
- **Signature**: `CreateScheduledRenewalConfigurationItem(CreateScheduledRenewalConfigurationItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `ScheduledRenewalsConfigurationId`
- **Returns**: `ScheduledRenewalConfigurationItemResponse`
- **Result**: `Task<ApiResult<ScheduledRenewalConfigurationItemResponse, CreateScheduledRenewalConfigurationItemError>> CreateScheduledRenewalConfigurationItemAsResult(CreateScheduledRenewalConfigurationItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateScheduledRenewalConfigurationItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateScheduledRenewalConfigurationItemRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionRenewals/CreateScheduledRenewalConfigurationItemRequest.cs` |
| `ScheduledRenewalConfigurationItemRequest` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalConfigurationItemRequest.cs` |
| `ScheduledRenewalConfigurationItemResponse` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalConfigurationItemResponse.cs` |
| `CreateScheduledRenewalConfigurationItemError` | `src/MaxioAdvancedBilling/Errors/CreateScheduledRenewalConfigurationItemError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### DeleteScheduledRenewalConfigurationItem

- **Auth**: `options.BasicAuth`
- **Signature**: `DeleteScheduledRenewalConfigurationItem(DeleteScheduledRenewalConfigurationItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `ScheduledRenewalsConfigurationId`, `Id`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteScheduledRenewalConfigurationItemError>> DeleteScheduledRenewalConfigurationItemAsResult(DeleteScheduledRenewalConfigurationItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteScheduledRenewalConfigurationItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteScheduledRenewalConfigurationItemRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionRenewals/DeleteScheduledRenewalConfigurationItemRequest.cs` |
| `DeleteScheduledRenewalConfigurationItemError` | `src/MaxioAdvancedBilling/Errors/DeleteScheduledRenewalConfigurationItemError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ListScheduledRenewalConfigurations

- **Auth**: `options.BasicAuth`
- **Signature**: `ListScheduledRenewalConfigurations(ListScheduledRenewalConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Query params (wire ← C#)**: `status` ← `Status`
- **Returns**: `ScheduledRenewalConfigurationsResponse`
- **Result**: `Task<ApiResult<ScheduledRenewalConfigurationsResponse, RawError>> ListScheduledRenewalConfigurationsAsResult(ListScheduledRenewalConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListScheduledRenewalConfigurationsRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionRenewals/ListScheduledRenewalConfigurationsRequest.cs` |
| `Status` | `src/MaxioAdvancedBilling/Models/Enums/Status.cs` |
| `ScheduledRenewalConfigurationsResponse` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalConfigurationsResponse.cs` |

### LockInScheduledRenewalImmediately

- **Auth**: `options.BasicAuth`
- **Signature**: `LockInScheduledRenewalImmediately(LockInScheduledRenewalImmediatelyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `Id`
- **Returns**: `ScheduledRenewalConfigurationResponse`
- **Result**: `Task<ApiResult<ScheduledRenewalConfigurationResponse, LockInScheduledRenewalImmediatelyError>> LockInScheduledRenewalImmediatelyAsResult(LockInScheduledRenewalImmediatelyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<LockInScheduledRenewalImmediatelyError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LockInScheduledRenewalImmediatelyRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionRenewals/LockInScheduledRenewalImmediatelyRequest.cs` |
| `ScheduledRenewalConfigurationResponse` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalConfigurationResponse.cs` |
| `LockInScheduledRenewalImmediatelyError` | `src/MaxioAdvancedBilling/Errors/LockInScheduledRenewalImmediatelyError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### ReadScheduledRenewalConfiguration

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadScheduledRenewalConfiguration(ReadScheduledRenewalConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `Id`
- **Returns**: `ScheduledRenewalConfigurationResponse`
- **Result**: `Task<ApiResult<ScheduledRenewalConfigurationResponse, RawError>> ReadScheduledRenewalConfigurationAsResult(ReadScheduledRenewalConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ReadScheduledRenewalConfigurationRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionRenewals/ReadScheduledRenewalConfigurationRequest.cs` |
| `ScheduledRenewalConfigurationResponse` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalConfigurationResponse.cs` |

### ScheduleScheduledRenewalLockIn

- **Auth**: `options.BasicAuth`
- **Signature**: `ScheduleScheduledRenewalLockIn(ScheduleScheduledRenewalLockInRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `Id`
- **Returns**: `ScheduledRenewalConfigurationResponse`
- **Result**: `Task<ApiResult<ScheduledRenewalConfigurationResponse, ScheduleScheduledRenewalLockInError>> ScheduleScheduledRenewalLockInAsResult(ScheduleScheduledRenewalLockInRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ScheduleScheduledRenewalLockInError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ScheduleScheduledRenewalLockInRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionRenewals/ScheduleScheduledRenewalLockInRequest.cs` |
| `ScheduledRenewalLockInRequest` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalLockInRequest.cs` |
| `ScheduledRenewalConfigurationResponse` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalConfigurationResponse.cs` |
| `ScheduleScheduledRenewalLockInError` | `src/MaxioAdvancedBilling/Errors/ScheduleScheduledRenewalLockInError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### UnpublishScheduledRenewalConfiguration

- **Auth**: `options.BasicAuth`
- **Signature**: `UnpublishScheduledRenewalConfiguration(UnpublishScheduledRenewalConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `Id`
- **Returns**: `ScheduledRenewalConfigurationResponse`
- **Result**: `Task<ApiResult<ScheduledRenewalConfigurationResponse, UnpublishScheduledRenewalConfigurationError>> UnpublishScheduledRenewalConfigurationAsResult(UnpublishScheduledRenewalConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UnpublishScheduledRenewalConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnpublishScheduledRenewalConfigurationRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionRenewals/UnpublishScheduledRenewalConfigurationRequest.cs` |
| `ScheduledRenewalConfigurationResponse` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalConfigurationResponse.cs` |
| `UnpublishScheduledRenewalConfigurationError` | `src/MaxioAdvancedBilling/Errors/UnpublishScheduledRenewalConfigurationError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### UpdateScheduledRenewalConfiguration

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateScheduledRenewalConfiguration(UpdateScheduledRenewalConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `Id`
- **Returns**: `ScheduledRenewalConfigurationResponse`
- **Result**: `Task<ApiResult<ScheduledRenewalConfigurationResponse, UpdateScheduledRenewalConfigurationError>> UpdateScheduledRenewalConfigurationAsResult(UpdateScheduledRenewalConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateScheduledRenewalConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateScheduledRenewalConfigurationRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionRenewals/UpdateScheduledRenewalConfigurationRequest.cs` |
| `ScheduledRenewalConfigurationRequest` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalConfigurationRequest.cs` |
| `ScheduledRenewalConfigurationResponse` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalConfigurationResponse.cs` |
| `UpdateScheduledRenewalConfigurationError` | `src/MaxioAdvancedBilling/Errors/UpdateScheduledRenewalConfigurationError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### UpdateScheduledRenewalConfigurationItem

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateScheduledRenewalConfigurationItem(UpdateScheduledRenewalConfigurationItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`, `ScheduledRenewalsConfigurationId`, `Id`
- **Returns**: `ScheduledRenewalConfigurationItemResponse`
- **Result**: `Task<ApiResult<ScheduledRenewalConfigurationItemResponse, UpdateScheduledRenewalConfigurationItemError>> UpdateScheduledRenewalConfigurationItemAsResult(UpdateScheduledRenewalConfigurationItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateScheduledRenewalConfigurationItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateScheduledRenewalConfigurationItemRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionRenewals/UpdateScheduledRenewalConfigurationItemRequest.cs` |
| `ScheduledRenewalUpdateRequest` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalUpdateRequest.cs` |
| `ScheduledRenewalConfigurationItemResponse` | `src/MaxioAdvancedBilling/Models/ScheduledRenewalConfigurationItemResponse.cs` |
| `UpdateScheduledRenewalConfigurationItemError` | `src/MaxioAdvancedBilling/Errors/UpdateScheduledRenewalConfigurationItemError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

