# Frontend API Guide

Protected browser endpoints use secure cookies:

- `autoparts_access_token` is an HttpOnly access-token cookie.
- `autoparts_refresh_token` is an HttpOnly refresh-token cookie.
- `XSRF-TOKEN` is a readable double-submit CSRF cookie.

Frontend requests must send cookies:

```ts
axios.create({
  baseURL: process.env.NEXT_PUBLIC_API_BASE_URL,
  withCredentials: true,
});
```

Frontend requests should also send the current UI language:

```txt
Accept-Language: az | ru | en
```

The API also accepts `X-Language: az | ru | en` as an optional override. Backend
messages use the current request culture when a resource value exists, then
fall back to AZ, then to the resource key.

For unsafe methods such as `POST`, `PUT`, `PATCH`, and `DELETE`, read the `XSRF-TOKEN` cookie and send it as:

```txt
X-XSRF-TOKEN: <XSRF-TOKEN cookie value>
```

Bearer tokens are still accepted for backward compatibility through:

```txt
Authorization: Bearer <accessToken>
```

## Catalog Data (Stage 19Z-Fix)

Catalog lookups (brands, models, generations, body/engine codes, part
categories, subcategories, cities, currencies) are served from database seed
data, not from frontend resource files:

- `GET /api/catalog/part-categories` and
  `GET /api/catalog/part-categories/{categoryId}/sub-categories` return a
  `nameTranslations` map (`{ az, ru, en }`) per item. The frontend renders the
  localized value via `getLocalizedName` using the active language, falling back
  to the default `name`.
- Category/subcategory display names must come from `nameTranslations` (DB seed)
  — do not duplicate them in frontend dictionaries. Frontend dictionaries are
  for static UI labels only.
- Search keyword matching resolves through seeded `PartAlias` rows, which
  include AZ/RU and common translit spellings (e.g. `nakladka`/`накладка`,
  `far`/`фара`, `amortizator`/`амортизатор`, `rulevaya reyka`/`рулевая рейка`,
  `turbo`/`турбина`). No alias data lives in the frontend.

The default seed contains foundation/catalog + admin only. Demo marketplace data
(users, sellers, listings, requests, offers, messages) is Development-only and
opt-in via `SeedOptions:EnableDemoSeed`. See `deployment-guide.md` for the seed
policy and local database reset steps.

## Auth

- `POST /api/auth/register`
- `POST /api/auth/login`
- `POST /api/auth/refresh`
- `POST /api/auth/logout`
- `GET /api/auth/me`

Use cookies for protected browser requests. Login and register set the auth cookies and return safe session metadata without exposing token values in the JSON response.

Call `GET /api/auth/me` on app load or route guard checks to restore the current user after a browser refresh.

Call `POST /api/auth/refresh` with credentials when the access token expires. The refresh token is read from the HttpOnly cookie, and the response refreshes the auth cookies.

Call `POST /api/auth/logout` with credentials and `X-XSRF-TOKEN` to revoke the refresh token when possible and clear auth cookies.

## Upload Flow

1. Upload image:
   - `POST /api/uploads/listing-images/single`
   - form field: `file`
2. Read the returned `url`.
3. Send that URL inside listing, seller, part request, offer, message, or admin content DTOs where image URLs are accepted.

Uploads validate file type and content, optimize images, and return metadata without updating database records directly.

## Listing Flow

- `GET /api/listings/latest`
- `GET /api/listings/search`
- `GET /api/listings/{id}`
- `GET /api/listings/by-slug/{slug}`
- `POST /api/my/listings`
- `GET /api/my/listings`
- `GET /api/my/listings/{id}`
- `PUT /api/my/listings/{id}`
- `PATCH /api/my/listings/{id}/status`
- `GET /api/my/listings/{id}/status-history`
- `POST /api/listings/{id}/favorite`

Create or update listing images by sending previously uploaded image URLs in the listing DTO.
`PUT /api/my/listings/{id}` replaces the stored listing image rows from the
submitted `images` array, so the frontend can remove and reorder images by
sending the final ordered URL list. There are no separate listing image
delete/reorder endpoints.

## Seller Profile Flow

- `GET /api/sellers/latest`
- `GET /api/sellers/{id}`
- `GET /api/sellers/by-slug/{slug}`
- `GET /api/catalog/seller-profile-types`
- `GET /api/my/seller-profile`
- `POST /api/my/seller-profile`
- `PUT /api/my/seller-profile/{id}`
- `POST /api/my/seller-profile/{sellerProfileId}/branches`
- `PUT /api/my/seller-profile/{sellerProfileId}/working-hours`

Seller logos and covers should be uploaded first, then sent as URLs in seller profile DTOs.

### Seller application (Stage 19F)

The customer-to-seller application flow reuses the protected `my/seller-profile`
endpoints:

- `GET /api/catalog/seller-profile-types` is anonymous and returns the available
  account types (`store`, `auto_service`, `salvage_yard`, `official_dealer`,
  `individual`) with `id`, `code`, `name`, and `displayOrder`. Use it to resolve
  `sellerProfileTypeId` for the application form.
- `GET /api/my/seller-profile` returns the current user's profile. When the user
  has no profile yet, the endpoint responds `400` with a "not found" envelope —
  treat that as the "no application" state and show the application form.
- `POST /api/my/seller-profile` creates the profile. New profiles default to
  `Status = Pending`; the authenticated user id is taken from the cookie session,
  so the request body does not include a user id.
- `PUT /api/my/seller-profile/{id}` updates/resubmits an existing profile (used
  after a rejection).
- The `GET` response now also returns `status` (`Pending`/`Approved`/`Rejected`/
  `Blocked`), `rejectionReason`, and `isActive` so the frontend can render the
  application status without a separate call.
- `GET /api/admin/sellers/moderation?status=pending|approved|rejected|blocked`
  returns seller applications/stores for admin moderation. Pending applicants,
  approved stores, rejected applications, and blocked stores should be shown as
  separate tabs or filters. Approve/reject actions are for pending
  applications; block/unblock actions are for approved/blocked stores.
- `PATCH /api/admin/sellers/moderation/{sellerProfileId}/status` with
  `approved` promotes the linked `AppUser` from `User` to `Seller`, marks the
  seller profile active/verified, writes status history, and sends the existing
  notification flow.

### Seller panel foundation (Stage 19G)

Approved seller routes in the frontend live outside `/account`:

- `/seller`
- `/seller/listings`

The seller route guard uses:

- `GET /api/my/seller-profile`

Guard behavior:

- `401` -> `/login?returnUrl=/seller`
- no seller profile (`400`/`404` envelope) -> `/account/seller/apply`
- `Pending`, `Rejected`, or `Blocked` -> `/account/seller/status`
- `Approved` -> seller panel access

