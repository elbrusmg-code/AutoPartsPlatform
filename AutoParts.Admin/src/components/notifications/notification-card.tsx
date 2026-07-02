"use client"

import { Bell, Check, ExternalLink } from "lucide-react"
import { useRouter } from "next/navigation"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import {
  getNotificationText,
  getNotificationTitle,
  getNotificationTypeCode,
  getNotificationTypeLabel,
  resolveNotificationHref,
} from "@/features/notifications/api"
import { useMarkNotificationRead } from "@/features/notifications/hooks"
import type { AppNotification } from "@/features/notifications/types"
import { cn } from "@/lib/utils"

export function NotificationCard({
  notification,
  area,
}: {
  notification: AppNotification
  area: "customer" | "seller"
}) {
  const router = useRouter()
  const markRead = useMarkNotificationRead()
  const href = resolveNotificationHref(notification, area)
  const isRead = Boolean(notification.isRead)
  const title = getNotificationTitle(notification)
  const text = getNotificationText(notification)
  const typeLabel = getNotificationTypeLabel(getNotificationTypeCode(notification))

  async function handleOpen() {
    if (!isRead) {
      await markRead.mutateAsync(notification.id)
    }

    if (href) {
      router.push(href)
    }
  }

  async function handleMarkRead() {
    await markRead.mutateAsync(notification.id)
  }

  return (
    <article
      className={cn(
        "rounded-lg border bg-white p-4 shadow-sm transition",
        isRead
          ? "border-slate-200"
          : "border-blue-200 bg-blue-50/50 shadow-blue-100"
      )}
    >
      <div className="flex min-w-0 gap-3">
        <span
          className={cn(
            "flex size-10 shrink-0 items-center justify-center rounded-lg",
            isRead ? "bg-slate-100 text-slate-500" : "bg-blue-700 text-white"
          )}
        >
          <Bell className="size-5" />
        </span>

        <div className="min-w-0 flex-1">
          <div className="flex flex-col gap-2 sm:flex-row sm:items-start sm:justify-between">
            <div className="min-w-0">
              <h3 className="break-words text-sm font-bold text-slate-950">
                {title}
              </h3>
              {text ? (
                <p className="mt-1 break-words text-sm leading-6 text-slate-600">
                  {text}
                </p>
              ) : null}
            </div>
            <Badge
              className={cn(
                "w-fit shrink-0",
                isRead
                  ? "bg-slate-100 text-slate-600"
                  : "bg-blue-100 text-blue-700"
              )}
            >
              {typeLabel}
            </Badge>
          </div>

          <div className="mt-3 flex flex-col gap-2 sm:flex-row sm:items-center sm:justify-between">
            <time className="text-xs font-medium text-slate-500">
              {formatNotificationDate(notification.createdAt)}
            </time>

            <div className="flex flex-wrap gap-2">
              {!isRead ? (
                <Button
                  type="button"
                  variant="outline"
                  size="sm"
                  onClick={handleMarkRead}
                  disabled={markRead.isPending}
                >
                  <Check className="size-4" />
                  Oxundu
                </Button>
              ) : null}
              <Button
                type="button"
                size="sm"
                className="bg-slate-900 text-white hover:bg-slate-800"
                onClick={handleOpen}
                disabled={markRead.isPending}
              >
                <ExternalLink className="size-4" />
                {href ? "Aç" : "Oxu"}
              </Button>
            </div>
          </div>
        </div>
      </div>
    </article>
  )
}

function formatNotificationDate(value?: string | null) {
  if (!value) {
    return "-"
  }

  const date = new Date(value)
  if (Number.isNaN(date.getTime())) {
    return "-"
  }

  return new Intl.DateTimeFormat("az-AZ", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(date)
}
