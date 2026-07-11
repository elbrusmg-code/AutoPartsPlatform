"use client"

import { useState } from "react"
import Link from "next/link"
import { ImageIcon, MapPin, ShieldCheck, Store } from "lucide-react"

import { FavoriteButton } from "@/components/public/favorite-button"
import { Badge } from "@/components/ui/badge"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import type { UiLanguage } from "@/features/language/types"
import type { PublicListingCard } from "@/features/public-listings/types"
import { formatMoney, formatShortDate } from "@/lib/format"
import { getApiBaseUrl } from "@/lib/runtime-config"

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

  return (
    <div className="group relative flex h-full flex-col overflow-hidden rounded-lg border border-slate-200 bg-white shadow-sm transition hover:-translate-y-0.5 hover:border-blue-200 hover:shadow-md">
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
          <div className="absolute bottom-1.5 left-1.5">
            <Badge
              className={`${getSellerBadgeClass(listing.sellerType)} px-1.5 py-0 text-[10px] font-semibold`}
            >
              {formatSellerType(listing.sellerType, language)}
            </Badge>
          </div>
        </div>

        <div className="flex flex-1 flex-col gap-1 p-2.5 sm:p-3">
          <p className="text-base font-bold leading-tight text-blue-800 sm:text-lg">
            {formatMoney(listing.price, listing.currencyCode)}
          </p>
          <h3 className="line-clamp-2 min-h-9 break-words text-sm font-semibold leading-snug text-slate-900">
            {title}
          </h3>
          {fitment ? (
            <p className="line-clamp-1 break-all text-xs text-slate-500">{fitment}</p>
          ) : null}
          <div className="mt-auto space-y-1 pt-1.5">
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
              <span aria-hidden>·</span>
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
      <div className="flex aspect-[4/3] w-full flex-col items-center justify-center gap-1.5 bg-slate-100 text-xs font-medium text-slate-400">
        <span className="flex size-9 items-center justify-center rounded-full bg-white text-slate-400 shadow-sm ring-1 ring-slate-200">
          <ImageIcon className="size-4" />
        </span>
        <span>{noImageLabel}</span>
      </div>
    )
  }

  return (
    <div className="aspect-[4/3] w-full overflow-hidden bg-slate-100">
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
    if (normalized === "vip") badges.add("VIP")
    else if (normalized === "featured") badges.add("Featured")
    else if (normalized === "searchboost" || normalized === "bump") badges.add("SearchBoost")
  })

  return Array.from(badges).slice(0, 3)
}

function formatPromotionBadge(value: string, language: UiLanguage) {
  if (value === "VIP") return t("promotions.vip", language)
  if (value === "SearchBoost") return t("promotions.searchBoost", language)
  return t("promotions.featured", language)
}

function getPromotionBadgeClass(value: string) {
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
    listing.bodyCode,
    formatYearRange(listing.yearFrom, listing.yearTo),
  ].filter(Boolean)

  return values.slice(0, 4).join(" · ")
}

function formatYearRange(yearFrom?: number | null, yearTo?: number | null) {
  if (yearFrom && yearTo) {
    return `${yearFrom}-${yearTo}`
  }

  return yearFrom || yearTo ? String(yearFrom ?? yearTo) : null
}
