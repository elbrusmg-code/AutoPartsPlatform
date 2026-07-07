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

## Production Environment

Use `AutoParts.Admin/.env.example` for safe production placeholders:

```env
NEXT_PUBLIC_API_BASE_URL=https://api.example.com
NEXT_PUBLIC_SIGNALR_BASE_URL=https://api.example.com
NEXT_PUBLIC_APP_URL=https://app.example.com
NEXT_PUBLIC_DEFAULT_LANGUAGE=az
```

Production builds do not silently fall back to localhost when the API base URL
is missing. Set `NEXT_PUBLIC_API_BASE_URL` and `NEXT_PUBLIC_SIGNALR_BASE_URL`
explicitly for split frontend/backend deployments. Auth tokens remain in
HttpOnly API cookies; only `autoparts.ui.language` is stored in localStorage.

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

Stage 20B redesigned the public marketplace into a compact premium grid without resetting development data:

- compact marketplace listing card (`src/components/public/listing-card.tsx`): 4:3 image, favorite button, VIP/Featured + seller-type badges, price-led hierarchy, 2-line title, one-line fitment, compact seller/city/date, whole-card link
- responsive grid density: 2 columns on mobile, 3 on tablet, 4 on desktop; homepage, `/listings`, and store pages share the same compact grid and shared skeleton (`listing-card-skeleton.tsx`)
- image polish: native lazy loading + async decoding, `object-cover` (no stretch), premium no-photo placeholder, and an `onError` fallback so broken uploads never break the layout
- homepage hero is now compact and search-first: quick search bar, popular alias searches, DB-driven quick category chips (localized via `nameTranslations`), and `Elanlara bax` / `Sorğu yarat` / `Elan yerləşdir` CTAs; featured/latest sections stay compact with no oversized empty gaps
- chunked loading via `useInfiniteSearchListings` + shared `LoadMoreControls`: `pageSize` 8, a "Daha çox göstər" button, optional near-bottom auto-load on `/listings`, and an end state; filters live in the query key so changing any filter resets pagination to page 1
- `/listings` shows a results count and "showing X of Y" and keeps the collapsible mobile filter panel with active-filter chips
- store pages (`/sellers/{slug}`) use the compact grid with a listing-count badge and load more
- performance: catalog lookups (`usePublic­Catalog` hooks) now cache for 15 min to avoid refetching brands/categories/cities across navigations; grids render in chunks with skeletons instead of blank states
- bug fix: the API client's 401 redirect used a `/seller` prefix that also matched the public `/sellers` pages, bouncing guests to login; it now matches only the seller dashboard (`/seller`, `/seller/...`) so public store pages stay guest-accessible
- catalog/category names remain DB-driven; only static UI labels were added to the frontend dictionary (AZ/RU/EN)
- the database was not reset for this stage; existing manual QA records are preserved and 6 extra listings were added through the normal create/approve API for load-more testing

Stage 20B-Fix-1 marketplace browsing notes:

- the homepage hero remains compact and search-first, with a central search box, DB-driven category shortcuts, popular quick-search chips, and small aligned CTAs
- the separate homepage featured/VIP section is hidden for now; VIP/featured/boosted listings are shown first inside the normal latest listings grid
- homepage, `/listings`, and public store listing grids use infinite scroll chunks of 4 records through the existing `/api/listings/search` page/pageSize contract, with skeleton cards and a load-more fallback
- public listing search keeps filters URL-synced; clearing filters resets the URL and pagination; homepage quick chips navigate with `query`, while category chips navigate with `categoryId`
- broad free-text search is sent as `keyword`; `partAliasKeyword` is no longer populated from every query, preventing brand/model/OEM searches from being over-constrained by alias-only filtering
- public API listing ordering ranks active VIP/featured/promoted listings first and then latest approved listings; payment, checkout, order, delivery, and escrow flows were not added
- the database was not reset and existing manual QA data was preserved

Stage 21B stabilized the seller store profile round-trip and added the working-hours editor without resetting development data:

