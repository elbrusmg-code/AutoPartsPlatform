"use client"

import { Bell } from "lucide-react"

import { useNotificationUnreadCount } from "@/features/notifications/hooks"
import { getNotificationCountValue } from "@/features/notifications/api"
import { cn } from "@/lib/utils"

export function NotificationBadge({
  className,
  showIcon = false,
}: {
  className?: string
  showIcon?: boolean
}) {
  const unreadQuery = useNotificationUnreadCount(true)
  const unreadCount = getNotificationCountValue(unreadQuery.data)

  if (unreadCount <= 0) {
    return showIcon ? <Bell className={cn("size-4", className)} /> : null
  }

  return (
    <span
      className={cn(
        "inline-flex min-w-5 items-center justify-center rounded-full bg-red-600 px-1.5 py-0.5 text-xs font-bold leading-none text-white",
        className
      )}
    >
      {unreadCount > 99 ? "99+" : unreadCount}
    </span>
  )
}