The guard must continue to require an approved seller profile. A `Seller` role
alone is not enough to unlock `/seller` if the profile is missing, pending,
rejected, blocked, or inactive.

### Development data reset (Stage 19Z-Cleanup)

Local cleanup is Development-only and explicit:

```json
{
  "SeedOptions": {
    "EnableDemoSeed": false,
    "ResetUserGeneratedDataOnStartup": true
  }
}
```

Run the API once in `Development`, confirm deletion logs, stop it, then set
`ResetUserGeneratedDataOnStartup=false` before the next run. The reset deletes
user-generated marketplace data (non-admin users, seller profiles, listings,
requests/offers, conversations/messages, notifications, payments, promotions,
reports, sessions/logs) and preserves languages, currencies, cities, vehicle
catalog, part catalog, seller profile types, payment providers, promotion
packages, system settings, and configured admin users. It is not exposed as a
public/admin UI delete-all action and is skipped outside Development.

### Public UI/i18n polish (Stage 19Z-Polish)

Public shell copy should continue to come from the frontend dictionary, while
catalog labels stay database-driven through `nameTranslations`.

- Header/footer/homepage static text is dictionary-backed in AZ/RU/EN.
- The public language switcher intentionally renders compact `AZ/RU/EN` labels
  on all breakpoints to avoid navigation overflow.
- Listing/request/seller cards must keep stable dimensions with no-photo
  placeholders and safe wrapping/truncation for long OEM, fitment, seller, city,
  and working-hours values.
- Guest listing submission success copy must tell the user the listing is in
  admin review and will appear after approval.

### Approved seller routing and listing contact UX (Stage 19Z-UX-Fix)

Login/default routing:

- After `POST /api/auth/login`, the frontend should honor an explicit
  `returnUrl` first.
- Without a `returnUrl`, call `GET /api/my/seller-profile`; if the returned
  profile status resolves to `Approved`, route to `/seller`, otherwise route to
  `/account`.
- `/seller` access must still be guarded by `GET /api/my/seller-profile` and an
  approved profile. Do not grant access from the `Seller` role alone.

Public listing detail responses include additive safe contact/display metadata:

- `sellerType`: `Store`, `Individual`, or `Guest`
- `sellerDisplayName`, `sellerCityName`, `sellerSlug`, `sellerLogoUrl`,
  `isVerifiedSeller`
- `contactName`, `contactPhoneMasked`, `contactPhone`, `whatsappNumber`
- `canRevealPhone`, `canOpenWhatsapp`

Frontend contact rules:

- Treat `contactPhoneMasked` as the pre-reveal display value and show
  `contactPhone` only after the user clicks reveal/call.
- Only render WhatsApp when `canOpenWhatsapp` and `whatsappNumber` (or an
  allowed phone fallback) are present.
- Do not render `contact.email`, owner user ids, or private seller user ids on
  public listing detail pages.
- Store listings may link to `/sellers/{sellerSlug}` when a slug is available.

### Compact marketplace grid + load more (Stage 20B)

Stage 20B is a frontend-only presentation change; no backend contract changed
and the development QA database was not reset. Do not enable
`SeedOptions:ResetUserGeneratedDataOnStartup`.

Listing grids (homepage latest, `/listings`, and store pages) now load in chunks
through the existing search contract:

- `GET /api/listings/search?...&page={n}&pageSize=8` — the frontend uses an
  infinite query (`useInfiniteSearchListings`) with `pageSize` 8 and advances
  `page` via a "load more" control (plus optional near-bottom auto-load on
  `/listings`). Paging uses the existing `{ items, totalCount, page, pageSize,
  totalPages, hasNextPage }` envelope; `hasNextPage`/`totalPages` drive the end
  state. Full pages are never fetched at once.
- All active filters are part of the query key, so changing any filter resets
  pagination back to the first page automatically.
- The search endpoint continues to return **approved, non-expired** public
  listing cards only; pending/rejected/blocked/archived listings are never
  returned to public callers, and cards expose no email or internal user id.

Catalog category chips on the homepage are rendered from
`GET /api/catalog/part-categories` using `nameTranslations` (DB-driven); no
catalog names live in the frontend dictionary. Catalog lookup hooks cache for 15
minutes to avoid refetching brands/categories/cities between navigations.

Image handling: listing card images use native lazy loading and `object-cover`
with an on-error fallback to a no-photo placeholder, so weak or broken uploads
never break the grid layout.

Auth note: the frontend 401 redirect guard was narrowed so the protected seller
dashboard (`/seller`, `/seller/...`) still redirects to login, while the public
seller directory/detail (`/sellers`, `/sellers/{slug}`) stays guest-accessible.

### Public individual seller and premium listing detail (Stage 20A)

Stage 20A keeps the existing development QA data intact. Do not enable
`SeedOptions:ResetUserGeneratedDataOnStartup` for this stage.

Public listing detail responses additionally expose:

- `individualSellerSlug` for approved individual-user listings
- `sellerType`, `sellerDisplayName`, and `sellerCityName` for public display

Individual seller public profile:

- `GET /api/sellers/individual/{slug}`
- Frontend route: `/individual-sellers/{slug}`
- The slug is an opaque public slug generated from display name plus a short
  server-side token; frontend must not infer or display raw `OwnerUserId`.
- Response shows display name, city, listing count, member-since date, and
  approved public listing cards.
- Response must not expose email, private account phone, or internal user id.
- Only approved, non-expired individual listings appear. Guest listings and
  store listings are excluded from individual seller pages.

Listing recommendations:

- `GET /api/listings/{id}/related?take=6`
- `GET /api/listings/{id}/same-seller?take=6`
- Both endpoints return approved public listing cards only, exclude the current
  listing, cap `take`, and do not include pending/rejected/blocked/deleted or
  expired listings.

Frontend contact/navigation rules:

- Individual registered-user listings link seller name and "all listings" to
  `/individual-sellers/{individualSellerSlug}`.
- Store listings link to `/sellers/{sellerSlug}` or `/sellers/{sellerProfileId}`.
- Guest listings have no seller profile link and show only listing-submitted
  contact data.
- Share/copy link is frontend-only and does not require backend state.

Performance notes:

- Public listing/seller read-only hooks use longer `staleTime`/`gcTime`.
- Backend public listing detail/search/recommendation queries are no-tracking,
  limited, and split where includes are needed.

The seller listings page reads:

- `GET /api/my/listings?take=100`

Current backend response is a list of listing cards, not a paged envelope. The
frontend normalizes both array responses and future `{ items, totalCount, page,
pageSize }` envelopes. Create/edit/image management UI is intentionally not
implemented in Stage 19G. Existing backend mutation routes remain documented for
future stages but are not exposed as active seller-panel controls yet.

### Seller listing create (Stage 19H)

Approved sellers create listings from:

- `/seller/listings/create`

The form uses existing catalog endpoints:

