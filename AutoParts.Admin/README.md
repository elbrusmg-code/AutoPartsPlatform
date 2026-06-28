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

- access token is stored in localStorage for local admin development
- the app redirects to `/admin`
- protected API calls attach the token as a Bearer token
- `401` responses clear the token and redirect to `/admin/login`

Refresh-token automation is intentionally not implemented yet.

## Implemented Pages

- `/` redirects to `/admin/login`
- `/admin/login`
- `/admin`
- `/admin/users`

The admin shell includes navigation links for future sections:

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

## Backend Integration

Current dashboard call:

```txt
GET /api/admin/dashboard/summary
```

SignalR package is installed for later realtime admin notifications and messaging features. No SignalR UI is implemented in this stage.

## Next Stages

- Admin users page
- Admin listings moderation page
- Admin sellers moderation page
- Payments and reports pages
- Notification bell integration
- SignalR admin realtime updates
- Customer/public frontend after admin panel foundations
