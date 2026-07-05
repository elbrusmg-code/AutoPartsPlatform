"use client"

import { Bell, CheckCheck } from "lucide-react"

import { NotificationList } from "@/components/notifications/notification-list"
import { Button } from "@/components/ui/button"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import { getNotificationCountValue } from "@/features/notifications/api"
import {
  useMarkAllNotificationsRead,
  useMyNotifications,
  useNotificationUnreadCount,
} from "@/features/notifications/hooks"

export default function SellerNotificationsPage() {
  const notificationsQuery = useMyNotifications({ take: 50 }, true)
  const language = useCurrentLanguage()
  const unreadQuery = useNotificationUnreadCount(true)
  const markAllRead = useMarkAllNotificationsRead()
  const notifications = notificationsQuery.data?.items ?? []
  const unreadCount = getNotificationCountValue(unreadQuery.data)

  async function handleMarkAllRead() {
    await markAllRead.mutateAsync()
  }

  return (
    <div className="mx-auto max-w-5xl space-y-5">
      <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
          <div className="min-w-0">
            <p className="flex items-center gap-2 text-xs font-bold uppercase text-blue-700">
              <Bell className="size-4" />
              Satıcı bildirişləri
            </p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950 sm:text-3xl">
              {t("notifications.title", language)}
            </h1>
            <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-600">
              Təklifləriniz, mesajlarınız və mağaza fəaliyyətinizlə bağlı yeniliklər.
            </p>
          </div>
          <Button
            type="button"
            variant="outline"
            className="h-11"
            onClick={handleMarkAllRead}
            disabled={unreadCount <= 0 || markAllRead.isPending}
          >
            <CheckCheck className="size-4" />
            {t("notifications.markAllRead", language)}
          </Button>
        </div>
      </section>

      <NotificationList
        notifications={notifications}
        area="seller"
        isLoading={notificationsQuery.isLoading}
        isError={notificationsQuery.isError}
        onRetry={() => notificationsQuery.refetch()}
        emptyTitle={t("notifications.empty", language)}
        emptyDescription="Təklifləriniz və mesajlarınızla bağlı yeniliklər burada görünəcək."
      />
    </div>
  )
}
