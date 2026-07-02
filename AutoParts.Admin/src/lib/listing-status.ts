import { cn } from "@/lib/utils"

export function normalizeListingStatus(status?: string | null) {
  return (status ?? "").trim().replace(/[\s_-]/g, "").toLowerCase()
}

export function getListingStatusLabel(status?: string | null) {
  switch (normalizeListingStatus(status)) {
    case "approved":
    case "active":
      return "Yayındadır"
    case "pending":
    case "pendingapproval":
      return "Yoxlamadadır"
    case "rejected":
      return "Rədd edilib"
    case "draft":
      return "Qaralama"
    case "expired":
      return "Vaxtı bitib"
    case "blocked":
      return "Bloklanıb"
    case "archived":
      return "Arxivdə"
    case "deleted":
      return "Silinib"
    default:
      return status || "Naməlum"
  }
}

export function getListingStatusDescription(status?: string | null) {
  switch (normalizeListingStatus(status)) {
    case "approved":
    case "active":
      return "Elan istifadəçilərə görünür."
    case "pending":
    case "pendingapproval":
      return "Elan admin tərəfindən təsdiq olunandan sonra saytda görünəcək."
    case "rejected":
      return "Səbəbi yoxlayın, düzəliş edib yenidən göndərin."
    case "draft":
      return "Elan hələ yayıma göndərilməyib."
    case "expired":
      return "Elanın yayım müddəti bitib. Düzəliş edib yenidən göndərə bilərsiniz."
    case "blocked":
      return "Elan platforma qaydalarına görə bloklanıb."
    case "deleted":
      return "Elan silinib."
    default:
      return "Elan statusu izlənilir."
  }
}

export function getListingStatusBadgeClass(status?: string | null) {
  switch (normalizeListingStatus(status)) {
    case "approved":
    case "active":
      return "bg-emerald-100 text-emerald-800"
    case "pending":
    case "pendingapproval":
      return "bg-amber-100 text-amber-800"
    case "rejected":
    case "blocked":
      return "bg-rose-100 text-rose-800"
    case "draft":
    case "archived":
    case "deleted":
      return "bg-slate-100 text-slate-700"
    case "expired":
      return "bg-orange-100 text-orange-800"
    default:
      return "bg-slate-100 text-slate-700"
  }
}

export function getListingStatusBannerClass(status?: string | null) {
  switch (normalizeListingStatus(status)) {
    case "approved":
    case "active":
      return "border-emerald-200 bg-emerald-50 text-emerald-900"
    case "rejected":
    case "blocked":
      return "border-rose-200 bg-rose-50 text-rose-900"
    case "pending":
    case "pendingapproval":
      return "border-amber-200 bg-amber-50 text-amber-950"
    default:
      return "border-slate-200 bg-white text-slate-800"
  }
}

export function canEditListing(status?: string | null) {
  return !["blocked", "deleted", "archived"].includes(normalizeListingStatus(status))
}

export function canViewPublicListing(status?: string | null) {
  const normalized = normalizeListingStatus(status)
  return normalized === "approved" || normalized === "active"
}

export function canResubmitListing(status?: string | null) {
  return ["draft", "rejected", "expired"].includes(normalizeListingStatus(status))
}

export function listingStatusBadgeClass(status?: string | null, className?: string) {
  return cn(getListingStatusBadgeClass(status), className)
}
