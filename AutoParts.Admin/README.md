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

Stage 19F added the seller application flow (customer-to-seller onboarding):

- `/account/seller/apply` — protected store application form (account type,
  store/seller name, city, phone, WhatsApp, email, address, description, and
  optional logo/cover upload). Requires customer auth; unauthenticated access
  redirects to `/login?returnUrl=/account/seller/apply`.
- `/account/seller/status` — application status page handling `none`, `pending`,
  `approved`, `rejected`, `blocked`, and `unknown` states.
- account overview card and customer sidebar entry ("Mağaza müraciəti") that
  reflect the current application state.
- public "Elan yerləşdir" header button now routes guests through login and
  logged-in users into the seller application flow; the apply page itself routes
  pending/approved/blocked profiles to the status page.
- pending-approval onboarding model: new profiles default to `Pending`; admins
  approve/reject from the existing `/admin/sellers` moderation, with no changes
  to admin moderation contracts.
- `src/features/customer-seller-application` holds the types, API, and hooks; the
  feature reuses the protected `my/seller-profile` endpoints and the new
  anonymous `GET /api/catalog/seller-profile-types` lookup.

Backend changes in Stage 19F were minimal and migration-free: the
`my/seller-profile` detail response now also returns `status`, `rejectionReason`,
and `isActive`, and a new anonymous `GET /api/catalog/seller-profile-types`
endpoint was added so the form can resolve a valid `sellerProfileTypeId`.

Not implemented in Stage 19F (deferred to later stages):

- seller dashboard
- seller listing create/edit UI
- part request UI
- messaging UI
- OEM / part-number API integration
- full AZ/RU/EN routing
- deployment

Stage 19G added the seller panel foundation:

- `/seller` approved-seller dashboard
- `/seller/listings` current seller listing overview
- seller protected route group, shell, compact sidebar, and header
- seller status guard using `GET /api/my/seller-profile`
- dashboard stats computed from `GET /api/my/listings?take=100`
- public header and account seller card route approved sellers to `/seller`
- create/edit/delete listing UI intentionally remains disabled/future-only

Known not implemented in Stage 19G:

- seller listing create/edit form
- seller listing image management
- part request UI
- seller offer UI
- messaging UI
- OEM / part-number API integration
- full AZ/RU/EN routing
- deployment

Stage 19H added seller listing create:

- `/seller/listings/create`
- approved seller guard inherited from the seller shell
- catalog-driven listing form using cities, currencies, brands, models,
  generations, body codes, engine codes, part categories, and subcategories
- listing image selection with local previews and upload through
  `POST /api/uploads/listing-images/many`
- protected create flow through `POST /api/my/listings`
- successful create redirects to `/seller/listings`
- created listings enter backend moderation as `PendingApproval`

Stage 19H-FIX-1 corrected listing ownership and dashboard routing:

- `/listings/create` is the public guest listing form.
- `/account/listings` and `/account/listings/create` are the logged-in user
  listing list/create flow.
- `/seller/listings/create` remains the approved seller professional-store flow.
- the public "Elan yerləşdir" button now routes guests to `/listings/create`,
  logged-in users to `/account/listings/create`, and approved sellers to
  `/seller/listings/create`.
- the shared `src/components/listings/listing-create-form.tsx` powers guest,
  user, and seller create modes.
- guest listings submit to `POST /api/listings/guest`; user and seller listings
  submit to `POST /api/my/listings`.
- listing image upload remains `POST /api/uploads/listing-images/many`, with the
  `listing-images` scope allowed for guest listing photos.

Stage 19H-FIX-2 cleaned up dashboard UX and mobile navigation:

- customer dashboard simplified around clear action cards and a primary
  `Elan yerləşdir` CTA
- `/account/listings` polished with mobile-friendly listing cards, readable
  status badges, public detail action, and disabled future edit action
- seller dashboard clarified as a professional store panel with store status,
  listings, new listing, public store page, and future request/message cards
