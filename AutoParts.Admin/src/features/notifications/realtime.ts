"use client"

import type { HubConnection } from "@microsoft/signalr"

import { createMessagingConnection } from "@/features/messaging/realtime"

import type {
  NotificationRealtimeCreatedPayload,
  NotificationRealtimeUnreadPayload,
} from "./types"

export type NotificationRealtimeHandlers = {
  onNotificationCreated?: (payload: NotificationRealtimeCreatedPayload) => void
  onUnreadCountChanged?: (payload: NotificationRealtimeUnreadPayload) => void
}

export function createNotificationConnection() {
  return createMessagingConnection()
}

export function registerNotificationHandlers(
  connection: HubConnection,
  handlers: NotificationRealtimeHandlers
) {
  connection.on(
    "notification.created",
    (payload: NotificationRealtimeCreatedPayload) => {
      handlers.onNotificationCreated?.(payload)
    }
  )

  connection.on(
    "notification.unread-count.changed",
    (payload: NotificationRealtimeUnreadPayload) => {
      handlers.onUnreadCountChanged?.(payload)
    }
  )
}
