"use client"

import Link from "next/link"
import { useQueryClient } from "@tanstack/react-query"
import {
  Bell,
  Gauge,
  LogOut,
  Menu,
  MessageCircle,
  PackageSearch,
  Plus,
  ShieldCheck,
  Store,
  Tags,
  UserRound,
  X,
} from "lucide-react"
import { useRouter } from "next/navigation"
import { useState, type ComponentType } from "react"

import { LanguageSwitcher } from "@/components/language/language-switcher"
import { Button } from "@/components/ui/button"
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu"
import { resolveApplicationStatus } from "@/features/customer-seller-application/api"
import { useMySellerProfile } from "@/features/customer-seller-application/hooks"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import { getUserRole, isAdminRole } from "@/features/public-auth/api"
import {
  useCurrentUser,
  useLogoutCustomer,
} from "@/features/public-auth/hooks"
import { cn } from "@/lib/utils"

const navItems = [
  { key: "nav.listings" as const, href: "/listings" },
  { key: "nav.requests" as const, href: "/requests" },
  { key: "nav.sellers" as const, href: "/sellers" },
]

const accountListingHref = "/account/listings/create"
const guestListingHref = "/listings/create"

export function PublicHeader() {
  const router = useRouter()
  const queryClient = useQueryClient()
  const [open, setOpen] = useState(false)
  const language = useCurrentLanguage()
  const currentUserQuery = useCurrentUser(true)
  const currentUser = currentUserQuery.data
  const logoutMutation = useLogoutCustomer()
  const isAuthenticated = Boolean(currentUser)
  const sellerProfileQuery = useMySellerProfile(isAuthenticated)
  const sellerStatus = resolveApplicationStatus(sellerProfileQuery.data)
  const userRole = getUserRole(currentUser)
  const placeListingHref = getPlaceListingHref(isAuthenticated, sellerStatus)

  async function handleLogout() {
    await logoutMutation.mutateAsync("")
    queryClient.removeQueries({ queryKey: ["public-auth"] })
    queryClient.removeQueries({ queryKey: ["customer-favorites"] })
    queryClient.removeQueries({ queryKey: ["customer-seller-application"] })
    queryClient.removeQueries({ queryKey: ["seller-dashboard"] })
    setOpen(false)
    router.replace("/")
  }

  return (
    <header className="sticky top-0 z-40 border-b border-slate-200 bg-white/95 shadow-[0_1px_8px_rgba(15,23,42,0.05)] backdrop-blur">
      <div className="mx-auto flex h-14 min-w-0 max-w-7xl items-center gap-3 px-3 sm:px-5 lg:px-8">
        <Link
          href="/"
          className="flex min-w-0 shrink-0 items-center gap-2"
          onClick={() => setOpen(false)}
        >
          <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-slate-900 text-white shadow-sm">
            <Gauge className="size-5 text-blue-300" />
          </span>
          <span className="truncate text-lg font-bold text-slate-950">
            AvtoHissə
          </span>
        </Link>

        <nav className="ml-5 hidden items-center gap-1 text-sm font-semibold text-slate-700 lg:flex">
          {navItems.map((item) => (
            <Link
              key={item.key}
              href={item.href}
              className="rounded-lg px-3 py-2 hover:bg-blue-50 hover:text-blue-700"
            >
              {t(item.key, language)}
            </Link>
          ))}
        </nav>

        <div className="ml-auto hidden items-center gap-2 lg:flex">
          <LanguageSwitcher />
          <HeaderActions
            isAuthenticated={isAuthenticated}
            isLoading={currentUserQuery.isLoading}
            isLoggingOut={logoutMutation.isPending}
            placeListingHref={placeListingHref}
            sellerStatus={sellerStatus}
            userRole={userRole}
            language={language}
            onLogout={handleLogout}
          />
        </div>

        <Button
          variant="outline"
          size="icon"
          className="ml-auto border-slate-300 lg:hidden"
          onClick={() => setOpen((value) => !value)}
          aria-label="Menyu"
        >
          {open ? <X className="size-4" /> : <Menu className="size-4" />}
        </Button>
      </div>

      <div
        className={cn(
          "border-t border-slate-200 bg-white px-3 py-3 lg:hidden",
          open ? "block" : "hidden"
        )}
      >
        <nav className="grid gap-1 text-sm font-semibold text-slate-700">
          {navItems.map((item) => (
            <Link
              key={item.key}
              href={item.href}
              className="rounded-lg px-3 py-2.5 hover:bg-blue-50 hover:text-blue-700"
              onClick={() => setOpen(false)}
            >
              {t(item.key, language)}
            </Link>
          ))}
          <div className="my-2 h-px bg-slate-100" />
          <LanguageSwitcher compact />
          <MobileAuthActions
            isAuthenticated={isAuthenticated}
            isLoading={currentUserQuery.isLoading}
            isLoggingOut={logoutMutation.isPending}
            placeListingHref={placeListingHref}
            sellerStatus={sellerStatus}
            userRole={userRole}
            language={language}
            onClose={() => setOpen(false)}
            onLogout={handleLogout}
          />
        </nav>
      </div>
    </header>
  )
}

