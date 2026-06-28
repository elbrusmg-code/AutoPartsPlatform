"use client"

import { useEffect, useSyncExternalStore } from "react"
import { usePathname, useRouter } from "next/navigation"
import { toast } from "sonner"

import { AdminHeader } from "@/components/layout/admin-header"
import { AdminSidebar } from "@/components/layout/admin-sidebar"
import { Skeleton } from "@/components/ui/skeleton"
import { setCurrentAdminSnapshot } from "@/features/auth/auth-store"
import { useCurrentAdmin } from "@/features/auth/hooks"
import {
  clearAccessToken,
  getAccessToken,
  subscribeToAccessTokenChanges,
} from "@/lib/token-storage"

export function AdminShell({ children }: { children: React.ReactNode }) {
  const pathname = usePathname()
  const router = useRouter()
  const isLoginPage = pathname === "/admin/login"
  const hasToken = useSyncExternalStore(
    subscribeToAccessTokenChanges,
    () => Boolean(getAccessToken()),
    () => false
  )
  const currentAdminQuery = useCurrentAdmin(hasToken && !isLoginPage)

  useEffect(() => {
    if (!hasToken && !isLoginPage) {
      router.replace("/admin/login")
    }
  }, [hasToken, isLoginPage, router])

  useEffect(() => {
    if (currentAdminQuery.data) {
      setCurrentAdminSnapshot(currentAdminQuery.data)
    }
  }, [currentAdminQuery.data])

  useEffect(() => {
    if (!currentAdminQuery.data) {
      return
    }

    const role = currentAdminQuery.data.role ?? ""
    if (role !== "Admin" && role !== "SuperAdmin") {
      toast.error("Bu səhifə üçün admin icazəsi tələb olunur.")
      clearAccessToken()
      setCurrentAdminSnapshot(null)
      router.replace("/admin/login")
    }
  }, [currentAdminQuery.data, router])

  if (isLoginPage) {
    return <>{children}</>
  }

  if (hasToken && currentAdminQuery.isLoading) {
    return (
      <div className="flex min-h-screen bg-slate-50">
        <AdminSidebar />
        <main className="flex min-w-0 flex-1 flex-col">
          <AdminHeader admin={null} />
          <div className="space-y-4 p-6 lg:p-8">
            <Skeleton className="h-8 w-64" />
            <Skeleton className="h-40 w-full" />
            <Skeleton className="h-80 w-full" />
          </div>
        </main>
      </div>
    )
  }

  return (
    <div className="flex min-h-screen bg-slate-50">
      <AdminSidebar />
      <main className="flex min-w-0 flex-1 flex-col">
        <AdminHeader admin={currentAdminQuery.data} />
        <div className="flex-1 p-4 sm:p-6 lg:p-8">{children}</div>
      </main>
    </div>
  )
}
