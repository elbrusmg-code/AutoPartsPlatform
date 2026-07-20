"use client"

import { usePathname } from "next/navigation"

import { MobileAppNav } from "@/components/mobile/mobile-app-nav"
import { PublicFooter } from "@/components/public/public-footer"
import { PublicHeader } from "@/components/public/public-header"
import { cn } from "@/lib/utils"
import { usePublicPlatformSettings } from "@/features/platform-settings/hooks"

const authPaths = new Set(["/login", "/register"])

export function PublicShell({ children }: { children: React.ReactNode }) {
  const pathname = usePathname()
  const isAuthPage = authPaths.has(pathname)
  const { data: settings } = usePublicPlatformSettings()

  return (
    <div
      className={cn(
        "flex min-h-screen flex-col overflow-x-hidden bg-[#f5f7fb] text-slate-950",
        !isAuthPage && "pb-24 md:pb-0"
      )}
    >
      <PublicHeader settings={settings} />
      {settings?.banner.enabled && (settings.banner.title || settings.banner.message) ? (
        <div className={cn("border-b px-4 py-3 text-sm", settings.banner.severity === "danger" ? "border-red-200 bg-red-50 text-red-900" : settings.banner.severity === "warning" ? "border-amber-200 bg-amber-50 text-amber-900" : "border-blue-200 bg-blue-50 text-blue-900")}>
          <div className="mx-auto flex max-w-7xl flex-wrap items-center gap-x-3 gap-y-1"><strong>{settings.banner.title}</strong><span>{settings.banner.message}</span>{settings.banner.linkUrl && settings.banner.linkLabel ? <a className="font-semibold underline" href={settings.banner.linkUrl}>{settings.banner.linkLabel}</a> : null}</div>
        </div>
      ) : null}
      <div className="flex min-h-0 flex-1 flex-col">{children}</div>
      {isAuthPage ? null : <PublicFooter settings={settings} />}
      {isAuthPage ? null : <MobileAppNav  mode="public" />}
    </div>
  )
}
