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

For unsafe methods such as `POST`, `PUT`, `PATCH`, and `DELETE`, read the `XSRF-TOKEN` cookie and send it as:

```txt
X-XSRF-TOKEN: <XSRF-TOKEN cookie value>
```

Bearer tokens are still accepted for backward compatibility through:

```txt
Authorization: Bearer <accessToken>
```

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
  application status without a separate call. Admin approval/rejection continues
  to use the existing `GET /api/admin/sellers/moderation` moderation contract,
  which is unchanged.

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
