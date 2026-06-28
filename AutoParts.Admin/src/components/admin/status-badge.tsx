import { Badge } from "@/components/ui/badge"
import { cn } from "@/lib/utils"

const labelMap: Record<string, string> = {
  active: "Aktiv",
  inactive: "Deaktiv",
  banned: "Bloklanıb",
  blocked: "Bloklanıb",
  customer: "Customer",
  user: "Customer",
  seller: "Seller",
  admin: "Admin",
  superadmin: "SuperAdmin",
}

const classMap: Record<string, string> = {
  active: "bg-emerald-50 text-emerald-700 ring-emerald-200",
  inactive: "bg-slate-100 text-slate-600 ring-slate-200",
  banned: "bg-rose-50 text-rose-700 ring-rose-200",
  blocked: "bg-rose-50 text-rose-700 ring-rose-200",
  customer: "bg-slate-100 text-slate-700 ring-slate-200",
  user: "bg-slate-100 text-slate-700 ring-slate-200",
  seller: "bg-blue-50 text-blue-700 ring-blue-200",
  admin: "bg-indigo-50 text-indigo-700 ring-indigo-200",
  superadmin: "bg-amber-50 text-amber-800 ring-amber-200",
}

export function StatusBadge({
  value,
  fallback = "Naməlum",
}: {
  value?: string | boolean | null
  fallback?: string
}) {
  const normalized =
    typeof value === "boolean"
      ? value
        ? "active"
        : "inactive"
      : (value ?? "").toString().trim().toLowerCase()

  const label = labelMap[normalized] ?? value?.toString() ?? fallback
  const className = classMap[normalized] ?? "bg-slate-100 text-slate-700 ring-slate-200"

  return (
    <Badge
      className={cn(
        "rounded-md px-2 py-0.5 text-xs font-medium ring-1 hover:bg-current/0",
        className
      )}
    >
      {label}
    </Badge>
  )
}