- `GET /api/catalog/cities`
- `GET /api/catalog/currencies`
- `GET /api/catalog/brands`
- `GET /api/catalog/brands/{brandId}/models`
- `GET /api/catalog/models/{modelId}/generations`
- `GET /api/catalog/models/{modelId}/body-codes`
- `GET /api/catalog/models/{modelId}/engine-codes`
- `GET /api/catalog/part-categories`
- `GET /api/catalog/part-categories/{categoryId}/sub-categories`

Images are uploaded before create:

- `POST /api/uploads/listing-images/many`
- form field: `files`

Create supports three listing ownership modes:

- guest public listing: `POST /api/listings/guest`
- logged-in user listing: `POST /api/my/listings`
- approved seller listing: `POST /api/my/listings` with `sellerProfileId`

The frontend sends the supported `CreateListingRequest` fields only:
`sellerProfileId`, `title`, `description`, `partName`, `price`, `currencyId`,
vehicle/catalog IDs, `partCategoryId`, optional `partSubCategoryId`, `cityId`,
`contact`, and `images`. The backend sets `UserId` from the cookie session for
`/api/my/listings`. Guest listings are stored with nullable owner/seller profile
IDs and `IsGuestListing = true`. All create paths store listings as
`PendingApproval`, so public detail may not show the listing until admin
moderation approves it.

### Vehicle/OEM search and compatibility (Stage 19P)

Listing search supports the existing vehicle/catalog filter IDs plus part-code
filters:

- `keyword`
- `brandId`
- `carModelId`
- `carGenerationId`
- `bodyCodeId`
- `engineCodeId`
- `partCategoryId`
- `partSubCategoryId`
- `oemNumber`
- `partNumber`
- `alternativePartNumber`
- `partAliasKeyword`
- `compatibilityKeyword`

Public listing cards/details now expose the existing Listing fitment fields:
brand/model/generation/body/engine, optional `yearFrom`/`yearTo`, `oemCode`,
`alternativeCode`, split `oemNumbers`, split `alternativePartNumbers`, and a
single primary compatibility row derived from the listing's own vehicle fields.
No external OEM catalog, VIN decoder, or new compatibility schema is used in
this stage.

Listing create/edit can send optional `yearFrom`, `yearTo`, `oemCode`, and
`alternativeCode`. Customer part requests can send optional `oemCode` and
`alternativeCode`; these map to existing backend columns and require no
migration.

### Listing edit + image management (Stage 19I)

Authenticated users and approved sellers edit their own listings through:

- `/account/listings/{id}/edit`
- `/seller/listings/{id}/edit`

Frontend edit flow:

- `GET /api/my/listings/{id}` loads the owner-scoped listing detail for prefill.
- `POST /api/uploads/listing-images/many` uploads newly selected images.
- `PUT /api/my/listings/{id}` saves listing fields and the complete ordered
  `images` array.

Image behavior:

- existing images are displayed from the listing detail response
- existing images can be removed locally before submit
- existing and newly selected images can be reordered within their groups
- submit sends the final image URL list, with the first image marked as main

Stage 19I initially kept the current listing status after edit; Stage 19Q
updates that behavior for rejected, draft, and expired listings as described
below.

### Listing moderation and public status polish (Stage 19Q)

Public listing search and detail endpoints now return only approved, unexpired
listings. Owner-scoped listing DTOs include `status`, `statusLabel`,
`rejectionReason`, `lastModeratedAt`, `isPublic`, `canEdit`, `canResubmit`, and
detail `statusHistory` so `/account/listings` and `/seller/listings` can explain
moderation state without calling admin APIs.

Rejected, draft, and expired owner listings can be resubmitted through:

- `POST /api/my/listings/{id}/resubmit`

Editing a rejected, draft, or expired listing through `PUT /api/my/listings/{id}`
also moves it back to `PendingApproval`. Approved listings remain public after
normal owner edits.

Admin listing moderation now returns the full moderation set, not only pending
items. The list/detail payload includes seller/owner info, guest contact fields,
listing fitment/OEM fields, image URLs, rejection reason, timestamps, and status
history. Reject and block actions should send a clear reason; rejected listing
notifications route owners back to their account or seller listing pages.

## Part Request And Offers Flow

- `GET /api/part-requests/open`
- `GET /api/part-requests/{id}`
- `GET /api/my/part-requests/{id}`
- `POST /api/part-requests`
- `GET /api/part-requests/my`
- `PUT /api/part-requests/{id}`
- `PATCH /api/part-requests/{id}/status`
- `GET /api/part-requests/{id}/status-history`
- `GET /api/part-requests/{partRequestId}/offers`
- `GET /api/part-requests/offers/{offerId}`
- `POST /api/part-requests/{partRequestId}/offers`
- `PUT /api/part-requests/offers/{offerId}`
- `PATCH /api/part-requests/offers/{offerId}/status`
- `POST /api/my/part-requests/{requestId}/offers/{offerId}/accept`
- `POST /api/my/part-requests/{requestId}/offers/{offerId}/reject`

Upload part request or offer images first, then include their URLs in the request or offer DTO:

- `POST /api/uploads/part-request-images/many`
- `POST /api/uploads/part-request-images/single`
- `POST /api/uploads/seller-offer-images/many`
- `POST /api/uploads/seller-offer-images/single`

### Customer part requests (Stage 19J)

Customer request pages:

- `/account/requests`
- `/account/requests/create`
- `/requests/create` public shortcut; guests are sent to
  `/login?returnUrl=/account/requests/create`

Frontend request creation flow:

- protected customer route loads catalog lookups for city, currency, brand/model,
  generation, body code, engine code, part category, and subcategory
- selected images are uploaded to `part-request-images` before create
- `POST /api/part-requests` creates the request with title, partName,
  description, optional vehicle/catalog IDs, cityId, contact fields, optional
  `maxBudget`/`currencyId`, and `images`
- `GET /api/part-requests/my?take=50` renders the customer's own requests

Backend note: the existing schema supports `MaxBudget` and `CurrencyId`; Stage
19J exposes those fields through the part request DTOs without a migration. A
separate minimum budget field is not part of the backend contract.

Seller offer UI remains intentionally unimplemented in Stage 19J.

### Seller offers (Stage 19K)

Approved seller request pages:

- `/seller/requests`
- `/seller/requests/{id}`

Frontend seller offer flow:

- seller routes use `GET /api/my/seller-profile` for the approved-seller guard
- `GET /api/part-requests/open?take=50` loads open/offer-received request cards
- `GET /api/part-requests/{id}` loads request detail
- `GET /api/part-requests/{partRequestId}/offers` loads current offers for the
  request
- selected offer images upload through `seller-offer-images` before create
- `POST /api/part-requests/{partRequestId}/offers` creates an offer with
  `sellerProfileId`, `price`, `currencyId`, optional `message`, optional
  `deliveryNote`, and optional `images`

