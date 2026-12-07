# Offers

## `POST /offers.json` (`createOffer`)

- **loud**, other/other: product_price_point_id is not a price point of product_id → outcome not stated. **Do:** Send a product_price_point_id that belongs to the offer's product_id. *(spec `spec/openapi.yaml`; `createOffer.2`)*
- **loud**, other/errors: A component in components is an On/Off component and its starting_quantity is not 0 or 1 → 422 "starting_quantity for an On/Off component can only be '1' or '0'". **Do:** Send starting_quantity 0 or 1 for On/Off components in an offer. *(spec `spec/openapi.yaml`; `createOffer.3`)*
- **silent**, -/values: product_price_point_id is not sent → The offer uses the product's default price point. **Do:** Send product_price_point_id when the offer must use a price point other than the product's default. *(spec `spec/openapi.yaml`; `createOffer.1`)*

## `GET /offers.json` (`listOffers`)

- **loud**, -/errors: page is below 1 → 422 "invalid page: -1". **Do:** Start paging at page 1. *(spec `spec/openapi.yaml`; `listOffers.1`)*
- **silent**, -/lists: page is past the last page of results → An empty result set is returned. **Do:** Stop paging when a page comes back empty. Also: `listWebhooks`, `listEvents`, `listSubscriptionEvents`, `readEventsCount`, `listSegmentsForPricePoint`, `listExportedProformaInvoices`, `listExportedInvoices`, `listExportedSubscriptions`, `listMrrMovements`, `listMrrPerSubscription`, `listMetafields`, `listMetadata`, `listMetadataForResourceType`, `listComponentPricePoints`, `listAllComponentPricePoints`, `listCouponsForProductFamily`, `listCoupons`, `listCouponSubcodes`, `listReasonCodes`, `listProducts`, `listProductsForProductFamily`, `listComponents`, `listComponentsForProductFamily`, `listAllProductPricePoints`, `listProductPricePoints`, `listInvoices`, `listInvoiceEvents`, `listCreditNotes`, `listConsolidatedInvoiceSegments`, `listProformaInvoices`, `listSubscriptionComponentsForSite`, `listUsages`, `listAllocations`. *(spec `spec/components/parameters/page.yaml`; `listWebhooks.5`)*