- customer and seller navigation improved for mobile with compact horizontal
  tabs and clear disabled/future states
- public header CTA flow preserved:
  guest -> `/listings/create`, logged-in user -> `/account/listings/create`,
  approved seller -> `/seller/listings/create`

Known not implemented in Stage 19H:

- listing edit UI
- listing image management after create
- part request UI
- seller offer UI
- messaging UI
- OEM / part-number API integration
- full AZ/RU/EN routing
- deployment

Stage 19I added listing edit and image management:

- `/account/listings/{id}/edit` for authenticated users editing their own listings
- `/seller/listings/{id}/edit` for approved sellers editing their own listings
- shared listing form supports create and edit modes for guest, user, and seller
  ownership flows
- edit forms prefill listing fields, contact data, catalog selections,
  price/currency, city, and existing images
- `src/features/listing-management` wraps `GET /api/my/listings/{id}`,
  `PUT /api/my/listings/{id}`, and listing image upload
- existing images can be removed locally before submit; existing and newly
  selected images can be reordered within their groups
- image updates use the backend's full `images` array replacement on
  `PUT /api/my/listings/{id}`; there are no separate image delete/reorder
  endpoints
- `/account/listings` and `/seller/listings` now link `Redaktə et` to the edit
  pages
- delete/deactivate actions remain disabled/not exposed

Known not implemented in Stage 19I:

- guest listing edit
- listing delete/deactivate UI
- part request UI
- seller offer UI
- messaging UI
- OEM / part-number API integration
- full AZ/RU/EN routing
- deployment

Stage 19J added customer part request creation:

- `/account/requests` for authenticated customers to view their own requests
- `/account/requests/create` protected request creation form
- `/requests/create` public shortcut that routes guests to
  `/login?returnUrl=/account/requests/create`
- `src/features/customer-part-requests` wraps `GET /api/part-requests/my`,
  `POST /api/part-requests`, optional request detail, and
  `POST /api/uploads/part-request-images/many`
- request create form includes part details, optional vehicle/catalog fields,
  city, optional maximum budget/currency, contact fields, and image previews
- request images upload first, then submitted as image URLs in the create DTO
- account dashboard and customer sidebar now link to request creation/listing
- public header, homepage CTA, and footer "Sorğu yarat" links are active
- backend DTOs now expose existing `MaxBudget` and `CurrencyId` fields without a
  schema migration

Known not implemented in Stage 19J:

- seller offer UI
- request detail/edit UI
- messaging UI
- OEM / part-number API integration
- full AZ/RU/EN routing
- deployment

Stage 19K added seller offers:

- `/seller/requests` approved-seller request marketplace
- `/seller/requests/{id}` request detail with offer form
- `src/features/seller-requests` wraps open request list, request detail,
  request offers, offer creation, and seller-offer image upload
- approved sellers can view open and offer-received customer part requests
- sellers can send offers with price, currency, message, delivery note, and
  optional images
- seller offer images upload first through
  `POST /api/uploads/seller-offer-images/many`
- seller dashboard and sidebar now link to request opportunities
- customer request cards continue to show offer counts, while customer offer
  detail/comparison stays disabled for a later stage
- backend offer creation now enforces active approved seller ownership, prevents
  offers on the seller's own request, and rejects closed/cancelled/expired
  requests without a schema migration

Known not implemented in Stage 19K:

- customer offer comparison/detail UI
- offer accept/reject flow
- messaging UI
- payment/checkout
- OEM/VIN integration
- full AZ/RU/EN routing
- deployment

## Backend Integration

Current dashboard call:

```txt
GET /api/admin/dashboard/summary
```

SignalR package is installed for later realtime admin notifications and messaging features. No SignalR UI is implemented in this stage.

## Next Stages

- Messaging UI
- Customer profile edit
- Full AZ/RU/EN language switching
- Localization and SEO list endpoints if the backend adds broad search/pagination
- Notification bell integration
- SignalR admin realtime updates
- Deployment
