"use client"

import { useEffect, useRef, useState } from "react"
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"
import { HubConnectionState, type HubConnection } from "@microsoft/signalr"

import {
  getMyNotifications,
  getNotificationUnreadCount,
  markAllNotificationsRead,
  markNotificationRead,
  type NotificationListParams,
} from "./api"
import {
  createNotificationConnection,
  registerNotificationHandlers,
  type NotificationRealtimeHandlers,
} from "./realtime"
import { registerRealtimeConnection } from "@/features/realtime/connection-manager"

export const notificationKeys = {
  all: ["notifications"] as const,
  list: (params: NotificationListParams = {}) =>
    [
      "notifications",
      "list",
      params.take ?? 50,
      params.unreadOnly ?? false,
    ] as const,
  unread: ["notifications", "unread-count"] as const,
}

export function useMyNotifications(
  params: NotificationListParams = {},
  enabled = true
) {
  return useQuery({
    queryKey: notificationKeys.list(params),
    queryFn: () => getMyNotifications(params),
    enabled,
    staleTime: 15_000,
  })
}

export function useNotificationUnreadCount(enabled = true) {
  return useQuery({
    queryKey: notificationKeys.unread,
    queryFn: getNotificationUnreadCount,
    enabled,
    staleTime: 15_000,
  })
}

export function useMarkNotificationRead() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: markNotificationRead,
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: notificationKeys.all })
    },
  })
}

export function useMarkAllNotificationsRead() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: markAllNotificationsRead,
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: notificationKeys.all })
    },
  })
}

export function useNotificationsRealtime(
  enabled: boolean,
  handlers: NotificationRealtimeHandlers = {}
) {
  const queryClient = useQueryClient()
  const [isConnected, setIsConnected] = useState(false)
  const [isLimited, setIsLimited] = useState(false)
  const connectionRef = useRef<HubConnection | null>(null)
  const handlersRef = useRef(handlers)

  useEffect(() => {
    handlersRef.current = handlers
  }, [handlers])

  useEffect(() => {
    if (!enabled) {
      return
    }

    const connection = createNotificationConnection()
    const unregisterConnection = registerRealtimeConnection(connection)
    let disposed = false
    connectionRef.current = connection

    registerNotificationHandlers(connection, {
      onNotificationCreated: (payload) => {
        handlersRef.current.onNotificationCreated?.(payload)
        void queryClient.invalidateQueries({ queryKey: notificationKeys.all })
      },
      onUnreadCountChanged: (payload) => {
        handlersRef.current.onUnreadCountChanged?.(payload)
        void queryClient.invalidateQueries({ queryKey: notificationKeys.unread })
      },
    })

    connection
      .start()
      .then(() => {
        if (disposed) {
          return connection.stop()
        }
        setIsConnected(connection.state === HubConnectionState.Connected)
        setIsLimited(false)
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
      void connection.stop()
      connectionRef.current = null
      setIsConnected(false)
    }
  }, [enabled, queryClient])

  return {
    isConnected,
    isLimited,
  }
}
