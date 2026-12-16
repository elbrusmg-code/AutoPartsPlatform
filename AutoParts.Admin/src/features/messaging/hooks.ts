"use client"

import { useEffect, useRef, useState } from "react"
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"
import type { HubConnection } from "@microsoft/signalr"

import {
  archiveConversation,
  getConversationDetail,
  getConversationMessages,
  getConversations,
  getUnreadCount,
  markConversationRead,
  sendMessage,
  shareSellerLocation,
  startListingConversation,
  unarchiveConversation,
  uploadMessageAttachments,
} from "./api"
import {
  createMessagingConnection,
  joinConversation,
  leaveConversation,
  registerMessagingHandlers,
  type MessagingRealtimeHandlers,
} from "./realtime"
import type {
  SendMessagePayload,
  StartListingConversationPayload,
} from "./types"
import { registerRealtimeConnection } from "@/features/realtime/connection-manager"

export const messagingKeys = {
  all: ["messaging"] as const,
  conversations: (take = 50, archived = false) =>
    ["messaging", "conversations", take, archived] as const,
  detail: (id?: number) => ["messaging", "detail", id] as const,
  messages: (id?: number, take = 30) =>
    ["messaging", "messages", id, take] as const,
  unread: ["messaging", "unread-count"] as const,
}

export function useConversations(take = 50, enabled = true, archived = false) {
  return useQuery({
    queryKey: messagingKeys.conversations(take, archived),
    queryFn: () => getConversations({ take, archived }),
    enabled,
    staleTime: 15_000,
  })
}

export function useArchiveConversation() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: archiveConversation,
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: messagingKeys.all })
    },
  })
}

export function useUnarchiveConversation() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: unarchiveConversation,
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: messagingKeys.all })
    },
  })
}

export function useConversationDetail(id?: number, enabled = true) {
  return useQuery({
    queryKey: messagingKeys.detail(id),
    queryFn: () => getConversationDetail(id as number),
    enabled: enabled && typeof id === "number" && id > 0,
    retry: false,
  })
}

export function useConversationMessages(id?: number, enabled = true, take = 30) {
  return useQuery({
    queryKey: messagingKeys.messages(id, take),
    queryFn: () => getConversationMessages(id as number, { take }),
    enabled: enabled && typeof id === "number" && id > 0,
    retry: false,
  })
}

export function useSendMessage(conversationId?: number) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (payload: SendMessagePayload) =>
      sendMessage(conversationId as number, payload),
    onSuccess: () => {
      void queryClient.invalidateQueries({
        queryKey: messagingKeys.messages(conversationId),
      })
      void queryClient.invalidateQueries({
        queryKey: messagingKeys.detail(conversationId),
      })
      void queryClient.invalidateQueries({ queryKey: messagingKeys.all })
    },
  })
}

export function useShareSellerLocation(conversationId?: number) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: () => shareSellerLocation(conversationId as number),
    onSuccess: () => {
      void queryClient.invalidateQueries({
        queryKey: messagingKeys.messages(conversationId),
      })
      void queryClient.invalidateQueries({
        queryKey: messagingKeys.detail(conversationId),
      })
      void queryClient.invalidateQueries({ queryKey: messagingKeys.all })
    },
  })
}

export function useMarkConversationRead(conversationId?: number) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: () => markConversationRead(conversationId as number),
    onSuccess: () => {
      void queryClient.invalidateQueries({
        queryKey: messagingKeys.detail(conversationId),
      })
      void queryClient.invalidateQueries({ queryKey: messagingKeys.unread })
      void queryClient.invalidateQueries({ queryKey: messagingKeys.all })
    },
  })
}

export function useUnreadCount(enabled = true) {
  return useQuery({
    queryKey: messagingKeys.unread,
    queryFn: getUnreadCount,
    enabled,
    staleTime: 15_000,
  })
}

export function useStartListingConversation() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (payload: StartListingConversationPayload) =>
      startListingConversation(payload),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: messagingKeys.all })
    },
  })
}

export function useUploadMessageAttachments() {
  return useMutation({
    mutationFn: (files: File[]) => uploadMessageAttachments(files),
  })
}

export function useMessagingRealtime(
  enabled: boolean,
  handlers: MessagingRealtimeHandlers,
  conversationId?: number
) {
  const [isConnected, setIsConnected] = useState(false)
  const [isLimited, setIsLimited] = useState(false)
  const connectionRef = useRef<HubConnection | null>(null)

  useEffect(() => {
    if (!enabled) {
      return
    }

    const connection = createMessagingConnection()
    const unregisterConnection = registerRealtimeConnection(connection)
    let disposed = false
    connectionRef.current = connection
    registerMessagingHandlers(connection, handlers)

    connection
      .start()
      .then(async () => {
        if (disposed) {
          await connection.stop()
          return
        }
        setIsConnected(true)
        setIsLimited(false)
        await joinConversation(connection, conversationId)
      })
      .catch(() => {
        if (disposed) {
          return
        }
        setIsConnected(false)
        setIsLimited(true)
      })

    return () => {
      disposed = true
      unregisterConnection()
      void leaveConversation(connection, conversationId).finally(() => {
        void connection.stop()
      })
      connectionRef.current = null
      setIsConnected(false)
    }
  }, [conversationId, enabled, handlers])

  return {
    isConnected,
    isLimited,
  }
}
