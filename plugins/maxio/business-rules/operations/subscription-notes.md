# Subscription Notes

## `POST /subscriptions/{subscription_id}/notes.json` (`createSubscriptionNote`)

- **loud**, other/errors: The note body is blank → 422 "Body: cannot be blank.". **Do:** Send a note body that is not empty. Also: `updateSubscriptionNote`. *(spec `spec/openapi.yaml`; `createSubscriptionNote.2`)*
- **silent**, -/other: A subscription note is written → It is never shown to the customer and stays for internal reference. **Do:** Use subscription notes for internal records only, never to tell the customer something. Also: `updateSubscriptionNote`. *(spec `spec/openapi.yaml`; `createSubscriptionNote.1`)*

## `GET /subscriptions/{subscription_id}/notes.json` (`listSubscriptionNotes`)

- **loud**, other/errors: page is below 1 → 422 "invalid page: -1". **Do:** Send page numbers from 1 up. *(spec `spec/openapi.yaml`; `listSubscriptionNotes.1`)*

## `PUT /subscriptions/{subscription_id}/notes/{note_id}.json` (`updateSubscriptionNote`)

- **loud**, other/errors: The note body is blank → 422 "Body: cannot be blank.". **Do:** Send a note body that is not empty. Also: `createSubscriptionNote`. *(spec `spec/openapi.yaml`; `createSubscriptionNote.2`)*
- **silent**, -/other: A subscription note is written → It is never shown to the customer and stays for internal reference. **Do:** Use subscription notes for internal records only, never to tell the customer something. Also: `createSubscriptionNote`. *(spec `spec/openapi.yaml`; `createSubscriptionNote.1`)*
