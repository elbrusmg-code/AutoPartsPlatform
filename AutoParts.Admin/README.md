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

Stage 19O polished notifications and activity UX:

- added `/account/notifications`
- added `/seller/notifications`
- added notification unread badges in customer and seller navigation/header
- added mark read and mark all read flows
- added latest notification and activity cards to customer and seller dashboards
- wired SignalR notification events to React Query refetches
- added offer accepted/rejected seller notifications where the backend can resolve the seller owner

Not implemented in Stage 19O:

- Email/SMS/push notifications
- Notification preferences/settings
- Payment/checkout
- Order creation
- Delivery tracking
- Escrow
- OEM/VIN integration
- Full AZ/RU/EN routing
- Deployment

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

Stage 19L added customer offer comparison:

- `/account/requests/{id}` owner-only request detail with a read-only seller
  offer comparison
- `/account/requests` cards now link to the detail page ("Ətraflı bax" and
  "Təkliflərə bax") instead of showing disabled future actions
- offer cards show seller name/logo, seller city, price, message, delivery note,
  status badge, created date, and offer images, plus a "Satıcıya bax" link to
  `/sellers/{slug}`
- client-side offer sorting (newest, price ascending/descending) and empty/not
  found/permission states
- `src/features/customer-part-requests` gains `getMyPartRequestDetail` /
  `useMyPartRequestDetail` backed by the owner-scoped endpoint
- accept/reject and "Mesaj yaz" actions are shown disabled as future stages
- backend changes were minimal and migration-free: a new owner-checked
  `GET /api/my/part-requests/{id}`, `PartRequestDetailDto.Offers` upgraded to the
  detail shape (adds `deliveryNote`/`images`), and `sellerCityName` added to the
  offer DTOs

Known not implemented in Stage 19L:

- offer accept/reject flow
- messaging UI
- payment/checkout
- OEM/VIN integration
- full AZ/RU/EN routing
- deployment

Stage 19M added messaging UI:

- `/account/messages` and `/account/messages/{id}` for authenticated customers
- `/seller/messages` and `/seller/messages/{id}` for approved sellers
- shared conversation list, conversation detail, message thread, message composer,
  message bubbles, and listing context card components
- `src/features/messaging` wraps conversations, conversation detail, messages,
  send message, mark-read, unread-count, listing conversation start, message
  attachment upload, and SignalR helper code
- customer and seller sidebars now link to messages and show the messaging unread
  count when the backend returns one
- listing detail "Mesaj yaz" starts a listing conversation through
  `POST /api/messaging/conversations/listing` and redirects to
  `/account/messages/{id}`; guests are sent to login with a return URL
- offer cards keep "Mesaj yaz" disabled because the backend does not expose an
  offer conversation start route yet
- SignalR uses `/hubs/messaging` with cookie credentials and subscribes to
  `message.sent`, `conversation.read`, and `unread-count.changed`; REST refetch
  remains the fallback if realtime negotiation fails
- backend change was intentionally small: listing conversation start can infer
  the seller participant from the listing owner or seller profile, so the
  frontend does not need private seller user ids

Known not implemented in Stage 19M:

- payment/checkout
- offer accept/reject flow
- part-request or offer conversation start routes
- advanced notification bell UI
- OEM/VIN integration
- full AZ/RU/EN routing
- deployment

Stage 19N added offer accept/reject and request lifecycle:

- customer `/account/requests/{id}` offer cards now allow pending offers to be
  accepted or rejected with confirmation dialogs
- accept calls `POST /api/my/part-requests/{requestId}/offers/{offerId}/accept`,
  highlights the selected offer, closes the request, and refreshes the request
  detail/list caches
- reject calls `POST /api/my/part-requests/{requestId}/offers/{offerId}/reject`
  and keeps the request active for other offers
- seller request detail offer previews now show pending/accepted/rejected status
  badges
- backend ownership, pending-only transition, sibling-offer rejection, request
  close, and status-history updates are handled server-side without a migration
- offer-card messaging stays disabled because no offer conversation start route
  exists yet

Known not implemented in Stage 19N:

- payment/checkout
- order creation
- delivery, escrow, or settlement workflow
- part-request or offer conversation start routes
- OEM/VIN integration
- full AZ/RU/EN routing
- deployment

Stage 19Q polished listing moderation and public status handling:

- public listing search/detail now rely on approved-only backend visibility
- owner listing cards show moderation status descriptions, rejection reasons, and
  public-visibility notes in `/account/listings` and `/seller/listings`
- listing edit pages show a moderation banner and can resubmit draft, rejected,
  or expired listings through `POST /api/my/listings/{id}/resubmit`
- editing rejected, draft, or expired listings sends them back to
  `PendingApproval`; approved listings stay public after normal edits
- admin listing moderation detail now shows owner/seller context, guest contact,
  fitment/OEM fields, images, moderation timestamps, rejection reason, and status
  history
- admin listing moderation notifications route owners back to account or seller
  listing pages when status changes

