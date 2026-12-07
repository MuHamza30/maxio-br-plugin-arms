<!-- Generated file — do not edit; regenerated with the SDK. -->

# CrossSite — operations

Accessor: `client.CrossSite` · Source: `src/MindbodyPublicApi/Api/CrossSite.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CopyCreditCard

- **Auth**: `options.ApiKey`
- **Signature**: `CopyCreditCard(CopyCreditCardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CopyCreditCardResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CopyCreditCardOperationRequest` | `src/MindbodyPublicApi/Requests/CrossSite/CopyCreditCardOperationRequest.cs` |
| `CopyCreditCardRequest` | `src/MindbodyPublicApi/Models/CopyCreditCardRequest.cs` |
| `CopyCreditCardResponse` | `src/MindbodyPublicApi/Models/CopyCreditCardResponse.cs` |

