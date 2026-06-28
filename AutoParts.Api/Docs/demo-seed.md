# Development demo seed

The demo seed creates fake data for frontend and API testing. It is disabled by default and only runs when both conditions are true:

- `ASPNETCORE_ENVIRONMENT=Development`
- `DemoSeed:Enabled=true`

The seed runs after the admin bootstrap during API startup. It is idempotent, so repeated startups reuse the same demo users, sellers, listings, requests, payments, reports, and log rows instead of duplicating them.

## Enable locally

Use environment variables for one-off local runs:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:DemoSeed__Enabled = "true"
dotnet run --project AutoParts.Api/AutoParts.Api.csproj
```

Or set the `DemoSeed` block in `AutoParts.Api/appsettings.Development.json`:

```json
"DemoSeed": {
  "Enabled": true,
  "IncludeUsers": true,
  "IncludeListings": true,
  "IncludePartRequests": true,
  "IncludePayments": true,
  "IncludeReports": true
}
```

Keep `Enabled` set to `false` in committed configuration unless a task explicitly needs demo data on startup.

## Demo credentials

All seeded users use the fake development-only password `Demo12345!`.

| Role | Email |
| --- | --- |
| Admin | `demo.admin@autoparts.local` |
| Seller | `demo.seller@autoparts.local` |
| Customer | `demo.customer@autoparts.local` |

## Seeded data

The seed creates prerequisite lookup rows when missing, including AZN currency, Baku and Ganja cities, demo seller profile types, demo brands, a manual payment provider, and report reason types.

When enabled, it adds sample sellers, approved and moderation-state listings, open and closed part requests, seller offers, fake payment transactions, moderation reports, an admin action log entry, and an audit log entry. Image URLs point to `/uploads/demo/...` placeholders and do not reference real external images.

## Options

- `IncludeUsers`: creates or loads the three demo users.
- `IncludeListings`: creates seller profiles and listings.
- `IncludePartRequests`: creates seller profiles, part requests, and seller offers.
- `IncludePayments`: creates fake payment transaction rows.
- `IncludeReports`: creates seller profiles, reports, admin action logs, and audit logs.

If you disable `IncludeUsers`, other seeded rows are still created when possible but may not be associated with demo users unless those users already exist.
