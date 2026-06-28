# Frontend API Guide

Protected endpoints require:

```txt
Authorization: Bearer <accessToken>
```

## Auth

- `POST /api/auth/register`
- `POST /api/auth/login`
- `POST /api/auth/refresh`
- `POST /api/auth/logout`
- `GET /api/auth/me`

Use `accessToken` for protected requests. Use `refreshToken` with `/api/auth/refresh` when the access token expires.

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
- `PUT /api/my/listings/{id}`
- `PATCH /api/my/listings/{id}/status`
- `POST /api/listings/{id}/favorite`

Create or update listing images by sending previously uploaded image URLs in the listing DTO.

## Seller Profile Flow

- `GET /api/sellers/latest`
- `GET /api/sellers/{id}`
- `GET /api/sellers/by-slug/{slug}`
- `GET /api/my/seller-profile`
- `POST /api/my/seller-profile`
- `PUT /api/my/seller-profile/{id}`
- `POST /api/my/seller-profile/{sellerProfileId}/branches`
- `PUT /api/my/seller-profile/{sellerProfileId}/working-hours`

Seller logos and covers should be uploaded first, then sent as URLs in seller profile DTOs.

## Part Request And Offers Flow

- `GET /api/part-requests/open`
- `GET /api/part-requests/{id}`
- `POST /api/part-requests`
- `GET /api/part-requests/my`
- `PUT /api/part-requests/{id}`
- `PATCH /api/part-requests/{id}/status`
- `POST /api/part-requests/{partRequestId}/offers`
- `PUT /api/part-requests/offers/{offerId}`
- `PATCH /api/part-requests/offers/{offerId}/status`

Upload part request or offer images first, then include their URLs in the request or offer DTO.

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

All admin endpoints require an admin or super admin token.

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
