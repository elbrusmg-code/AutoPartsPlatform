"use client"

import { usePathname } from "next/navigation"

import { PublicFooter } from "@/components/public/public-footer"
import { PublicHeader } from "@/components/public/public-header"

const authPaths = new Set(["/login", "/register"])

export function PublicShell({ children }: { children: React.ReactNode }) {
  const pathname = usePathname()
  const isAuthPage = authPaths.has(pathname)

  return (
    <div className="min-h-screen bg-[#f5f7fb] text-slate-950">
      <PublicHeader />
      <main>{children}</main>
      {isAuthPage ? null : <PublicFooter />}
    </div>
  )
}
