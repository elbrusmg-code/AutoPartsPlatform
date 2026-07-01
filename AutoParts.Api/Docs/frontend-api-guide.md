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

Backend moderation behavior after edit is unchanged in Stage 19I: the current
listing status is kept by the existing update service.

## Part Request And Offers Flow

- `GET /api/part-requests/open`
- `GET /api/part-requests/{id}`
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

## Messaging Flow

- `GET /api/messaging/conversations`
- `GET /api/messaging/conversations/{conversationId}`
- `GET /api/messaging/conversations/{conversationId}/messages`
- `POST /api/messaging/conversations/listing`
- `POST /api/messaging/messages`
- `POST /api/messaging/conversations/{conversationId}/read`
- `GET /api/messaging/unread-count`

Message attachments should be uploaded first through `message-attachments`, then sent as URLs in message DTOs.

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
