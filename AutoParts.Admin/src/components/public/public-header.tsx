"use client"

import Link from "next/link"
import { useQueryClient } from "@tanstack/react-query"
import {
  Bell,
  Edit3,
  ExternalLink,
  Gauge,
  LogOut,
  Menu,
  MessageCircle,
  PackageSearch,
  Plus,
  Search,
  ShieldCheck,
  Store,
  Tags,
  UserRound,
  X,
} from "lucide-react"
import { useRouter } from "next/navigation"
import { useState, type ComponentType, type FormEvent } from "react"

import { LanguageSwitcher } from "@/components/language/language-switcher"
import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu"
import {
  getProfileDisplayName,
  resolveApplicationStatus,
} from "@/features/customer-seller-application/api"
import { useMySellerProfile } from "@/features/customer-seller-application/hooks"
import type { MySellerProfile } from "@/features/customer-seller-application/types"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import { getUserRole, isAdminRole } from "@/features/public-auth/api"
import {
  useCurrentUser,
  useLogoutCustomer,
} from "@/features/public-auth/hooks"
import { cn } from "@/lib/utils"
import type { PublicPlatformSettings } from "@/features/platform-settings/types"

const navItems = [
  { key: "nav.listings" as const, href: "/listings" },
  { key: "nav.requests" as const, href: "/requests" },
  { key: "nav.sellers" as const, href: "/sellers" },
  { label: "OEM kod yoxla", href: "/part-code-check" },
]

const accountListingHref = "/account/listings/create"
const guestListingHref = "/listings/create"
const mobileSearchChips = ["Fara", "Əyləc qəlibi", "ABS blok", "Turbo"]

