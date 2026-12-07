# PricingOption

## `POST /public/v{version}/pricingoption/updatepricingoption` (`UpdatePricingOption`)

- **loud**, state/errors: IsThirdPartyDiscountPricing is already true and the request tries to change it → outcome not stated. **Do:** Set IsThirdPartyDiscountPricing to true only when the pricing option will always be sold at third-party discounted rates. *(spec `spec/mindbody-public-api-v6.json`; `UpdatePricingOption.2`)*
- **silent**, -/values: MembershipId, SellAtLocationIds or UseAtLocationIds is not passed → That value is left unchanged. **Do:** Leave out MembershipId, SellAtLocationIds and UseAtLocationIds to keep their current values. *(spec `spec/mindbody-public-api-v6.json`; `UpdatePricingOption.1`)*
- **silent**, -/values: RestrictedMembershipIds is null or empty → The pricing option is not restricted to any membership. **Do:** Send the membership IDs in RestrictedMembershipIds whenever the pricing option must stay restricted to them. *(spec `spec/mindbody-public-api-v6.json`; `UpdatePricingOption.3`)*
