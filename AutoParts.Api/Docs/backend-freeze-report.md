# Backend Freeze Report

Date: 2026-06-28

## Build status

Final backend build verification passed:

- `dotnet build AutoParts.Core/AutoParts.Core.csproj`: 0 warnings, 0 errors
- `dotnet build AutoParts.Data/AutoParts.Data.csproj`: 0 warnings, 0 errors
- `dotnet build AutoParts.Business/AutoParts.Business.csproj`: 0 warnings, 0 errors
- `dotnet build AutoParts.Api/AutoParts.Api.csproj`: 0 warnings, 0 errors
- `dotnet build AutoPartsPlatform.slnx`: 0 warnings, 0 errors

## Migration status

Applied migrations:

- `20260626234020_InitialCreate`
- `20260627132014_AddPartNameToListing`
- `20260628154600_AddUserNotifications`

`dotnet ef database update --project AutoParts.Data --startup-project AutoParts.Data --context AutoPartsDbContext` reported that no migrations were pending and the database was already up to date.

No migration was created during Stage 17Z.

## Runtime status

The API started successfully in Development with default local settings:

- `/health`: 200
- `/scalar/v1`: 200
- `/openapi/v1.json`: 200

Default config remains disabled/safe:

- `AdminBootstrap:Enabled=false`
- `DemoSeed:Enabled=false`
- `FileStorage:Provider=Local`
- `SeedDataOnStartup=false` in Development

`appsettings.json` uses an empty default connection string and placeholder JWT secret. Git was not available on PATH, so tracked/untracked status for `appsettings.Development.json` could not be verified.

## OpenAPI status

OpenAPI was available and exposed the expected public, protected, and admin route groups.

Notes:

- Catalog categories are exposed as `/api/catalog/part-categories`, not `/api/catalog/categories`.
- Admin reports are exposed through `/api/admin/reports/pending` and `/api/admin/reports/{id}`.
- Admin settings are exposed through `/api/admin/settings/public` and `/api/admin/settings/{key}`.
- Admin uploads are exposed through `/api/admin/uploads/admin-content/single` and `/api/admin/uploads/admin-content/many`.

Sensitive public write checks:

- Public payment status mutation route: not exposed.
- Public localization write route: not exposed; public localization routes are GET-only.
- Public SEO write route: not exposed; public SEO route is GET-only.
- Public admin user/block/role routes without admin prefix: not exposed.
- Public admin upload route without admin prefix: not exposed.

## Public API status

Anonymous smoke tests:

- `GET /api/catalog/brands`: 200
- `GET /api/catalog/part-categories`: 200
- `GET /api/listings/latest`: 200
- `GET /api/listings/search`: 200
- `GET /api/sellers/latest`: 200
- `GET /api/part-requests/open`: 200
- `GET /api/notifications`: 401
- `GET /api/my/listings`: 401
- `GET /api/messaging/conversations`: 401
- `GET /api/admin/dashboard/summary`: 401
- `POST /api/uploads/listing-images/single`: 401
- `POST /hubs/messaging/negotiate`: 401

## Protected API status

Demo customer authentication:

- `POST /api/auth/login`: 200
- `GET /api/auth/me`: 200
- `POST /api/auth/refresh`: 200
- `POST /api/auth/logout`: 200
- `GET /api/auth/me` after logout: 200 with the still-valid access token, which matches the current stateless access-token behavior.

Protected user smoke tests:

- `GET /api/my/listings`: 200
- `GET /api/listings/favorites/my`: 200
- `GET /api/messaging/conversations`: 200
- `GET /api/messaging/unread-count`: 200
- `GET /api/notifications`: 200
- `GET /api/notifications/unread-count`: 200
- `PATCH /api/notifications/read-all`: 200
- `GET /api/admin/dashboard/summary` as normal user: 403

## Seller API status

Demo seller smoke tests:

- `GET /api/my/seller-profile`: 200
- `GET /api/my/seller-profile/{sellerProfileId}/branches`: 200
- `GET /api/my/seller-profile/{sellerProfileId}/working-hours`: 200
- `GET /api/part-requests/open`: 200
- `GET /api/part-requests/my`: 200

`GET /api/part-requests/offers/my` is not part of the current API contract.

## Admin API status

Demo admin smoke tests:

- `GET /api/admin/dashboard/summary`: 200
- `GET /api/admin/users/latest`: 200
- `GET /api/admin/listings/moderation`: 200
- `GET /api/admin/sellers/moderation`: 200
- `GET /api/admin/payments/transactions`: 200
- `GET /api/admin/reports/pending`: 200
- `GET /api/admin/settings/public`: 200
- `GET /api/admin/logs/admin-actions`: 200

No admin mutation smoke test was run during freeze to avoid changing real data.

## Upload status

Authenticated upload smoke tests:

- Valid PNG upload to `POST /api/uploads/listing-images/single`: 200
- Returned URL was relative under `/uploads/...`
- Optimized content type was `image/webp`
- No absolute disk path was returned
- Fake JPEG bytes sent as `image/jpeg`: 400
- Anonymous upload: 401

One local optimized test upload was created under the configured local upload root.

## SignalR status

SignalR negotiate smoke tests:

- Anonymous `POST /hubs/messaging/negotiate`: 401
- Authenticated `POST /hubs/messaging/negotiate?access_token=<token>`: 200

WebSocket event delivery was not tested during freeze; negotiate/auth behavior was verified.

## Notification status

Notification read smoke tests with authenticated user:

- `GET /api/notifications`: 200
- `GET /api/notifications/unread-count`: 200
- `PATCH /api/notifications/read-all`: 200

No new message/offer/moderation/payment notification was triggered during freeze to avoid mutating demo data.

## Security, rate-limit, and logging status

Security smoke tests:

- Invalid auth login attempts eventually returned 429.
- `X-Correlation-ID: test-correlation-123` round-tripped in the response.
- Overly long correlation ID was safely replaced.
- Security headers were present:
  - `X-Content-Type-Options: nosniff`
  - `X-Frame-Options: DENY`
  - `Referrer-Policy: no-referrer`
  - `X-XSS-Protection: 0`
  - `Permissions-Policy`

Request logging middleware logs method, path without query string, status code, elapsed time, correlation ID, safe user ID, and remote IP. It does not log request bodies, Authorization headers, SignalR access tokens, passwords, refresh tokens, R2/S3 keys, or full query strings.

## Known limitations

- Git was not available on PATH, so repository tracking status and config diffs could not be verified locally.
- R2 live verification is still pending.
- Email/push/SMS providers are not implemented.
- Payment webhooks are not implemented.
- Frontend is not implemented yet.
- Deployment is not implemented yet.
- SignalR WebSocket event delivery was not smoke-tested in this freeze pass.
- Notification creation through a fresh business event was not triggered in this freeze pass.

## Freeze rule

After Stage 17Z, backend is considered frozen for frontend integration.

Allowed changes after freeze:

- Bug fixes
- Missing docs
- Frontend-blocking small API fixes

Not allowed without explicit new stage:

- New feature modules
- Schema changes
- Route contract changes
- Auth contract changes

## Next phase

Frontend Admin Panel.
