"use client"

import { useState } from "react"
import Link from "next/link"
import { ImageIcon, MapPin, ShieldCheck, Store, Wrench } from "lucide-react"

import { FavoriteButton } from "@/components/public/favorite-button"
import { Badge } from "@/components/ui/badge"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import type { UiLanguage } from "@/features/language/types"
import type { PublicListingCard } from "@/features/public-listings/types"
import { formatMoney, formatShortDate } from "@/lib/format"
import { getApiBaseUrl } from "@/lib/runtime-config"
import { cn } from "@/lib/utils"

/**
 * Compact marketplace listing card. The whole card is clickable; the favorite
 * button sits outside the link so it never triggers navigation. Images lazy
 * load with a skeleton background and fall back to a premium no-photo state.
 */
export function ListingCard({
  listing,
  initialIsFavorite = false,
  onFavoriteChange,
}: {
  listing: PublicListingCard
  initialIsFavorite?: boolean
  onFavoriteChange?: (isFavorite: boolean) => void
}) {
  const language = useCurrentLanguage()
  const title = listing.title || listing.partName || t("listings.noName", language)
  const href = `/listings/${listing.slug || listing.id}`
  const sellerName =
    listing.sellerDisplayName ||
    listing.sellerName ||
    listing.seller?.sellerName
  const fitment = formatFitment(listing)
  const promotionBadges = getPromotionBadges(listing)
  const isPremium = promotionBadges.includes("Premium")
  const isVip = !isPremium && promotionBadges.includes("VIP")
  const primaryCode = getPrimaryPartCode(listing)

  return (
    <div className={cn(
      "group relative flex h-full flex-col overflow-hidden rounded-md border bg-white shadow-sm transition hover:shadow-md",
      isPremium && "border-violet-400 bg-violet-50/30 ring-1 ring-violet-200 shadow-violet-100",
      isVip && "border-amber-300 bg-amber-50/20 hover:border-amber-400",
      !isPremium && !isVip && "border-slate-200 hover:border-blue-300"
    )}>
      {isPremium ? <div aria-hidden className="absolute inset-x-0 top-0 z-10 h-0.5 bg-violet-600" /> : null}
      {isVip ? <div aria-hidden className="absolute inset-x-0 top-0 z-10 h-px bg-amber-400" /> : null}
      <Link href={href} className="flex h-full flex-col" prefetch={false}>
        <div className="relative">
          <ListingImage
            src={listing.mainImageUrl}
            alt={title}
            noImageLabel={t("listings.noImage", language)}
          />
          {promotionBadges.length > 0 ? (
            <div className="absolute top-1.5 left-1.5 flex flex-wrap gap-1">
              {promotionBadges.map((badge) => (
                <Badge
                  key={badge}
                  className={`${getPromotionBadgeClass(badge)} px-1.5 py-0 text-[10px] font-bold`}
                >
                  {formatPromotionBadge(badge, language)}
                </Badge>
              ))}
            </div>
          ) : null}
          <div className="absolute bottom-1.5 left-1.5 max-w-[calc(100%-3rem)]">
            <Badge
              className={`${getSellerBadgeClass(listing.sellerType)} max-w-full px-1.5 py-0 text-[10px] font-semibold`}
            >
              <span className="truncate">{formatSellerType(listing.sellerType, language)}</span>
            </Badge>
          </div>
        </div>

        <div className="flex flex-1 flex-col gap-1 p-1.5 sm:p-2">
          <p className="text-sm font-bold leading-tight text-blue-800 sm:text-[15px]">
            {formatMoney(listing.price, listing.currencyCode)}
          </p>
          <h3 className="line-clamp-2 min-h-8 break-words text-[13px] font-semibold leading-4 text-slate-900 sm:text-sm sm:leading-[18px]">
            {title}
          </h3>
          {fitment ? (
            <p className="flex min-w-0 items-center gap-1 text-xs text-slate-500">
              <Wrench className="size-3 shrink-0 text-slate-400" />
              <span className="truncate">{fitment}</span>
            </p>
          ) : null}
          {primaryCode ? (
            <span
              className="inline-flex max-w-full self-start rounded border border-slate-200 bg-slate-50 px-1.5 py-0.5 font-mono text-[10px] font-semibold text-slate-600"
              title={`${primaryCode.label} ${primaryCode.value}`}
            >
              <span className="shrink-0">{primaryCode.label}</span>
              <span className="ml-1 max-w-24 truncate sm:max-w-28">{primaryCode.value}</span>
            </span>
          ) : null}
          <div className="mt-auto space-y-0.5 pt-0.5">
            <p className="flex min-w-0 items-center gap-1 text-xs text-slate-500">
              <Store className="size-3 shrink-0 text-slate-400" />
              <span className="truncate">{sellerName || "-"}</span>
              {listing.seller?.isVerified ? (
                <ShieldCheck className="size-3 shrink-0 text-emerald-600" />
              ) : null}
            </p>
            <p className="flex min-w-0 items-center gap-1 text-xs text-slate-400">
              <MapPin className="size-3 shrink-0" />
              <span className="truncate">{listing.cityName || "-"}</span>
              <span aria-hidden>{"·"}</span>
              <span className="shrink-0">{formatShortDate(listing.createdAt)}</span>
            </p>
          </div>
        </div>
      </Link>

      <div className="absolute top-1.5 right-1.5">
        <FavoriteButton
          listingId={listing.id}
          initialIsFavorite={initialIsFavorite}
          compact
          onFavoriteChange={onFavoriteChange}
        />
      </div>
    </div>
  )
}

