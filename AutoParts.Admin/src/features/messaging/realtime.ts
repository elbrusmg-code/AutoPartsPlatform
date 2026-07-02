"use client"

import {
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
  type HubConnection,
} from "@microsoft/signalr"

import type {
  MessagingRealtimeMessagePayload,
  MessagingRealtimeReadPayload,
  MessagingRealtimeUnreadPayload,
} from "./types"

export type MessagingRealtimeHandlers = {
  onMessageSent?: (payload: MessagingRealtimeMessagePayload) => void
  onConversationRead?: (payload: MessagingRealtimeReadPayload) => void
  onUnreadCountChanged?: (payload: MessagingRealtimeUnreadPayload) => void
}

export function createMessagingConnection() {
  const baseUrl =
    process.env.NEXT_PUBLIC_SIGNALR_BASE_URL ??
    process.env.NEXT_PUBLIC_API_BASE_URL ??
    "http://localhost:5000"

  return new HubConnectionBuilder()
    .withUrl(`${baseUrl.replace(/\/$/, "")}/hubs/messaging`, {
      withCredentials: true,
    })
    .withAutomaticReconnect()
    .configureLogging(LogLevel.Warning)
    .build()
}

export function registerMessagingHandlers(
  connection: HubConnection,
  handlers: MessagingRealtimeHandlers
) {
  connection.on("message.sent", (payload: MessagingRealtimeMessagePayload) => {
    handlers.onMessageSent?.(payload)
  })

  connection.on("conversation.read", (payload: MessagingRealtimeReadPayload) => {
    handlers.onConversationRead?.(payload)
  })

  connection.on(
    "unread-count.changed",
    (payload: MessagingRealtimeUnreadPayload) => {
      handlers.onUnreadCountChanged?.(payload)
    }
  )
}

export async function joinConversation(
  connection: HubConnection | null,
  conversationId?: number
) {
  if (
    !connection ||
    !conversationId ||
    connection.state !== HubConnectionState.Connected
  ) {
    return
  }

  await connection.invoke("JoinConversation", conversationId)
}

export async function leaveConversation(
  connection: HubConnection | null,
  conversationId?: number
) {
  if (
    !connection ||
    !conversationId ||
    connection.state !== HubConnectionState.Connected
  ) {
    return
  }

  await connection.invoke("LeaveConversation", conversationId)
}
