# Admin Bootstrap

This feature is development-only.

Default committed config:

```txt
AdminBootstrap:Enabled=false
```

Do not commit real admin credentials.

Recommended local setup:

- Ensure `AutoParts.Api/appsettings.Development.json` is ignored and untracked by Git.
- Put local values there, or use environment variables.

Environment variables:

```txt
AdminBootstrap__Enabled=true
AdminBootstrap__Email=admin@example.com
AdminBootstrap__Password=<local-password>
AdminBootstrap__FullName=System Administrator
AdminBootstrap__Role=SuperAdmin
```

Allowed roles are `Admin` and `SuperAdmin`.

Never enable this in production.
Never expose admin creation as an API endpoint.