- backend now exposes the previously orphan `SellerProfile` entity fields
  (`InstagramUrl`, `FacebookUrl`, `TikTokUrl`, `Latitude`, `Longitude`) through
  `UpdateSellerProfileRequest` / `SellerProfileDetailDto` / `SellerMappingExtensions`,
  and the detail DTO also carries the read-only `IsPremium`, `ViewCount`,
  `PhoneClickCount`, `WhatsAppClickCount` counters so the UI can display them
  later without another API change.
- `SellerService.UpdateAsync` now returns the fresh full `SellerProfileDetailDto`
  (was `SellerProfileMutationResultDto` with only `Id` / `Slug`). The interface
  and `MySellerProfileController.Update` route are unchanged in path/verb; only
  the response body type changed.
- frontend `useUpdateSellerStoreProfile.onSuccess` now calls
  `queryClient.setQueryData(sellerDashboardKeys.profile, fresh)` — the seller
  profile page shows the just-saved values synchronously and the previous
  "city/profile-type boş görünür" race after save/navigation is gone.
- `/seller/profile` form waits for `cities` and `sellerProfileTypes` queries to
  settle before running `form.reset()`, so Radix Select can bind `value="1"` to
  an existing `SelectItem` instead of falling back to the placeholder.
- new "Sosial linklər" input row (Instagram / Facebook / TikTok) on the same
  page — round-trips through the extended DTO.
- new "İş saatları" section (7 rows: `Bazar ertəsi`..`Bazar`, each with a
  "Bağlıdır" checkbox and `Açılış vaxtı` / `Bağlanış vaxtı` time inputs, and
  a "İş saatlarını yadda saxla" button). Uses the pre-existing
  `GET/PUT /api/my/seller-profile/{sellerProfileId}/working-hours` endpoints
  through new `useSellerWorkingHours` / `useUpdateSellerWorkingHours` hooks.
- public store page `/sellers/{slug}` already had the working-hours display —
  it now reflects the newly saved values (verified end-to-end).
- public listing detail same-seller rail label is now conditional:
  `Bu mağazanın digər elanları` for store listings vs.
  `Bu satıcının digər elanları` for individual registered-user listings.
  Guest listings continue to render no seller-profile link.
- added AZ/RU/EN dictionary keys under `sellerProfile.*`
  (`workingHours`, `socialLinks`, `instagram`, `facebook`, `tiktok`, `opensAt`,
  `closesAt`, `open`, `closed`, `saveWorkingHours`, `workingHoursSaved`,
  `workingHoursSaveError`, `workingHoursRequiredTimes`,
  `workingHoursOpensBeforeCloses`, `monday`..`sunday`) and under
  `listingDetail.storeOtherListings` / `listingDetail.individualOtherListings`.
- **no migration** was added — the audit confirmed all entity fields already
  existed in the DB from Stage 19F/19H schema. This stage only exposed the
  entity fields through DTOs/mapping.
- the database was not reset; `ResetUserGeneratedDataOnStartup` stayed `false`
  and existing manual QA data (users, sellers, listings, promotions, working
  hours) was preserved.

Stage 20C completed the free promotion / doping foundation without resetting development data:

- promotion foundation is **free and admin-controlled** — no real payment,
  checkout, or provider integration was added. Packages carry a `Price = 0` and
  `IsFreeCurrently = true`, with `FuturePrice` set for later billing.
- backend model (`PromotionPackage`, `ListingPromotion`) has all Stage 20C
  fields: `IsFreeCurrently`, `FuturePrice`, `PromotionTypeCode`, plus
  `ApprovedAt`, `ApprovedByAdminId`, `RequestedByUserId`, `IsFree`,
  `PaymentStatus`, `RejectionReason`, `PromotionStatus`. EF migration
  `Stage20C_PromotionFoundationSchema` and the model snapshot are in sync with
  the DB; the earlier `column p.FuturePrice does not exist` / `column l.ApprovedAt does not exist`
  runtime errors are fully resolved.
