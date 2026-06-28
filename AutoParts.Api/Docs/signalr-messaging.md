# SignalR messaging

SignalR realtime messaging is available at:

```txt
/hubs/messaging
```

The hub requires the same JWT access token used by the REST API. WebSocket clients can pass it with the SignalR query-string convention:

```txt
/hubs/messaging?access_token=<JWT>
```

The query-string token is accepted only for `/hubs/messaging`. Normal REST API JWT authentication still uses the `Authorization: Bearer <JWT>` header.

## Groups

Connections automatically join their private user group after authentication:

```txt
user:{userId}
```

Clients can join and leave conversation groups:

```txt
conversation:{conversationId}
```

Conversation group ownership is not rechecked in the hub in this foundation stage. Message sending and read operations still go through the existing REST API, which validates participants.

## Client methods

```txt
JoinConversation(conversationId)
LeaveConversation(conversationId)
Ping()
```

`Ping()` returns the server UTC timestamp.

## Client events

```txt
message.sent
conversation.read
unread-count.changed
```

`message.sent` is emitted after a successful REST message send. It is sent to the conversation group, the sender user group, and the receiver user group when the receiver can be resolved from the existing conversation DTO.

`conversation.read` is emitted after a successful REST read marker update.

`unread-count.changed` is emitted to the affected user group after successful message send or read operations when the unread count can be calculated.

## REST remains the write path

Sending messages is still done through REST:

```txt
POST /api/messaging/messages
```

The hub does not write messages to the database, send push notifications, send email notifications, or replace any existing messaging REST endpoint.