function ListingImage({
  src,
  alt,
  noImageLabel,
}: {
  src?: string | null
  alt: string
  noImageLabel: string
}) {
  const [failed, setFailed] = useState(false)
  const imageUrl = resolveImageUrl(src)

  if (!imageUrl || failed) {
    return (
      <div className="flex aspect-[16/10] w-full flex-col items-center justify-center gap-1 bg-slate-100 text-xs font-medium text-slate-400">
        <span className="flex size-9 items-center justify-center rounded-full bg-white text-slate-400 shadow-sm ring-1 ring-slate-200">
          <ImageIcon className="size-4" />
        </span>
        <span>{noImageLabel}</span>
      </div>
    )
  }

  return (
    <div className="aspect-[16/10] w-full overflow-hidden bg-slate-100">
      {/* eslint-disable-next-line @next/next/no-img-element -- uploaded marketplace images come from the API host; native lazy img keeps layout stable without a remote-image allowlist */}
      <img
        src={imageUrl}
        alt={alt}
        loading="lazy"
        decoding="async"
        className="h-full w-full object-cover transition duration-300 group-hover:scale-[1.03]"
        onError={() => setFailed(true)}
      />
    </div>
  )
}

function getPromotionBadges(listing: PublicListingCard) {
  const badges = new Set<string>()
  ;(listing.activePromotionTypes ?? []).forEach((type) => {
    const normalized = type.trim().toLowerCase()
    if (normalized === "premium") badges.add("Premium")
    else if (normalized === "vip") badges.add("VIP")
    else if (normalized === "featured") badges.add("Featured")
    else if (normalized === "searchboost" || normalized === "bump") badges.add("SearchBoost")
  })

  const priority = ["Premium", "VIP", "Featured", "SearchBoost"]
  return priority.filter((badge) => badges.has(badge)).filter((badge) => badge !== "VIP" || !badges.has("Premium")).slice(0, 2)
}

function formatPromotionBadge(value: string, language: UiLanguage) {
  if (value === "Premium") return "Premium"
  if (value === "VIP") return t("promotions.vip", language)
  if (value === "SearchBoost") return t("promotions.searchBoost", language)
  return t("promotions.featured", language)
}

function getPromotionBadgeClass(value: string) {
  if (value === "Premium") return "bg-violet-700 text-white shadow-sm"
  if (value === "VIP") {
    return "bg-amber-400 text-slate-950 shadow-sm"
  }

  if (value === "SearchBoost") {
    return "bg-emerald-600 text-white shadow-sm"
  }

  return "bg-blue-600 text-white shadow-sm"
}

function formatSellerType(value: PublicListingCard["sellerType"], language: UiLanguage) {
  const normalized = (value ?? "").trim().toLowerCase()
  if (normalized === "store") return t("contact.store", language)
  if (normalized === "guest") return t("seller.guestListing", language)
  return t("seller.individualSeller", language)
}

function getSellerBadgeClass(value: PublicListingCard["sellerType"]) {
  const normalized = (value ?? "").trim().toLowerCase()
  if (normalized === "store") {
    return "bg-emerald-600/95 text-white shadow-sm"
  }

  if (normalized === "guest") {
    return "bg-slate-700/95 text-white shadow-sm"
  }

  return "bg-sky-600/95 text-white shadow-sm"
}

function resolveImageUrl(value?: string | null) {
  if (!value?.trim()) {
    return null
  }

  if (/^https?:\/\//i.test(value)) {
    return value
  }

  const baseUrl = getApiBaseUrl()
  return `${baseUrl.replace(/\/$/, "")}/${value.replace(/^\//, "")}`
}

function formatFitment(listing: PublicListingCard) {
  const values = [
    listing.brandName,
    listing.carModelName,
    listing.carGenerationName,
    listing.engineCode,
    listing.bodyCode,
    formatYearRange(listing.yearFrom, listing.yearTo),
  ].filter(Boolean)

  return values.slice(0, 5).join(" · ")
}

function formatYearRange(yearFrom?: number | null, yearTo?: number | null) {
  if (yearFrom && yearTo) {
    return `${yearFrom}-${yearTo}`
  }

  return yearFrom || yearTo ? String(yearFrom ?? yearTo) : null
}

function getPrimaryPartCode(listing: PublicListingCard) {
  const oem =
    listing.oemNumbers?.find(Boolean) ||
    splitCodes(listing.oemCode).find(Boolean)

  if (oem) {
    return { label: "OEM", value: oem }
  }

  const alternative =
    listing.alternativePartNumbers?.find(Boolean) ||
    splitCodes(listing.alternativeCode).find(Boolean)

  if (alternative) {
    return { label: "Kod", value: alternative }
  }

  return null
}

function splitCodes(value?: string | null) {
  return (value ?? "")
    .split(/[,\n;]+/)
    .map((item) => item.trim())
    .filter(Boolean)
}
