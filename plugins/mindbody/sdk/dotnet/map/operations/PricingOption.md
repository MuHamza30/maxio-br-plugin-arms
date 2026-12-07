<!-- Generated file — do not edit; regenerated with the SDK. -->

# PricingOption — operations

Accessor: `client.PricingOption` · Source: `src/MindbodyPublicApi/Api/PricingOption.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### UpdatePricingOption

- **Auth**: `options.ApiKey`
- **Signature**: `UpdatePricingOption(UpdatePricingOptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdatePricingOptionOperationRequest` | `src/MindbodyPublicApi/Requests/PricingOption/UpdatePricingOptionOperationRequest.cs` |
| `UpdatePricingOptionRequest` | `src/MindbodyPublicApi/Models/UpdatePricingOptionRequest.cs` |