- promotion package seed is idempotent: existing rows are updated in place to
  the free-currently pricing without duplicating or deleting history. Seeded
  packages are `listing_vip_7_days`, `listing_vip_15_days`, `listing_boost_3_days`
  (Bump), `listing_featured_7_days`, `listing_premium_7_days`, and
  `store_premium_monthly`, with the correct `PromotionTypeCode`
  (`Vip`/`Bump`/`Featured`/`Premium`).
- owner flow: `POST /api/my/listings/{listingId}/promotions` creates a
  Pending request; admin must approve. Owners see the promote action on their
  approved listings at `/account/listings` and `/seller/listings`.
- admin flow: `/admin/promotions` lists all requests. `POST /api/admin/promotions/{id}/approve`
  activates a promotion, setting `StartsAt`, `EndsAt`, and flipping the linked
  listing's `IsVip` / `IsFeatured` flag as appropriate. `POST .../reject`
  records the rejection reason and notifies the owner.
- public UI: `activePromotionTypes`, `isVip`, `isFeatured` badges appear on
  listing cards and detail. Ordering already prioritizes active non-expired
  promotions ahead of normal listings across the search endpoint (`VipFirst`,
  `FeaturedFirst`, `Newest`).
- security: promotion endpoints require auth; owners can only promote their
  own approved public listings; admin endpoints require the admin policy; no
  payment/checkout route was added; no JWT is stored in browser storage; unsafe
  actions use `X-XSRF-TOKEN`.
- the database was not reset; `ResetUserGeneratedDataOnStartup` stayed `false`
  and existing manual QA data (listings, promotions, users) was preserved. The
  seed was re-run to migrate the 4 existing packages to free pricing and add 2
  new packages (`listing_vip_15_days`, `listing_premium_7_days`).

Stage 20B-Hotfix-2 stabilized guest console noise and duplicate listing keys without resetting development data:

- shared `uniqueById` helper in `src/lib/utils.ts` dedupes listing lists by id so
  infinite scroll never re-appends the same listing when the backend order
  shifts between pages (VIP-first ordering, expiring promotions)
- homepage latest, `/listings` search, and `/sellers/{slug}` store grids now
  dedupe with `uniqueById` and use section-prefixed React keys
  (`home-latest-*`, `listings-page-*`, `store-{sellerId}-*`,
  `individual-{slug}-*`, `same-seller-*`, `related-*`) so no duplicate-key
  warnings fire on `/`, `/listings`, or `/listings/{slug}`
- the axios response interceptor no longer triggers `/api/auth/refresh` when the
  401 came from any auth endpoint (`/auth/me`, `/auth/login`, `/auth/register`,
  `/auth/refresh`, `/auth/logout`); guests visiting public pages see one 401
  from `/auth/me` and nothing else in the console
- `getCurrentUser` returns `null` on a 401 instead of throwing, so React Query
  keeps the guest state clean without an error toast/console spam
- authenticated flow is unchanged: `/auth/me` 200 for logged-in users, refresh
  still fires on protected endpoint 401s, admin/customer/seller redirects still
  work; VIP/promoted-first ordering and the 4-by-4 chunked grid are preserved
- the database was not reset; `ResetUserGeneratedDataOnStartup` stayed `false`
  and existing manual QA data was preserved

Stage 20B-Fix-3 turned the mobile seller panel into an app-style management screen without resetting development data:

- `/seller` now renders a mobile-first, app-like layout below `sm` while the
  tablet/desktop hero + sidebar stay professional and unchanged: a compact store
  status card (logo, store name, approved badge, city, public-store + edit-profile
  buttons — no oversized cover), a primary action row (Yeni elan / Hissə
  sorğuları), a 2×2 stats grid (active, pending, messages, notifications), an
  app-like quick management tile grid, and a recent-activity/notifications block
- the mobile bottom-nav center `+` now opens a seller-specific quick-action bottom
  sheet (`mobile-app-nav.tsx`): it shows the store name + approved status header
  and an 8-tile launcher — Yeni elan, Elanlarım, Hissə sorğuları, Mesajlar,
  Bildirişlər, Mağaza profili, Public mağaza (`/sellers/{slug}`), and Fərdi hesab
  (`/account`); it closes on outside click, Escape, the close button, and route
  change, with no horizontal overflow
