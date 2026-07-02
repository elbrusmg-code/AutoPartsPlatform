"use client"

import { RefreshCcw } from "lucide-react"

import { NotificationCard } from "@/components/notifications/notification-card"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Skeleton } from "@/components/ui/skeleton"
import type { AppNotification } from "@/features/notifications/types"

export function NotificationList({
  notifications,
  area,
  isLoading,
  isError,
  emptyTitle,
  emptyDescription,
  onRetry,
}: {
  notifications: AppNotification[]
  area: "customer" | "seller"
  isLoading?: boolean
  isError?: boolean
  emptyTitle: string
  emptyDescription: string
  onRetry?: () => void
}) {
  if (isLoading) {
    return (
      <div className="space-y-3">
        <Skeleton className="h-32 rounded-lg" />
        <Skeleton className="h-32 rounded-lg" />
        <Skeleton className="h-32 rounded-lg" />
      </div>
    )
  }

  if (isError) {
    return (
      <Alert variant="destructive" className="bg-white">
        <AlertTitle>Bildirişlər yüklənmədi.</AlertTitle>
        <AlertDescription className="mt-2">
          Bir az sonra yenidən cəhd edin.
        </AlertDescription>
        {onRetry ? (
          <Button
            type="button"
            variant="outline"
            className="mt-4"
            onClick={onRetry}
          >
            <RefreshCcw className="size-4" />
            Yenidən yoxla
          </Button>
        ) : null}
      </Alert>
    )
  }

  if (notifications.length === 0) {
    return (
      <div className="rounded-lg border border-dashed border-slate-300 bg-white p-8 text-center">
        <h2 className="text-lg font-bold text-slate-950">{emptyTitle}</h2>
        <p className="mx-auto mt-2 max-w-md text-sm leading-6 text-slate-600">
          {emptyDescription}
        </p>
      </div>
    )
  }

  return (
    <div className="space-y-3">
      {notifications.map((notification) => (
        <NotificationCard
          key={notification.id}
          notification={notification}
          area={area}
        />
      ))}
    </div>
  )
}
