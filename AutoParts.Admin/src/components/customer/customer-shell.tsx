"use client"

import { useEffect } from "react"
import { usePathname, useRouter } from "next/navigation"

import { CustomerHeader } from "@/components/customer/customer-header"
import { CustomerSidebar } from "@/components/customer/customer-sidebar"
import { MobileAppNav } from "@/components/mobile/mobile-app-nav"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { useNotificationsRealtime } from "@/features/notifications/hooks"
import { useCurrentUser } from "@/features/public-auth/hooks"
import { clearAccessToken } from "@/lib/token-storage"

export function CustomerShell({ children }: { children: React.ReactNode }) {
  const router = useRouter()
  const pathname = usePathname()
  const currentUserQuery = useCurrentUser(true)
  useNotificationsRealtime(Boolean(currentUserQuery.data))

  useEffect(() => {
    if (currentUserQuery.isError) {
      clearAccessToken()
      const returnUrl = pathname && pathname !== "/account" ? pathname : null
      router.replace(
        returnUrl
          ? `/login?returnUrl=${encodeURIComponent(returnUrl)}`
          : "/login"
      )
    }
  }, [currentUserQuery.isError, pathname, router])

  if (currentUserQuery.isLoading) {
    return <CustomerShellSkeleton />
  }

  return (
    <div className="min-h-screen overflow-x-hidden bg-slate-100 text-slate-950">
      <CustomerHeader user={currentUserQuery.data} />
      <div className="flex min-h-[calc(100vh-3.5rem)] flex-col lg:flex-row">
        <CustomerSidebar />
        <main className="min-w-0 flex-1 p-3 pb-28 sm:p-5 sm:pb-28 md:pb-5 lg:p-6">
          {children}
        </main>
      </div>
      <MobileAppNav key={pathname} mode="customer" />
    </div>
  )
}

function CustomerShellSkeleton() {
  return (
    <div className="min-h-screen bg-slate-100">
      <div className="border-b border-slate-200 bg-white px-4 py-3 sm:px-6 lg:px-8">
        <Skeleton className="h-10 w-48" />
      </div>
      <div className="mx-auto max-w-6xl p-4 sm:p-6 lg:p-8">
        <Card className="border-slate-200 bg-white">
          <CardContent className="space-y-4 p-6">
            <Skeleton className="h-8 w-64" />
            <Skeleton className="h-24 w-full" />
            <Skeleton className="h-32 w-full" />
          </CardContent>
        </Card>
      </div>
    </div>
  )
}
