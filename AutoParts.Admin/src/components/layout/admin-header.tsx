"use client"

import Link from "next/link"
import { usePathname, useRouter } from "next/navigation"
import { Bell, LogOut, Menu, Search } from "lucide-react"

import { Avatar, AvatarFallback } from "@/components/ui/avatar"
import { Button } from "@/components/ui/button"
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu"
import { Input } from "@/components/ui/input"
import {
  Sheet,
  SheetContent,
  SheetHeader,
  SheetTitle,
  SheetTrigger,
} from "@/components/ui/sheet"
import { siteConfig } from "@/config/site"
import { setCurrentAdminSnapshot } from "@/features/auth/auth-store"
import { useLogoutAdmin } from "@/features/auth/hooks"
import type { AdminUserDto } from "@/features/auth/types"
import { clearAccessToken } from "@/lib/token-storage"
import { cn } from "@/lib/utils"

export function AdminHeader({ admin }: { admin?: AdminUserDto | null }) {
  const pathname = usePathname()
  const router = useRouter()
  const logoutMutation = useLogoutAdmin()

  async function handleLogout() {
    await logoutMutation.mutateAsync("")
    clearAccessToken()
    setCurrentAdminSnapshot(null)
    router.replace("/admin/login")
  }

  return (
    <header className="sticky top-0 z-30 border-b border-slate-200 bg-white/85 backdrop-blur">
      <div className="flex h-16 items-center gap-3 px-4 sm:px-6 lg:px-8">
        <Sheet>
          <SheetTrigger asChild>
            <Button variant="outline" size="icon" className="lg:hidden">
              <Menu className="size-4" />
              <span className="sr-only">Open navigation</span>
            </Button>
          </SheetTrigger>
          <SheetContent side="left" className="w-80 p-0">
            <SheetHeader className="border-b px-5 py-4 text-left">
              <SheetTitle>AutoParts Admin</SheetTitle>
            </SheetHeader>
            <nav className="space-y-5 px-3 py-4">
              {siteConfig.navGroups.map((group) => (
                <div key={group.title} className="space-y-1">
                  <div className="px-3 text-[11px] font-semibold uppercase tracking-wide text-slate-400">
                    {group.title}
                  </div>

                  {group.items.map((item) => {
                    const Icon = item.icon
                    const isActive =
                      pathname === item.href ||
                      (item.href !== "/admin" && pathname.startsWith(item.href))

                    return (
                      <Link
                        key={item.href}
                        href={item.href}
                        className={cn(
                          "flex h-10 items-center gap-3 rounded-lg px-3 text-sm font-medium text-slate-600 hover:bg-slate-100 hover:text-slate-950",
                          isActive &&
                            "bg-blue-50 text-blue-700 shadow-[inset_0_0_0_1px_rgba(37,99,235,0.10)]"
                        )}
                      >
                        <Icon className="size-4" />
                        {item.title}
                      </Link>
                    )
                  })}
                </div>
              ))}
            </nav>
          </SheetContent>
        </Sheet>

        <div className="relative hidden w-full max-w-md md:block">
          <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-slate-400" />
          <Input
            className="h-10 rounded-lg border-slate-200 bg-slate-50 pl-9"
            placeholder="Axtarış"
            type="search"
          />
        </div>

        <div className="ml-auto flex items-center gap-2">
          <Button variant="outline" size="icon" aria-label="Notifications">
            <Bell className="size-4" />
          </Button>

          <DropdownMenu>
            <DropdownMenuTrigger asChild>
              <Button variant="ghost" className="h-10 gap-2 px-2">
                <Avatar className="size-8">
                  <AvatarFallback className="bg-blue-50 text-xs font-semibold text-blue-700">
                    {(admin?.fullName ?? admin?.email ?? "AD")
                      .slice(0, 2)
                      .toUpperCase()}
                  </AvatarFallback>
                </Avatar>
                <span className="hidden max-w-36 truncate text-sm text-slate-700 sm:block">
                  {admin?.fullName ?? "Admin"}
                </span>
              </Button>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="end" className="w-56">
              <DropdownMenuLabel>
                <span className="block truncate">{admin?.fullName ?? "Admin"}</span>
                <span className="block truncate text-xs font-normal text-muted-foreground">
                  {admin?.email ?? "admin"}
                </span>
              </DropdownMenuLabel>
              <DropdownMenuSeparator />
              <DropdownMenuItem onClick={handleLogout}>
                <LogOut className="size-4" />
                Çıxış
              </DropdownMenuItem>
            </DropdownMenuContent>
          </DropdownMenu>
        </div>
      </div>
    </header>
  )
}
