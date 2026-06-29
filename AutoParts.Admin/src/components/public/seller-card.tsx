import Link from "next/link"
import { MapPin, PackageSearch, ShieldCheck, Store } from "lucide-react"

import { Card, CardContent } from "@/components/ui/card"
import type { PublicSellerCard } from "@/features/public-sellers/types"

export function SellerCard({ seller }: { seller: PublicSellerCard }) {
  const name =
    seller.displayName || seller.storeName || seller.companyName || seller.name || "Adsız satıcı"

  return (
    <Card className="border-slate-200 bg-white shadow-sm transition hover:-translate-y-0.5 hover:shadow-md">
      <CardContent className="p-4">
        <div className="flex items-start gap-3">
          <SellerLogo src={seller.logoUrl} name={name} />
          <div className="min-w-0">
            <h3 className="truncate font-semibold text-slate-950">{name}</h3>
            <p className="mt-1 text-sm text-slate-500">
              {seller.profileType || seller.sellerTypeName || "Satıcı"}
            </p>
          </div>
        </div>
        <div className="mt-5 grid gap-2 text-sm text-slate-500">
          <span className="flex items-center gap-2">
            <MapPin className="size-4" />
            {seller.cityName || "-"}
          </span>
          <span className="flex items-center gap-2">
            <PackageSearch className="size-4" />
            {typeof seller.listingsCount === "number"
              ? `${seller.listingsCount} elan`
              : "Elan sayı sonra əlavə olunacaq"}
          </span>
          {seller.isVerified ? (
            <span className="flex items-center gap-2 text-emerald-700">
              <ShieldCheck className="size-4" />
              Yoxlanılıb
            </span>
          ) : null}
        </div>
        <Link
          href={`/sellers/${seller.slug || seller.id}`}
          className="mt-5 inline-flex h-10 w-full items-center justify-center rounded-lg border border-slate-200 text-sm font-semibold text-slate-800 hover:border-blue-200 hover:bg-blue-50 hover:text-blue-700"
        >
          Satıcıya bax
        </Link>
      </CardContent>
    </Card>
  )
}

function SellerLogo({ src, name }: { src?: string | null; name: string }) {
  const imageUrl = resolveImageUrl(src)

  if (!imageUrl) {
    return (
      <span className="flex size-12 shrink-0 items-center justify-center rounded-xl bg-blue-50 text-blue-700">
        <Store className="size-6" />
      </span>
    )
  }

  return (
    <span
      role="img"
      aria-label={name}
      className="size-12 shrink-0 rounded-xl border border-slate-200 bg-slate-100 bg-cover bg-center"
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
