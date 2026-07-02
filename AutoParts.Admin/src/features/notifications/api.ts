import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  AppNotification,
  NotificationUnreadCount,
  NotificationsResult,
} from "./types"

export type NotificationListParams = {
  take?: number
  unreadOnly?: boolean
}

export async function getMyNotifications(
  params: NotificationListParams = {}
): Promise<NotificationsResult> {
  const response = await apiClient.get<
    AppNotification[] | { data: AppNotification[] }
  >("/api/notifications", {
    params: {
      take: params.take ?? 50,
      unreadOnly: params.unreadOnly ?? false,
    },
  })

  const items = unwrapApiResponse<AppNotification[]>(response.data) ?? []
  const unreadCount = items.filter((item) => !item.isRead).length

  return {
    items,
    totalCount: items.length,
    unreadCount,
  }
}

export async function getNotificationUnreadCount() {
  const response = await apiClient.get<
    NotificationUnreadCount | { data: NotificationUnreadCount }
  >("/api/notifications/unread-count")

  return unwrapApiResponse<NotificationUnreadCount>(response.data)
}

export async function markNotificationRead(id: number) {
  const response = await apiClient.patch<boolean | { data: boolean }>(
    `/api/notifications/${id}/read`,
    {}
  )

  return unwrapApiResponse<boolean>(response.data)
}

export async function markAllNotificationsRead() {
  const response = await apiClient.patch<boolean | { data: boolean }>(
    "/api/notifications/read-all",
    {}
  )

  return unwrapApiResponse<boolean>(response.data)
}

export function getNotificationCountValue(
  count?: NotificationUnreadCount | null
) {
  return count?.unreadCount ?? count?.count ?? 0
}

export function getNotificationTypeCode(notification: AppNotification) {
  return notification.typeCode ?? notification.type ?? null
}

export function getNotificationText(notification: AppNotification) {
  return notification.body ?? notification.message ?? null
}

export function getNotificationTitle(notification: AppNotification) {
  return notification.title || getNotificationTypeLabel(getNotificationTypeCode(notification))
}

export function getNotificationTypeLabel(typeCode?: string | null) {
  const normalized = normalizeType(typeCode)

  switch (normalized) {
    case "offer_received":
    case "offercreated":
    case "offer_created":
      return "Yeni təklif"
    case "offer_accepted":
    case "offeraccepted":
      return "Təklif qəbul edildi"
    case "offer_rejected":
    case "offerrejected":
      return "Təklif rədd edildi"
    case "message_received":
    case "messagereceived":
      return "Yeni mesaj"
    case "listing_approved":
    case "listingapproved":
      return "Elan təsdiqləndi"
    case "listing_rejected":
    case "listingrejected":
      return "Elan rədd edildi"
    case "seller_approved":
    case "sellerapproved":
      return "Mağaza təsdiqləndi"
    case "seller_rejected":
    case "sellerrejected":
      return "Mağaza rədd edildi"
    case "request_closed":
    case "requestclosed":
      return "Sorğu bağlandı"
    default:
      return "Bildiriş"
  }
}

export function resolveNotificationHref(
  notification: AppNotification,
  area: "customer" | "seller"
) {
  const rawUrl = notification.linkUrl ?? notification.url
  const targetType = normalizeType(notification.targetType)
  const targetId = notification.targetId

  if (rawUrl) {
    if (rawUrl.startsWith("/account") || rawUrl.startsWith("/seller")) {
      return rawUrl
    }

    if (rawUrl.startsWith("/part-requests/")) {
      return rawUrl.replace("/part-requests/", "/account/requests/")
    }

    if (rawUrl.startsWith("/messages/")) {
      return rawUrl.replace(
        "/messages/",
        area === "seller" ? "/seller/messages/" : "/account/messages/"
      )
    }

    if (rawUrl.startsWith("/listings/")) {
      return area === "seller" ? "/seller/listings" : "/account/listings"
    }

    if (rawUrl.startsWith("/sellers/")) {
      return "/account/seller/status"
    }
  }

  if (targetType === "conversation" && targetId) {
    return area === "seller"
      ? `/seller/messages/${targetId}`
      : `/account/messages/${targetId}`
  }

  if (targetType === "part_request" && targetId) {
    return area === "seller"
      ? `/seller/requests/${targetId}`
      : `/account/requests/${targetId}`
  }

  if (targetType === "seller_offer" && targetId) {
    return area === "seller" ? "/seller/requests" : "/account/requests"
  }

  if (targetType === "listing") {
    return area === "seller" ? "/seller/listings" : "/account/listings"
  }

  if (targetType === "seller_profile") {
    return "/account/seller/status"
  }

  return null
}

function normalizeType(value?: string | null) {
  return (value ?? "").trim().replace(/[\s-]/g, "_").toLowerCase()
}
