import Link from "next/link"
import { CalendarDays, MapPin, Store } from "lucide-react"

import { Badge } from "@/components/ui/badge"
import { Card, CardContent } from "@/components/ui/card"
import type { PublicListingCard } from "@/features/public-listings/types"
import { formatDate, formatMoney } from "@/lib/format"

export function ListingCard({ listing }: { listing: PublicListingCard }) {
  const title = listing.title || listing.partName || "Adsız elan"
  const href = `/listings/${listing.slug || listing.id}`
  const sellerName = listing.sellerName || listing.seller?.sellerName

  return (
    <Card className="group overflow-hidden border-slate-200 bg-white shadow-sm transition hover:-translate-y-0.5 hover:shadow-md">
      <PublicCardImage src={listing.mainImageUrl} label={title} />
      <CardContent className="space-y-4 p-4">
        <div className="flex flex-wrap gap-2">
          {listing.isVip ? <Badge className="bg-amber-100 text-amber-800">VIP</Badge> : null}
          {listing.isFeatured ? (
            <Badge className="bg-blue-100 text-blue-800">Seçilmiş</Badge>
          ) : null}
        </div>
        <div>
          <h3 className="line-clamp-2 min-h-12 text-base font-semibold text-slate-950">
            {title}
          </h3>
          <p className="mt-2 text-lg font-semibold text-blue-700">
            {formatMoney(listing.price, listing.currencyCode)}
          </p>
        </div>
        <div className="grid gap-2 text-sm text-slate-500">
          <span className="flex items-center gap-2">
            <MapPin className="size-4" />
            {listing.cityName || "-"}
          </span>
          <span className="flex items-center gap-2">
            <Store className="size-4" />
            {sellerName || "-"}
          </span>
          <span className="flex items-center gap-2">
            <CalendarDays className="size-4" />
            {formatDate(listing.createdAt)}
          </span>
        </div>
        <Link
          href={href}
          className="inline-flex h-10 w-full items-center justify-center rounded-lg border border-slate-200 text-sm font-semibold text-slate-800 hover:border-blue-200 hover:bg-blue-50 hover:text-blue-700"
        >
          Ətraflı bax
        </Link>
      </CardContent>
    </Card>
  )
}

function PublicCardImage({ src, label }: { src?: string | null; label: string }) {
  const imageUrl = resolveImageUrl(src)

  if (!imageUrl) {
    return (
      <div className="flex h-40 items-center justify-center bg-slate-100 text-sm text-slate-400">
        Şəkil yoxdur
      </div>
    )
  }

  return (
    <div
      role="img"
      aria-label={label}
      className="h-40 bg-slate-100 bg-cover bg-center transition group-hover:scale-[1.02]"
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