export function PublicHeader({ settings }: { settings?: PublicPlatformSettings }) {
  const router = useRouter()
  const queryClient = useQueryClient()
  const [open, setOpen] = useState(false)
  const [searchOpen, setSearchOpen] = useState(false)
  const language = useCurrentLanguage()
  const currentUserQuery = useCurrentUser(true)
  const currentUser = currentUserQuery.data
  const logoutMutation = useLogoutCustomer()
  const isAuthenticated = Boolean(currentUser)
  const sellerProfileQuery = useMySellerProfile(isAuthenticated)
  const sellerProfile = sellerProfileQuery.data
  const sellerStatus = resolveApplicationStatus(sellerProfile)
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
    <header data-public-header className="sticky top-0 z-40 border-b border-slate-200 bg-white/95 shadow-[0_1px_10px_rgba(15,23,42,0.06)] backdrop-blur">
      <div className="mx-auto flex h-14 min-w-0 max-w-7xl items-center gap-3 px-3 sm:px-5 lg:px-8">
        <Link
          href="/"
          className="flex min-w-0 shrink-0 items-center gap-2"
          onClick={() => setOpen(false)}
        >
          <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-slate-950 text-white shadow-sm">
            <Gauge className="size-5 text-blue-300" />
          </span>
          <span className="truncate text-lg font-bold text-slate-950">
            {settings?.site.name || "AvtoHissə"}
          </span>
        </Link>

        <nav className="ml-5 hidden items-center gap-1 text-sm font-semibold text-slate-700 lg:flex">
          {navItems.map((item) => (
            <Link
              key={item.href}
              href={item.href}
              className="rounded-lg px-3 py-2 transition hover:bg-blue-50 hover:text-blue-700"
            >
              {"label" in item ? item.label : t(item.key, language)}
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
            sellerProfile={sellerProfile}
            userRole={userRole}
            language={language}
            onLogout={handleLogout}
          />
        </div>

        <div className="ml-auto flex items-center gap-2 lg:hidden">
          <Button
            variant="outline"
            size="icon"
            className="size-10 border-slate-300"
            onClick={() => {
              setSearchOpen((value) => !value)
              setOpen(false)
            }}
            aria-label={t("mobile.search", language)}
            aria-expanded={searchOpen}
          >
            <Search className="size-4" />
          </Button>
          <Button
            variant="outline"
            size="icon"
            className="size-10 border-slate-300"
            onClick={() => {
              setOpen((value) => !value)
              setSearchOpen(false)
            }}
            aria-label={t("common.open", language)}
            aria-expanded={open}
          >
            {open ? <X className="size-4" /> : <Menu className="size-4" />}
          </Button>
        </div>
      </div>

      <MobileSearchPanel
        open={searchOpen}
        language={language}
        onClose={() => setSearchOpen(false)}
      />

      <div
        className={cn(
          "border-t border-slate-200 bg-white px-3 py-3 lg:hidden",
          open ? "block" : "hidden"
        )}
      >
        <nav className="grid gap-1 text-sm font-semibold text-slate-700">
          {navItems.map((item) => (
            <Link
              key={item.href}
              href={item.href}
              className="rounded-lg px-3 py-2.5 hover:bg-blue-50 hover:text-blue-700"
              onClick={() => setOpen(false)}
            >
              {"label" in item ? item.label : t(item.key, language)}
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
            sellerProfile={sellerProfile}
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

function MobileSearchPanel({
  open,
  language,
  onClose,
}: {
  open: boolean
  language: ReturnType<typeof useCurrentLanguage>
  onClose: () => void
}) {
  const router = useRouter()
  const [query, setQuery] = useState("")

  function submitSearch(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    navigateToSearch(query)
  }

  function navigateToSearch(value: string) {
    const trimmed = value.trim()
    router.push(trimmed ? `/listings?query=${encodeURIComponent(trimmed)}` : "/listings")
    onClose()
  }

  return (
    <div
      className={cn(
        "border-t border-slate-200 bg-white px-3 py-3 shadow-sm lg:hidden",
        open ? "block" : "hidden"
      )}
    >
      <form onSubmit={submitSearch} className="flex gap-2">
        <div className="relative min-w-0 flex-1">
          <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-slate-400" />
          <Input
            value={query}
            onChange={(event) => setQuery(event.target.value)}
            className="h-10 pl-9"
            placeholder={t("search.placeholder", language)}
          />
        </div>
        <Button className="h-10 bg-blue-700 px-4 text-white hover:bg-blue-800">
          {t("mobile.search", language)}
        </Button>
      </form>
      <div className="mt-2 flex flex-wrap gap-2">
        {mobileSearchChips.map((chip) => (
          <button
            key={chip}
            type="button"
            className="rounded-full border border-blue-100 bg-blue-50 px-3 py-1.5 text-xs font-bold text-blue-700"
            onClick={() => navigateToSearch(chip)}
          >
            {chip}
          </button>
        ))}
      </div>
    </div>
  )
}

function HeaderActions({
  isAuthenticated,
  isLoading,
  isLoggingOut,
  placeListingHref,
  sellerStatus,
  sellerProfile,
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
        sellerProfile={sellerProfile}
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
  sellerProfile,
  userRole,
  isLoggingOut,
  language,
  onLogout,
}: {
  sellerStatus: ReturnType<typeof resolveApplicationStatus>
  sellerProfile?: MySellerProfile | null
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
          <AccountMenuItem href="/admin" icon={ShieldCheck} label={t("nav.adminPanel", language)} />
        ) : null}
        {sellerStatus === "approved" ? (
          <ApprovedSellerMenuItems profile={sellerProfile} language={language} />
        ) : (
          <>
            <AccountMenuItem href="/account" icon={UserRound} label={t("account.dashboard", language)} />
            <AccountMenuItem href="/account/listings" icon={Tags} label={t("account.myListings", language)} />
            <AccountMenuItem
              href="/account/requests"
              icon={PackageSearch}
              label={t("account.myRequests", language)}
            />
            <AccountMenuItem
              href="/account/messages"
              icon={MessageCircle}
              label={t("account.messages", language)}
            />
            <AccountMenuItem
              href="/account/notifications"
              icon={Bell}
              label={t("account.notifications", language)}
            />
          </>
        )}
        {sellerStatus !== "approved" ? (
          <AccountMenuItem
            href={sellerStatus === "none" ? "/account/seller/apply" : "/account/seller/status"}
            icon={Store}
            label={
              sellerStatus === "none"
                ? t("account.openStore", language)
                : t("nav.sellerApplicationStatus", language)
            }
          />
        ) : null}
        <DropdownMenuSeparator />
        <DropdownMenuItem
          className="text-red-700 focus:text-red-700"
          disabled={isLoggingOut}
          onClick={onLogout}
        >
          <LogOut className="size-4" />
          {t("nav.logout", language)}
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

function ApprovedSellerMenuItems({
  profile,
  language,
}: {
  profile?: MySellerProfile | null
  language: ReturnType<typeof useCurrentLanguage>
}) {
  const publicStoreHref = profile?.slug ? `/sellers/${profile.slug}` : "/sellers"
  const storeName = profile ? getProfileDisplayName(profile) : null

  return (
    <>
      <AccountMenuItem
        href="/seller"
        icon={Store}
        label={t("sellerDashboard.storePanel", language)}
      />
      <AccountMenuItem
        href="/seller/profile"
        icon={Edit3}
        label={t("sellerDashboard.storeProfile", language)}
      />
      <AccountMenuItem
        href={publicStoreHref}
        icon={ExternalLink}
        label={storeName ?? t("sellerDashboard.publicStore", language)}
      />
      <DropdownMenuSeparator />
      <AccountMenuItem
        href="/account"
        icon={UserRound}
        label={t("sellerDashboard.personalAccount", language)}
      />
      <AccountMenuItem
        href="/seller/listings"
        icon={Tags}
        label={t("account.myListings", language)}
      />
      <AccountMenuItem
        href="/seller/messages"
        icon={MessageCircle}
        label={t("account.messages", language)}
      />
      <AccountMenuItem
        href="/seller/notifications"
        icon={Bell}
        label={t("account.notifications", language)}
      />
    </>
  )
}

function MobileAuthActions({
  isAuthenticated,
  isLoading,
  isLoggingOut,
  placeListingHref,
  sellerStatus,
  sellerProfile,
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
        <MobileLink href="/admin" label={t("nav.adminPanel", language)} icon={ShieldCheck} onClick={onClose} />
      ) : null}
      {sellerStatus === "approved" ? (
        <>
          <MobileLink
            href="/seller"
            label={t("sellerDashboard.storePanel", language)}
            icon={Store}
            onClick={onClose}
          />
          <MobileLink href="/seller/profile" label={t("sellerDashboard.storeProfile", language)} icon={Edit3} onClick={onClose} />
          <MobileLink href={sellerProfile?.slug ? `/sellers/${sellerProfile.slug}` : "/sellers"} label={t("sellerDashboard.publicStore", language)} icon={ExternalLink} onClick={onClose} />
          <MobileLink href="/account" label={t("sellerDashboard.personalAccount", language)} icon={UserRound} onClick={onClose} />
          <MobileLink href="/seller/listings" label={t("account.myListings", language)} icon={Tags} onClick={onClose} />
          <MobileLink href="/seller/messages" label={t("account.messages", language)} icon={MessageCircle} onClick={onClose} />
          <MobileLink href="/seller/notifications" label={t("account.notifications", language)} icon={Bell} onClick={onClose} />
        </>
      ) : (
        <>
          <MobileLink href="/account" label={t("account.dashboard", language)} icon={UserRound} onClick={onClose} />
          <MobileLink href="/account/listings" label={t("account.myListings", language)} icon={Tags} onClick={onClose} />
          <MobileLink href="/account/requests" label={t("account.myRequests", language)} icon={PackageSearch} onClick={onClose} />
          <MobileLink href="/account/messages" label={t("account.messages", language)} icon={MessageCircle} onClick={onClose} />
          <MobileLink href="/account/notifications" label={t("account.notifications", language)} icon={Bell} onClick={onClose} />
        </>
      )}
      {sellerStatus !== "approved" ? (
        <MobileLink
          href={sellerStatus === "none" ? "/account/seller/apply" : "/account/seller/status"}
          label={
            sellerStatus === "none"
              ? t("account.openStore", language)
              : t("nav.sellerApplicationStatus", language)
          }
          icon={Store}
          onClick={onClose}
        />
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
        {t("nav.logout", language)}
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
    <Button asChild variant="outline" className="h-10 border-blue-200 text-blue-700">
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
    <Button asChild className="h-10 bg-blue-600 text-white hover:bg-blue-700">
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
  sellerProfile?: MySellerProfile | null
  userRole?: string | null
  language: ReturnType<typeof useCurrentLanguage>
  onLogout: () => void
}