Backend Stage 19K notes:

- offer image support uses the existing upload and seller-offer image schema
- `GET /api/part-requests/open` now includes requests in `Open` and
  `OfferReceived` status so multiple sellers can continue to see active
  requests after the first offer
- request cards now include images and accurate offer counts
- offer creation requires an active approved seller profile owned by the
  authenticated user, rejects offers on the seller's own request, and only
  allows active requests (`Open` or `OfferReceived`)

Known not implemented in Stage 19K:

- customer offer comparison/detail UI
- offer accept/reject flow
- messaging UI
- payment/checkout
- OEM/VIN integration

### Customer offer comparison (Stage 19L)

Customer request detail page:

- `/account/requests/{id}` — owner-only request detail with a read-only seller
  offer comparison (guests are sent to
  `/login?returnUrl=/account/requests/{id}` by the account shell guard)

Frontend flow:

- `GET /api/my/part-requests/{id}` loads the current user's own request together
  with its offers. Ownership is enforced server-side: requests that do not
  belong to the caller return the same `400` "not found" envelope as missing
  requests, so existence is not leaked. Use this owner-scoped endpoint (not the
  anonymous `GET /api/part-requests/{id}`) for the account request detail page.
- Offers are rendered read-only and sorted client-side (newest, price
  ascending/descending). Each offer shows seller name/slug/logo, seller city,
  price/currency, message, delivery note, status, created date, and offer
  images.

Backend Stage 19L notes (minimal, migration-free):

- added `GET /api/my/part-requests/{id}` (`MyPartRequestsController`,
  authenticated, owner-checked) returning `PartRequestDetailDto`
- `PartRequestDetailDto.Offers` now uses `SellerOfferDetailDto` (extends the
  card shape) so offers carry `deliveryNote` and `images`; this is additive for
  existing consumers of the request detail
- added `sellerCityName` to `SellerOfferCardDto` (and therefore the detail DTO),
  populated by including `SellerProfile.City` in the offer/detail queries
- no offer accept/reject endpoint was added; accept/reject and messaging remain
  future stages

Known not implemented in Stage 19L:

- offer accept/reject flow
- messaging UI
- payment/checkout
- OEM/VIN integration

### Offer accept/reject lifecycle (Stage 19N)

Customer-owned request detail now supports offer decisions through owner-scoped
endpoints:

```txt
POST /api/my/part-requests/{requestId}/offers/{offerId}/accept
POST /api/my/part-requests/{requestId}/offers/{offerId}/reject
```

Both endpoints require cookie-authenticated account access and use the same
non-leaking ownership rule as `GET /api/my/part-requests/{id}`: missing and
non-owned requests return the same not-found envelope.

Lifecycle rules:

- only pending offers on the current user's own `Open` or `OfferReceived`
  request can be accepted or rejected
- accepting one offer marks it `Accepted`, marks other pending offers on that
  request `Rejected`, closes the part request, and writes a
  `PartRequestStatusHistory` entry from the previous request status to `Closed`
- rejecting one offer marks only that offer `Rejected`; the request remains
  active and can still receive or show other offers
- accepted/closed requests are no longer returned from
  `GET /api/part-requests/open`, so sellers cannot create new offers for them
- the endpoints return refreshed `PartRequestDetailDto` data so the frontend can
  update the comparison page immediately

Frontend Stage 19N notes:

- `/account/requests/{id}` shows confirmation dialogs for pending offer accept
  and reject actions
- accepted offers are highlighted and a selected-offer summary is shown above
  the comparison list
- rejected offers stay visible with a rejected status badge
- seller request detail previews now show offer status badges so sellers can see
  pending/accepted/rejected state
- offer-card messaging remains disabled because no part-request/offer
  conversation start endpoint exists yet

Known not implemented in Stage 19N:

- payment/checkout
- order creation
- delivery, escrow, or settlement workflow
- part-request or offer conversation start routes
- OEM/VIN integration

## Messaging Flow

- `GET /api/messaging/conversations`
- `GET /api/messaging/conversations/{conversationId}`
- `GET /api/messaging/conversations/{conversationId}/messages`
- `POST /api/messaging/conversations/listing`
- `POST /api/messaging/messages`
- `POST /api/messaging/conversations/{conversationId}/read`
- `GET /api/messaging/unread-count`

Message attachments should be uploaded first through
`POST /api/uploads/message-attachments/many`, then sent as `attachments` in the
message DTO:

```json
{
  "conversationId": 123,
  "body": "Salam",
  "attachments": [
    {
      "fileUrl": "/uploads/message-attachments/file.jpg",
      "fileName": "file.jpg",
      "contentType": "image/jpeg",
      "sizeBytes": 12345
    }
  ]
}
```

### Messaging UI (Stage 19M)

Frontend routes:

- `/account/messages`
- `/account/messages/{id}`
- `/seller/messages`
- `/seller/messages/{id}`

Stage 19M UI supports conversation list/detail, send message, read marking,
optional attachments, unread-count badges in customer/seller sidebars, and
SignalR-assisted refetching with REST fallback.

Listing conversation start uses:

```txt
POST /api/messaging/conversations/listing
```

with:

```json
{
  "listingId": 123,
  "initialMessage": "Salam, bu elanla maraqlaniram.",
  "attachments": []
}
```

The backend infers the seller participant from the listing owner or seller
profile when `sellerUserId` is not supplied. This avoids exposing private seller
user ids through public listing detail DTOs. Guest listings without an owner or
seller profile cannot start internal messaging.

No part-request or seller-offer conversation start endpoint exists yet. The
frontend must keep offer-card messaging disabled until a route such as
`POST /api/messaging/offers/{offerId}/start` is added.

Realtime:

- Hub: `/hubs/messaging`
- Client methods: `JoinConversation(conversationId)`, `LeaveConversation(conversationId)`
- Events: `message.sent`, `conversation.read`, `unread-count.changed`

The browser frontend connects with credentials/cookies. If SignalR negotiation
fails, the messaging UI must continue through REST reads/writes and manual or
event-triggered refetching.

## Notification Flow

- `GET /api/notifications?take=50&unreadOnly=false`
- `GET /api/notifications/unread-count`
- `PATCH /api/notifications/{id}/read`
- `PATCH /api/notifications/read-all`

Notification responses use the standard API envelope and include fields such as
`id`, `typeCode`, `title`, `message`, `targetType`, `targetId`, `url`,
`isRead`, `createdAt`, and `readAt`.

Unsafe notification mutations require credentials and the `X-XSRF-TOKEN`
header. Users only see and mark their own notifications.

SignalR notification events are emitted through the messaging hub:

```txt
notification.created
notification.unread-count.changed
```

The frontend should refetch notification unread count and relevant notification
lists when these events arrive.

