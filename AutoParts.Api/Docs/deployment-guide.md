# AutoPartsPlatform Deployment Guide

Stage 19Y audited the backend and frontend for production-like deployment. This
guide documents the current configuration surface and the checks required before
go-live.

## Backend Environment

Required production settings:

```env
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection=Host=<db-host>;Port=5432;Database=<db-name>;Username=<db-user>;Password=<db-password>;Ssl Mode=Require;Trust Server Certificate=true

Jwt__Issuer=AutoPartsPlatform
Jwt__Audience=AutoPartsPlatform.Client
Jwt__SecretKey=<at-least-32-random-characters>
Jwt__AccessTokenMinutes=15
Jwt__RefreshTokenDays=7

AuthCookies__Secure=true
AuthCookies__SameSite=None
Cors__AllowedOrigins__0=https://app.example.com

DemoSeed__Enabled=false
SeedOptions__EnableDemoSeed=false
SeedOptions__ResetUserGeneratedDataOnStartup=false
SeedDataOnStartup=false
```

`Jwt__SecretKey` is the actual project key name. Do not use `Jwt__Key`.

If the frontend and backend are same-site subdomains and the browser flow works
with it, `AuthCookies__SameSite=Lax` can be acceptable. For separate domains,
use `SameSite=None` and `Secure=true`.

## Admin Bootstrap and Seed Mode

Default production configuration has:

- `AdminBootstrap__Enabled=false`
- `DemoSeed__Enabled=false`
- `SeedOptions__EnableDemoSeed=false`
- `SeedOptions__ResetUserGeneratedDataOnStartup=false`
- `SeedDataOnStartup=false`

Development-only admin bootstrap and demo seed are skipped outside Development
by code. If bootstrap is temporarily enabled in Development, set
`AdminBootstrap__Password` from an environment secret and disable it after the
account is created.

### Seed policy (Stage 19Z-Fix)

There are two independent seeders:

- **Master/catalog seed** (`DataSeeder`, `SeedDataOnStartup=true`): idempotent
  foundation data only — languages, currencies, cities, the full vehicle
  catalog (brands, models, generations, body codes, engine codes), the part
  catalog (categories, subcategories, AZ/RU/EN name translations, search
  aliases), lookup types, promotion packages, and system settings. It **never**
  creates users, sellers, listings, part requests, offers, conversations,
  messages, notifications, or payments. Because it is user/marketplace-free it
  is safe to run in any environment; it matches records by slug/code and
  updates names/translations/aliases in place, so re-running never duplicates
  rows and never deletes data. To load or refresh catalog data in production,
  run once with `SeedDataOnStartup=true`, then set it back to `false`.
- **Demo marketplace seed** (`DemoSeedService`): opt-in and Development-only.
  It runs only when the app is in the `Development` environment **and**
  `DemoSeed__Enabled=true` or `SeedOptions__EnableDemoSeed=true`. It is the only
  code path that creates demo users (`demo.customer`, `demo.seller`,
  `demo.admin`), demo sellers/listings/requests/offers/messages/notifications/
  payments. With the defaults above it never runs, so production and a default
  local run start with catalog + admin only.

Catalog category/subcategory names are DB-driven through the seed and
`EntityTranslation` rows (`nameTranslations`). They are **not** stored in
frontend dictionary files or backend `.resx`. Frontend dictionaries hold static
UI labels only; backend `.resx` holds validation/error/static backend messages
only.

Admin accounts are config-driven: no admin is seeded unless
`AdminBootstrap__Enabled=true` with `AdminBootstrap__Email`/`__Password` set
from environment secrets. No default or weak admin credentials are seeded.

### Resetting a local database

The seed never deletes data. To wipe old demo data from a local database, reset
it manually and re-seed catalog only:

```bash
# From the AutoParts.Api project directory
dotnet ef database drop --project ../AutoParts.Data --startup-project . --force
dotnet ef database update --project ../AutoParts.Data --startup-project .
# Then start once with catalog seed enabled (demo stays disabled):
SeedDataOnStartup=true dotnet run
# After the first successful run, set SeedDataOnStartup=false again.
```

To also load demo marketplace data in Development, additionally set
`SeedOptions__EnableDemoSeed=true` for that run.

### Development user-generated data reset (Stage 19Z-Cleanup)

For local manual testing, the API has an explicit hard-delete reset service:

```json
{
  "SeedOptions": {
    "EnableDemoSeed": false,
    "ResetUserGeneratedDataOnStartup": true
  }
}
```

Safety rules:

- runs only when `IHostEnvironment.IsDevelopment()` is true
- skipped unless `SeedOptions:ResetUserGeneratedDataOnStartup=true`
- default is `false` in both base and Development settings
- no production endpoint or normal admin delete-all control is exposed
- set the flag back to `false` immediately after one successful reset run