function HeaderActions({
  isAuthenticated,
  isLoading,
  isLoggingOut,
  placeListingHref,
  sellerStatus,
  userRole,
  language,
  onLogout,
}: HeaderActionProps) {
  if (isLoading) {
    return <span className="px-2 text-sm text-slate-500">{t("common.loading", language)}...</span>
  }

  if (!isAuthenticated) {
    return (
      <>
        <Button asChild variant="ghost" className="text-slate-700 hover:text-blue-700">
          <Link href="/login">{t("nav.login", language)}</Link>
        </Button>
        <Button asChild variant="outline">
          <Link href="/register">{t("nav.register", language)}</Link>
        </Button>
        <RequestButton language={language} />
        <PlaceListingButton href={guestListingHref} language={language} />
      </>
    )
  }

  return (
    <>
      <AccountMenu
        sellerStatus={sellerStatus}
        userRole={userRole}
        isLoggingOut={isLoggingOut}
        language={language}
        onLogout={onLogout}
      />
      <RequestButton language={language} />
      <PlaceListingButton href={placeListingHref} language={language} />
    </>
  )
}

function AccountMenu({
  sellerStatus,
  userRole,
  isLoggingOut,
  language,
  onLogout,
}: {
  sellerStatus: ReturnType<typeof resolveApplicationStatus>
  userRole?: string | null
  isLoggingOut: boolean
  language: ReturnType<typeof useCurrentLanguage>
  onLogout: () => void
}) {
  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <Button variant="ghost" className="text-slate-700 hover:text-blue-700">
          <UserRound className="size-4" />
          {t("nav.account", language)}
        </Button>
      </DropdownMenuTrigger>
      <DropdownMenuContent align="end" className="w-56 bg-white">
        {isAdminRole(userRole) ? (
          <AccountMenuItem href="/admin" icon={ShieldCheck} label="Admin panel" />
        ) : null}
        {sellerStatus === "approved" ? (
          <AccountMenuItem
            href="/seller"
            icon={Store}
            label={t("nav.storeDashboard", language)}
          />
        ) : null}
        <AccountMenuItem href="/account" icon={UserRound} label="Fərdi hesab" />
        <AccountMenuItem href="/account/listings" icon={Tags} label="Elanlarım" />
        <AccountMenuItem
          href="/account/requests"
          icon={PackageSearch}
          label="Sorğularım"
        />
        <AccountMenuItem
          href="/account/messages"
          icon={MessageCircle}
          label="Mesajlarım"
        />
        <AccountMenuItem
          href="/account/notifications"
          icon={Bell}
          label="Bildirişlər"
        />
        {sellerStatus !== "approved" ? (
          <AccountMenuItem href="/account/seller/apply" icon={Store} label="Mağaza aç" />
        ) : null}
        <DropdownMenuSeparator />
        <DropdownMenuItem
          className="text-red-700 focus:text-red-700"
          disabled={isLoggingOut}
          onClick={onLogout}
        >
          <LogOut className="size-4" />
          Çıxış
        </DropdownMenuItem>
      </DropdownMenuContent>
    </DropdownMenu>
  )
}

function AccountMenuItem({
  href,
  icon: Icon,
  label,
}: {
  href: string
  icon: IconComponent
  label: string
}) {
  return (
    <DropdownMenuItem asChild>
      <Link href={href}>
        <Icon className="size-4" />
        {label}
      </Link>
    </DropdownMenuItem>
  )
}

