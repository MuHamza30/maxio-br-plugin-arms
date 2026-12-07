# Advance Invoice

## `POST /subscriptions/{subscription_id}/advance_invoice/issue.json` (`issueAdvanceInvoice`)

- **loud**, state/errors: An advance invoice already exists for the billing period and force is not true → 422 "Advance invoice already exists". **Do:** Read the existing advance invoice first, or send force: true to void and regenerate it. *(spec `spec/openapi.yaml`; `issueAdvanceInvoice.1`)*
- **loud**, state/errors: Nothing is due for the next renewal → 422 "Cannot generate an invoice in advance when nothing is due". **Do:** Skip issuing an advance invoice when nothing is due, for example after previewing a proforma invoice. *(spec `spec/openapi.yaml`; `issueAdvanceInvoice.3`)*
- **loud**, other/errors: The subscription is in a subscription group → 422 "Cannot generate an invoice in advance for subscription in the group". **Do:** Do not issue advance invoices for subscriptions in a group. *(spec `spec/openapi.yaml`; `issueAdvanceInvoice.4`)*
- **loud**, state/errors: The subscription is not active → 422 "Cannot generate an invoice in advance for inactive subscription". **Do:** Issue advance invoices only for active subscriptions. *(spec `spec/openapi.yaml`; `issueAdvanceInvoice.5`)*
- **loud**, other/errors: The subscription uses calendar billing → 422 "Cannot generate an invoice in advance for a calendar billing subscription". **Do:** Do not issue advance invoices for calendar billing subscriptions. *(spec `spec/openapi.yaml`; `issueAdvanceInvoice.6`)*
- **loud**, other/errors: The subscription is a prepaid subscription → 422 "Cannot generate an invoice in advance for a prepaid subscription". **Do:** Do not issue advance invoices for prepaid subscriptions. *(spec `spec/openapi.yaml`; `issueAdvanceInvoice.7`)*
- **loud**, state/errors: The subscription renews within the next hour → 422 "Cannot generate an invoice in advance within an hour of renewal". **Do:** Issue an advance invoice more than an hour before the renewal. *(spec `spec/openapi.yaml`; `issueAdvanceInvoice.8`)*
- **loud**, other/errors: The subscription uses the site level exchange rate → 422 "Cannot generate an invoice in advance for a subscription using the site level exchange rate". **Do:** Do not issue advance invoices for subscriptions that use the site level exchange rate. *(spec `spec/openapi.yaml`; `issueAdvanceInvoice.9`)*
- **loud**, other/errors: The subscription uses prepaid components → 422 "Cannot generate an invoice in advance when a subscription uses prepaid components". **Do:** Do not issue advance invoices for subscriptions with prepaid components. *(spec `spec/openapi.yaml`; `issueAdvanceInvoice.10`)*
- **silent**, state/side-effects: force is true → An existing advance invoice is voided and a new one generated; with none, a new one is generated. **Do:** Send force: true only when the existing advance invoice should be voided and replaced. *(spec `spec/openapi.yaml`; `issueAdvanceInvoice.2`)*
- **silent**, state/other: The subscription's advance invoice has been voided → A new advance invoice can be issued later. **Do:** Issue a new advance invoice after voiding when one is still wanted. Also: `voidAdvanceInvoice`. *(spec `spec/openapi.yaml`; `voidAdvanceInvoice.3`)*

## `POST /subscriptions/{subscription_id}/advance_invoice/void.json` (`voidAdvanceInvoice`)

- **loud**, state/-: The advance invoice does not have an open status → outcome not stated. **Do:** Void only an open advance invoice. *(spec `spec/openapi.yaml`; `voidAdvanceInvoice.1`)*
- **silent**, -/side-effects: An advance invoice is voided → Prepayments and credits applied to it are returned to the subscription. **Do:** Expect the prepayments and credits applied to a voided advance invoice to be back on the subscription. *(spec `spec/openapi.yaml`; `voidAdvanceInvoice.2`)*
- **silent**, state/other: The subscription's advance invoice has been voided → A new advance invoice can be issued later. **Do:** Issue a new advance invoice after voiding when one is still wanted. Also: `issueAdvanceInvoice`. *(spec `spec/openapi.yaml`; `voidAdvanceInvoice.3`)*