## Admin Flow

All admin endpoints require an authenticated admin or super admin session.

- `GET /api/admin/dashboard/summary`
- `GET /api/admin/listings/moderation`
- `PATCH /api/admin/listings/moderation/{listingId}/status`
- `GET /api/admin/sellers/moderation`
- `GET /api/admin/users/latest`
- `GET /api/admin/payments/transactions`
- `PATCH /api/admin/payments/transactions/{transactionNumber}/status`
- `GET /api/admin/localization/entity-translations`
- `POST /api/admin/localization/entity-translations`
- `GET /api/admin/seo/metadata`
- `POST /api/admin/seo/metadata`

Use development admin bootstrap only for local setup. Never expose admin creation through the frontend.

## Stage 19R-Fix Core Product Logic Cleanup

Role and seller rules:

- A normal registered user is an individual user with `User` role by default.
- Store/seller access is granted only after a linked `SellerProfile` is approved.
- Admin seller approval changes the seller profile status to approved/active and
  promotes the linked user from `User` to `Seller`.
- Pending, rejected, or blocked seller applications must not grant `/seller`
  access; the frontend seller shell should continue checking the current seller
  profile status, not role alone.

Guest part requests:

- `POST /api/part-requests` accepts anonymous requests.
- If the caller is authenticated, the API attaches the current user id.
- If the caller is anonymous, `UserId` remains null and `IsGuestRequest=true`.
- Guest request contact fields are the fields the guest intentionally submits:
  contact name plus phone, WhatsApp, or email.
- `part-request-images` uploads are allowed as a public upload scope for the
  request create flow.

Seed and catalog:

- Default/foundation seed is limited to useful marketplace data: languages,
  currencies, cities, vehicle brands/models/catalog values, seller profile
  types, categories/subcategories, aliases, system settings, and admin bootstrap
  when configured.
- Demo users, sellers, listings, part requests, offers, conversations, messages,
  notifications, payments, reports, and logs remain optional development demo
  data. Use `DemoSeed:Enabled=true` or `SeedOptions:EnableDemoSeed=true` only
  when fake demo data is intentionally wanted.
- Part categories/subcategories can return `nameTranslations` keyed by language
  code for AZ/RU/EN catalog display.
- Listing search matches normal keyword fields, OEM/alternative codes, vehicle
  fields, category/subcategory names, and category/subcategory aliases including
  Azerbaijani, Russian, transliteration, and English seed terms.

Frontend routing:

- `/requests/create` is public and should not redirect guests to login.
- `/account/requests/create` remains the authenticated account route using the
  same request form.
- `Elan yerləşdir` routes guests to `/listings/create`, individual users to
  `/account/listings/create`, and approved sellers to `/seller/listings/create`.
- `Sorğu yarat` always routes to `/requests/create`.

Known not implemented in Stage 19R-Fix:

- full public request board (`/requests`, `/requests/{id}`)
- guest request tracking link/token
- individual user request responses
- full UI translation for every page
- payment/checkout, order creation, delivery tracking, escrow
- external OEM/VIN integration
- deployment

## Stage 19S Public Request Board

Public request visibility:

- `GET /api/part-requests/open` is anonymous and returns safe public request
  cards for `Open` and `OfferReceived` requests only.
- Query filters supported by the public board: `query`, `brandId`,
  `carModelId`, `carGenerationId`, `partCategoryId`, `partSubCategoryId`,
  `cityId`, `oemCode`, `alternativeCode`, `status`, `page`, and `take`.
- Public search matches title/part name, description, OEM/alternative codes,
  brand/model, city, category/subcategory names, and category/subcategory
  aliases seeded for AZ/RU/EN-style search.
- `GET /api/part-requests/{id}` is anonymous and now returns the safe public
  detail DTO for visible open requests. Closed, cancelled, expired, deleted, or
  otherwise non-public requests return the normal not-found failure envelope.

Privacy and contact handling:

- Public request DTOs do not expose registered-user email, internal user id,
  owner-private profile data, admin notes, or owner offer-comparison data.
- Public detail does not expose seller offer lists. Owner offer comparison
  remains scoped to `GET /api/my/part-requests/{id}`.
- Guest phone/WhatsApp is not shown in full. If the request is a guest request
  and public contact preview is intentionally allowed by the stored contact
  flags, public detail returns a masked `contactPreview`; otherwise it is null.
- Sellers should use the existing approved-seller offer flow instead of public
  phone scraping.

Frontend routes:

- `/requests` is the public marketplace board for open part requests.
- `/requests/{id}` is a safe, read-only public detail page.
- `/requests/create` remains the public guest/authenticated create form.
- `/account/requests` and `/account/requests/{id}` remain authenticated owner
  lifecycle and offer comparison surfaces.
- Seller CTAs route guests to login, non-sellers to the seller application or
  status page, and approved sellers to `/seller/requests/{id}`.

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

## Stage 19T Multilingual Catalog Foundation

Catalog APIs:

- `GET /api/catalog/part-categories` and category subcategory endpoints return
  `nameTranslations` dictionaries keyed by language code when seed/admin
  translations exist.
- Frontend catalog labels should use selected `az`, `ru`, or `en`, then fall
  back to `az`, then `name`.

Search:

- Public listing search now sends the main `query` as `partAliasKeyword` too.
- Listing and public request search match category/subcategory names,
  AZ/RU/EN entity translations, aliases, OEM/alternative codes, vehicle fields,
  and normal title/description/part-name fields.
- Seed aliases include common AZ/RU/EN/transliteration terms such as
  `nakladka`, `far`, `amartizator`, `amortizator`, `rulevoy reyka`,
  `rulevaya reyka`, `ABS blok`, and `turbo`.

Frontend language preference:

- Supported UI languages are `az`, `ru`, and `en`; default is `az`.
- `?lang=az|ru|en` can set the UI language.
- The selected language is stored only in `localStorage` under
  `autoparts.ui.language`. It is not an auth token and must not be used for
  authentication or authorization.

Out of scope for Stage 19T:

- full admin translation workflow
- localized SEO routes
- external translation/OEM/VIN APIs
- payment, order, delivery, deployment

## Stage 19U Marketplace Polish Notes

Frontend UX expectations:

- Public homepage is structured as a marketplace entry point with hero search,
  quick searches, latest/featured listings, latest requests, seller highlights,
  trust cards, and CTA strips.
- Listing, request, and seller cards are shared public components and should
  remain safe for mobile grids and list layouts.
- `/listings` and `/requests` filters remain URL-param based, with mobile
  collapsible panels and active filter chips.
- Category/subcategory labels still use the Stage 19T language preference and
  `nameTranslations` fallback rules.
- Public request cards/details continue to expose only safe public request data;
  guest contact is shown only as an already-masked preview when the backend
  provides it.

Known not implemented in Stage 19U:

