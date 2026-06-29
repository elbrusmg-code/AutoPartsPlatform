import { PublicFooter } from "@/components/public/public-footer"
import { PublicHeader } from "@/components/public/public-header"

export function PublicShell({ children }: { children: React.ReactNode }) {
  return (
    <div className="min-h-screen bg-slate-50 text-slate-950">
      <PublicHeader />
      <main>{children}</main>
      <PublicFooter />
    </div>
  )
}
