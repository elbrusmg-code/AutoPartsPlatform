"use client"

import Link from "next/link"
import { useQueryClient } from "@tanstack/react-query"
import { Gauge, Heart, LogOut, Menu, Plus, UserRound, X } from "lucide-react"
import { useRouter } from "next/navigation"
import { useState } from "react"

import { Button } from "@/components/ui/button"
import { resolveApplicationStatus } from "@/features/customer-seller-application/api"
import { useMySellerProfile } from "@/features/customer-seller-application/hooks"
import {
  useCurrentUser,
  useLogoutCustomer,
} from "@/features/public-auth/hooks"
import { cn } from "@/lib/utils"

const navItems = [
  { label: "Bütün elanlar", href: "/listings" },
  { label: "Mağazalar", href: "/sellers" },
  { label: "Hissə sorğusu", href: "#" },
]

const languages = ["AZ", "RU", "EN"] as const
const accountListingHref = "/account/listings/create"
const guestListingHref = "/listings/create"

export function PublicHeader() {
  const router = useRouter()
  const queryClient = useQueryClient()
  const [open, setOpen] = useState(false)
  const [language, setLanguage] = useState<(typeof languages)[number]>("AZ")
  const currentUserQuery = useCurrentUser(true)
  const logoutMutation = useLogoutCustomer()
  const isAuthenticated = Boolean(currentUserQuery.data)
  const sellerProfileQuery = useMySellerProfile(isAuthenticated)
  const sellerStatus = resolveApplicationStatus(sellerProfileQuery.data)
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
          {navItems.map((item) =>
            item.href === "#" ? (
              <span
                key={item.label}
                className="rounded-lg px-3 py-2 text-slate-400"
                title="Növbəti mərhələdə aktiv olacaq"
              >
                {item.label}
              </span>
            ) : (
              <Link
                key={item.label}
                href={item.href}
                className="rounded-lg px-3 py-2 hover:bg-blue-50 hover:text-blue-700"
              >
                {item.label}
              </Link>
            )
          )}
        </nav>

        <div className="ml-auto hidden items-center gap-2 md:flex">
          <LanguageSwitch value={language} onChange={setLanguage} />
          <HeaderActions
            isAuthenticated={isAuthenticated}
            isLoading={currentUserQuery.isLoading}
            isLoggingOut={logoutMutation.isPending}
            placeListingHref={placeListingHref}
            onLogout={handleLogout}
          />
        </div>

        <Button
          variant="outline"
          size="icon"
          className="ml-auto border-slate-300 md:hidden"
          onClick={() => setOpen((value) => !value)}
          aria-label="Menyu"
        >
          {open ? <X className="size-4" /> : <Menu className="size-4" />}
        </Button>
      </div>

      <div
        className={cn(
          "border-t border-slate-200 bg-white px-3 py-3 md:hidden",
          open ? "block" : "hidden"
        )}
      >
        <nav className="grid gap-1 text-sm font-semibold text-slate-700">
          {navItems.map((item) =>
            item.href === "#" ? (
              <span
                key={item.label}
                className="rounded-lg px-3 py-2.5 text-slate-400"
              >
                {item.label}
              </span>
            ) : (
              <Link
                key={item.label}
                href={item.href}
                className="rounded-lg px-3 py-2.5 hover:bg-blue-50 hover:text-blue-700"
                onClick={() => setOpen(false)}
              >
                {item.label}
              </Link>
            )
          )}
          <div className="my-2 h-px bg-slate-100" />
          <LanguageSwitch value={language} onChange={setLanguage} compact />
          <MobileAuthActions
            isAuthenticated={isAuthenticated}
            isLoading={currentUserQuery.isLoading}
            isLoggingOut={logoutMutation.isPending}
            placeListingHref={placeListingHref}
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
  onLogout,
}: {
  isAuthenticated: boolean
  isLoading: boolean
  isLoggingOut: boolean
  placeListingHref: string
  onLogout: () => void
}) {
  if (isLoading) {
    return <span className="px-2 text-sm text-slate-500">Yoxlanılır...</span>
  }

  if (isAuthenticated) {
    return (
      <>
        <Button asChild variant="ghost" className="text-slate-700 hover:text-blue-700">
          <Link href="/account">
            <UserRound className="size-4" />
            Hesabım
          </Link>
        </Button>
        <Button asChild variant="ghost" className="text-slate-700 hover:text-blue-700">
          <Link href="/account/favorites">
            <Heart className="size-4" />
            Seçilmişlər
          </Link>
        </Button>
        <Button variant="outline" onClick={onLogout} disabled={isLoggingOut}>
          <LogOut className="size-4" />
          Çıxış
        </Button>
        <Button asChild className="bg-red-600 text-white hover:bg-red-700">
          <Link href={placeListingHref}>
            <Plus className="size-4" />
            Elan yerləşdir
          </Link>
        </Button>
      </>
    )
  }

  return (
    <>
      <Button asChild variant="ghost" className="text-slate-700 hover:text-blue-700">
        <Link href="/login">Daxil ol</Link>
      </Button>
      <Button asChild variant="outline">
        <Link href="/register">Qeydiyyat</Link>
      </Button>
      <Button asChild className="bg-red-600 text-white hover:bg-red-700">
        <Link href={guestListingHref}>
          <Plus className="size-4" />
          Elan yerləşdir
        </Link>
      </Button>
    </>
  )
}

