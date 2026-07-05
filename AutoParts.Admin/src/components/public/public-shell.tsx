"use client"

import { usePathname } from "next/navigation"

import { MobileAppNav } from "@/components/mobile/mobile-app-nav"
import { PublicFooter } from "@/components/public/public-footer"
import { PublicHeader } from "@/components/public/public-header"
import { cn } from "@/lib/utils"

const authPaths = new Set(["/login", "/register"])

export function PublicShell({ children }: { children: React.ReactNode }) {
  const pathname = usePathname()
  const isAuthPage = authPaths.has(pathname)

  return (
    <div
      className={cn(
        "min-h-screen bg-[#f5f7fb] text-slate-950",
        !isAuthPage && "pb-24 md:pb-0"
      )}
    >
      <PublicHeader key={pathname} />
      <main>{children}</main>
      {isAuthPage ? null : <PublicFooter />}
      {isAuthPage ? null : <MobileAppNav key={pathname} mode="public" />}
    </div>
  )
}
