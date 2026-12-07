# UserToken

## `POST /public/v{version}/usertoken/issue` (`IssueToken`)

- **loud**, -/errors: Username or Password is missing → 400. **Do:** Send both Username and Password. *(spec `spec/mindbody-public-api-v6.json`; `IssueToken.1`)*
- **loud**, auth/errors: The username or password is invalid → 403. **Do:** Get the correct staff username and password before calling again. *(spec `spec/mindbody-public-api-v6.json`; `IssueToken.2`)*
- **loud**, auth/errors: The user is not a staff, owner or admin user → 403. **Do:** Issue staff user tokens only for staff, owner or admin logins. *(spec `spec/mindbody-public-api-v6.json`; `IssueToken.3`)*
- **loud**, auth/errors: The credentials are accepted but the user is not found as staff, owner or admin on the site in the SiteId header → 403 "StaffMemberNotFound". **Do:** Do not retry with the same credentials and SiteId; correct the staff login or the site mapping instead. *(spec `spec/mindbody-public-api-v6.json`; `IssueToken.4`)*
- **silent**, auth/values: A staff user token reaches the end of its lifetime, 24 hours after it is issued → The token expires at the Expires time, in UTC, that IssueToken returned. **Do:** Renew the token with RenewToken (24 hours more from the current expiration, up to 7 renewals) or issue a new one before its Expires time. Also: `background:staff-token-expiry`, `RenewToken`. *(spec `spec/mindbody-public-api-v6.json`; `background.1`)*
- **silent**, -/values: The token's user is an Admin or Owner → User.Id is 0. **Do:** Do not use User.Id as a staff ID when User.Type is Admin or Owner. *(spec `spec/mindbody-public-api-v6.json`; `IssueToken.6`)*

## `POST /public/v{version}/usertoken/renew` (`RenewToken`)

- **loud**, limits/-: The token has already been renewed 7 times → outcome not stated. **Do:** Issue a new token with IssueToken once a token has been renewed 7 times. *(spec `spec/mindbody-public-api-v6.json`; `RenewToken.2`)*
- **silent**, auth/values: A staff user token reaches the end of its lifetime, 24 hours after it is issued → The token expires at the Expires time, in UTC, that IssueToken returned. **Do:** Renew the token with RenewToken (24 hours more from the current expiration, up to 7 renewals) or issue a new one before its Expires time. Also: `background:staff-token-expiry`, `IssueToken`. *(spec `spec/mindbody-public-api-v6.json`; `background.1`)*
- **silent**, -/values: A token is renewed → Its expiry moves to 24 hours after its current expiration. **Do:** Renew the token before it expires; each renewal adds 24 hours to its current expiration. *(spec `spec/mindbody-public-api-v6.json`; `RenewToken.1`)*

## `DELETE /public/v{version}/usertoken/revoke` (`RevokeToken`)

- **silent**, -/side-effects: RevokeToken is called → The user token in the authorization header is revoked. **Do:** Send the token to revoke in the authorization header, and stop using it afterwards. *(spec `spec/mindbody-public-api-v6.json`; `RevokeToken.1`)*
