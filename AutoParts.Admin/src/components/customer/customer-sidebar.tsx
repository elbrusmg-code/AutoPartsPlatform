"use client"

import Link from "next/link"
import {
  Heart,
  LayoutDashboard,
  MessageCircle,
  PackageSearch,
  Store,
  Tags,
} from "lucide-react"
import { usePathname } from "next/navigation"

import { cn } from "@/lib/utils"

const navItems = [
  {
    label: "Hesabım",
    href: "/account",
    icon: LayoutDashboard,
    disabled: false,
  },
  {
    label: "Elanlarım",
    href: "/account/listings",
    icon: Tags,
    disabled: false,
  },
  {
    label: "Seçilmişlər",
    href: "/account/favorites",
    icon: Heart,
    disabled: false,
  },
  {
    label: "Mağaza müraciəti",
    href: "/account/seller/status",
    icon: Store,
    disabled: false,
    helper: "Professional satıcı profili üçündür.",
  },
  {
    label: "Sorğularım",
    href: "/account/requests",
    icon: PackageSearch,
    disabled: false,
  },
  {
    label: "Mesajlarım",
    href: "#",
    icon: MessageCircle,
    disabled: true,
  },
]

export function CustomerSidebar() {
  const pathname = usePathname()

  return (
    <aside className="border-b border-slate-200 bg-white lg:w-64 lg:border-r lg:border-b-0">
      <div className="px-3 py-3 lg:p-4">
        <nav className="flex gap-2 overflow-x-auto pb-1 lg:grid lg:overflow-visible lg:pb-0">
          {navItems.map((item) => {
            const Icon = item.icon
            const active =
              pathname === item.href ||
              (item.href !== "/account" && pathname.startsWith(`${item.href}/`))

            if (item.disabled) {
              return (
                <span
                  key={item.label}
                  className="flex min-h-11 shrink-0 items-center gap-2 rounded-lg border border-dashed border-slate-200 bg-slate-50 px-3 text-sm font-semibold text-slate-400 lg:w-full"
                  title="Növbəti mərhələdə aktiv olacaq"
                  aria-disabled="true"
                >
                  <Icon className="size-4" />
                  <span>{item.label}</span>
                  <span className="hidden text-xs font-medium text-slate-400 lg:inline">
                    Gələcək
                  </span>
                </span>
              )
            }

            return (
              <Link
                key={item.label}
                href={item.href}
                className={cn(
                  "flex min-h-11 shrink-0 items-center gap-2 rounded-lg px-3 text-sm font-semibold lg:w-full",
                  active
                    ? "bg-blue-50 text-blue-700 ring-1 ring-blue-100"
                    : "text-slate-600 hover:bg-slate-100 hover:text-slate-950"
                )}
                title={item.helper}
              >
                <Icon className="size-4" />
                <span>{item.label}</span>
              </Link>
            )
          })}
        </nav>
        <p className="mt-3 hidden rounded-lg bg-slate-50 p-3 text-xs leading-5 text-slate-500 lg:block">
          Mağaza müraciəti yalnız professional satıcı profili üçündür. Adi elan
          yerləşdirmək üçün “Elan yerləşdir” düyməsindən istifadə edin.
        </p>
      </div>
    </aside>
  )
}
