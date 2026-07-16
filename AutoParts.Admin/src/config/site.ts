import {
  BarChart3,
  Ban,
  BookOpen,
  CarFront,
  FileSearch,
  Globe2,
  LayoutDashboard,
  ListChecks,
  Logs,
  MapPin,
  Rocket,
  Search,
  Settings,
  Store,
  UploadCloud,
  Users,
  WalletCards,
} from "lucide-react"

import type { LucideIcon } from "lucide-react"

export type AdminNavItem = {
  title: string
  href: string
  icon: LucideIcon
}

export type AdminNavGroup = {
  title: string
  items: AdminNavItem[]
}

const adminNavGroups: AdminNavGroup[] = [
  {
    title: "Overview",
    items: [{ title: "Dashboard", href: "/admin", icon: LayoutDashboard }],
  },
  {
    title: "Users & Sellers",
    items: [
      { title: "Users", href: "/admin/users", icon: Users },
      { title: "Sellers", href: "/admin/sellers", icon: Store },
    ],
  },
  {
    title: "Listings & Moderation",
    items: [
      { title: "Listings", href: "/admin/listings", icon: ListChecks },
      { title: "Part Requests", href: "/admin/requests", icon: FileSearch },
      { title: "Reports", href: "/admin/reports", icon: FileSearch },
      { title: "Blocked Keywords", href: "/admin/blocked-keywords", icon: Ban },
    ],
  },
  {
    title: "Catalog & Data",
    items: [
      { title: "Part Catalog", href: "/admin/catalog/parts", icon: BookOpen },
      { title: "Vehicle Catalog", href: "/admin/catalog/vehicles", icon: CarFront },
      { title: "Locations", href: "/admin/locations", icon: MapPin },
      { title: "Localization", href: "/admin/localization", icon: Globe2 },
      { title: "SEO", href: "/admin/seo", icon: Search },
    ],
  },
  {
    title: "Business",
    items: [
      { title: "Promotions", href: "/admin/promotions", icon: Rocket },
      { title: "Promotion Packages", href: "/admin/promotions/packages", icon: WalletCards },
      { title: "Promotion Credits", href: "/admin/promotions/credits", icon: WalletCards },
      { title: "Auto Bump", href: "/admin/promotions/auto-bump", icon: Rocket },
      { title: "Payments", href: "/admin/payments", icon: WalletCards },
    ],
  },
  {
    title: "Content",
    items: [{ title: "Uploads", href: "/admin/uploads", icon: UploadCloud }],
  },
  {
    title: "System",
    items: [
      { title: "Settings", href: "/admin/settings", icon: Settings },
      { title: "Logs", href: "/admin/logs", icon: Logs },
    ],
  },
]

export const siteConfig = {
  name: "AutoParts Admin",
  description: "AutoPartsPlatform idarəetmə paneli",
  navGroups: adminNavGroups,
  navItems: adminNavGroups.flatMap((group) => group.items),
  dashboardIcon: BarChart3,
}
