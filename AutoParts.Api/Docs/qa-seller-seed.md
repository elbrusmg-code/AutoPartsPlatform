# QA Seller Seed

The QA seller seed is a Development-only helper for authenticated seller flow checks. It is disabled by default and never runs outside the `Development` environment.

Enable it locally with environment variables before starting the API:

```powershell
$env:QaSellerSeed__Enabled = "true"
$env:QaSellerSeed__Password = "<local-test-password>"
dotnet run --project AutoParts.Api --launch-profile http
```

Optional overrides:

```powershell
$env:QaSellerSeed__Email = "qa.seller@autoparts.local"
$env:QaSellerSeed__FullName = "QA Stage 22A Seller"
$env:QaSellerSeed__StoreName = "QA Stage 22A Store"
$env:QaSellerSeed__Slug = "qa-stage-22a-store"
```

Safety notes:

- The seed requires `ASPNETCORE_ENVIRONMENT=Development`.
- The seed requires a non-empty `QaSellerSeed__Password`.
- The seed email must use the `@autoparts.local` test domain.
- It creates or repairs only the configured QA test user/profile/listing and does not reset or delete data.
