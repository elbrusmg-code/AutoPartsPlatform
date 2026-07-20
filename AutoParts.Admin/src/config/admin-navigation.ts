import {
  Ban,
  BookOpen,
  CarFront,
  FileSearch,
  Globe2,
  LayoutDashboard,
  ListChecks,
  MapPin,
  Rocket,
  Search,
  Settings,
  Store,
  Users,
  WalletCards,
} from "lucide-react"
import type { LucideIcon } from "lucide-react"

export type AdminNavigationItem = {
  label: string
  href: string
  icon: LucideIcon
  exact?: boolean
}

export type AdminNavigationGroup = {
  label: string
  items: AdminNavigationItem[]
}

export const adminNavigation: AdminNavigationGroup[] = [
  { label: "Overview", items: [{ label: "Dashboard", href: "/admin", icon: LayoutDashboard, exact: true }] },
  { label: "Users & Sellers", items: [{ label: "Users", href: "/admin/users", icon: Users }, { label: "Sellers", href: "/admin/sellers", icon: Store }] },
  { label: "Listings & Moderation", items: [{ label: "Listings", href: "/admin/listings", icon: ListChecks }, { label: "Part Requests", href: "/admin/requests", icon: FileSearch }, { label: "Reports", href: "/admin/reports", icon: FileSearch }, { label: "Blocked Keywords", href: "/admin/blocked-keywords", icon: Ban }] },
  { label: "Catalog & Data", items: [{ label: "Part Catalog", href: "/admin/catalog/parts", icon: BookOpen }, { label: "Vehicle Catalog", href: "/admin/catalog/vehicles", icon: CarFront }, { label: "OEM Part Codes", href: "/admin/part-codes", icon: Search }, { label: "Locations", href: "/admin/locations", icon: MapPin }, { label: "Localization", href: "/admin/localization", icon: Globe2 }, { label: "SEO", href: "/admin/seo", icon: Search }] },
  { label: "Business", items: [{ label: "Promotions", href: "/admin/promotions", icon: Rocket }, { label: "Payments", href: "/admin/payments", icon: WalletCards }] },
  { label: "Platform", items: [{ label: "Settings", href: "/admin/settings", icon: Settings }] },
]

export const adminNavigationItems = adminNavigation.flatMap((group) => group.items)

export function isAdminNavigationItemActive(pathname: string, item: AdminNavigationItem) {
  if (item.exact) return pathname === item.href
  return pathname === item.href || pathname.startsWith(`${item.href}/`)
}
