# Middleware and Observability

## Middleware order

The API foundation middleware is applied in this order:

1. Global exception handling
2. Correlation ID
3. Request logging
4. Security headers
5. Response compression
6. Request localization
7. HTTPS redirection
8. Static upload files
9. Routing
10. CORS
11. Rate limiting
12. Authentication
13. Authorization
14. Development OpenAPI/Scalar mappings
15. Health checks

Controllers and SignalR hubs are mapped from `Program.cs` after the API foundation is configured.

## Correlation ID

Clients may send `X-Correlation-ID`.

The server accepts the incoming value only when it is non-empty, at most 128 characters, and contains no control characters. Unsafe or missing values are replaced with a generated ID. The selected value is stored in `HttpContext.Items["CorrelationId"]` and returned on every response as `X-Correlation-ID`.

## Request logging

Request logs include:

- HTTP method
- Path without query string
- Status code
- Elapsed milliseconds
- Correlation ID
- Authenticated user ID when available
- Remote IP address

Request logging intentionally does not log request bodies, authorization headers, cookies, JWTs, refresh tokens, upload payloads, payment payloads, passwords, secret keys, or query strings. This avoids leaking `access_token` values used by SignalR negotiation.

## Sensitive data rules

Do not log:

- `Authorization` headers
- `access_token`, `token`, `refreshToken`, `password`, `secret`, or `key` query/body values
- R2/S3 access keys or secret keys
- Auth request bodies
- Upload bodies
- Payment request bodies

## Security headers

The security headers middleware adds:

- `X-Content-Type-Options: nosniff`
- `X-Frame-Options: DENY`
- `Referrer-Policy: no-referrer`
- `X-XSS-Protection: 0`
- A restrictive `Permissions-Policy`

A complex CSP is intentionally not enabled yet so Scalar, OpenAPI, local uploads, and future frontend hosting are not accidentally broken.

## Rate limits

Rate limiting is applied globally with path-aware buckets:

- `auth`: login, register, refresh
- `upload`: user and admin upload endpoints
- `messaging`: message send, listing conversation start, SignalR negotiate
- `admin`: non-GET admin mutations
- `write`: selected public/user write flows such as part requests, seller offers, payments, and monetization
- `default`: all other endpoints

The limiter partitions by remote IP address and returns `429` with the standard API error shape.

## CORS

Allowed origins come from configuration under `Cors:AllowedOrigins`. Development settings allow local frontend origins. Production should set explicit frontend origins and must not use wildcard origins with credentials.

## Health and OpenAPI

`/health` is mapped and should return `200` when the API is running.

OpenAPI and Scalar are exposed only in Development:

- `/openapi/v1.json`
- `/scalar/v1`

Health responses do not expose secret configuration values.

## SignalR token rule

JWT bearer auth reads the `access_token` query parameter only for `/hubs/messaging`. This supports browser WebSocket clients while preventing query-string tokens from being treated as bearer tokens on normal REST endpoints.
