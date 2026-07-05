"use client"

import { useEffect, useMemo, useRef, useState, type ComponentType } from "react"
import Link from "next/link"
import { usePathname } from "next/navigation"
import {
  Bell,
  ExternalLink,
  FileSearch,
  Heart,
  Home,
  LayoutDashboard,
  ListChecks,
  MessageCircle,
  PackageSearch,
  Plus,
  Search,
  Store,
  Tags,
  UserRound,
  Users,
  X,
} from "lucide-react"

import { Button } from "@/components/ui/button"
import { resolveApplicationStatus } from "@/features/customer-seller-application/api"
import { useMySellerProfile } from "@/features/customer-seller-application/hooks"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import { useUnreadCount } from "@/features/messaging/hooks"
import { getNotificationCountValue } from "@/features/notifications/api"
import { useNotificationUnreadCount } from "@/features/notifications/hooks"
import { getUserRole, isAdminRole } from "@/features/public-auth/api"
import { useCurrentUser } from "@/features/public-auth/hooks"
import { cn } from "@/lib/utils"

type MobileNavMode = "public" | "customer" | "seller" | "admin"

type MobileNavItem = {
  href: string
  label: string
  icon: IconComponent
  badge?: number
  exact?: boolean
}

type QuickAction = {
  href: string
  label: string
  icon: IconComponent
  primary?: boolean
}