The reset deletes non-admin users, seller profiles/branches/hours/brands/status
history, listings/images/contacts/favorites/views/status history/promotions,
part requests/images/status history, seller offers/images, conversations,
participants/messages/attachments, notifications, payment transactions,
reports/status history, ad campaigns, seller subscriptions, refresh tokens,
OTP rows, non-admin login/activity rows, and old admin/audit log rows.

It preserves catalog and configuration data: languages, currencies, cities,
vehicle brands/models/generations/body codes/engine codes, part categories,
subcategories, aliases/translations, seller profile types, payment providers,
promotion packages, ad placements, report reason types, system settings, and
configured admin users/admin bootstrap behavior.

After reset, run once more with the flag back to `false` and confirm the log says
`Development data reset is disabled.`

Stage 19Z-Polish clean-state verification should show zero user-generated
marketplace rows after the reset (`non_admin_users`, sellers, listings,
requests, offers, conversations/messages, notifications, payments, reports)
while catalog/lookup rows remain populated. Public smoke checks should include
desktop and mobile visits to `/`, `/listings`, `/requests`, `/sellers`, and
guest listing creation, with no corrupted public text and no horizontal
overflow.

## CORS, Cookies, and CSRF

Credentialed CORS is enabled only for configured origins. Wildcard origins are
rejected at startup because cookies and `AllowCredentials()` are used.

Production example:

```env
Cors__AllowedOrigins__0=https://app.example.com
```

Browser auth uses HttpOnly access and refresh cookies. The `XSRF-TOKEN` cookie
is intentionally readable so the frontend can send it as `X-XSRF-TOKEN` on
unsafe requests. Logout clears auth and XSRF cookies.

Public anonymous endpoints intentionally include public reads plus guest listing
and part-request creation. Authenticated unsafe requests require XSRF unless
explicitly exempted, such as `/api/auth/login`, `/api/auth/register`, and
SignalR negotiate.

## Storage

Current storage settings use the `FileStorage` section:

```env
FileStorage__Provider=Local
FileStorage__RootPath=uploads
FileStorage__PublicBasePath=/uploads
FileStorage__MaxImageSizeBytes=5242880
FileStorage__MaxFileSizeBytes=10485760
```

Supported scopes:

- `listing-images`
- `seller-logos`
- `seller-covers`
- `part-request-images`
- `seller-offer-images`
- `message-attachments`
- `admin-content`

Images allow JPEG, PNG, WebP, and GIF. Message attachments additionally allow
PDF. File signatures and configured size limits are checked.

Local uploads are not suitable for stateless deployment unless persistent disk
or a mounted volume is configured. Production options:

- Render persistent disk or equivalent mounted volume
- Cloudflare R2 using the S3-compatible settings in `storage-r2.md`
- S3-compatible object storage with a public base URL

Never commit `FileStorage__S3__AccessKey` or `FileStorage__S3__SecretKey`.

## Database and Migrations

Build and migration readiness commands:

```bash
dotnet restore
dotnet build AutoPartsPlatform.slnx
dotnet ef database update --project AutoParts.Data --startup-project AutoParts.Api --context AutoPartsDbContext
dotnet publish AutoParts.Api/AutoParts.Api.csproj -c Release -o ./publish
```

The design-time factory reads `ConnectionStrings__DefaultConnection` when
present. Use the production connection string only from environment variables or
the deployment platform secret store.

## Health, Logging, and OpenAPI

Health endpoint:

```txt
GET /health
```

The health check verifies the app and database connectivity.

OpenAPI and Scalar are mapped only in Development. Request logging records
method, path, status, elapsed time, correlation ID, safe user ID, and remote IP.
It does not log bodies, cookies, authorization headers, query strings, passwords,
or storage keys. Production exception responses hide stack traces and return the
safe error envelope.

## Frontend Environment

Required production settings:

```env
NEXT_PUBLIC_API_BASE_URL=https://api.example.com
NEXT_PUBLIC_SIGNALR_BASE_URL=https://api.example.com
NEXT_PUBLIC_APP_URL=https://app.example.com
NEXT_PUBLIC_DEFAULT_LANGUAGE=az
```

The frontend uses HttpOnly cookies with `withCredentials`; it does not store JWTs
in `localStorage` or `sessionStorage`. Only `autoparts.ui.language` is stored in
localStorage.

In production builds, missing API base URL no longer falls back to localhost.
Set `NEXT_PUBLIC_API_BASE_URL` explicitly for split frontend/backend deployment.

## Frontend Build

```bash
cd AutoParts.Admin
npm ci
npm run lint
npm run build
npm start
```

## Backend Runtime Smoke

After deployment:

```bash
curl https://api.example.com/health
curl https://api.example.com/api/catalog/cities
```

Then run the manual checklist in `production-smoke-checklist.md`.
