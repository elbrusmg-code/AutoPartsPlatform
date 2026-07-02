"use client"

import Link from "next/link"
import {
  Bell,
  Heart,
  LayoutDashboard,
  MessageCircle,
  PackageSearch,
  Store,
  Tags,
} from "lucide-react"
import { usePathname } from "next/navigation"

import { useUnreadCount } from "@/features/messaging/hooks"
import { getNotificationCountValue } from "@/features/notifications/api"
import { useNotificationUnreadCount } from "@/features/notifications/hooks"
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
    href: "/account/messages",
    icon: MessageCircle,
    disabled: false,
  },
  {
    label: "Bildirişlər",
    href: "/account/notifications",
    icon: Bell,
    disabled: false,
  },
]

export function CustomerSidebar() {
  const pathname = usePathname()
  const unreadQuery = useUnreadCount(true)
  const unreadCount = unreadQuery.data?.count ?? unreadQuery.data?.unreadCount ?? 0
  const notificationUnreadQuery = useNotificationUnreadCount(true)
  const notificationUnreadCount = getNotificationCountValue(
    notificationUnreadQuery.data
  )

  return (
    <aside className="border-b border-slate-200 bg-white lg:w-64 lg:border-r lg:border-b-0">
      <div className="px-3 py-3 lg:p-4">
        <nav className="flex gap-2 overflow-x-auto pb-1 lg:grid lg:overflow-visible lg:pb-0">
          {navItems.map((item) => {
            const Icon = item.icon
            const active =
              pathname === item.href ||
              (item.href !== "/account" && pathname.startsWith(`${item.href}/`))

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
                {item.href === "/account/messages" && unreadCount > 0 ? (
                  <CountBadge count={unreadCount} tone="blue" />
                ) : null}
                {item.href === "/account/notifications" &&
                notificationUnreadCount > 0 ? (
                  <CountBadge count={notificationUnreadCount} tone="red" />
                ) : null}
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

function CountBadge({ count, tone }: { count: number; tone: "blue" | "red" }) {
  return (
    <span
      className={cn(
        "ml-auto rounded-full px-2 py-0.5 text-xs font-bold text-white",
        tone === "blue" ? "bg-blue-700" : "bg-red-600"
      )}
    >
      {count > 99 ? "99+" : count}
    </span>
  )
}
