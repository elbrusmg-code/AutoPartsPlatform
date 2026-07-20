"use client"

import Link from "next/link"
import {
  CarFront,
  CalendarDays,
  HandCoins,
  MapPin,
  MessageSquareQuote,
  PackageSearch,
} from "lucide-react"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import type { PublicPartRequestCard } from "@/features/public-requests/types"
import { formatDate, formatMoney, truncateText } from "@/lib/format"
import { getApiBaseUrl } from "@/lib/runtime-config"

type RequestCardProps = {
  request: PublicPartRequestCard
  offerHref: string
}

export function RequestCard({ request, offerHref }: RequestCardProps) {
  const language = useCurrentLanguage()
  const title =
    request.title || request.partName || request.description || `${t("requests.title", language)} #${request.id}`
  const vehicle = [
    request.brandName,
    request.carModelName,
    request.carGenerationName,
  ]
    .filter(Boolean)
    .join(" ")
  const category = [
    request.partCategoryName || request.categoryName,
    request.partSubCategoryName || request.subCategoryName,
  ]
    .filter(Boolean)
    .join(" / ")
  const imageUrl = resolveImageUrl(
    request.images?.[0]?.imageUrl || request.images?.[0]?.url
  )
  const offersCount = request.offersCount ?? request.offerCount ?? 0
  const budget = request.budgetMax ?? request.maxBudget

  return (
    <article className="flex min-w-0 flex-col overflow-hidden rounded-lg border border-slate-200 bg-white shadow-sm transition hover:border-blue-200 hover:shadow-md">
      <Link
        href={`/requests/${request.id}`}
        className="aspect-[16/10] overflow-hidden border-b border-amber-100 bg-amber-50"
        aria-label={title}
      >
        {imageUrl ? (
          <span
            className="block h-full w-full bg-cover bg-center"
            style={{ backgroundImage: `url("${imageUrl}")` }}
          />
        ) : (
          <span className="flex h-full flex-col items-center justify-center gap-1 text-[11px] font-medium text-slate-400">
            <PackageSearch className="size-6" />
            <span className="text-center">{t("common.noImage", language)}</span>
          </span>
        )}
      </Link>

      <div className="min-w-0 flex-1 space-y-2 p-3">
        <div className="flex min-w-0 flex-wrap items-center gap-1.5">
          <StatusBadge value={request.status} />
          <Badge variant="outline" className="bg-slate-50 px-1.5 py-0 text-[10px] text-slate-600">
            {request.isGuestRequest
              ? t("requests.guest", language)
              : t("requests.user", language)}
          </Badge>
        </div>
        <div>
          <Link
            href={`/requests/${request.id}`}
            className="line-clamp-2 break-words text-sm font-semibold leading-snug text-slate-950 hover:text-blue-700 sm:text-base"
          >
            {title}
          </Link>
          <p className="mt-1 line-clamp-2 min-h-10 text-xs leading-5 text-slate-500">
            {truncateText(request.description, 90)}
          </p>
        </div>
        <div className="flex min-w-0 flex-wrap gap-x-3 gap-y-1 text-xs text-slate-500">
          <Meta icon={CarFront} value={vehicle || category || "-"} />
          <Meta icon={MapPin} value={request.cityName || "-"} />
          {budget ? (
            <Meta icon={HandCoins} value={formatMoney(budget, request.currencyCode)} />
          ) : null}
          <Meta icon={MessageSquareQuote} value={`${offersCount} ${t("requests.offersCount", language)}`} />
          <Meta icon={CalendarDays} value={formatDate(request.createdAt)} />
        </div>
        <div className="flex min-w-0 flex-wrap gap-1.5">
          {request.oemCode ? (
            <Badge variant="outline" className="max-w-full bg-white px-1.5 py-0 font-mono text-[10px]">
              <span className="truncate">OEM {request.oemCode}</span>
            </Badge>
          ) : null}
          {request.alternativeCode ? (
            <Badge variant="outline" className="max-w-full bg-white px-1.5 py-0 font-mono text-[10px]">
              <span className="truncate">Kod {request.alternativeCode}</span>
            </Badge>
          ) : null}
        </div>
      </div>

      <div className="grid grid-cols-2 gap-2 border-t border-slate-100 p-3">
        <Button
          asChild
          variant="outline"
          size="sm"
          className="h-9 min-w-0 border-blue-100 bg-white px-2 text-xs text-blue-700 hover:bg-blue-50"
        >
          <Link href={`/requests/${request.id}`}>{t("common.viewDetails", language)}</Link>
        </Button>
        <Button
          asChild
          size="sm"
          className="h-9 min-w-0 bg-blue-700 px-2 text-xs text-white hover:bg-blue-800"
        >
          <Link href={offerHref}>{t("requests.sendOffer", language)}</Link>
        </Button>
      </div>
    </article>
  )
}

function Meta({
  icon: Icon,
  value,
}: {
  icon: typeof CarFront
  value: string
}) {
  return (
    <span className="inline-flex min-w-0 max-w-full items-center gap-1">
      <Icon className="size-3.5 shrink-0 text-blue-700" />
      <span className="truncate">{value}</span>
    </span>
  )
}

export function StatusBadge({ value }: { value?: string | null }) {
  const language = useCurrentLanguage()
  const normalized = (value ?? "").trim().toLowerCase()
  const badge =
    normalized === "open"
      ? { label: t("status.open", language), className: "bg-emerald-100 text-emerald-800" }
      : normalized === "offerreceived"
        ? { label: t("status.offerReceived", language), className: "bg-blue-100 text-blue-800" }
        : { label: value || t("status.none", language), className: "bg-slate-100 text-slate-700" }

  return <Badge className={`${badge.className} px-1.5 py-0 text-[10px]`}>{badge.label}</Badge>
}

function resolveImageUrl(value?: string | null) {
  if (!value) {
    return null
  }

  if (value.startsWith("http://") || value.startsWith("https://")) {
    return value
  }

  const baseUrl =
    getApiBaseUrl()

  return `${baseUrl}${value.startsWith("/") ? value : `/${value}`}`
}
