"use client"

import Link from "next/link"
import { usePathname } from "next/navigation"

import { siteConfig } from "@/config/site"
import { isAdminNavigationItemActive } from "@/config/admin-navigation"
import { cn } from "@/lib/utils"

export function AdminSidebar() {
  const pathname = usePathname()
  const DashboardIcon = siteConfig.dashboardIcon

  return (
    <aside className="hidden h-dvh w-72 shrink-0 flex-col overflow-hidden border-r border-slate-200 bg-white/90 px-4 py-5 lg:sticky lg:top-0 lg:flex">
      <Link href="/admin" className="flex items-center gap-3 px-2">
        <span className="flex size-10 items-center justify-center rounded-lg bg-slate-950 text-white shadow-sm">
          <DashboardIcon className="size-5" />
        </span>
        <span className="min-w-0">
          <span className="block truncate text-sm font-semibold text-slate-950">
            AutoParts
          </span>
          <span className="block truncate text-xs text-slate-500">
            Admin panel
          </span>
        </span>
      </Link>

      <nav className="mt-8 min-h-0 flex-1 space-y-5 overflow-x-hidden overflow-y-auto pb-5 pr-1">
        {siteConfig.navGroups.map((group) => (
          <div key={group.label} className="space-y-1">
            <div className="px-3 text-[11px] font-semibold uppercase tracking-wide text-slate-400">
              {group.label}
            </div>

            {group.items.map((item) => {
              const Icon = item.icon
              const isActive = isAdminNavigationItemActive(pathname, item)

              return (
                <Link
                  key={item.href}
                  href={item.href}
                  aria-current={isActive ? "page" : undefined}
                  className={cn(
                    "flex h-10 items-center gap-3 rounded-lg px-3 text-sm font-medium text-slate-600 transition-colors hover:bg-slate-100 hover:text-slate-950",
                    isActive &&
                      "bg-blue-50 text-blue-700 shadow-[inset_0_0_0_1px_rgba(37,99,235,0.10)]"
                  )}
                >
                  <Icon className="size-4 shrink-0" />
                  <span className="min-w-0 truncate">{item.label}</span>
                </Link>
              )
            })}
          </div>
        ))}
      </nav>
    </aside>
  )
}
