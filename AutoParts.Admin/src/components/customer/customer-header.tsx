"use client"

import Link from "next/link"
import { useQueryClient } from "@tanstack/react-query"
import { Gauge, LogOut, ShieldCheck } from "lucide-react"
import { useRouter } from "next/navigation"

import { Avatar, AvatarFallback } from "@/components/ui/avatar"
import { Button } from "@/components/ui/button"
import { getUserRole, isAdminRole } from "@/features/public-auth/api"
import { useLogoutCustomer } from "@/features/public-auth/hooks"
import type { PublicAuthUser } from "@/features/public-auth/types"
import { publicText } from "@/lib/public-texts"

export function CustomerHeader({ user }: { user?: PublicAuthUser | null }) {
  const router = useRouter()
  const queryClient = useQueryClient()
  const logoutMutation = useLogoutCustomer()
  const role = getUserRole(user)

  async function handleLogout() {
    await logoutMutation.mutateAsync("")
    queryClient.removeQueries({ queryKey: ["public-auth"] })
    queryClient.removeQueries({ queryKey: ["customer-favorites"] })
    router.replace("/")
  }

  return (
    <header className="sticky top-0 z-30 border-b border-slate-200 bg-white/95 shadow-sm backdrop-blur">
      <div className="flex h-14 items-center gap-3 px-3 sm:px-6 lg:px-8">
        <Link href="/" className="flex items-center gap-2">
          <span className="flex size-9 items-center justify-center rounded-lg bg-slate-900 text-white">
            <Gauge className="size-5 text-blue-300" />
          </span>
          <span className="text-lg font-bold text-slate-950">
            {publicText.nav.brand}
          </span>
        </Link>

        <div className="ml-auto flex items-center gap-2">
          {isAdminRole(role) ? (
            <Button asChild variant="outline" className="hidden sm:inline-flex">
              <Link href="/admin">
                <ShieldCheck className="size-4" />
                Admin panel
              </Link>
            </Button>
          ) : null}
          <Avatar className="size-9">
            <AvatarFallback className="bg-blue-50 text-xs font-bold text-blue-700">
              {getInitials(user)}
            </AvatarFallback>
          </Avatar>
          <div className="hidden min-w-0 sm:block">
            <p className="max-w-40 truncate text-sm font-semibold text-slate-800">
              {user?.fullName || publicText.auth.account}
            </p>
            <p className="max-w-40 truncate text-xs text-slate-500">
              {user?.email || role || "Müştəri"}
            </p>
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

function getInitials(user?: PublicAuthUser | null) {
  const source = user?.fullName || user?.email || "MH"
  return source.slice(0, 2).toUpperCase()
}