function MobileAuthActions({
  isAuthenticated,
  isLoading,
  isLoggingOut,
  placeListingHref,
  sellerStatus,
  userRole,
  language,
  onClose,
  onLogout,
}: HeaderActionProps & {
  onClose: () => void
}) {
  if (isLoading) {
    return (
      <span className="rounded-lg px-3 py-2 text-slate-500">
        {t("common.loading", language)}...
      </span>
    )
  }

  if (!isAuthenticated) {
    return (
      <>
        <MobileLink href="/login" label={t("nav.login", language)} onClick={onClose} />
        <MobileLink href="/register" label={t("nav.register", language)} onClick={onClose} />
        <MobileLink
          href="/requests/create"
          label={t("nav.createRequest", language)}
          icon={PackageSearch}
          onClick={onClose}
        />
        <MobileLink
          href={guestListingHref}
          label={t("nav.createListing", language)}
          icon={Plus}
          primary
          onClick={onClose}
        />
      </>
    )
  }

  return (
    <>
      {isAdminRole(userRole) ? (
        <MobileLink href="/admin" label="Admin panel" icon={ShieldCheck} onClick={onClose} />
      ) : null}
      {sellerStatus === "approved" ? (
        <MobileLink
          href="/seller"
          label={t("nav.storeDashboard", language)}
          icon={Store}
          onClick={onClose}
        />
      ) : null}
      <MobileLink href="/account" label="Fərdi hesab" icon={UserRound} onClick={onClose} />
      <MobileLink href="/account/listings" label="Elanlarım" icon={Tags} onClick={onClose} />
      <MobileLink href="/account/requests" label="Sorğularım" icon={PackageSearch} onClick={onClose} />
      <MobileLink href="/account/messages" label="Mesajlarım" icon={MessageCircle} onClick={onClose} />
      {sellerStatus !== "approved" ? (
        <MobileLink href="/account/seller/apply" label="Mağaza aç" icon={Store} onClick={onClose} />
      ) : null}
      <MobileLink
        href="/requests/create"
        label={t("nav.createRequest", language)}
        icon={PackageSearch}
        onClick={onClose}
      />
      <MobileLink
        href={placeListingHref}
        label={t("nav.createListing", language)}
        icon={Plus}
        primary
        onClick={onClose}
      />
      <button
        type="button"
        className="flex items-center gap-2 rounded-lg px-3 py-2.5 text-left hover:bg-blue-50 hover:text-blue-700 disabled:text-slate-400"
        onClick={onLogout}
        disabled={isLoggingOut}
      >
        <LogOut className="size-4" />
        Çıxış
      </button>
    </>
  )
}

function MobileLink({
  href,
  label,
  icon: Icon,
  primary = false,
  onClick,
}: {
  href: string
  label: string
  icon?: IconComponent
  primary?: boolean
  onClick: () => void
}) {
  return (
    <Link
      href={href}
      className={cn(
        "flex items-center gap-2 rounded-lg px-3 py-2.5",
        primary
          ? "bg-blue-600 text-white"
          : "hover:bg-blue-50 hover:text-blue-700"
      )}
      onClick={onClick}
    >
      {Icon ? <Icon className="size-4" /> : null}
      {label}
    </Link>
  )
}

function RequestButton({
  language,
}: {
  language: ReturnType<typeof useCurrentLanguage>
}) {
  return (
    <Button asChild variant="outline" className="border-blue-200 text-blue-700">
      <Link href="/requests/create">
        <PackageSearch className="size-4" />
        {t("nav.createRequest", language)}
      </Link>
    </Button>
  )
}

function PlaceListingButton({
  href,
  language,
}: {
  href: string
  language: ReturnType<typeof useCurrentLanguage>
}) {
  return (
    <Button asChild className="bg-blue-600 text-white hover:bg-blue-700">
      <Link href={href}>
        <Plus className="size-4" />
        {t("nav.createListing", language)}
      </Link>
    </Button>
  )
}

function getPlaceListingHref(
  isAuthenticated: boolean,
  sellerStatus: ReturnType<typeof resolveApplicationStatus>
) {
  if (!isAuthenticated) {
    return guestListingHref
  }

  if (sellerStatus === "approved") {
    return "/seller/listings/create"
  }

  return accountListingHref
}

type IconComponent = ComponentType<{ className?: string }>

type HeaderActionProps = {
  isAuthenticated: boolean
  isLoading: boolean
  isLoggingOut: boolean
  placeListingHref: string
  sellerStatus: ReturnType<typeof resolveApplicationStatus>
  userRole?: string | null
  language: ReturnType<typeof useCurrentLanguage>
  onLogout: () => void
}