- full app translation
- seller store profile edit
- payment/checkout
- order creation
- delivery tracking
- escrow
- external OEM/VIN provider
- deployment

## Stage 20B-Fix-1 Marketplace Browsing Notes

Frontend behavior:

- The public homepage uses a compact marketplace search area with a central
  search input, popular quick-search chips, DB-driven category shortcuts, and
  small CTAs for browsing listings, creating a request, and posting a listing.
- Quick-search chips navigate to `/listings?query=...`; category shortcuts
  navigate to `/listings?categoryId=...`.
- `/listings` filters stay synchronized with URL params. Clearing filters
  returns to `/listings` and resets infinite pagination.
- Listing cards are compact, whole-card clickable, and keep the favorite action
  separate so favorite clicks do not navigate.
- Homepage, `/listings`, and public store grids load listing records in chunks
  of 4 using the existing `page` and `pageSize` query contract. Skeleton cards
  render while the next chunk loads, and a small load-more control remains as a
  fallback.

Search/API behavior:

- Broad marketplace text search should be sent as `keyword`.
- `partAliasKeyword` is reserved for explicit alias filtering and should not be
  populated automatically from every free-text query.
- Public listing grids order active VIP/featured/promoted listings first, then
  the latest approved listings. This ordering is applied in API queries rather
  than only in frontend sorting.
- The separate homepage featured/VIP section is hidden for now; promotion
  badges still render on cards inside normal grids.

Stage guardrails:

- The development database must not be reset, wiped, truncated, recreated,
  reseeded, or cleaned for this stage.
- Payment/checkout, order creation, delivery tracking, escrow, paid external
  APIs, deployment, and mobile bottom navigation are outside this stage.

## Stage 20B-Fix-2 Mobile App Navigation

Frontend behavior:

- `AutoParts.Admin/src/components/mobile/mobile-app-nav.tsx` provides the shared
  bottom navigation for public, customer, seller, and admin shells below the
  `md` breakpoint. Existing tablet/desktop headers and sidebars remain the
  primary navigation.
- The mobile tab set is role/context aware:
  - guest/public: home, listings, requests, stores, login/account
  - customer: home, listings, own requests, post listing, account
  - seller applicant: account, own listings, own requests, seller status,
    notifications
  - approved seller: seller dashboard, seller listings, open requests, messages,
    seller profile
  - admin: admin dashboard, listing moderation, seller moderation, reports, users
- The centered quick-action button opens contextual shortcuts for the current
  role. Message and notification badges are display-only counts backed by the
  existing unread-count hooks; no new messaging or notification contracts were
  added.
- Public mobile header search routes to the existing listing search contract via
  `/listings?query=...`; empty submit routes to `/listings`.
- Static mobile labels belong in the frontend dictionary. Catalog/category names
  continue to come from database `nameTranslations`.

Stage guardrails:

- This is a frontend presentation/navigation stage. No API contract, payment,
  checkout, order, delivery, escrow, paid provider, or deployment behavior was
  added.
- The development database must not be reset, wiped, truncated, recreated,
  reseeded, or cleaned for this stage. Keep
  `SeedOptions:ResetUserGeneratedDataOnStartup=false`.

## Stage 21B Seller Profile Round-Trip + Working Hours Editor

**No migration was added** — the audit confirmed the DB already carries every
touched column (`InstagramUrl`, `FacebookUrl`, `TikTokUrl`, `Latitude`,
`Longitude`, `IsPremium`, `ViewCount`, `PhoneClickCount`, `WhatsAppClickCount`).
Stage 21B only wires these existing columns through DTOs / mapping / UI.

Contract changes:

- `PUT /api/my/seller-profile/{id}` now accepts `instagramUrl`, `facebookUrl`,
  `tikTokUrl`, `latitude`, `longitude` in the body. All are optional.
- `PUT /api/my/seller-profile/{id}` now returns the **full fresh**
  `SellerProfileDetailDto` (previously returned only `Id` / `Slug`). The
  frontend uses this to call `queryClient.setQueryData` and eliminate the
  Stage 21A "city görünmür" race after save.
- `GET /api/my/seller-profile`, `GET /api/sellers/by-slug/{slug}`,
  `GET /api/sellers/{id}`, and `GET /api/sellers/individual/{slug}` now include
  `instagramUrl`, `facebookUrl`, `tikTokUrl`, `latitude`, `longitude`,
  `isPremium`, `viewCount`, `phoneClickCount`, `whatsAppClickCount` on the
  detail DTO. `viewCount` / click counters are read-only.
- `GET/PUT /api/my/seller-profile/{sellerProfileId}/working-hours` — existing
  contract, unchanged. Frontend now consumes it: `useSellerWorkingHours` /
  `useUpdateSellerWorkingHours` hooks live in
  `src/features/seller-dashboard/hooks.ts`. Payload: `{ workingHours: [{ dayOfWeek: 1..7, isClosed, opensAt: "HH:mm:ss" | null, closesAt: "HH:mm:ss" | null }] }`.

Frontend behavior:

- `/seller/profile` now includes a "Sosial linklər" input row (Instagram /
  Facebook / TikTok) and an "İş saatları" section with 7 day rows and a
  "İş saatlarını yadda saxla" button.
- Form `reset()` waits for `cities` and `sellerProfileTypes` queries to settle
  so the Radix Select can resolve `value="1"` to a `SelectItem` and doesn't
  briefly flash the placeholder.
- `useUpdateSellerStoreProfile.onSuccess` calls
  `queryClient.setQueryData(sellerDashboardKeys.profile, freshDto)` so the
  UI shows the saved values immediately.
- Public listing detail same-seller rail title branches on
  `listing.sellerType`: `listingDetail.storeOtherListings` for Store,
  `listingDetail.individualOtherListings` for Individual. Guest listings still
  render no seller profile link.
- New AZ/RU/EN dictionary keys under `sellerProfile.*` and
  `listingDetail.storeOtherListings` / `.individualOtherListings`.

The development database must not be reset for this stage. Keep
`SeedOptions:ResetUserGeneratedDataOnStartup=false`.

## Stage 20C Free Promotion / Doping Foundation

Free, admin-controlled promotion foundation. **No real payment is implemented.**
The `Price` field on packages is `0` and `IsFreeCurrently = true` while the
marketplace is early; `FuturePrice` carries the intended paid price for later
billing. No checkout, order, delivery, escrow, or payment provider integration
was added.

Endpoints (existing, unchanged contracts):

- `GET  /api/promotions/packages` — active packages with `promotionTypeCode`
  (`Vip`/`Bump`/`Featured`/`Premium`), `price`, `futurePrice`, `isFreeCurrently`,
  `durationDays`, and the classic `makesVip`/`makesFeatured`/`movesToTop`/
  `highlightsListing` flags.
