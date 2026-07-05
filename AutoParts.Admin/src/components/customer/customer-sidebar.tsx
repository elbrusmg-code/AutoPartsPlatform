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

import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import { useUnreadCount } from "@/features/messaging/hooks"
import { getNotificationCountValue } from "@/features/notifications/api"
import { useNotificationUnreadCount } from "@/features/notifications/hooks"
import { cn } from "@/lib/utils"

const navItems = [
  { labelKey: "account.dashboard", href: "/account", icon: LayoutDashboard },
  { labelKey: "account.myListings", href: "/account/listings", icon: Tags },
  { labelKey: "account.favorites", href: "/account/favorites", icon: Heart },
  {
    labelKey: "account.storeApplication",
    href: "/account/seller/status",
    icon: Store,
  },
  {
    labelKey: "account.myRequests",
    href: "/account/requests",
    icon: PackageSearch,
  },
  { labelKey: "account.messages", href: "/account/messages", icon: MessageCircle },
  { labelKey: "account.notifications", href: "/account/notifications", icon: Bell },
]

export function CustomerSidebar() {
  const pathname = usePathname()
  const language = useCurrentLanguage()
  const unreadQuery = useUnreadCount(true)
  const unreadCount = unreadQuery.data?.count ?? unreadQuery.data?.unreadCount ?? 0
  const notificationUnreadQuery = useNotificationUnreadCount(true)
  const notificationUnreadCount = getNotificationCountValue(
    notificationUnreadQuery.data
  )

  return (
    <aside className="hidden border-b border-slate-200 bg-white md:block lg:w-64 lg:border-r lg:border-b-0">
      <div className="px-3 py-3 lg:p-4">
        <nav className="flex gap-2 overflow-x-auto pb-1 lg:grid lg:overflow-visible lg:pb-0">
          {navItems.map((item) => {
            const Icon = item.icon
            const active =
              pathname === item.href ||
              (item.href !== "/account" && pathname.startsWith(`${item.href}/`))

            return (
              <Link
                key={item.href}
                href={item.href}
                className={cn(
                  "flex min-h-11 shrink-0 items-center gap-2 rounded-lg px-3 text-sm font-semibold lg:w-full",
                  active
                    ? "bg-blue-50 text-blue-700 ring-1 ring-blue-100"
                    : "text-slate-600 hover:bg-slate-100 hover:text-slate-950"
                )}
              >
                <Icon className="size-4" />
                <span>{t(item.labelKey, language)}</span>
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
          {t("account.storeApplication", language)}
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