export function MobileAppNav({ mode = "public" }: { mode?: MobileNavMode }) {
  const pathname = usePathname()
  const language = useCurrentLanguage()
  const [quickOpen, setQuickOpen] = useState(false)
  const menuRef = useRef<HTMLDivElement | null>(null)
  const currentUserQuery = useCurrentUser(mode !== "admin")
  const currentUser = currentUserQuery.data
  const isAuthenticated = Boolean(currentUser)
  const sellerProfileQuery = useMySellerProfile(mode !== "admin" && isAuthenticated)
  const sellerStatus = resolveApplicationStatus(sellerProfileQuery.data)
  const sellerProfile = sellerProfileQuery.data
  const sellerSlug = sellerProfile?.slug ?? undefined
  const sellerStoreName =
    sellerProfile?.storeName ||
    sellerProfile?.displayName ||
    sellerProfile?.companyName ||
    sellerProfile?.name ||
    ""
  const userRole = getUserRole(currentUser)
  const isAdmin = mode === "admin" || isAdminRole(userRole)
  const isApprovedSeller = mode === "seller" || sellerStatus === "approved"
  const unreadQuery = useUnreadCount(isAuthenticated || mode === "seller")
  const notificationQuery = useNotificationUnreadCount(
    isAuthenticated || mode === "seller"
  )
  const unreadMessages =
    unreadQuery.data?.unreadCount ?? unreadQuery.data?.count ?? 0
  const unreadNotifications = getNotificationCountValue(notificationQuery.data)
  const resolvedMode = resolveMode({
    mode,
    isAdmin,
    isApprovedSeller,
    isAuthenticated,
  })
  const items = useMemo(
    () =>
      getNavItems({
        mode: resolvedMode,
        language,
        isAuthenticated,
        unreadMessages,
        unreadNotifications,
      }),
    [isAuthenticated, language, resolvedMode, unreadMessages, unreadNotifications]
  )
  const quickActions = useMemo(
    () =>
      getQuickActions({
        mode: resolvedMode,
        language,
        isAuthenticated,
        sellerSlug,
      }),
    [isAuthenticated, language, resolvedMode, sellerSlug]
  )
  const isSellerQuickMenu = resolvedMode === "seller"

  useEffect(() => {
    if (!quickOpen) {
      return
    }

    function handlePointerDown(event: MouseEvent) {
      if (!menuRef.current?.contains(event.target as Node)) {
        setQuickOpen(false)
      }
    }

    function handleKeyDown(event: KeyboardEvent) {
      if (event.key === "Escape") {
        setQuickOpen(false)
      }
    }

    document.addEventListener("mousedown", handlePointerDown)
    document.addEventListener("keydown", handleKeyDown)

    return () => {
      document.removeEventListener("mousedown", handlePointerDown)
      document.removeEventListener("keydown", handleKeyDown)
    }
  }, [quickOpen])

  if (pathname === "/admin/login") {
    return null
  }

  return (
    <div className="md:hidden">
      <div
        ref={menuRef}
        className="fixed inset-x-3 bottom-[4.75rem] z-50 flex justify-center"
      >
        {quickOpen ? (
          <div className="w-full max-w-sm rounded-2xl border border-blue-100 bg-white p-2 shadow-2xl shadow-slate-950/20">
            {isSellerQuickMenu ? (
              <div className="mb-2 flex items-center gap-2 rounded-xl bg-slate-50 px-2.5 py-2">
                <span className="flex size-8 shrink-0 items-center justify-center rounded-lg bg-blue-700 text-white">
                  <Store className="size-4" />
                </span>
                <div className="min-w-0">
                  <p className="truncate text-sm font-bold text-slate-950">
                    {sellerStoreName || t("sellerMobile.manageStore", language)}
                  </p>
                  <p className="text-[11px] font-semibold text-emerald-700">
                    {t("status.approved", language)}
                  </p>
                </div>
                <Button
                  type="button"
                  variant="ghost"
                  size="icon-sm"
                  className="ml-auto"
                  onClick={() => setQuickOpen(false)}
                  aria-label={t("mobile.close", language)}
                >
                  <X className="size-4" />
                </Button>
              </div>
            ) : (
              <div className="mb-1 flex items-center justify-between px-2 py-1">
                <p className="text-xs font-bold uppercase tracking-wide text-slate-500">
                  {t("mobile.quickActions", language)}
                </p>
                <Button
                  type="button"
                  variant="ghost"
                  size="icon-sm"
                  onClick={() => setQuickOpen(false)}
                  aria-label={t("mobile.close", language)}
                >
                  <X className="size-4" />
                </Button>
              </div>
            )}

            {isSellerQuickMenu ? (
              <div className="grid grid-cols-2 gap-1.5">
                {quickActions.map((action) => {
                  const Icon = action.icon

                  return (
                    <Link
                      key={`${action.href}-${action.label}`}
                      href={action.href}
                      className={cn(
                        "flex min-h-16 flex-col items-center justify-center gap-1.5 rounded-xl px-2 py-2 text-center text-xs font-semibold transition",
                        action.primary
                          ? "col-span-2 min-h-11 flex-row bg-blue-700 text-white hover:bg-blue-800"
                          : "bg-slate-50 text-slate-700 hover:bg-blue-50 hover:text-blue-700"
                      )}
                    >
                      <Icon className="size-5 shrink-0" />
                      <span className="max-w-full truncate leading-tight">
                        {action.label}
                      </span>
                    </Link>
                  )
                })}
              </div>
            ) : (
              <div className="grid gap-1">
                {quickActions.map((action) => {
                  const Icon = action.icon

                  return (
                    <Link
                      key={`${action.href}-${action.label}`}
                      href={action.href}
                      className={cn(
                        "flex min-h-11 items-center gap-3 rounded-xl px-3 text-sm font-semibold transition",
                        action.primary
                          ? "bg-blue-700 text-white hover:bg-blue-800"
                          : "text-slate-700 hover:bg-blue-50 hover:text-blue-700"
                      )}
                    >
                      <Icon className="size-4" />
                      <span className="truncate">{action.label}</span>
                    </Link>
                  )
                })}
              </div>
            )}
          </div>
        ) : null}
      </div>

      <nav
        className="fixed inset-x-0 bottom-0 z-40 border-t border-blue-100 bg-white/95 px-2 pb-[max(env(safe-area-inset-bottom),0.45rem)] pt-2 shadow-[0_-8px_24px_rgba(15,23,42,0.12)] backdrop-blur"
        aria-label={t("mobile.quickActions", language)}
      >
        <div className="relative mx-auto grid max-w-md grid-cols-5 items-end gap-1">
          <button
            type="button"
            className="absolute left-1/2 top-0 z-10 flex size-12 -translate-x-1/2 -translate-y-5 items-center justify-center rounded-full bg-[linear-gradient(135deg,#1d4ed8_0%,#0f172a_100%)] text-white shadow-lg shadow-blue-950/30 ring-4 ring-white focus-visible:outline-none focus-visible:ring-blue-200"
            aria-label={t("mobile.quickActions", language)}
            aria-expanded={quickOpen}
            onClick={() => setQuickOpen((value) => !value)}
          >
            {quickOpen ? <X className="size-5" /> : <Plus className="size-5" />}
          </button>
          {items.map((item) => (
            <BottomNavLink key={item.href} item={item} pathname={pathname} />
          ))}
        </div>
      </nav>
    </div>
  )
}

