"use client"

import Link from "next/link"
import { useQueryClient } from "@tanstack/react-query"
import { Bell, Gauge, LogOut, PlusCircle, ShieldCheck } from "lucide-react"
import { useRouter } from "next/navigation"

import { LanguageSwitcher } from "@/components/language/language-switcher"
import { NotificationBadge } from "@/components/notifications/notification-badge"
import { Avatar, AvatarFallback } from "@/components/ui/avatar"
import { Button } from "@/components/ui/button"
import { getUserRole, isAdminRole } from "@/features/public-auth/api"
import { useLogoutCustomer } from "@/features/public-auth/hooks"
import type { PublicAuthUser } from "@/features/public-auth/types"

export function CustomerHeader({ user }: { user?: PublicAuthUser | null }) {
  const router = useRouter()
  const queryClient = useQueryClient()
  const logoutMutation = useLogoutCustomer()
  const role = getUserRole(user)

  async function handleLogout() {
    await logoutMutation.mutateAsync("")
    queryClient.removeQueries({ queryKey: ["public-auth"] })
    queryClient.removeQueries({ queryKey: ["customer-favorites"] })
    queryClient.removeQueries({ queryKey: ["customer-seller-application"] })
    queryClient.removeQueries({ queryKey: ["seller-dashboard"] })
    router.replace("/")
  }

  return (
    <header className="sticky top-0 z-30 border-b border-slate-200 bg-white/95 shadow-sm backdrop-blur">
      <div className="flex h-14 min-w-0 items-center gap-2 px-3 sm:px-6 lg:px-8">
        <Link href="/" className="flex min-w-0 shrink-0 items-center gap-2">
          <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-slate-900 text-white">
            <Gauge className="size-5 text-blue-300" />
          </span>
          <span className="truncate text-lg font-bold text-slate-950">
            AvtoHissə
          </span>
        </Link>

        <div className="ml-auto flex min-w-0 items-center gap-2">
          <div className="hidden sm:block">
            <LanguageSwitcher />
          </div>
          <Button
            asChild
            className="hidden h-10 bg-blue-600 text-white hover:bg-blue-700 sm:inline-flex"
          >
            <Link href="/account/listings/create">
              <PlusCircle className="size-4" />
              Elan yerləşdir
            </Link>
          </Button>
          {isAdminRole(role) ? (
            <Button asChild variant="outline" className="hidden h-10 lg:inline-flex">
              <Link href="/admin">
                <ShieldCheck className="size-4" />
                Admin panel
              </Link>
            </Button>
          ) : null}
          <Button
            asChild
            variant="outline"
            size="icon"
            className="relative size-10 border-slate-300"
          >
            <Link href="/account/notifications" aria-label="Bildirişlər">
              <Bell className="size-4" />
              <NotificationBadge className="absolute -right-1 -top-1" />
            </Link>
          </Button>
          <Avatar className="size-9 shrink-0">
            <AvatarFallback className="bg-blue-50 text-xs font-bold text-blue-700">
              {getInitials(user)}
            </AvatarFallback>
          </Avatar>
          <div className="hidden min-w-0 md:block">
            <p className="max-w-44 truncate text-sm font-semibold text-slate-800">
              {user?.fullName || "Hesabım"}
            </p>
            <p className="max-w-44 truncate text-xs text-slate-500">
              {user?.email || role || "İstifadəçi"}
            </p>
          </div>
          <Button
            variant="outline"
            size="icon"
            className="size-10 border-slate-300 sm:w-auto sm:px-3"
            onClick={handleLogout}
            disabled={logoutMutation.isPending}
            aria-label="Çıxış"
          >
            <LogOut className="size-4" />
            <span className="hidden sm:inline">Çıxış</span>
          </Button>
        </div>
      </div>
    </header>
  )
}

function getInitials(user?: PublicAuthUser | null) {
  const source = user?.fullName || user?.email || "AH"
  return source.slice(0, 2).toUpperCase()
}
