# AutoParts Admin

Admin panel frontend for `AutoPartsPlatform`.

## Stack

- Next.js App Router
- TypeScript
- Tailwind CSS
- shadcn/ui
- Axios
- TanStack Query
- React Hook Form
- Zod
- Sonner
- Lucide React
- Microsoft SignalR client

## Local Setup

```bash
npm install
cp .env.local.example .env.local
npm run dev
```

Set the backend URL in `.env.local`:

```env
NEXT_PUBLIC_API_BASE_URL=http://localhost:5000
NEXT_PUBLIC_SIGNALR_BASE_URL=http://localhost:5000
```

If the local API is running on the smoke-test port, use:

```env
NEXT_PUBLIC_API_BASE_URL=http://localhost:5120
NEXT_PUBLIC_SIGNALR_BASE_URL=http://localhost:5120
```

## Admin Login Flow

The login page posts to:

```txt
POST /api/auth/login
```

The backend expects `{ login, password }`. The form uses an email field and maps it to `login`.

On successful admin login:

- auth cookies are set by the API
- the app redirects to `/admin`
- protected API calls send cookies with `withCredentials`
- unsafe requests send the readable `XSRF-TOKEN` cookie as the `X-XSRF-TOKEN` header
- `401` responses attempt `/api/auth/refresh`; if refresh fails, admin routes redirect to `/admin/login` and customer account routes redirect to `/login`

JWT values are not stored in localStorage or sessionStorage. Legacy token keys are cleared automatically during auth flows.

## Implemented Pages

- `/` redirects to `/admin/login`
- `/admin/login`
- `/admin`
- `/admin/users`
- `/admin/listings`
- `/admin/sellers`
- `/admin/payments`
- `/admin/reports`
- `/admin/settings`
- `/admin/localization`
- `/admin/seo`
- `/admin/logs`

The admin shell includes navigation links for:

- Users
- Listings
- Sellers
- Payments
- Reports
- Settings
- Localization
- SEO
- Logs

Stage 18A implemented the admin shell and dashboard.

Stage 18B implemented Admin Users:

- latest users
- search
- detail sheet
- role change
- block/unblock

Stage 18C implemented Admin Listings:

- moderation list
- status filters
- listing detail preview
- approve/reject/block dialogs

Stage 18D implemented Admin Sellers:

- seller moderation list
- status filters
- seller detail preview
- approve/reject/block dialogs

Stage 18E implemented Admin Payments:

- provider overview
- transaction list
- status filter
- transaction detail
- payment status change dialog

Stage 18F implemented Admin Reports:

- pending reports list
- report detail preview
- report status change

Stage 18G implemented Admin Settings:

- settings list
- search/filter
- edit dialog

Stage 18G implemented Admin Logs:

- logs list
- log detail preview

Stage 18H implemented Admin Localization:

- entity translation lookup by entity name, entity ID, and language ID
- entity translation create/edit/delete using supported backend routes
- static content lookup by code
- static content translation save for existing static content

Stage 18H implemented Admin SEO:

- SEO metadata lookup by page code, optional language ID, and optional entity key
- SEO metadata create/edit using supported backend routes
- metadata table and edit dialog

Stage 18I polished the admin UI:

- listing and seller moderation images use the shared admin image component
- local backend image hosts are configured for Next image handling
- status badges cover the current admin roles and moderation/payment/report states
- shared format helpers handle invalid dates, invalid currencies, booleans, and text truncation
- localization and SEO remain lookup-first screens because broad backend list endpoints are not available yet

Stage 19A started the public frontend:

- `/` public home page
- public header/footer
- latest listings section
- featured/VIP section
- latest sellers section
- marketplace hero/search UI

Stage 19B added public listings browsing:

- `/listings`
- listing search/results
- filters
- listing detail page
- homepage search navigation

Stage 19C added public sellers browsing:

- `/sellers`
- seller directory
- seller detail page
- seller cards link to detail
- listing detail seller mini-card links to seller page where possible

Stage 19D started public customer auth:

- `/login`
- `/register`
- `/account`
- customer protected account shell
- public header auth state
- logout flow

Stage 19E added public customer favorites:

- `/account/favorites`
- favorites API/hooks
- favorite button on listing cards/detail
- guest login-required flow
- customer remove favorite flow

Stage 19E-UI polished the public/customer marketplace UI:

- redesigned public header with compact nav, stronger brand styling, and AZ/RU/EN language placeholder
- polished login/register pages with marketplace-style auth cards
- compact public footer/auth layout
- i18n-ready public text dictionary
- polished listing/seller/favorite cards
- polished account/favorites customer UI

Stage 19E-UI-Fix refined the public/auth design:

- redesigned login/register pages with a cleaner professional marketplace style
- removed the large public footer from auth pages
- cleaned public header visual style around navy/blue with red reserved for the listing CTA
- clarified seller registration model: normal user first, seller application later
- preserved favorites, auth, and admin behavior

Stage 19E-SEC hardened auth:

- moved browser auth to HttpOnly access and refresh cookies
- removed frontend JWT storage and Bearer injection
- added `withCredentials` API calls and refresh retry
- added double-submit CSRF protection with `XSRF-TOKEN` and `X-XSRF-TOKEN`
- kept backend Bearer support for compatibility clients

## Backend Integration

Current dashboard call:

```txt
GET /api/admin/dashboard/summary
```

SignalR package is installed for later realtime admin notifications and messaging features. No SignalR UI is implemented in this stage.

## Next Stages

- Part request creation UI
- Messaging UI
- Customer profile edit
- Seller dashboard
- Real seller application form
- Full AZ/RU/EN language switching
- Localization and SEO list endpoints if the backend adds broad search/pagination
- Notification bell integration
- SignalR admin realtime updates
- Deployment
