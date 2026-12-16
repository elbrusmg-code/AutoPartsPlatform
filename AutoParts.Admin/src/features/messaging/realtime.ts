"use client"

import {
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
  type HubConnection,
} from "@microsoft/signalr"

import { getSignalRBaseUrl } from "@/lib/runtime-config"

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
  return new HubConnectionBuilder()
    .withUrl(`${getSignalRBaseUrl()}/hubs/messaging`, {
      withCredentials: true,
    })
    .withAutomaticReconnect([1_000, 5_000, 15_000])
    .configureLogging(LogLevel.None)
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
