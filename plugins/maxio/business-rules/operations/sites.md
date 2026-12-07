# Sites

## `GET /site.json` (`readSite`)

- **silent**, account-config/values: The site has Relationship invoicing enabled → customer_hierarchy_enabled, whopays_enabled, whopays_default_payer and multi_frequency_enabled are returned; otherwise they are absent. **Do:** Treat those site fields as optional and read them only on Relationship invoicing sites. *(spec `spec/openapi.yaml`; spec `spec/components/schemas/Site.yaml`; `readSite.1`)*

## `POST /sites/clear_data.json` (`clearSite`)

- **loud**, account-config/errors: The site is in live mode, not test mode → 403 "FORBIDDEN". **Do:** Call clearSite only on test-mode sites. *(spec `spec/openapi.yaml`; `clearSite.1`)*
- **silent**, -/side-effects: Site data is cleared → The clearing runs asynchronously, and the data may still exist for a while after the call returns. **Do:** Wait, and check that no products or other records remain, before using the site again, such as in an automated test. *(spec `spec/openapi.yaml`; `clearSite.2`)*
- **silent**, -/side-effects: cleanup_scope is all, its default when not sent → All products, customers and related subscriptions are cleared from the site. **Do:** Send cleanup_scope=customers when the product catalog must be kept. *(spec `spec/components/parameters/cleanup-scope.yaml`; spec `spec/components/schemas/Cleanup-Scope.yaml`; `clearSite.3`)*
- **silent**, -/side-effects: cleanup_scope is customers → Only customers and their subscriptions are cleared, products are kept, and revenue is reset to 0. **Do:** Expect revenue to read 0 after clearing customers. *(spec `spec/components/parameters/cleanup-scope.yaml`; spec `spec/components/schemas/Cleanup-Scope.yaml`; `clearSite.4`)*
- **silent**, order/-: A site moves to production or live mode without its test data cleared → The gateway does not process real money until the site data is cleared. **Do:** Clear the site's test data before taking it live. *(docs `content/introduction/basic-concepts/connected-sites.md`; `clearSite.5`)*