function MobileAuthActions({
  isAuthenticated,
  isLoading,
  isLoggingOut,
  placeListingHref,
  onClose,
  onLogout,
}: {
  isAuthenticated: boolean
  isLoading: boolean
  isLoggingOut: boolean
  placeListingHref: string
  onClose: () => void
  onLogout: () => void
}) {
  if (isLoading) {
    return <span className="rounded-lg px-3 py-2 text-slate-500">Yoxlanılır...</span>
  }

  if (isAuthenticated) {
    return (
      <>
        <Link
          href="/account"
          className="flex items-center gap-2 rounded-lg px-3 py-2.5 hover:bg-blue-50 hover:text-blue-700"
          onClick={onClose}
        >
          <UserRound className="size-4" />
          Hesabım
        </Link>
        <Link
          href="/account/favorites"
          className="flex items-center gap-2 rounded-lg px-3 py-2.5 hover:bg-blue-50 hover:text-blue-700"
          onClick={onClose}
        >
          <Heart className="size-4" />
          Seçilmişlər
        </Link>
        <Link
          href={placeListingHref}
          className="flex items-center gap-2 rounded-lg bg-red-600 px-3 py-2.5 text-white"
          onClick={onClose}
        >
          <Plus className="size-4" />
          Elan yerləşdir
        </Link>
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

  return (
    <>
      <Link
        href="/login"
        className="rounded-lg px-3 py-2.5 hover:bg-blue-50 hover:text-blue-700"
        onClick={onClose}
      >
        Daxil ol
      </Link>
      <Link
        href="/register"
        className="rounded-lg px-3 py-2.5 hover:bg-blue-50 hover:text-blue-700"
        onClick={onClose}
      >
        Qeydiyyat
      </Link>
      <Link
        href={guestListingHref}
        className="flex items-center gap-2 rounded-lg bg-red-600 px-3 py-2.5 text-white"
        onClick={onClose}
      >
        <Plus className="size-4" />
        Elan yerləşdir
      </Link>
    </>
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

function LanguageSwitch({
  value,
  onChange,
  compact = false,
}: {
  value: (typeof languages)[number]
  onChange: (value: (typeof languages)[number]) => void
  compact?: boolean
}) {
  return (
    <div
      className={cn(
        "flex w-fit items-center rounded-md border border-slate-200 bg-slate-50 p-0.5 text-[11px] font-bold text-slate-500",
        compact && "mb-2"
      )}
      aria-label="Dil seçimi"
    >
      {languages.map((item) => (
        <button
          key={item}
          type="button"
          className={cn(
            "h-6 rounded px-2 transition",
            item === value
              ? "bg-white text-blue-700 shadow-sm"
              : "hover:bg-white hover:text-slate-800"
          )}
          onClick={() => onChange(item)}
        >
          {item}
        </button>
      ))}
    </div>
  )
}
