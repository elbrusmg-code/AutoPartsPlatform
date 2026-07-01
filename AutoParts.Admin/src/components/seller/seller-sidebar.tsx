"use client"

import Link from "next/link"
import {
  ArrowLeft,
  LayoutDashboard,
  MessageCircle,
  PackageSearch,
  PlusCircle,
  Store,
  Tags,
} from "lucide-react"
import { usePathname } from "next/navigation"

import { cn } from "@/lib/utils"

const navItems = [
  { label: "Dashboard", href: "/seller", icon: LayoutDashboard, disabled: false },
  { label: "Elanlarım", href: "/seller/listings", icon: Tags, disabled: false },
  { label: "Yeni elan", href: "/seller/listings/create", icon: PlusCircle, disabled: false },
  {
    label: "Hissə sorğuları",
    href: "/seller/requests",
    icon: PackageSearch,
    disabled: false,
  },
  { label: "Mesajlar", href: "#", icon: MessageCircle, disabled: true },
  {
    label: "Mağaza profili",
    href: "/account/seller/status",
    icon: Store,
    disabled: false,
  },
  { label: "Public sayta qayıt", href: "/", icon: ArrowLeft, disabled: false },
]

export function SellerSidebar() {
  const pathname = usePathname()

  return (
    <aside className="border-b border-slate-200 bg-white lg:w-64 lg:border-r lg:border-b-0">
      <div className="px-3 py-3 lg:p-4">
        <nav className="flex gap-2 overflow-x-auto pb-1 lg:grid lg:overflow-visible lg:pb-0">
          {navItems.map((item) => {
            const Icon = item.icon
            const active =
              pathname === item.href ||
              (item.href !== "/seller" && pathname.startsWith(`${item.href}/`))

            if (item.disabled) {
              return (
                <span
                  key={item.label}
                  className="flex min-h-11 shrink-0 items-center gap-2 rounded-lg border border-dashed border-slate-200 bg-slate-50 px-3 text-sm font-semibold text-slate-400 lg:w-full"
                  title="Növbəti mərhələdə aktiv olacaq"
                  aria-disabled="true"
                >
                  <Icon className="size-4" />
                  {item.label}
                  <span className="hidden text-xs font-medium lg:inline">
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
              >
                <Icon className="size-4" />
                {item.label}
              </Link>
            )
          })}
        </nav>
        <p className="mt-3 hidden rounded-lg bg-slate-50 p-3 text-xs leading-5 text-slate-500 lg:block">
          Bu panel təsdiqlənmiş mağaza və professional satıcılar üçündür.
        </p>
      </div>
    </aside>
  )
}