- other roles keep their existing quick menus (guests, customers/applicants,
  admins are unchanged); only approved sellers get the seller launcher, and
  non-sellers hitting `/seller` are still redirected by the seller status guard
- seller subpages (`/seller/listings`, `/seller/listings/create`,
  `/seller/requests`, `/seller/messages`, `/seller/profile`) verified at 390 /
  768 / desktop with no document-level horizontal overflow and bottom-nav-safe
  padding; the profile page stacks form sections cleanly on mobile
- added `sellerMobile.*` AZ/RU/EN dictionary keys with short mobile labels;
  catalog/category names stay DB-driven
- no backend contract change; the mobile panel reuses the existing
  `GET /api/my/seller-profile`, `GET /api/my/listings`, messaging/notification
  unread-count endpoints
- the database was not reset; `ResetUserGeneratedDataOnStartup` stayed `false`
  and existing manual QA data was preserved (a test seller was created and
  approved through the normal register → apply → admin-approve API for
  verification, deleting nothing)

Stage 20B-Fix-2 added mobile app navigation without resetting development data:

- public, customer, seller, and admin shells now mount a shared mobile bottom
  navigation (`src/components/mobile/mobile-app-nav.tsx`) below the `md`
  breakpoint; tablet and desktop keep the existing headers/sidebars
- the mobile nav is role-aware: guests see marketplace links and login/account,
  customers see account/listing/request actions, seller applicants see seller
  status, approved sellers see seller-panel links, and admins see moderation
  links
- a centered quick-action button opens role-specific shortcuts such as post
  listing, create request, messages, seller profile, reports, users, or
  moderation; unread messages/notifications reuse the existing count hooks
- public mobile header now includes a compact search panel with quick chips that
  route to `/listings?query=...`
- customer and seller dashboard cards/stats were tightened for phone layouts,
  while sidebars remain visible from `md` upward
- no payments, checkout, order creation, delivery, escrow, paid APIs, or
  deployment behavior was added
- the database was not reset; `ResetUserGeneratedDataOnStartup` stayed `false`
  and existing manual QA data was preserved

Stage 20A added public marketplace polish without resetting development data:

- public individual seller pages at `/individual-sellers/{slug}`
- individual listing contact cards now link to the seller's public listings page
- store listing contact cards continue linking to `/sellers/{slug}`
- guest listings do not expose a profile link
- listing detail now has a stronger gallery/detail/contact layout, share/copy link action, report affordance, metadata/code/fitment sections, and related/same-seller rails
- public listing and seller read-only queries use longer TanStack Query cache windows for better perceived speed
- privacy rule: individual seller public pages show display name, city, member-since date, listing count, and approved public listings only; they do not show email, raw user id, or private account phone
- the database was not reset for this stage; existing manual QA records are preserved

Stage 19Z-Cleanup prepared clean manual testing:

- added a Development-only user-generated data reset flag
- kept demo seed disabled by default
- preserved catalog, lookup/configuration seed data, and admin bootstrap behavior
- separated seller applications from approved/rejected/blocked stores in admin sellers
- seller approval promotes the linked user from `User` to `Seller`
- `/seller` remains gated by an approved seller profile, not role alone
- the customer account remains an individual dashboard; approved sellers get a separate store dashboard link
- normal admin UI uses moderation/block/unblock actions instead of destructive delete-all controls
- i18n-ready public text dictionary
- polished listing/seller/favorite cards
- polished account/favorites customer UI

Stage 19Z-Polish refined the clean manual-test public surface:

- public header/footer/homepage use AZ/RU/EN dictionary strings for visible shell
  copy, quick-search text, trust cards, footer links, and seller-application
  status labels
- the language switcher now renders compact `AZ/RU/EN` labels on desktop and
  mobile to avoid nav overflow
- listing, request, and seller cards handle no-photo states, long OEM/fitment
  strings, long seller names, cities, and working-hours text without horizontal
  overflow
- guest listing success copy now states that the listing was submitted for admin
  review and will appear after approval, with AZ/RU/EN translations
