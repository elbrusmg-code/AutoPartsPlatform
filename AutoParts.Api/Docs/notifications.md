# Notifications

## REST endpoints

```txt
GET /api/notifications
GET /api/notifications/unread-count
PATCH /api/notifications/{id}/read
PATCH /api/notifications/read-all
```

## SignalR events

```txt
notification.created
notification.unread-count.changed
```

## Notes

Email, push, and SMS providers are not implemented yet.

Frontend notification bell can use the unread-count endpoint and SignalR events.
