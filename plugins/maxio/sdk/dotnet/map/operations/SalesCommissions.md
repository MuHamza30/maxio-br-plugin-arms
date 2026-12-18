<!-- Generated file — do not edit; regenerated with the SDK. -->

# SalesCommissions — operations

Accessor: `client.SalesCommissions` · Source: `src/MaxioAdvancedBilling/Api/SalesCommissions.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListSalesCommissionSettings

- **Auth**: `options.BasicAuth`
- **Signature**: `ListSalesCommissionSettings(ListSalesCommissionSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SellerId`
- **Query params (wire ← C#)**: `live_mode` ← `LiveMode`, `page` ← `Page`, `per_page` ← `PerPage`
- **Returns**: `IReadOnlyList<SaleRepSettings>`
- **Result**: `Task<ApiResult<IReadOnlyList<SaleRepSettings>, RawError>> ListSalesCommissionSettingsAsResult(ListSalesCommissionSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSalesCommissionSettingsRequest` | `src/MaxioAdvancedBilling/Requests/SalesCommissions/ListSalesCommissionSettingsRequest.cs` |
| `SaleRepSettings` | `src/MaxioAdvancedBilling/Models/SaleRepSettings.cs` |

### ListSalesReps

- **Auth**: `options.BasicAuth`
- **Signature**: `ListSalesReps(ListSalesRepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SellerId`
- **Query params (wire ← C#)**: `live_mode` ← `LiveMode`, `page` ← `Page`, `per_page` ← `PerPage`
- **Returns**: `IReadOnlyList<ListSaleRepItem>`
- **Result**: `Task<ApiResult<IReadOnlyList<ListSaleRepItem>, RawError>> ListSalesRepsAsResult(ListSalesRepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSalesRepsRequest` | `src/MaxioAdvancedBilling/Requests/SalesCommissions/ListSalesRepsRequest.cs` |
| `ListSaleRepItem` | `src/MaxioAdvancedBilling/Models/ListSaleRepItem.cs` |

### ReadSalesRep

- **Auth**: `options.BasicAuth`
- **Signature**: `ReadSalesRep(ReadSalesRepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SellerId`, `SalesRepId`
- **Query params (wire ← C#)**: `live_mode` ← `LiveMode`, `page` ← `Page`, `per_page` ← `PerPage`
- **Returns**: `SaleRep`
- **Result**: `Task<ApiResult<SaleRep, RawError>> ReadSalesRepAsResult(ReadSalesRepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ReadSalesRepRequest` | `src/MaxioAdvancedBilling/Requests/SalesCommissions/ReadSalesRepRequest.cs` |
| `SaleRep` | `src/MaxioAdvancedBilling/Models/SaleRep.cs` |

