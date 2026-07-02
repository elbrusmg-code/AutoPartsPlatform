import Link from "next/link"
import { CalendarDays, MapPin, Settings, ShieldCheck, Store } from "lucide-react"

import { FavoriteButton } from "@/components/public/favorite-button"
import { Badge } from "@/components/ui/badge"
import { Card, CardContent } from "@/components/ui/card"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import type { PublicListingCard } from "@/features/public-listings/types"
import { formatDate, formatMoney } from "@/lib/format"
import { publicText } from "@/lib/public-texts"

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
  const title = listing.title || listing.partName || publicText.listings.noName
  const href = `/listings/${listing.slug || listing.id}`
  const sellerName = listing.sellerName || listing.seller?.sellerName
  const fitment = formatFitment(listing)
  const primaryPartNumber =
    listing.oemNumbers?.[0] ||
    listing.oemCode ||
    listing.alternativePartNumbers?.[0] ||
    listing.alternativeCode

  return (
    <Card className="group h-full overflow-hidden rounded-lg border-slate-200 bg-white py-0 shadow-sm transition hover:-translate-y-0.5 hover:border-blue-200 hover:shadow-lg">
      <div className="relative overflow-hidden">
        <PublicCardImage src={listing.mainImageUrl} label={title} />
        <div className="absolute top-2 right-2">
          <FavoriteButton
            listingId={listing.id}
            initialIsFavorite={initialIsFavorite}
            compact
            onFavoriteChange={onFavoriteChange}
          />
        </div>
        <div className="absolute bottom-2 left-2 flex flex-wrap gap-1.5">
          {listing.isVip ? (
            <Badge className="bg-amber-400 text-slate-950 shadow-sm">VIP</Badge>
          ) : null}
          {listing.isFeatured ? (
            <Badge className="bg-blue-600 text-white shadow-sm">
              {publicText.listings.selected}
            </Badge>
          ) : null}
        </div>
      </div>
      <CardContent className="flex flex-1 flex-col space-y-3 p-4">
        <div>
          <h3 className="line-clamp-2 min-h-11 text-base font-bold leading-snug text-slate-950">
            {title}
          </h3>
          <p className="mt-2 text-xl font-bold text-blue-800">
            {formatMoney(listing.price, listing.currencyCode)}
          </p>
        </div>
        <div className="grid flex-1 gap-1.5 text-sm text-slate-500">
          {primaryPartNumber ? (
            <span className="inline-flex w-fit items-center rounded-md border border-blue-100 bg-blue-50 px-2 py-1 text-xs font-bold text-blue-700">
              OEM {primaryPartNumber}
            </span>
          ) : null}
          {fitment ? (
            <span className="flex items-center gap-2">
              <Settings className="size-4 text-slate-400" />
              <span className="truncate">{fitment}</span>
            </span>
          ) : null}
          <span className="flex items-center gap-2">
            <MapPin className="size-4 text-slate-400" />
            {listing.cityName || "-"}
          </span>
          <span className="flex items-center gap-2">
            <Store className="size-4 text-slate-400" />
            <span className="truncate">{sellerName || "-"}</span>
            {listing.seller?.isVerified ? (
              <ShieldCheck className="size-3.5 shrink-0 text-emerald-600" />
            ) : null}
          </span>
          <span className="flex items-center gap-2">
            <CalendarDays className="size-4 text-slate-400" />
            {formatDate(listing.createdAt)}
          </span>
        </div>
        <Link
          href={href}
          className="inline-flex h-10 w-full items-center justify-center rounded-lg border border-blue-100 bg-blue-50 text-sm font-bold text-blue-700 hover:border-blue-200 hover:bg-blue-100"
        >
          {t("common.viewDetails", language)}
        </Link>
      </CardContent>
    </Card>
  )
}

function PublicCardImage({ src, label }: { src?: string | null; label: string }) {
  const imageUrl = resolveImageUrl(src)

  if (!imageUrl) {
    return (
      <div className="flex h-44 items-center justify-center bg-slate-100 text-sm font-medium text-slate-400">
        {publicText.listings.noImage}
      </div>
    )
  }

  return (
    <div
      role="img"
      aria-label={label}
      className="h-44 bg-slate-100 bg-cover bg-center transition duration-300 group-hover:scale-[1.03]"
      style={{ backgroundImage: `url("${imageUrl}")` }}
    />
  )
}

function resolveImageUrl(value?: string | null) {
  if (!value?.trim()) {
    return null
  }

  if (/^https?:\/\//i.test(value)) {
    return value
  }

  const baseUrl = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5000"
  return `${baseUrl.replace(/\/$/, "")}/${value.replace(/^\//, "")}`
}

function formatFitment(listing: PublicListingCard) {
  return [
    listing.brandName,
    listing.carModelName,
    listing.carGenerationName,
    listing.bodyCode,
    listing.engineCode,
    formatYearRange(listing.yearFrom, listing.yearTo),
  ]
    .filter(Boolean)
    .join(" · ")
}

function formatYearRange(yearFrom?: number | null, yearTo?: number | null) {
  if (yearFrom && yearTo) {
    return `${yearFrom}-${yearTo}`
  }

  return yearFrom || yearTo ? String(yearFrom ?? yearTo) : null
}
