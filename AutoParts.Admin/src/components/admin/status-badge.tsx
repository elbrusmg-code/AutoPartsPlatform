import { Badge } from "@/components/ui/badge"
import { cn } from "@/lib/utils"

const labelMap: Record<string, string> = {
  active: "Aktiv",
  inactive: "Deaktiv",
  pending: "Gözləyir",
  pendingapproval: "Gözləyir",
  pendingpayment: "Gözləyir",
  pendingreview: "Gözləyir",
  reviewing: "Baxılır",
  inreview: "Baxılır",
  review: "Baxılır",
  resolved: "Həll edildi",
  closed: "Bağlandı",
  paid: "Ödənilib",
  completed: "Tamamlanıb",
  failed: "Uğursuz",
  cancelled: "Ləğv edilib",
  canceled: "Ləğv edilib",
  refunded: "Geri qaytarılıb",
  approved: "Təsdiqlənib",
  rejected: "Rədd edilib",
  banned: "Bloklanıb",
  blocked: "Bloklanıb",
  suspended: "Dayandırılıb",
  customer: "Müştəri",
  user: "Müştəri",
  seller: "Satıcı",
  sellerprofile: "Satıcı",
  listing: "Elan",
  admin: "Admin",
  superadmin: "SuperAdmin",
  true: "Bəli",
  false: "Xeyr",
}

const classMap: Record<string, string> = {
  active: "bg-emerald-50 text-emerald-700 ring-emerald-200",
  inactive: "bg-slate-100 text-slate-600 ring-slate-200",
  pending: "bg-amber-50 text-amber-800 ring-amber-200",
  pendingapproval: "bg-amber-50 text-amber-800 ring-amber-200",
  pendingpayment: "bg-amber-50 text-amber-800 ring-amber-200",
  pendingreview: "bg-amber-50 text-amber-800 ring-amber-200",
  reviewing: "bg-blue-50 text-blue-700 ring-blue-200",
  inreview: "bg-blue-50 text-blue-700 ring-blue-200",
  review: "bg-blue-50 text-blue-700 ring-blue-200",
  resolved: "bg-emerald-50 text-emerald-700 ring-emerald-200",
  closed: "bg-slate-100 text-slate-700 ring-slate-200",
  paid: "bg-emerald-50 text-emerald-700 ring-emerald-200",
  completed: "bg-emerald-50 text-emerald-700 ring-emerald-200",
  failed: "bg-rose-50 text-rose-700 ring-rose-200",
  cancelled: "bg-slate-100 text-slate-700 ring-slate-200",
  canceled: "bg-slate-100 text-slate-700 ring-slate-200",
  refunded: "bg-violet-50 text-violet-700 ring-violet-200",
  approved: "bg-emerald-50 text-emerald-700 ring-emerald-200",
  rejected: "bg-rose-50 text-rose-700 ring-rose-200",
  banned: "bg-rose-50 text-rose-700 ring-rose-200",
  blocked: "bg-rose-50 text-rose-700 ring-rose-200",
  suspended: "bg-rose-50 text-rose-700 ring-rose-200",
  customer: "bg-slate-100 text-slate-700 ring-slate-200",
  user: "bg-slate-100 text-slate-700 ring-slate-200",
  seller: "bg-blue-50 text-blue-700 ring-blue-200",
  sellerprofile: "bg-blue-50 text-blue-700 ring-blue-200",
  listing: "bg-blue-50 text-blue-700 ring-blue-200",
  admin: "bg-indigo-50 text-indigo-700 ring-indigo-200",
  superadmin: "bg-amber-50 text-amber-800 ring-amber-200",
  true: "bg-emerald-50 text-emerald-700 ring-emerald-200",
  false: "bg-slate-100 text-slate-700 ring-slate-200",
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
      : (value ?? "").toString().trim().replace(/[\s_-]/g, "").toLowerCase()

  const label = labelMap[normalized] ?? value?.toString() ?? fallback
  const className =
    classMap[normalized] ?? "bg-slate-100 text-slate-700 ring-slate-200"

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