- final local reset verification preserves catalog data while user-generated
  users, sellers, listings, requests, offers, conversations, notifications,
  payments, and reports are zeroed

Stage 19Z-UX-Fix refined approved seller routing and public listing contact UX:

- successful customer login now defaults approved seller profiles to `/seller`,
  while explicit `returnUrl` links are still honored
- public and customer headers route approved sellers to seller-first actions
  (`/seller`, `/seller/listings/create`, seller profile, public store) while
  keeping `/account` available as the personal account area
- seller dashboard metrics now include unread messages and notifications, with a
  clearer approved-store hero/status treatment
- public listing detail uses safe additive seller/contact metadata from the API,
  shows store/individual/guest seller context, masks phone until reveal, opens
  WhatsApp only when allowed, and does not render contact email or internal user
  ids
- route guards remain profile-status based: a role alone still does not unlock
  `/seller`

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

Stage 19V cleaned up i18n resources:

- static public/customer/seller UI labels now live in
  `src/features/language` dictionary/resources with AZ/RU/EN keys and safe
  fallback to AZ, then to the key
- public header, shared listing/request/seller cards, public filters,
  customer/seller sidebars, messages, notifications, and major marketplace
  headings/actions use the dictionary helper
- catalog category/subcategory labels remain backend/database-driven through
  `nameTranslations` and `getLocalizedName`; category names were not copied
  into the frontend dictionary
- the API client sends the selected UI language as `Accept-Language`
- backend localization keeps the existing `SharedResource` foundation, adds
  requested validation/error key aliases, and falls back to AZ when a culture
  value is missing
- language switcher labels were polished for AZ/RU/EN and compact/mobile
  layouts continue using short labels to avoid overflow
- `localStorage` is still limited to `autoparts.ui.language`; legacy token keys
  are only removed by cleanup code
- notifications currently store generated text at creation time; a future stage
  can store notification type plus payload and render localized text

Known not implemented in Stage 19V:

- full admin translation
- SEO localized routes or professional route-based i18n
- notification payload-based localization or migration of old notifications
- external translation API
- external OEM/VIN provider
- payment/checkout
- order creation
- delivery tracking
- escrow
- deployment

Stage 19W polished approved seller store profiles:

- `/seller/profile` lets approved sellers edit the public store name, type,
  city, description, phone, WhatsApp, email, website, address, logo, and cover
  image using the existing protected seller profile endpoints
- seller logo/cover uploads use authenticated upload scopes
  `seller-logos` and `seller-covers`; uploaded URLs are then saved on
  `PUT /api/my/seller-profile/{id}`
- the seller dashboard now leads with the store cover/logo, public page action,
  profile edit action, listing/request/message shortcuts, and listing stats
- seller sidebar/header navigation separates store profile, public store page,
  and personal account
- `/sellers` adds city filtering and keeps URL-synced seller search/type/take
  filters
- `/sellers/{slug}` now renders a fuller shop page with cover/logo, verified
  badge, about text, contact details, branches, brands, working hours, and
  dynamic listing previews
- `GET /api/sellers/latest` cards now include description and approved listing
  count so public cards/search can show real shop data
- added AZ/RU/EN dictionary labels for seller profile, seller dashboard, and
  public store detail surfaces

Known not implemented in Stage 19W:

- branch management UI
- working-hours management UI
- payment/checkout
- order creation
- delivery tracking
- escrow
- external OEM/VIN provider
- deployment

Stage 19X added promotions / VIP listing foundation:

- public promotion package loading through `GET /api/promotions/packages/active`
- owner promotion request flow through
  `POST /api/my/listings/{listingId}/promotions`
- `/account/listings/{id}/promote` and `/seller/listings/{id}/promote` package
  selection pages for approved/public owner listings
- owner listing cards show active/pending/rejected promotion summary where the
  backend returns it
- `/admin/promotions` moderation page for pending listing promotion requests
  with approve and reject-with-reason actions
- public listing cards render VIP, featured, homepage, and boosted badges from
  active promotion windows
