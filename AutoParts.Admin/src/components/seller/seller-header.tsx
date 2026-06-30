"use client"

import Link from "next/link"
import { useQueryClient } from "@tanstack/react-query"
import { Gauge, LogOut, Store } from "lucide-react"
import { useRouter } from "next/navigation"

import { Avatar, AvatarFallback } from "@/components/ui/avatar"
import { Button } from "@/components/ui/button"
import { getSellerDashboardName } from "@/features/seller-dashboard/api"
import { useSellerDashboardProfile } from "@/features/seller-dashboard/hooks"
import { useLogoutCustomer } from "@/features/public-auth/hooks"
import { publicText } from "@/lib/public-texts"

export function SellerHeader() {
  const router = useRouter()
  const queryClient = useQueryClient()
  const logoutMutation = useLogoutCustomer()
  const profileQuery = useSellerDashboardProfile(true)
  const sellerName = getSellerDashboardName(profileQuery.data)

  async function handleLogout() {
    await logoutMutation.mutateAsync("")
    queryClient.removeQueries({ queryKey: ["public-auth"] })
    queryClient.removeQueries({ queryKey: ["customer-favorites"] })
    queryClient.removeQueries({ queryKey: ["seller-dashboard"] })
    router.replace("/")
  }

  return (
    <header className="sticky top-0 z-30 border-b border-slate-200 bg-white/95 shadow-sm backdrop-blur">
      <div className="flex h-14 items-center gap-3 px-3 sm:px-6 lg:px-8">
        <Link href="/seller" className="flex min-w-0 items-center gap-2">
          <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-slate-900 text-white">
            <Gauge className="size-5 text-blue-300" />
          </span>
          <span className="truncate text-lg font-bold text-slate-950">
            {publicText.nav.brand}
          </span>
        </Link>

        <div className="ml-auto flex min-w-0 items-center gap-2">
          <Button asChild variant="outline" className="hidden sm:inline-flex">
            <Link href="/account/seller/status">
              <Store className="size-4" />
              Mağaza statusu
            </Link>
          </Button>
          <Avatar className="size-9">
            <AvatarFallback className="bg-blue-50 text-xs font-bold text-blue-700">
              {sellerName.slice(0, 2).toUpperCase()}
            </AvatarFallback>
          </Avatar>
          <div className="hidden min-w-0 sm:block">
            <p className="max-w-48 truncate text-sm font-semibold text-slate-800">
              {sellerName}
            </p>
            <p className="text-xs text-emerald-700">Təsdiqlənmiş satıcı</p>
          </div>
          <Button
            variant="outline"
            className="border-slate-300"
            onClick={handleLogout}
            disabled={logoutMutation.isPending}
          >
            <LogOut className="size-4" />
            <span className="hidden sm:inline">{publicText.auth.logout}</span>
          </Button>
        </div>
      </div>
    </header>
  )
}
