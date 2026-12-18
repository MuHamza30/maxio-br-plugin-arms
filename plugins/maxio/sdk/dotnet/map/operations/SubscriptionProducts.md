<!-- Generated file — do not edit; regenerated with the SDK. -->

# SubscriptionProducts — operations

Accessor: `client.SubscriptionProducts` · Source: `src/MaxioAdvancedBilling/Api/SubscriptionProducts.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MigrateSubscriptionProduct

- **Auth**: `options.BasicAuth`
- **Signature**: `MigrateSubscriptionProduct(MigrateSubscriptionProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `SubscriptionResponse`
- **Result**: `Task<ApiResult<SubscriptionResponse, MigrateSubscriptionProductError>> MigrateSubscriptionProductAsResult(MigrateSubscriptionProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MigrateSubscriptionProductError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MigrateSubscriptionProductRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionProducts/MigrateSubscriptionProductRequest.cs` |
| `SubscriptionProductMigrationRequest` | `src/MaxioAdvancedBilling/Models/SubscriptionProductMigrationRequest.cs` |
| `SubscriptionResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionResponse.cs` |
| `MigrateSubscriptionProductError` | `src/MaxioAdvancedBilling/Errors/MigrateSubscriptionProductError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

### PreviewSubscriptionProductMigration

- **Auth**: `options.BasicAuth`
- **Signature**: `PreviewSubscriptionProductMigration(PreviewSubscriptionProductMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SubscriptionId`
- **Returns**: `SubscriptionMigrationPreviewResponse`
- **Result**: `Task<ApiResult<SubscriptionMigrationPreviewResponse, PreviewSubscriptionProductMigrationError>> PreviewSubscriptionProductMigrationAsResult(PreviewSubscriptionProductMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PreviewSubscriptionProductMigrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorListResponseModel([NotNullWhen(true)] out ErrorListResponseModel? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PreviewSubscriptionProductMigrationRequest` | `src/MaxioAdvancedBilling/Requests/SubscriptionProducts/PreviewSubscriptionProductMigrationRequest.cs` |
| `SubscriptionMigrationPreviewRequest` | `src/MaxioAdvancedBilling/Models/SubscriptionMigrationPreviewRequest.cs` |
| `SubscriptionMigrationPreviewResponse` | `src/MaxioAdvancedBilling/Models/SubscriptionMigrationPreviewResponse.cs` |
| `PreviewSubscriptionProductMigrationError` | `src/MaxioAdvancedBilling/Errors/PreviewSubscriptionProductMigrationError.cs` |
| `ErrorListResponseModel` | `src/MaxioAdvancedBilling/Models/ErrorListResponseModel.cs` |

