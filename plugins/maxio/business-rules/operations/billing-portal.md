# Billing Portal

## `POST /portal/customers/{customer_id}/enable.json` (`enableBillingPortalForCustomer`)

- **loud**, state/errors: The Billing Portal is already enabled for the customer → 422 "Portal is already enabled for this customer.". **Do:** Check the customer's portal fields first and skip enabling when the portal is already on. *(spec `spec/openapi.yaml`; `enableBillingPortalForCustomer.2`)*
- **silent**, -/side-effects: auto_invite=1 is sent → An invitation email is sent to the customer; with auto_invite=0 or left out, none is sent. **Do:** Send auto_invite=1 when the customer should be emailed an invitation. *(spec `spec/openapi.yaml`; `enableBillingPortalForCustomer.1`)*
- **silent**, state/side-effects: The customer has been invited to the Billing Portal → A Management URL is added automatically at the bottom of the customer's statements, invoices and receipts. **Do:** Tell the customer that invoices and receipts carry the portal link once invited. *(spec `spec/openapi.yaml`; `enableBillingPortalForCustomer.3`)*
- **silent**, -/values: A Management URL has been issued → It changes periodically and is valid for 65 days only. **Do:** Store the URL with its expires_at and reuse it until then, instead of treating it as permanent. Also: `readBillingPortalLink`. *(spec `spec/openapi.yaml`; `readBillingPortalLink.1`)*

## `GET /portal/customers/{customer_id}/management_link.json` (`readBillingPortalLink`)

- **loud**, limits/errors: More than 15 requests are made for the same customer's URL before new_link_available_at → 429 "Too many requests for this customer's management link". **Do:** Cache the URL, never request it on every page view, and request a new one only after new_link_available_at. *(spec `spec/openapi.yaml`; `readBillingPortalLink.4`)*
- **loud**, state/errors: The Billing Portal is not enabled for the customer → 422 "Billing Portal is not enabled for this customer.". **Do:** Enable the Billing Portal for the customer before requesting the management link. *(spec `spec/openapi.yaml`; `readBillingPortalLink.5`)*
- **silent**, -/values: A Management URL has been issued → It changes periodically and is valid for 65 days only. **Do:** Store the URL with its expires_at and reuse it until then, instead of treating it as permanent. Also: `enableBillingPortalForCustomer`. *(spec `spec/openapi.yaml`; `readBillingPortalLink.1`)*
- **silent**, order/values: An app needs a customer's Management URL → The URL is cryptographically signed with a timestamp, so only one requested through the API is valid. **Do:** Get the Management URL from readBillingPortalLink; never build it. *(spec `spec/openapi.yaml`; `readBillingPortalLink.2`)*
- **silent**, idempotency/values: The management link is requested again for the same customer within 15 days → The same URL is returned; a new one is not generated for 15 days. **Do:** Cache the URL and reuse it rather than requesting a new one within 15 days. *(spec `spec/openapi.yaml`; `readBillingPortalLink.3`)*

## `POST /portal/customers/{customer_id}/invitations/invite.json` (`resendBillingPortalInvitation`)

- **loud**, limits/errors: An invitation is resent 5 times within 30 minutes → 422 "Too many requests for this customer. You can perform 5 requests within 00:30:00.". **Do:** Limit invitation resends to fewer than 5 per customer in any 30 minutes. *(spec `spec/openapi.yaml`; `resendBillingPortalInvitation.1`)*
- **loud**, state/errors: The Billing Portal is already disabled for the customer → 422. **Do:** Check that the customer's Billing Portal is enabled before resending or revoking an invitation. Also: `revokeBillingPortalAccess`. *(spec `spec/openapi.yaml`; `resendBillingPortalInvitation.2`)*
- **loud**, order/errors: The customer does not exist → 404. **Do:** Resend invitations only for customer ids that exist on the site. *(spec `spec/openapi.yaml`; `resendBillingPortalInvitation.3`)*
- **silent**, -/other: The request is made in any format → Only a JSON response is returned. **Do:** Call these endpoints with JSON and parse a JSON response, even in an XML integration. Also: `revokeBillingPortalAccess`. *(spec `spec/openapi.yaml`; `resendBillingPortalInvitation.4`)*

## `DELETE /portal/customers/{customer_id}/invitations/revoke.json` (`revokeBillingPortalAccess`)

- **loud**, state/errors: The Billing Portal is already disabled for the customer → 422. **Do:** Check that the customer's Billing Portal is enabled before resending or revoking an invitation. Also: `resendBillingPortalInvitation`. *(spec `spec/openapi.yaml`; `resendBillingPortalInvitation.2`)*
- **silent**, -/other: The request is made in any format → Only a JSON response is returned. **Do:** Call these endpoints with JSON and parse a JSON response, even in an XML integration. Also: `resendBillingPortalInvitation`. *(spec `spec/openapi.yaml`; `resendBillingPortalInvitation.4`)*
