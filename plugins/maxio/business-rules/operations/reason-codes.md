# Reason Codes

## `POST /reason_codes.json` (`createReasonCode`)

- **loud**, other/errors: code is already used by another reason code → 422 "Code: This code is already in use.". **Do:** List the existing reason codes and pick a code none of them uses. Also: `updateReasonCode`. *(spec `spec/openapi.yaml`; `createReasonCode.1`)*
- **loud**, -/errors: code is blank → 422 "Code: cannot be blank.". **Do:** Send a non-empty code. *(spec `spec/openapi.yaml`; `createReasonCode.2`)*
- **loud**, -/errors: description is blank → 422 "Description: cannot be blank.". **Do:** Send a non-empty description. *(spec `spec/openapi.yaml`; `createReasonCode.3`)*
- **silent**, -/lists: Reason codes are listed → They appear in the order of their position. **Do:** Set position on each reason code to control the order they are listed in. Also: `listReasonCodes`, `updateReasonCode`. *(spec `spec/components/schemas/Create-Reason-Code.yaml`; spec `spec/components/schemas/Update-Reason-Code.yaml`; `listReasonCodes.2`)*

## `GET /reason_codes.json` (`listReasonCodes`)

- **loud**, -/errors: page is 0 → 422 "invalid page: 0". **Do:** Start paging at page 1. *(spec `spec/openapi.yaml`; `listReasonCodes.1`)*
- **silent**, -/lists: Reason codes are listed → They appear in the order of their position. **Do:** Set position on each reason code to control the order they are listed in. Also: `createReasonCode`, `updateReasonCode`. *(spec `spec/components/schemas/Create-Reason-Code.yaml`; spec `spec/components/schemas/Update-Reason-Code.yaml`; `listReasonCodes.2`)*
- **silent**, -/lists: page is past the last page of results → An empty result set is returned. **Do:** Stop paging when a page comes back empty. Also: `listWebhooks`, `listEvents`, `listSubscriptionEvents`, `readEventsCount`, `listSegmentsForPricePoint`, `listExportedProformaInvoices`, `listExportedInvoices`, `listExportedSubscriptions`, `listMrrMovements`, `listMrrPerSubscription`, `listMetafields`, `listMetadata`, `listMetadataForResourceType`, `listComponentPricePoints`, `listAllComponentPricePoints`, `listCouponsForProductFamily`, `listCoupons`, `listCouponSubcodes`, `listOffers`, `listProducts`, `listProductsForProductFamily`, `listComponents`, `listComponentsForProductFamily`, `listAllProductPricePoints`, `listProductPricePoints`, `listInvoices`, `listInvoiceEvents`, `listCreditNotes`, `listConsolidatedInvoiceSegments`, `listProformaInvoices`, `listSubscriptionComponentsForSite`, `listUsages`, `listAllocations`. *(spec `spec/components/parameters/page.yaml`; `listWebhooks.5`)*

## `PUT /reason_codes/{reason_code_id}.json` (`updateReasonCode`)

- **loud**, other/errors: code is already used by another reason code → 422 "Code: This code is already in use.". **Do:** List the existing reason codes and pick a code none of them uses. Also: `createReasonCode`. *(spec `spec/openapi.yaml`; `createReasonCode.1`)*
- **silent**, -/lists: Reason codes are listed → They appear in the order of their position. **Do:** Set position on each reason code to control the order they are listed in. Also: `listReasonCodes`, `createReasonCode`. *(spec `spec/components/schemas/Create-Reason-Code.yaml`; spec `spec/components/schemas/Update-Reason-Code.yaml`; `listReasonCodes.2`)*

## `DELETE /reason_codes/{reason_code_id}.json` (`deleteReasonCode`)

- **silent**, -/side-effects: A reason code is deleted → It is removed at once and cannot be restored. **Do:** Confirm before deleting a reason code, since the deletion cannot be undone. *(spec `spec/openapi.yaml`; `deleteReasonCode.1`)*
