# Referral Codes

## `GET /referral_codes/validate.json` (`validateReferralCode`)

- **loud**, -/errors: The referral code is not valid or not applicable within the site → 404 "Referral code is invalid.". **Do:** Validate a referral code a customer enters before signing them up with it, and treat 404 as an invalid code. *(spec `spec/openapi.yaml`; docs `content/introduction/about-the-api/expert-usage.md`; `validateReferralCode.1`)*
