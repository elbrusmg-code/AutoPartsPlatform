import {
  BarChart3,
  FileSearch,
  Globe2,
  LayoutDashboard,
  ListChecks,
  Logs,
  Rocket,
  Search,
  Settings,
  Store,
  Users,
  WalletCards,
} from "lucide-react"

export const siteConfig = {
  name: "AutoParts Admin",
  description: "AutoPartsPlatform idarəetmə paneli",
  navItems: [
    { title: "Dashboard", href: "/admin", icon: LayoutDashboard },
    { title: "Users", href: "/admin/users", icon: Users },
    { title: "Listings", href: "/admin/listings", icon: ListChecks },
    { title: "Sellers", href: "/admin/sellers", icon: Store },
    { title: "Promotions", href: "/admin/promotions", icon: Rocket },
    { title: "Payments", href: "/admin/payments", icon: WalletCards },
    { title: "Reports", href: "/admin/reports", icon: FileSearch },
    { title: "Settings", href: "/admin/settings", icon: Settings },
    { title: "Localization", href: "/admin/localization", icon: Globe2 },
    { title: "SEO", href: "/admin/seo", icon: Search },
    { title: "Logs", href: "/admin/logs", icon: Logs },
  ],
  dashboardIcon: BarChart3,
}
