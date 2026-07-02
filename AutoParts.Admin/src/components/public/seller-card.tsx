import Link from "next/link"
import { Clock3, MapPin, PackageSearch, ShieldCheck, Store } from "lucide-react"

import { Card, CardContent } from "@/components/ui/card"
import type { PublicSellerCard } from "@/features/public-sellers/types"
import { publicText } from "@/lib/public-texts"

export function SellerCard({ seller }: { seller: PublicSellerCard }) {
  const name =
    seller.displayName ||
    seller.storeName ||
    seller.companyName ||
    seller.name ||
    publicText.sellers.noName

  return (
    <Card className="h-full rounded-lg border-slate-200 bg-white py-0 shadow-sm transition hover:-translate-y-0.5 hover:border-blue-200 hover:shadow-lg">
      <CardContent className="p-4">
        <div className="flex items-start gap-3">
          <SellerLogo src={seller.logoUrl} name={name} />
          <div className="min-w-0">
            <div className="flex items-center gap-2">
              <h3 className="truncate font-bold text-slate-950">{name}</h3>
              {seller.isVerified ? (
                <ShieldCheck className="size-4 shrink-0 text-emerald-600" />
              ) : null}
            </div>
            <p className="mt-1 text-sm font-medium text-slate-500">
              {seller.profileType || seller.sellerTypeName || publicText.sellers.seller}
            </p>
          </div>
        </div>
        <div className="mt-5 grid gap-2 text-sm text-slate-500">
          <span className="flex items-center gap-2">
            <MapPin className="size-4 text-slate-400" />
            {seller.cityName || "-"}
          </span>
          <span className="flex items-center gap-2">
            <PackageSearch className="size-4 text-slate-400" />
            {typeof seller.listingsCount === "number"
              ? `${seller.listingsCount} elan`
              : publicText.sellers.listingsComing}
          </span>
          {seller.isVerified ? (
            <span className="flex items-center gap-2 rounded-md bg-emerald-50 px-2 py-1 text-emerald-700">
              <ShieldCheck className="size-4" />
              {publicText.sellers.verified}
            </span>
          ) : null}
          {seller.workingHoursPreview ? (
            <span className="flex items-center gap-2">
              <Clock3 className="size-4 text-slate-400" />
              {seller.workingHoursPreview}
            </span>
          ) : null}
        </div>
        <Link
          href={`/sellers/${seller.slug || seller.id}`}
          className="mt-5 inline-flex h-10 w-full items-center justify-center rounded-lg border border-blue-100 bg-blue-50 text-sm font-bold text-blue-700 hover:border-blue-200 hover:bg-blue-100"
        >
          {publicText.sellers.viewSeller}
        </Link>
      </CardContent>
    </Card>
  )
}

function SellerLogo({ src, name }: { src?: string | null; name: string }) {
  const imageUrl = resolveImageUrl(src)

  if (!imageUrl) {
    return (
      <span className="flex size-12 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700 ring-1 ring-blue-100">
        <Store className="size-6" />
      </span>
    )
  }

  return (
    <span
      role="img"
      aria-label={name}
      className="size-12 shrink-0 rounded-lg border border-slate-200 bg-slate-100 bg-cover bg-center"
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
