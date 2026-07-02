"use client"

import { SellerHeader } from "@/components/seller/seller-header"
import { SellerSidebar } from "@/components/seller/seller-sidebar"
import { SellerStatusGuard } from "@/components/seller/seller-status-guard"
import { useNotificationsRealtime } from "@/features/notifications/hooks"

export function SellerShell({ children }: { children: React.ReactNode }) {
  useNotificationsRealtime(true)

  return (
    <SellerStatusGuard>
      <div className="min-h-screen overflow-x-hidden bg-slate-100 text-slate-950">
        <SellerHeader />
        <div className="flex min-h-[calc(100vh-3.5rem)] flex-col lg:flex-row">
          <SellerSidebar />
          <main className="min-w-0 flex-1 p-3 sm:p-5 lg:p-6">{children}</main>
        </div>
      </div>
    </SellerStatusGuard>
  )
}
