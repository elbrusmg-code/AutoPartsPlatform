export type AppNotification = {
  id: number
  title?: string | null
  body?: string | null
  message?: string | null
  type?: string | null
  typeCode?: string | null
  targetType?: string | null
  targetId?: number | null
  linkUrl?: string | null
  url?: string | null
  isRead?: boolean
  readAt?: string | null
  createdAt?: string | null
}

export type NotificationsResult = {
  items: AppNotification[]
  totalCount?: number
  unreadCount?: number
}

export type NotificationUnreadCount = {
  unreadCount?: number
  count?: number
}

export type NotificationRealtimeCreatedPayload = AppNotification

export type NotificationRealtimeUnreadPayload = {
  userId?: number
  unreadCount?: number
}