Known not implemented in Stage 19Q:

- payment/order/delivery/escrow flow
- external OEM/VIN integration
- deployment

Stage 19R-Fix cleaned up core product logic before adding more marketplace features:

- normal registered users remain individual users and can create their own
  listings and part requests
- seller/store access is an approved profile upgrade, not the default
  registration state
- admin seller approval now updates the linked user's role from `User` to
  `Seller` while preserving admin/super-admin roles
- pending, rejected, or blocked seller applicants remain outside `/seller`; the
  seller shell still requires an approved seller profile
- `/account` is an individual account dashboard with listing, request,
  favorite, message, notification, and store-application actions
- approved sellers see a clear "Mağaza paneli" entry while `/account` remains
  secondary as the individual account area
- `/requests/create` is now the public guest request form; authenticated users
  can use the same form and still have the request attached to their account
- public header navigation is blue marketplace-oriented: `Elanlar`, `Hissə
  sorğuları`, `Mağazalar`, `Elan yerləşdir`, and `Sorğu yarat`
- default seed remains foundation-only; demo users, sellers, listings, requests,
  offers, messages, notifications, and payment/report samples stay behind demo
  seed configuration
- catalog category/subcategory DTOs can expose AZ/RU/EN `nameTranslations`, and
  request forms can display localized catalog labels when available
- touched customer/public/seller surfaces use blue CTAs instead of Turbo.az red

Known not implemented in Stage 19R-Fix:

- full public request board (`/requests` and `/requests/{id}`) is deferred
- guest request tracking link/token is deferred
- individual user responses to requests are deferred
- full UI translation for every page is deferred
- payment/checkout, order creation, delivery tracking, escrow, external OEM/VIN
  providers, and deployment remain intentionally out of scope

Stage 19S added the public request board:

- `/requests` lists open marketplace part requests for guests, users, and
  sellers
- `/requests/{id}` shows a safe read-only public detail page
- `/requests/create` remains the public request creation page
- guest and logged-in requests can appear publicly while `Open` or
  `OfferReceived`
- public detail does not expose registered-user private profile data, internal
  user ids, or owner-scoped seller offer comparison data
- guest contact is handled as a masked `contactPreview` only when the backend
  intentionally provides it; full phone/WhatsApp values are not shown publicly
- seller CTAs send guests to login, non-sellers to seller application/status,
  and approved sellers to `/seller/requests/{id}`
- homepage now includes a light "Son hissə sorğuları" section with links to the
  full board and request creation
- public header `Hissə sorğuları` now opens `/requests`
- owner request lifecycle in `/account/requests` and seller offer flow in
  `/seller/requests` remain separate

Known not implemented in Stage 19S:

- guest tracking link/token
- individual user responses to requests
- public offer list for guests
- payment/checkout
- order creation
- delivery tracking
- escrow
- external OEM/VIN provider
- full UI translation
- deployment

Stage 19T added the multilingual catalog/UI foundation:

- public, customer, and seller headers expose an AZ/RU/EN language switcher
- selected language is stored only as the UI preference
  `autoparts.ui.language` in `localStorage`; auth tokens remain out of
  `localStorage`
- `?lang=az|ru|en` is adopted by the frontend when present and then persisted
  as the UI preference
- public listings, public requests, listing create/edit, request create, and
  seller request filters display category/subcategory labels from
  `nameTranslations` when available, falling back to AZ/name
- shared public cards use localized common CTA labels for view details/send
  offer
- full professional page translation and localized routes remain out of scope

Stage 19U added marketplace polish and mobile UX improvements:

- homepage now has a stronger marketplace hero, quick part/category searches,
  listing/request/seller sections, trust cards, and a mobile-friendly CTA strip
- reusable listing, request, and seller cards were polished with clearer image
  ratios, badges, metadata hierarchy, and blue marketplace CTAs
- public listings and request boards now use mobile-collapsible filters and
  active filter chips while preserving URL-synced query params and localized
  catalog labels
- public/customer/seller headers keep the language switcher and avoid tablet
  overflow by switching to the compact menu before desktop action buttons
- customer and seller dashboard headers received a lighter marketplace-style
  treatment instead of an admin-heavy feel
- public detail pages continue to use prominent gallery/summary/sidebar layouts
  with safe request privacy behavior

Known not implemented in Stage 19U:

- full app translation
- seller store profile edit
- payment/checkout
- order creation
- delivery tracking
- escrow
- external OEM/VIN provider
- deployment

## Backend Integration

Current dashboard call:

```txt
GET /api/admin/dashboard/summary
```

SignalR is used by the messaging UI when `/hubs/messaging` accepts the current
cookie-authenticated session. Messaging REST endpoints continue to work when
realtime is unavailable.

## Next Stages

- Customer profile edit
- Full AZ/RU/EN language switching
- Localization and SEO list endpoints if the backend adds broad search/pagination
- Notification bell integration
- SignalR admin realtime updates
- Deployment