- `POST /api/my/listings/{listingId}/promotions` — owner requests a promotion
  for their own approved public listing. Returns 400 if the listing is not
  owned, not approved/public, or already has an active same-type promotion.
- `GET  /api/admin/promotions?take=` — admin lists promotion requests.
- `POST /api/admin/promotions/{id}/approve` — flips the promotion to
  `Active` and sets `StartsAt = now`, `EndsAt = now + DurationDays`, plus the
  listing's `IsVip` / `IsFeatured` flag if the package sets them.
- `POST /api/admin/promotions/{id}/reject` (body: `{ "reason": "..." }`) —
  records the rejection reason and notifies the owner.

Public listing DTOs expose `isVip`, `isFeatured`, and `activePromotionTypes`
(e.g. `["VIP"]`, `["SearchBoost"]`). Search ordering already prioritizes active
non-expired promotions ahead of normal listings for `VipFirst`, `FeaturedFirst`,
and default sorts, using either the listing flag or a live join to
`ListingPromotions`.

Schema: EF migration `Stage20C_PromotionFoundationSchema` and the model
snapshot include `PromotionPackage.FuturePrice / IsFreeCurrently / PromotionTypeCode`
and `ListingPromotion.ApprovedAt / ApprovedByAdminId / IsFree / PaymentStatus /
PromotionStatus / RejectionReason / RequestedByUserId`. The earlier runtime
errors (`column p.FuturePrice does not exist`, `column l.ApprovedAt does not exist`)
are resolved.

The development database must not be reset for this stage. Keep
`SeedOptions:ResetUserGeneratedDataOnStartup=false`.

## Stage 20B-Hotfix-2 Guest Auth Cleanup + Duplicate Key Fix

Frontend-only stabilization (no backend contract change):

- `GET /api/auth/me` returning 401 is the expected guest state. The frontend
  now treats it as "unauthenticated" (returns `null` and stops there) and no
  longer triggers `POST /api/auth/refresh` on that 401. The refresh flow still
  fires for **non-auth** protected endpoints when the access-token cookie
  expires for a logged-in user.
- Auth endpoints (`/auth/me`, `/auth/login`, `/auth/register`, `/auth/refresh`,
  `/auth/logout`) are all excluded from the 401 → refresh → retry interceptor,
  so guests no longer see repeated `refresh` 400/429 in the browser network log.
- Public listing grids (homepage latest, `/listings` search, store pages,
  individual-seller pages, listing-detail related/same-seller rails) dedupe by
  id via a shared `uniqueById` helper and use section-prefixed React keys, so
  no duplicate-key warnings fire when the backend order shifts between infinite
  pages or when the same listing appears in adjacent rails.
- No API contract, no schema, no payment/checkout/order/delivery/escrow
  behavior was added. The development database was not reset. Keep
  `SeedOptions:ResetUserGeneratedDataOnStartup=false`.

## Stage 20B-Fix-3 Mobile Seller Dashboard + Quick Actions

Frontend behavior (no backend contract change):

- `/seller` renders an app-style layout below the `sm` breakpoint (compact store
  status card without an oversized cover, a primary action row, a 2×2 stats
  grid, an app-like management tile grid, and a recent-activity block). The
  tablet/desktop hero and sidebar are preserved.
- The mobile bottom-nav center `+` opens a seller-specific quick-action bottom
  sheet for approved sellers: a store name/status header plus an 8-tile launcher
  (new listing, my listings, part requests, messages, notifications, store
  profile, public store `/sellers/{slug}`, personal account `/account`). It
  closes on outside click, Escape, close button, and route change. Other roles
  keep their existing quick menus.
- Data comes only from existing endpoints: `GET /api/my/seller-profile` (store
  name, `slug`, status, city), `GET /api/my/listings` (active/pending stats),
  and the messaging/notification unread-count endpoints. No new API, and unsafe
  actions still send `X-XSRF-TOKEN`.
- Only approved sellers reach `/seller`; the seller status guard redirects other
  roles. New static labels use `sellerMobile.*` dictionary keys (AZ/RU/EN);
  catalog names stay DB-driven.
- No payment, checkout, order, delivery, escrow, paid-provider, or deployment
  behavior was added, and the development database was not reset. Keep
  `SeedOptions:ResetUserGeneratedDataOnStartup=false`.

## Stage 19V Full i18n Resource Cleanup

Frontend i18n:

- static public/customer/seller UI labels belong in
  `AutoParts.Admin/src/features/language`
- the frontend dictionary supports `az`, `ru`, and `en`
- translation lookup falls back to AZ and then the key, so missing keys do not
  crash the UI
- the frontend API client sends the selected UI language as `Accept-Language`
- `?lang=az|ru|en` and `autoparts.ui.language` remain the UI language controls

Catalog i18n:

- catalog data remains backend/database-driven
- category/subcategory options and detail display continue to use
  `nameTranslations` through `getLocalizedName`
- aliases remain backend seed/database search data, not frontend dictionary
  entries

Backend i18n:

- `AutoParts.Business/Resources/SharedResource*.resx` remains the resource
  foundation
- Stage 19V added minimal validation/error aliases such as
  `Validation.Required`, `Auth.Unauthorized`, `Listing.NotFound`,
  `Request.NotFound`, `Offer.NotPending`, and `Seller.NotApproved`
- high-value offer lifecycle and seller-not-approved failures use the new
  resource keys where practical

Notification localization decision:

- current notifications store generated text at creation time
- existing notification rows are not migrated
- a future stage can store notification type plus payload and render localized
  text client-side or server-side

Known not implemented in Stage 19V:

- full admin translation
- SEO localized routes
- professional route-based i18n
- notification payload-based localization
- migration of old notifications
- external translation API
- external OEM/VIN provider
- payment/checkout
- order creation
- delivery tracking
- escrow
- deployment

## Stage 19W Seller Store Profile Polish

Public seller APIs:

- `GET /api/sellers/latest` returns approved/verified active seller cards and
  now includes additive `description` and `listingsCount` fields.
- `GET /api/sellers/{id}` and `GET /api/sellers/by-slug/{slug}` remain the
  public seller detail endpoints. Frontend store pages should use the returned
  logo, banner, city, address, contact fields, branches, brands, and working
  hours directly.
- Public store listing previews should continue to use
  `GET /api/listings/search?sellerProfileId={sellerId}` so only approved,
  unexpired listings appear.

Approved seller profile editing:

- `/seller/profile` uses `GET /api/my/seller-profile` to load the approved
  seller's profile.
- Store profile saves use `PUT /api/my/seller-profile/{id}` with the existing
  profile DTO fields: `name`, `sellerProfileTypeId`, `cityId`, `phoneNumber`,
  `whatsAppNumber`, `email`, `address`, `websiteUrl`, `description`,
  `logoUrl`, `bannerUrl`, and existing `brandIds`.
