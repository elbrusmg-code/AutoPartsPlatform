"use client"

import Link from "next/link"
import { Bell, ChevronRight } from "lucide-react"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import {
  getNotificationText,
  getNotificationTitle,
  getNotificationTypeCode,
  getNotificationTypeLabel,
  resolveNotificationHref,
} from "@/features/notifications/api"
import { useMyNotifications } from "@/features/notifications/hooks"

export function LatestNotificationsCard({
  area,
  href,
}: {
  area: "customer" | "seller"
  href: string
}) {
  const notificationsQuery = useMyNotifications({ take: 3 }, true)
  const notifications = notificationsQuery.data?.items ?? []

  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardContent className="p-5">
        <div className="flex items-center justify-between gap-3">
          <div className="flex min-w-0 items-center gap-3">
            <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
              <Bell className="size-5" />
            </span>
            <div className="min-w-0">
              <h2 className="font-bold text-slate-950">Son bildirişlər</h2>
              <p className="text-sm text-slate-500">
                Təkliflər, mesajlar və status yenilikləri.
              </p>
            </div>
          </div>
          <Button asChild variant="outline" size="sm">
            <Link href={href}>
              Hamısı
              <ChevronRight className="size-4" />
            </Link>
          </Button>
        </div>

        <div className="mt-4 space-y-3">
          {notificationsQuery.isLoading ? (
            <>
              <Skeleton className="h-16 rounded-lg" />
              <Skeleton className="h-16 rounded-lg" />
              <Skeleton className="h-16 rounded-lg" />
            </>
          ) : notifications.length === 0 ? (
            <p className="rounded-lg bg-slate-50 p-4 text-sm leading-6 text-slate-600">
              Hələ bildiriş yoxdur.
            </p>
          ) : (
            notifications.map((notification) => {
              const itemHref = resolveNotificationHref(notification, area) ?? href

              return (
                <Link
                  key={notification.id}
                  href={itemHref}
                  className="block rounded-lg border border-slate-200 p-3 transition hover:border-blue-200 hover:bg-blue-50/40"
                >
                  <div className="flex gap-3">
                    <span className="mt-1 size-2 shrink-0 rounded-full bg-blue-600" />
                    <div className="min-w-0 flex-1">
                      <div className="flex flex-col gap-1 sm:flex-row sm:items-center sm:justify-between">
                        <p className="break-words text-sm font-bold text-slate-950">
                          {getNotificationTitle(notification)}
                        </p>
                        <Badge className="w-fit bg-slate-100 text-slate-600">
                          {getNotificationTypeLabel(
                            getNotificationTypeCode(notification)
                          )}
                        </Badge>
                      </div>
                      {getNotificationText(notification) ? (
                        <p className="mt-1 line-clamp-2 break-words text-xs leading-5 text-slate-500">
                          {getNotificationText(notification)}
                        </p>
                      ) : null}
                    </div>
                  </div>
                </Link>
              )
            })
          )}
        </div>
      </CardContent>
    </Card>
  )
}
