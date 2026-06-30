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
  { label: "Yeni elan", href: "#", icon: PlusCircle, disabled: true },
  { label: "Sorğular", href: "#", icon: PackageSearch, disabled: true },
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
      <nav className="flex gap-2 overflow-x-auto p-3 lg:grid lg:overflow-visible lg:p-4">
        {navItems.map((item) => {
          const Icon = item.icon
          const active = pathname === item.href

          if (item.disabled) {
            return (
              <span
                key={item.label}
                className="flex h-10 shrink-0 items-center gap-2 rounded-lg px-3 text-sm font-semibold text-slate-400 lg:w-full"
                title="Növbəti mərhələdə aktiv olacaq"
              >
                <Icon className="size-4" />
                {item.label}
              </span>
            )
          }

          return (
            <Link
              key={item.label}
              href={item.href}
              className={cn(
                "flex h-10 shrink-0 items-center gap-2 rounded-lg px-3 text-sm font-semibold lg:w-full",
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
    </aside>
  )
}