- Seller logo and cover image uploads use authenticated upload scopes:
  `POST /api/uploads/seller-logos/single` and
  `POST /api/uploads/seller-covers/single`.
- The seller guard and admin approval logic are unchanged: only approved seller
  profiles can access `/seller`, `/seller/listings`, `/seller/requests`, and
  `/seller/profile`.

Frontend routes:

- `/seller` is the approved seller dashboard with store identity, quick actions,
  listing stats, notifications, and shortcuts.
- `/seller/profile` is the approved seller store profile editor.
- `/sellers` is the public seller directory with search, type, city, and take
  filters.
- `/sellers/{slug}` is the public store page with contact/profile/details and
  approved listing previews.

Known not implemented in Stage 19W:

- branch management UI
- working-hours management UI
- payment/order/delivery/escrow
- external OEM/VIN provider
- deployment

## Stage 19X Promotions / VIP Listings

Promotion package discovery:

- `GET /api/promotions/packages`
- `GET /api/promotions/packages/active`
- Existing compatibility route remains: `GET /api/monetization/promotion-packages`

Owner promotion request:

- `POST /api/my/listings/{listingId}/promotions`
- Authenticated owner only.
- Listing must be approved/public.
- Request body: `promotionPackageId`, optional `note`, optional
  `paymentMethod` (`Manual` is used by the frontend in this stage).
- The backend creates a manual pending promotion/payment record. No online
  payment capture or checkout is performed in Stage 19X.

Owner listing DTOs now include:

- `activePromotions`
- `activePromotionTypes`
- `canPromote`

Public listing cards/details expose safe display flags:

- `isVip`
- `isFeatured`
- `activePromotionTypes`

Only active, non-expired promotion windows affect public badges and featured/VIP
listing queries. Pending, rejected, expired, and cancelled promotions do not
boost public display.

Admin promotion moderation:

- `GET /api/admin/promotions`
- `GET /api/admin/promotions/{id}`
- `POST /api/admin/promotions/{id}/approve`
- `POST /api/admin/promotions/{id}/reject`

Approval activates the promotion, sets `startsAt = now`, sets
`endsAt = now + package.durationDays`, syncs listing VIP/Featured display flags,
and notifies the owner when notification services are available. Rejection stores
the safe reason on the manual payment transaction and notifies the owner.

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

Deployment docs:

- `AutoParts.Api/Docs/deployment-guide.md`
- `AutoParts.Api/Docs/production-smoke-checklist.md`

Production environment keys are documented with placeholders only. Backend
configuration uses `ConnectionStrings__DefaultConnection`, `Jwt__SecretKey`,
`AuthCookies__Secure`, `AuthCookies__SameSite`, `Cors__AllowedOrigins__0`,
`DemoSeed__Enabled`, `SeedOptions__EnableDemoSeed`, and `FileStorage__*`.

Frontend configuration uses:

- `NEXT_PUBLIC_API_BASE_URL`
- `NEXT_PUBLIC_SIGNALR_BASE_URL`
- `NEXT_PUBLIC_APP_URL`
- `NEXT_PUBLIC_DEFAULT_LANGUAGE`

Security notes:

- Access and refresh tokens remain in HttpOnly cookies.
- The readable `XSRF-TOKEN` cookie is intentional for the double-submit CSRF
  flow.
- Authenticated unsafe requests must send `X-XSRF-TOKEN`.
- Wildcard CORS origins are rejected when credentialed cookies are enabled.
- OpenAPI and Scalar remain Development-only.
- `/health` now includes database connectivity.
- Local uploads require persistent disk, mounted volume, or S3/R2-compatible
  storage for stateless production deployment.

## Stage 21C-1: Admin Catalog Foundation

Base route: `/api/admin/catalog` (requires `AdminOnly` policy, HttpOnly cookie auth + `X-XSRF-TOKEN` for unsafe methods).

- `GET|POST /part-categories`, `PUT|PATCH /part-categories/{id}`, `PATCH /part-categories/{id}/status`
- `GET|POST /part-subcategories?partCategoryId=`, `PUT|PATCH /part-subcategories/{id}`, `PATCH /part-subcategories/{id}/status`
- `GET|POST /brands`, `PUT|PATCH /brands/{id}`, `PATCH /brands/{id}/status`
- `GET|POST /cities`, `PUT|PATCH /cities/{id}`, `PATCH /cities/{id}/status`

Save payload:
```
{ "name": "...", "slug": "...", "displayOrder": 0, "isActive": true,
  "partCategoryId": 1,           // only for subcategories
  "countryName": "...", "logoUrl": "...",  // brands only
  "nameTranslations": { "az": "...", "ru": "...", "en": "..." } }
```

Status payload: `{ "isActive": true|false }`.

Rules:
- AZ name required; RU/EN optional.
- Translations upserted into `EntityTranslation` (FieldName = "Name"). No duplicates.
- Never hard-delete; deactivation only.
- A category cannot be deactivated while it has active subcategories.
- Duplicate name/slug validation per entity (subcategory: within same parent).

Public catalog changes:
- `PartCategoryDto`, `PartSubCategoryDto`, `BrandDto`, `CityDto` all expose `nameTranslations` for AZ/RU/EN switching.
- Public endpoints still filter to `IsActive == true` items only.

## Stage 21C-2: Vehicle Catalog Management

Additional admin routes under `/api/admin/catalog` (same auth policy as 21C-1):

- `GET|POST /car-models`, `PUT /car-models/{id}`, `PATCH /car-models/{id}/status` — `GET` supports `?brandId=`.
- `GET|POST /car-generations`, `PUT /car-generations/{id}`, `PATCH /car-generations/{id}/status` — `GET` supports `?carModelId=`.
- `GET|POST /engine-codes`, `PUT /engine-codes/{id}`, `PATCH /engine-codes/{id}/status` — `GET` supports `?carModelId=&carGenerationId=`.
- `GET|POST /body-codes`, `PUT /body-codes/{id}`, `PATCH /body-codes/{id}/status` — `GET` supports `?carModelId=&carGenerationId=`.

Save payload extras (in addition to the 21C-1 shape): brandId, carModelId, carGenerationId, code, mainCode, displayName, bodyTypeName, fuelTypeName, displacement, yearFrom, yearTo.

Rules:
- Car model requires `brandId` and unique `(brandId, name/slug)`.
- Car generation requires `carModelId` and unique `(carModelId, name)`.
- Engine/body codes require `carModelId` + `code`; unique `(carModelId, code)`.
- `AZ` name optional for engine/body codes, required for models and generations.
- Translations upsert into `EntityTranslation` (`FieldName = "Name"`). Never hard-delete.

Public catalog: `CarModelDto`, `CarGenerationDto`, `EngineCodeDto`, `BodyCodeDto` now include `nameTranslations`. Endpoints preserve existing shape.