function BottomNavLink({
  item,
  pathname,
}: {
  item: MobileNavItem
  pathname: string
}) {
  const Icon = item.icon
  const active = isActiveRoute(pathname, item)

  return (
    <Link
      href={item.href}
      className={cn(
        "relative flex min-h-12 min-w-0 flex-col items-center justify-center gap-1 rounded-xl px-1 text-[11px] font-bold leading-none transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-blue-200",
        active ? "bg-blue-50 text-blue-700" : "text-slate-500 hover:text-blue-700"
      )}
      aria-current={active ? "page" : undefined}
    >
      <span className="relative">
        <Icon className="size-5" />
        {item.badge && item.badge > 0 ? (
          <span className="absolute -right-2.5 -top-2 inline-flex min-w-4 items-center justify-center rounded-full bg-red-600 px-1 text-[10px] font-bold leading-4 text-white">
            {item.badge > 99 ? "99+" : item.badge}
          </span>
        ) : null}
      </span>
      <span className="max-w-full truncate">{item.label}</span>
    </Link>
  )
}

function resolveMode({
  mode,
  isAdmin,
  isApprovedSeller,
  isAuthenticated,
}: {
  mode: MobileNavMode
  isAdmin: boolean
  isApprovedSeller: boolean
  isAuthenticated: boolean
}): MobileNavMode | "applicant" {
  if (mode === "admin" || isAdmin) {
    return "admin"
  }

  if (mode === "seller" || isApprovedSeller) {
    return "seller"
  }

  if (mode === "customer" && isAuthenticated) {
    return "applicant"
  }

  if (mode === "public" && isAuthenticated) {
    return "customer"
  }

  return mode
}

function getNavItems({
  mode,
  language,
  isAuthenticated,
  unreadMessages,
  unreadNotifications,
}: {
  mode: MobileNavMode | "applicant"
  language: ReturnType<typeof useCurrentLanguage>
  isAuthenticated: boolean
  unreadMessages: number
  unreadNotifications: number
}): MobileNavItem[] {
  if (mode === "admin") {
    return [
      { href: "/admin", label: t("mobile.admin", language), icon: LayoutDashboard, exact: true },
      { href: "/admin/listings", label: t("mobile.moderation", language), icon: ListChecks },
      { href: "/admin/sellers", label: t("mobile.stores", language), icon: Store },
      { href: "/admin/reports", label: t("mobile.reports", language), icon: FileSearch },
      { href: "/admin/users", label: t("mobile.users", language), icon: Users },
    ]
  }

  if (mode === "seller") {
    return [
      { href: "/seller", label: t("mobile.sellerPanel", language), icon: Store, exact: true },
      { href: "/seller/listings", label: t("mobile.myListings", language), icon: Tags },
      { href: "/seller/requests", label: t("mobile.requests", language), icon: PackageSearch },
      { href: "/seller/messages", label: t("mobile.messages", language), icon: MessageCircle, badge: unreadMessages },
      { href: "/seller/profile", label: t("mobile.profile", language), icon: UserRound },
    ]
  }

  if (mode === "applicant") {
    return [
      { href: "/account", label: t("mobile.account", language), icon: UserRound, exact: true },
      { href: "/account/listings", label: t("mobile.myListings", language), icon: Tags },
      { href: "/account/requests", label: t("mobile.requests", language), icon: PackageSearch },
      { href: "/account/seller/status", label: t("mobile.stores", language), icon: Store },
      { href: "/account/notifications", label: t("mobile.notifications", language), icon: Bell, badge: unreadNotifications },
    ]
  }

  if (mode === "customer") {
    return [
      { href: "/", label: t("mobile.home", language), icon: Home, exact: true },
      { href: "/listings", label: t("mobile.listings", language), icon: Search },
      { href: "/account/requests", label: t("mobile.requests", language), icon: PackageSearch },
      { href: "/account/listings/create", label: t("mobile.postListing", language), icon: Plus },
      { href: "/account", label: t("mobile.account", language), icon: UserRound, exact: true },
    ]
  }

  return [
    { href: "/", label: t("mobile.home", language), icon: Home, exact: true },
    { href: "/listings", label: t("mobile.listings", language), icon: Search },
    { href: "/requests", label: t("mobile.requests", language), icon: PackageSearch },
    { href: "/sellers", label: t("mobile.stores", language), icon: Store },
    {
      href: isAuthenticated ? "/account" : "/login",
      label: t("mobile.account", language),
      icon: UserRound,
    },
  ]
}