- admin sidebar links to Promotions
- AZ/RU/EN dictionary keys were added for promotion labels and actions
- backend approval activates a time-bound promotion window and sends owner
  notifications when notification services are available

Known not implemented in Stage 19X:

- real online payment gateway
- checkout
- balance/wallet deduction
- invoices
- order creation
- delivery tracking
- escrow
- external OEM/VIN provider
- deployment

## Stage 19Y Production Readiness

Stage 19Y added production-readiness documentation and small deployment safety
fixes:

- backend deployment guide and smoke checklist
- safe backend and frontend `.env.example` files
- `/health` database connectivity check
- wildcard CORS rejection for credentialed cookie deployments
- production-safe frontend runtime URL fallback
- `NEXT_PUBLIC_DEFAULT_LANGUAGE` support
- deployment notes for cookie/CORS/CSRF, seed/demo mode, migrations, logging,
  OpenAPI, storage, and manual smoke testing

Build commands:

```bash
dotnet build AutoPartsPlatform.slnx
dotnet publish AutoParts.Api/AutoParts.Api.csproj -c Release -o ./publish
cd AutoParts.Admin
npm ci
npm run lint
npm run build
npm start
```

Deployment docs:

- `AutoParts.Api/Docs/deployment-guide.md`
- `AutoParts.Api/Docs/production-smoke-checklist.md`

## Seed policy (Stage 19Z-Fix)

The database seed is split into two independent, idempotent paths:

- **Master/catalog seed** (`DataSeeder`, run when `SeedDataOnStartup=true`):
  languages, currencies, an expanded Azerbaijan cities list, a full vehicle
  catalog (76 brands, popular models, key generations/body codes/engine codes),
  and a rich part catalog (18 categories, ~80 subcategories) with AZ/RU/EN
  `nameTranslations` and search aliases (including translit spellings). It only
  touches foundation/catalog/lookup tables, matches by slug/code, and never
  creates users, sellers, listings, requests, offers, or messages.
- **Demo marketplace seed** (`DemoSeedService`): Development-only and opt-in via
  `SeedOptions:EnableDemoSeed` (or `DemoSeed:Enabled`). Disabled by default, so a
  default run seeds catalog + admin only — no demo users/sellers/listings.

Catalog names are DB-driven through `nameTranslations`; they are never stored in
frontend dictionaries or backend `.resx`. Frontend dictionaries hold static UI
labels only. No demo credentials are seeded by default, and admin creation is
config/env-driven (`AdminBootstrap`). To clear old local demo data, reset the
database manually (drop → migrate → seed) — the seed never deletes data. See
`AutoParts.Api/Docs/deployment-guide.md` for the full policy and reset steps.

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

## Stage 21C-1: Admin Catalog Foundation

- `/admin/catalog` — tabbed CRUD for Kateqoriyalar, Alt kateqoriyalar, Markalar, Şəhərlər.
- AZ/RU/EN adları `EntityTranslation` cədvəlinə upsert edilir (`FieldName = "Name"`).
- Aktiv/deaktiv toggle; heç bir hard-delete yoxdur.
- Backend: `AdminCatalogController` altında `/api/admin/catalog/{part-categories|part-subcategories|brands|cities}`.
- Public `BrandDto`/`CityDto` artıq `nameTranslations` qaytarır (əvvəlcə yalnız `PartCategoryDto`/`PartSubCategoryDto`).
- Migration əlavə edilməyib — mövcud entitylər artıq `IsActive`, `DisplayOrder`, `Slug` sahələrinə malikdir.
- DB reset yoxdur.

## Stage 21C-2: Vehicle Catalog Management

- `/admin/catalog` extended with 4 tabs: **Modellər**, **Generasiyalar**, **Mühərrik kodları**, **Body kodları**.
- Parent selects wired: model → brand, generation → model, engine/body → model (+ optional generation).
- AZ/RU/EN translations upserted into `EntityTranslation` for all vehicle catalog entities.
- Public `CarModelDto` / `CarGenerationDto` / `EngineCodeDto` / `BodyCodeDto` now expose `nameTranslations`.
- No migration and no DB reset — existing columns cover all needed fields.
