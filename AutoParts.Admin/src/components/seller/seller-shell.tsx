"use client"

import { usePathname } from "next/navigation"

import { SellerHeader } from "@/components/seller/seller-header"
import { SellerSidebar } from "@/components/seller/seller-sidebar"
import { SellerStatusGuard } from "@/components/seller/seller-status-guard"
import { MobileAppNav } from "@/components/mobile/mobile-app-nav"
import { useNotificationsRealtime } from "@/features/notifications/hooks"
import { useCurrentUser } from "@/features/public-auth/hooks"

export function SellerShell({ children }: { children: React.ReactNode }) {
  const pathname = usePathname()
  const currentUserQuery = useCurrentUser(true)

  useNotificationsRealtime(Boolean(currentUserQuery.data))

  return (
    <SellerStatusGuard>
      <div className="min-h-screen overflow-x-hidden bg-slate-100 text-slate-950">
        <SellerHeader />
        <div className="flex min-h-[calc(100vh-3.5rem)] flex-col lg:flex-row">
          <SellerSidebar />
          <main className="min-w-0 flex-1 p-3 pb-28 sm:p-5 sm:pb-28 md:pb-5 lg:p-6">
            {children}
          </main>
        </div>
        <MobileAppNav key={pathname} mode="seller" />
      </div>
    </SellerStatusGuard>
  )
}
