"use client"

import Link from "next/link"
import {
  CarFront,
  HandCoins,
  ImageIcon,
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

type RequestCardProps = {
  request: PublicPartRequestCard
  offerHref: string
}

export function RequestCard({ request, offerHref }: RequestCardProps) {
  const language = useCurrentLanguage()
  const title =
    request.title || request.partName || request.description || `Sorğu #${request.id}`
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
    <article className="grid min-w-0 gap-4 rounded-lg border border-blue-100 bg-white p-4 shadow-sm transition hover:border-blue-200 hover:shadow-md sm:grid-cols-[156px_1fr] xl:grid-cols-[176px_1fr_auto]">
      <Link
        href={`/requests/${request.id}`}
        className="aspect-[4/3] overflow-hidden rounded-lg border border-amber-100 bg-amber-50"
        aria-label={title}
      >
        {imageUrl ? (
          <span
            className="block h-full w-full bg-cover bg-center"
            style={{ backgroundImage: `url("${imageUrl}")` }}
          />
        ) : (
          <span className="flex h-full items-center justify-center text-slate-400">
            <PackageSearch className="size-9" />
          </span>
        )}
      </Link>

      <div className="min-w-0 space-y-3">
        <div className="flex flex-wrap items-center gap-2">
          <StatusBadge value={request.status} />
          <Badge variant="outline" className="bg-slate-50 text-slate-600">
            {request.isGuestRequest ? "Qonaq sorğusu" : "İstifadəçi sorğusu"}
          </Badge>
        </div>
        <div>
          <Link
            href={`/requests/${request.id}`}
            className="line-clamp-2 text-lg font-semibold text-slate-950 hover:text-blue-700"
          >
            {title}
          </Link>
          <p className="mt-2 line-clamp-2 text-sm leading-6 text-slate-600">
            {truncateText(request.description, 170)}
          </p>
        </div>
        <div className="grid gap-2 text-sm sm:grid-cols-2 lg:grid-cols-3">
          <Info icon={CarFront} label="Avtomobil" value={vehicle || "-"} />
          <Info icon={PackageSearch} label="Kateqoriya" value={category || "-"} />
          <Info icon={MapPin} label="Şəhər" value={request.cityName || "-"} />
          <Info
            icon={HandCoins}
            label="Büdcə"
            value={formatMoney(budget, request.currencyCode)}
          />
          <Info icon={MessageSquareQuote} label="Təklif" value={String(offersCount)} />
          <Info
            icon={ImageIcon}
            label="Tarix"
            value={formatDate(request.createdAt)}
          />
        </div>
        <div className="flex flex-wrap gap-2">
          {request.oemCode ? (
            <Badge variant="outline" className="max-w-full truncate">
              OEM: {request.oemCode}
            </Badge>
          ) : null}
          {request.alternativeCode ? (
            <Badge variant="outline" className="max-w-full truncate">
              Alt: {request.alternativeCode}
            </Badge>
          ) : null}
        </div>
      </div>

      <div className="flex gap-2 sm:col-span-2 xl:col-span-1 xl:w-40 xl:flex-col xl:self-center">
        <Button
          asChild
          variant="outline"
          className="min-w-0 flex-1 border-blue-100 bg-white text-blue-700 hover:bg-blue-50 xl:w-full"
        >
          <Link href={`/requests/${request.id}`}>{t("common.viewDetails", language)}</Link>
        </Button>
        <Button
          asChild
          className="min-w-0 flex-1 bg-blue-700 text-white hover:bg-blue-800 xl:w-full"
        >
          <Link href={offerHref}>{t("common.sendOffer", language)}</Link>
        </Button>
      </div>
    </article>
  )
}

function Info({
  icon: Icon,
  label,
  value,
}: {
  icon: typeof CarFront
  label: string
  value: string
}) {
  return (
    <div className="flex min-w-0 items-start gap-2 rounded-md bg-slate-50 px-3 py-2 ring-1 ring-slate-100">
      <Icon className="mt-0.5 size-4 shrink-0 text-blue-700" />
      <div className="min-w-0">
        <p className="text-xs text-slate-500">{label}</p>
        <p className="mt-0.5 truncate font-semibold text-slate-900">{value}</p>
      </div>
    </div>
  )
}

export function StatusBadge({ value }: { value?: string | null }) {
  const normalized = (value ?? "").trim().toLowerCase()
  const badge =
    normalized === "open"
      ? { label: "Açıq", className: "bg-emerald-100 text-emerald-800" }
      : normalized === "offerreceived"
        ? { label: "Təklif var", className: "bg-blue-100 text-blue-800" }
        : { label: value || "Status yoxdur", className: "bg-slate-100 text-slate-700" }

  return <Badge className={badge.className}>{badge.label}</Badge>
}

function resolveImageUrl(value?: string | null) {
  if (!value) {
    return null
  }

  if (value.startsWith("http://") || value.startsWith("https://")) {
    return value
  }

  const baseUrl =
    process.env.NEXT_PUBLIC_API_BASE_URL?.replace(/\/$/, "") ??
    "http://localhost:5000"

  return `${baseUrl}${value.startsWith("/") ? value : `/${value}`}`
}
