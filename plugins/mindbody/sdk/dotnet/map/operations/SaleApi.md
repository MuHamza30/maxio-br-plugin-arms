<!-- Generated file — do not edit; regenerated with the SDK. -->

# SaleApi — operations

Accessor: `client.SaleApi` · Source: `src/MindbodyPublicApi/Api/SaleApi.cs` · 25 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CheckoutShoppingCart

- **Auth**: `options.ApiKey`
- **Signature**: `CheckoutShoppingCart(CheckoutShoppingCartOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CheckoutShoppingCartResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CheckoutShoppingCartOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/CheckoutShoppingCartOperationRequest.cs` |
| `CheckoutShoppingCartRequest` | `src/MindbodyPublicApi/Models/CheckoutShoppingCartRequest.cs` |
| `CheckoutShoppingCartResponse` | `src/MindbodyPublicApi/Models/CheckoutShoppingCartResponse.cs` |

### CompleteCheckoutShoppingCartUsingAlternativePayments

- **Auth**: `options.ApiKey`
- **Signature**: `CompleteCheckoutShoppingCartUsingAlternativePayments(CompleteCheckoutShoppingCartUsingAlternativePaymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CheckoutShoppingCartResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CompleteCheckoutShoppingCartUsingAlternativePaymentsOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/CompleteCheckoutShoppingCartUsingAlternativePaymentsOperationRequest.cs` |
| `CompleteCheckoutShoppingCartUsingAlternativePaymentsRequest` | `src/MindbodyPublicApi/Models/CompleteCheckoutShoppingCartUsingAlternativePaymentsRequest.cs` |
| `CheckoutShoppingCartResponse` | `src/MindbodyPublicApi/Models/CheckoutShoppingCartResponse.cs` |

### GetAcceptedCardTypes

- **Auth**: `options.ApiKey`
- **Signature**: `GetAcceptedCardTypes(GetAcceptedCardTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<string>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAcceptedCardTypesRequest` | `src/MindbodyPublicApi/Requests/SaleApi/GetAcceptedCardTypesRequest.cs` |

### GetAlternativePaymentMethods

- **Auth**: `options.ApiKey`
- **Signature**: `GetAlternativePaymentMethods(GetAlternativePaymentMethodsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.clientId` ← `RequestClientId`, `request.locationId` ← `RequestLocationId`
- **Returns**: `GetAlternativePaymentMethodsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAlternativePaymentMethodsOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/GetAlternativePaymentMethodsOperationRequest.cs` |
| `GetAlternativePaymentMethodsResponse` | `src/MindbodyPublicApi/Models/GetAlternativePaymentMethodsResponse.cs` |

### GetContracts

