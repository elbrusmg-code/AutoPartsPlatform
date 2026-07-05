# Production Smoke Checklist

Run this checklist after every production-like deployment. Use seeded demo data
only in Development; production checks should use manually created test accounts.

## Auth

- Login as customer, seller, and admin.
- Refresh a protected page after access-token expiry.
- Logout clears the session and protected API calls return `401`.
- Hard refresh preserves a valid cookie session.
- Confirm no JWT is stored in `localStorage` or `sessionStorage`.

## Public

- Open `/`.
- Open `/listings`.
- Open a listing detail page.
- Open `/requests`.
- Open a request detail page.
- Open `/sellers`.
- Open a seller detail page.
- Change language between AZ, RU, and EN.

## Customer

- Create a listing.
- Edit the listing.
- Create a part request.
- Compare seller offers on a request.
- Accept and reject offers where applicable.
- Open messages and send a message.
- Confirm notifications load and unread count updates.

## Seller

- Open `/seller`.
- Edit `/seller/profile`.
- Create and edit a seller listing.
- Review requests and create an offer.
- Open messages and send a message.
- Confirm notifications load and unread count updates.
- Request a listing promotion from `/seller/listings/{id}/promote`.

## Admin

- Open `/admin`.
- Moderate a listing.
- Approve or reject a seller application.
- Approve and reject listing promotions.
- Review reports.
- Review logs.
- Review settings.

## Security

- Guest protected routes redirect or return `401`.
- Seller routes require an approved seller profile.
- Admin routes require an admin or super-admin role.
- Authenticated unsafe API mutation without `X-XSRF-TOKEN` is rejected.
- CORS allows only configured origins and sends credentials.
- Cookie flags match deployment model: `Secure=true`, and `SameSite=None` for
  cross-domain frontend/backend.

## Uploads

- Upload listing images.
- Upload seller logo and cover images.
- Upload part-request images.
- Upload seller-offer images.
- Upload a message attachment.
- Confirm uploaded URLs render after hard refresh.

## Promotions

- Owner can request a promotion only for an approved owned listing.
- Pending and rejected listings cannot be promoted.
- Admin can approve a promotion.
- Admin can reject a promotion with a reason.
- Active VIP/Featured badges appear publicly.

## Mobile Spot Check

Check these widths: `390px`, `768px`, and desktop.

- `/`
- `/listings`
- `/requests`
- `/sellers`
- `/account`
- `/seller`
- `/admin/login`

Confirm there is no document-level horizontal overflow, header controls and the
language switcher are usable, and cards remain readable.