function getQuickActions({
  mode,
  language,
  isAuthenticated,
  sellerSlug,
}: {
  mode: MobileNavMode | "applicant"
  language: ReturnType<typeof useCurrentLanguage>
  isAuthenticated: boolean
  sellerSlug?: string
}): QuickAction[] {
  if (mode === "admin") {
    return [
      { href: "/admin/listings", label: t("mobile.moderation", language), icon: ListChecks, primary: true },
      { href: "/admin/sellers", label: t("mobile.stores", language), icon: Store },
      { href: "/admin/reports", label: t("mobile.reports", language), icon: FileSearch },
      { href: "/admin/users", label: t("mobile.users", language), icon: Users },
    ]
  }

  if (mode === "seller") {
    return [
      { href: "/seller/listings/create", label: t("sellerMobile.newListing", language), icon: Plus, primary: true },
      { href: "/seller/listings", label: t("sellerMobile.myListings", language), icon: Tags },
      { href: "/seller/requests", label: t("sellerMobile.partRequests", language), icon: PackageSearch },
      { href: "/seller/messages", label: t("sellerMobile.messages", language), icon: MessageCircle },
      { href: "/seller/notifications", label: t("sellerMobile.notifications", language), icon: Bell },
      { href: "/seller/profile", label: t("sellerMobile.storeProfile", language), icon: Store },
      { href: sellerSlug ? `/sellers/${sellerSlug}` : "/sellers", label: t("sellerMobile.publicStore", language), icon: ExternalLink },
      { href: "/account", label: t("sellerMobile.personalAccount", language), icon: UserRound },
    ]
  }

  if (mode === "applicant" || mode === "customer") {
    return [
      { href: "/account/listings/create", label: t("mobile.postListing", language), icon: Plus, primary: true },
      { href: "/account/requests/create", label: t("mobile.createRequest", language), icon: PackageSearch },
      { href: "/account/messages", label: t("mobile.messages", language), icon: MessageCircle },
      { href: "/account/favorites", label: t("common.favorite", language), icon: Heart },
    ]
  }

  return [
    { href: "/listings/create", label: t("mobile.postListing", language), icon: Plus, primary: true },
    { href: "/requests/create", label: t("mobile.createRequest", language), icon: PackageSearch },
    { href: isAuthenticated ? "/account" : "/login", label: t("nav.login", language), icon: UserRound },
  ]
}

function isActiveRoute(pathname: string, item: MobileNavItem) {
  if (item.exact) {
    return pathname === item.href
  }

  return pathname === item.href || pathname.startsWith(`${item.href}/`)
}

type IconComponent = ComponentType<{ className?: string }>