- **Auth**: `options.ApiKey`
- **Signature**: `GetContracts(GetContractsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestLocationId`
- **Query params (wire ← C#)**: `request.locationId` ← `RequestLocationId`, `request.contractIds` ← `RequestContractIds`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.promoCode` ← `RequestPromoCode`, `request.soldOnline` ← `RequestSoldOnline`, `request.uniqueClientId` ← `RequestUniqueClientId`
- **Returns**: `GetContractsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetContractsOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/GetContractsOperationRequest.cs` |
| `GetContractsResponse` | `src/MindbodyPublicApi/Models/GetContractsResponse.cs` |

### GetCustomPaymentMethods

- **Auth**: `options.ApiKey`
- **Signature**: `GetCustomPaymentMethods(GetCustomPaymentMethodsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`
- **Returns**: `GetCustomPaymentMethodsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetCustomPaymentMethodsOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/GetCustomPaymentMethodsOperationRequest.cs` |
| `GetCustomPaymentMethodsResponse` | `src/MindbodyPublicApi/Models/GetCustomPaymentMethodsResponse.cs` |

### GetGiftCardBalance

- **Auth**: `options.ApiKey`
- **Signature**: `GetGiftCardBalance(GetGiftCardBalanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `barcodeId` ← `BarcodeId`
- **Returns**: `GetGiftCardBalanceResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetGiftCardBalanceRequest` | `src/MindbodyPublicApi/Requests/SaleApi/GetGiftCardBalanceRequest.cs` |
| `GetGiftCardBalanceResponse` | `src/MindbodyPublicApi/Models/GetGiftCardBalanceResponse.cs` |

### GetGiftCards

- **Auth**: `options.ApiKey`
- **Signature**: `GetGiftCards(GetGiftCardsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.ids` ← `RequestIds`, `request.includeCustomLayouts` ← `RequestIncludeCustomLayouts`, `request.limit` ← `RequestLimit`, `request.locationId` ← `RequestLocationId`, `request.offset` ← `RequestOffset`, `request.soldOnline` ← `RequestSoldOnline`
- **Returns**: `GetGiftCardResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetGiftCardsOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/GetGiftCardsOperationRequest.cs` |
| `GetGiftCardResponse` | `src/MindbodyPublicApi/Models/GetGiftCardResponse.cs` |

### GetPackages

- **Auth**: `options.ApiKey`
- **Signature**: `GetPackages(GetPackagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.limit` ← `RequestLimit`, `request.locationId` ← `RequestLocationId`, `request.offset` ← `RequestOffset`, `request.packageIds` ← `RequestPackageIds`, `request.sellOnline` ← `RequestSellOnline`
- **Returns**: `GetPackagesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetPackagesOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/GetPackagesOperationRequest.cs` |
| `GetPackagesResponse` | `src/MindbodyPublicApi/Models/GetPackagesResponse.cs` |

### GetProducts

- **Auth**: `options.ApiKey`
- **Signature**: `GetProducts(GetProductsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.categoryIds` ← `RequestCategoryIds`, `request.limit` ← `RequestLimit`, `request.locationId` ← `RequestLocationId`, `request.offset` ← `RequestOffset`, `request.productIds` ← `RequestProductIds`, `request.searchText` ← `RequestSearchText`, `request.secondaryCategoryIds` ← `RequestSecondaryCategoryIds`, `request.sellOnline` ← `RequestSellOnline`, `request.subCategoryIds` ← `RequestSubCategoryIds`
- **Returns**: `GetProductsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetProductsOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/GetProductsOperationRequest.cs` |
| `GetProductsResponse` | `src/MindbodyPublicApi/Models/GetProductsResponse.cs` |

### GetProductsInventory

- **Auth**: `options.ApiKey`
- **Signature**: `GetProductsInventory(GetProductsInventoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.barcodeIds` ← `RequestBarcodeIds`, `request.limit` ← `RequestLimit`, `request.locationIds` ← `RequestLocationIds`, `request.offset` ← `RequestOffset`, `request.productIds` ← `RequestProductIds`
- **Returns**: `GetProductsInventoryResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetProductsInventoryOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/GetProductsInventoryOperationRequest.cs` |
| `GetProductsInventoryResponse` | `src/MindbodyPublicApi/Models/GetProductsInventoryResponse.cs` |

### GetPurchaseContractStatus

- **Auth**: `options.ApiKey`
- **Signature**: `GetPurchaseContractStatus(GetPurchaseContractStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccessToken`
- **Query params (wire ← C#)**: `accessToken` ← `AccessToken`
- **Returns**: `PurchaseContractResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetPurchaseContractStatusRequest` | `src/MindbodyPublicApi/Requests/SaleApi/GetPurchaseContractStatusRequest.cs` |
| `PurchaseContractResponse` | `src/MindbodyPublicApi/Models/PurchaseContractResponse.cs` |

### GetSales

- **Auth**: `options.ApiKey`
- **Signature**: `GetSales(GetSalesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.endSaleDateTime` ← `RequestEndSaleDateTime`, `request.limit` ← `RequestLimit`, `request.offset` ← `RequestOffset`, `request.paymentMethodId` ← `RequestPaymentMethodId`, `request.saleId` ← `RequestSaleId`, `request.startSaleDateTime` ← `RequestStartSaleDateTime`
- **Returns**: `GetSalesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetSalesOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/GetSalesOperationRequest.cs` |
| `GetSalesResponse` | `src/MindbodyPublicApi/Models/GetSalesResponse.cs` |

### GetServices

- **Auth**: `options.ApiKey`
- **Signature**: `GetServices(GetServicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.classId` ← `RequestClassId`, `request.classScheduleId` ← `RequestClassScheduleId`, `request.hideRelatedPrograms` ← `RequestHideRelatedPrograms`, `request.includeDiscontinued` ← `RequestIncludeDiscontinued`, `request.includeSaleInContractOnly` ← `RequestIncludeSaleInContractOnly`, `request.limit` ← `RequestLimit`, `request.locationId` ← `RequestLocationId`, `request.offset` ← `RequestOffset`, `request.programIds` ← `RequestProgramIds`, `request.sellOnline` ← `RequestSellOnline`, `request.serviceIds` ← `RequestServiceIds`, `request.sessionTypeIds` ← `RequestSessionTypeIds`, `request.staffId` ← `RequestStaffId`
- **Returns**: `GetServicesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetServicesOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/GetServicesOperationRequest.cs` |
| `GetServicesResponse` | `src/MindbodyPublicApi/Models/GetServicesResponse.cs` |

### GetTransactions

- **Auth**: `options.ApiKey`
- **Signature**: `GetTransactions(GetTransactionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `request.clientId` ← `RequestClientId`, `request.limit` ← `RequestLimit`, `request.locationId` ← `RequestLocationId`, `request.offset` ← `RequestOffset`, `request.saleId` ← `RequestSaleId`, `request.status` ← `RequestStatus`, `request.transactionEndDateTime` ← `RequestTransactionEndDateTime`, `request.transactionId` ← `RequestTransactionId`, `request.transactionStartDateTime` ← `RequestTransactionStartDateTime`
- **Returns**: `GetTransactionsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetTransactionsOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/GetTransactionsOperationRequest.cs` |
| `GetTransactionsResponse` | `src/MindbodyPublicApi/Models/GetTransactionsResponse.cs` |

### InitiateCheckoutShoppingCartUsingAlternativePayments

- **Auth**: `options.ApiKey`
- **Signature**: `InitiateCheckoutShoppingCartUsingAlternativePayments(InitiateCheckoutShoppingCartUsingAlternativePaymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `InitiateCheckoutShoppingCartUsingAlternativePaymentsOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/InitiateCheckoutShoppingCartUsingAlternativePaymentsOperationRequest.cs` |
| `InitiateCheckoutShoppingCartUsingAlternativePaymentsRequest` | `src/MindbodyPublicApi/Models/InitiateCheckoutShoppingCartUsingAlternativePaymentsRequest.cs` |

### InitiatePurchaseContractUsingAlternativePayments

- **Auth**: `options.ApiKey`
- **Signature**: `InitiatePurchaseContractUsingAlternativePayments(InitiatePurchaseContractUsingAlternativePaymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `InitiatePurchaseContractUsingAlternativePaymentsRequest` | `src/MindbodyPublicApi/Requests/SaleApi/InitiatePurchaseContractUsingAlternativePaymentsRequest.cs` |
| `InitiatePurchaseContractRequest` | `src/MindbodyPublicApi/Models/InitiatePurchaseContractRequest.cs` |

### PurchaseAccountCredit

- **Auth**: `options.ApiKey`
- **Signature**: `PurchaseAccountCredit(PurchaseAccountCreditOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `PurchaseAccountCreditResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PurchaseAccountCreditOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/PurchaseAccountCreditOperationRequest.cs` |
| `PurchaseAccountCreditRequest` | `src/MindbodyPublicApi/Models/PurchaseAccountCreditRequest.cs` |
| `PurchaseAccountCreditResponse` | `src/MindbodyPublicApi/Models/PurchaseAccountCreditResponse.cs` |

### PurchaseContract

- **Auth**: `options.ApiKey`
- **Signature**: `PurchaseContract(PurchaseContractOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `PurchaseContractResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PurchaseContractOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/PurchaseContractOperationRequest.cs` |
| `PurchaseContractRequest` | `src/MindbodyPublicApi/Models/PurchaseContractRequest.cs` |
| `PurchaseContractResponse` | `src/MindbodyPublicApi/Models/PurchaseContractResponse.cs` |

### PurchaseGiftCard

- **Auth**: `options.ApiKey`
- **Signature**: `PurchaseGiftCard(PurchaseGiftCardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `PurchaseGiftCardResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PurchaseGiftCardOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/PurchaseGiftCardOperationRequest.cs` |
| `PurchaseGiftCardRequest` | `src/MindbodyPublicApi/Models/PurchaseGiftCardRequest.cs` |
| `PurchaseGiftCardResponse` | `src/MindbodyPublicApi/Models/PurchaseGiftCardResponse.cs` |

### ReturnSale

- **Auth**: `options.ApiKey`
- **Signature**: `ReturnSale(ReturnSaleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ReturnSaleResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ReturnSaleOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/ReturnSaleOperationRequest.cs` |
| `ReturnSaleRequest` | `src/MindbodyPublicApi/Models/ReturnSaleRequest.cs` |
| `ReturnSaleResponse` | `src/MindbodyPublicApi/Models/ReturnSaleResponse.cs` |

### UpdateProductPrice

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateProductPrice(UpdateProductPriceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `UpdateProductPriceResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateProductPriceOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/UpdateProductPriceOperationRequest.cs` |
| `UpdateProductPriceRequest` | `src/MindbodyPublicApi/Models/UpdateProductPriceRequest.cs` |
| `UpdateProductPriceResponse` | `src/MindbodyPublicApi/Models/UpdateProductPriceResponse.cs` |

### UpdateProducts

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateProducts(UpdateProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GetProductsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateProductsRequest` | `src/MindbodyPublicApi/Requests/SaleApi/UpdateProductsRequest.cs` |
| `UpdateProductRequest` | `src/MindbodyPublicApi/Models/UpdateProductRequest.cs` |
| `GetProductsResponse` | `src/MindbodyPublicApi/Models/GetProductsResponse.cs` |

### UpdateSaleDate

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateSaleDate(UpdateSaleDateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `UpdateSaleDateResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSaleDateOperationRequest` | `src/MindbodyPublicApi/Requests/SaleApi/UpdateSaleDateOperationRequest.cs` |
| `UpdateSaleDateRequest` | `src/MindbodyPublicApi/Models/UpdateSaleDateRequest.cs` |
| `UpdateSaleDateResponse` | `src/MindbodyPublicApi/Models/UpdateSaleDateResponse.cs` |

### UpdateServices

- **Auth**: `options.ApiKey`
- **Signature**: `UpdateServices(UpdateServicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `UpdateServiceResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateServicesRequest` | `src/MindbodyPublicApi/Requests/SaleApi/UpdateServicesRequest.cs` |
| `UpdateServiceRequest` | `src/MindbodyPublicApi/Models/UpdateServiceRequest.cs` |
| `UpdateServiceResponse` | `src/MindbodyPublicApi/Models/UpdateServiceResponse.cs` |

