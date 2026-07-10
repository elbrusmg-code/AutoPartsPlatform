"use client"

import Link from "next/link"
import { useQueryClient } from "@tanstack/react-query"
import { Bell, ExternalLink, Gauge, Home, LogOut, PlusCircle, Store } from "lucide-react"
import { useRouter } from "next/navigation"

import { LanguageSwitcher } from "@/components/language/language-switcher"
import { NotificationBadge } from "@/components/notifications/notification-badge"
import { Avatar, AvatarFallback } from "@/components/ui/avatar"
import { Button } from "@/components/ui/button"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import { getSellerDashboardName } from "@/features/seller-dashboard/api"
import { useSellerDashboardProfile } from "@/features/seller-dashboard/hooks"
import { useLogoutCustomer } from "@/features/public-auth/hooks"

export function SellerHeader() {
  const router = useRouter()
  const queryClient = useQueryClient()
  const logoutMutation = useLogoutCustomer()
  const profileQuery = useSellerDashboardProfile(true)
  const sellerName = getSellerDashboardName(profileQuery.data)
  const publicStoreHref = profileQuery.data?.slug
    ? `/sellers/${profileQuery.data.slug}`
    : "/sellers"
  const language = useCurrentLanguage()

  async function handleLogout() {
    await logoutMutation.mutateAsync("")
    queryClient.removeQueries({ queryKey: ["public-auth"] })
    queryClient.removeQueries({ queryKey: ["customer-favorites"] })
    queryClient.removeQueries({ queryKey: ["customer-seller-application"] })
    queryClient.removeQueries({ queryKey: ["seller-dashboard"] })
    router.replace("/")
  }

  return (
    <header  data-public-header className="sticky top-0 z-30 border-b border-slate-200 bg-white/95 shadow-sm backdrop-blur">
      <div className="flex h-14 min-w-0 items-center gap-2 px-3 sm:px-6 lg:px-8">
        <Link href="/seller" className="flex min-w-0 shrink-0 items-center gap-2">
          <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-slate-900 text-white">
            <Gauge className="size-5 text-blue-300" />
          </span>
          <span className="truncate text-lg font-bold text-slate-950">
            AvtoHissə
          </span>
        </Link>

        <div className="ml-auto flex min-w-0 items-center gap-2">
          <Button
            asChild
            variant="outline"
            size="icon"
            className="size-10 border-slate-300 sm:hidden"
          >
            <Link href="/" aria-label={t("nav.publicSite", language)}>
              <Home className="size-4" />
            </Link>
          </Button>
          <Button
            asChild
            variant="outline"
            size="icon"
            className="size-10 border-slate-300 sm:hidden"
          >
            <Link href={publicStoreHref} aria-label={t("sellerDashboard.publicStore", language)}>
              <ExternalLink className="size-4" />
            </Link>
          </Button>
          <div className="hidden sm:block">
            <LanguageSwitcher />
          </div>
          <Button
            asChild
            className="hidden h-10 bg-blue-600 text-white hover:bg-blue-700 sm:inline-flex"
          >
            <Link href="/seller/listings/create">
              <PlusCircle className="size-4" />{t("sellerDashboard.newListing", language)}</Link>
          </Button>
          <Button asChild variant="outline" className="hidden h-10 lg:inline-flex">
            <Link href="/seller/profile">
              <Store className="size-4" />{t("sellerDashboard.storeProfile", language)}</Link>
          </Button>
          <Button asChild variant="outline" className="hidden h-10 xl:inline-flex">
            <Link href={publicStoreHref}>
              <ExternalLink className="size-4" />{t("sellerDashboard.publicStore", language)}</Link>
          </Button>
          <Button
            asChild
            variant="outline"
            size="icon"
            className="relative size-10 border-slate-300"
          >
            <Link href="/seller/notifications" aria-label={t("account.notifications", language)}>
              <Bell className="size-4" />
              <NotificationBadge className="absolute -right-1 -top-1" />
            </Link>
          </Button>
          <Avatar className="size-9 shrink-0">
            <AvatarFallback className="bg-blue-50 text-xs font-bold text-blue-700">
              {sellerName.slice(0, 2).toUpperCase()}
            </AvatarFallback>
          </Avatar>
          <div className="hidden min-w-0 md:block">
            <p className="max-w-48 truncate text-sm font-semibold text-slate-800">
              {sellerName}
            </p>
            <p className="text-xs text-emerald-700">{t("sellerDashboard.approvedStore", language)}</p>
          </div>
          <Button
            variant="outline"
            size="icon"
            className="size-10 border-slate-300 sm:w-auto sm:px-3"
            onClick={handleLogout}
            disabled={logoutMutation.isPending}
            aria-label={t("nav.logout", language)}
          >
            <LogOut className="size-4" />
            <span className="hidden sm:inline">{t("nav.logout", language)}</span>
          </Button>
        </div>
      </div>
    </header>
  )
}
