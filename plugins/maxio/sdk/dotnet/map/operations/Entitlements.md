<!-- Generated file — do not edit; regenerated with the SDK. -->

# Entitlements — operations

Accessor: `client.Entitlements` · Source: `src/MaxioAdvancedBilling/Api/Entitlements.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ReadSubscriptionEntitlements

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadSubscriptionEntitlements(ReadSubscriptionEntitlementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `AggregatedEntitlementsResponse`
- **Result**: `Task<ApiResult<AggregatedEntitlementsResponse, ReadSubscriptionEntitlementsError>> ReadSubscriptionEntitlementsAsResult(ReadSubscriptionEntitlementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReadSubscriptionEntitlementsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [403] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReadSubscriptionEntitlementsRequest` | `src/MaxioAdvancedBilling/Requests/Entitlements/ReadSubscriptionEntitlementsRequest.cs` |
| `AggregatedEntitlementsResponse` | `src/MaxioAdvancedBilling/Models/AggregatedEntitlementsResponse.cs` |
| `ReadSubscriptionEntitlementsError` | `src/MaxioAdvancedBilling/Errors/ReadSubscriptionEntitlementsError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

