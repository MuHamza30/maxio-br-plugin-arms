# PickASpot

## `PUT /public/v{version}/pickaspot/v1/reservation/{pathInfo}` (`UpdateReservation`)

- **loud**, auth/-: The request has no user token in the authorization header → outcome not stated. **Do:** Send a user token in the authorization header. Also: `CreateReservation`, `DeleteReservation`, `AddAppointment`. *(spec `spec/mindbody-public-api-v6.json`; `UpdateReservation.1`)*

## `POST /public/v{version}/pickaspot/v1/reservation/{pathInfo}` (`CreateReservation`)

- **loud**, order/-: The client's class visit does not exist yet → outcome not stated. **Do:** Book the client into the class first, then send that visit's Id as ReservationExternalId. *(spec `spec/mindbody-public-api-v6.json`; `CreateReservation.1`)*
- **loud**, auth/-: The request has no user token in the authorization header → outcome not stated. **Do:** Send a user token in the authorization header. Also: `UpdateReservation`, `DeleteReservation`, `AddAppointment`. *(spec `spec/mindbody-public-api-v6.json`; `UpdateReservation.1`)*
- **silent**, -/values: AutoConfirm is not sent → The reservation is not confirmed automatically. **Do:** Send AutoConfirm true when the reservation must be confirmed at once. *(spec `spec/mindbody-public-api-v6.json`; `CreateReservation.2`)*
- **silent**, -/values: AutoAssignSpot is true → The SpotNumber sent is overridden and a spot is assigned automatically. **Do:** Leave AutoAssignSpot false when the client must get the SpotNumber they chose. *(spec `spec/mindbody-public-api-v6.json`; `CreateReservation.3`)*

## `DELETE /public/v{version}/pickaspot/v1/reservation/{pathInfo}` (`DeleteReservation`)

- **loud**, auth/-: The request has no user token in the authorization header → outcome not stated. **Do:** Send a user token in the authorization header. Also: `UpdateReservation`, `CreateReservation`, `AddAppointment`. *(spec `spec/mindbody-public-api-v6.json`; `UpdateReservation.1`)*
