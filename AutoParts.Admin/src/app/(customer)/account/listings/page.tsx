"use client"

import Image from "next/image"
import Link from "next/link"
import { Eye, Pencil, PlusCircle, Rocket, Search, Tags } from "lucide-react"
import { useMemo, useState } from "react"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Input } from "@/components/ui/input"
import { Skeleton } from "@/components/ui/skeleton"
import { useMySellerListings } from "@/features/seller-dashboard/hooks"
import type { SellerListingItem } from "@/features/seller-dashboard/types"
import { formatDate, formatMoney } from "@/lib/format"
import {
  canEditListing,
  canViewPublicListing,
  getListingStatusDescription,
} from "@/lib/listing-status"

export default function AccountListingsPage() {
  const [query, setQuery] = useState("")
  const listingsQuery = useMySellerListings({ take: 100 }, true)
  const listings = useMemo(
    () => listingsQuery.data?.items ?? [],
    [listingsQuery.data?.items]
  )
  const filteredListings = useMemo(
    () => filterListings(listings, query),
    [listings, query]
  )

  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
          <div className="min-w-0">
            <p className="text-xs font-bold uppercase text-blue-700">
              Hesab elanları
            </p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950 sm:text-3xl">
              Elanlarım
            </h1>
            <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-600">
              Şəxsi elanlarınızı buradan izləyin. Mağaza müraciəti normal elan
              yerləşdirmək üçün tələb olunmur.
            </p>
          </div>
          <Button asChild className="h-11 bg-red-600 text-white hover:bg-red-700">
            <Link href="/account/listings/create">
              <PlusCircle className="size-4" />
              Yeni elan yerləşdir
            </Link>
          </Button>
        </div>
      </section>

      <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
        <CardContent className="space-y-4 p-4 sm:p-5">
          <div className="relative">
            <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-slate-400" />
            <Input
              value={query}
              onChange={(event) => setQuery(event.target.value)}
              className="h-11 pl-9"
              placeholder="Elan və ya hissə adı üzrə axtar"
            />
          </div>

          {listingsQuery.isLoading ? (
            <ListingsSkeleton />
          ) : listingsQuery.isError ? (
            <div className="rounded-lg border border-rose-200 bg-rose-50 p-5 text-sm text-rose-800">
              <p className="font-semibold">Elanlar yüklənmədi</p>
              <p className="mt-1">Bir az sonra yenidən cəhd edin.</p>
              <Button
                variant="outline"
                className="mt-4 bg-white"
                onClick={() => listingsQuery.refetch()}
              >
                Yenidən yüklə
              </Button>
            </div>
          ) : filteredListings.length === 0 ? (
            <EmptyState hasListings={listings.length > 0} />
          ) : (
            <div className="grid gap-3">
              {filteredListings.map((listing) => (
                <ListingCard key={listing.id} listing={listing} />
              ))}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  )
}

function ListingCard({ listing }: { listing: SellerListingItem }) {
  const title = listing.title || listing.partName || `Elan #${listing.id}`
  const publicHref = listing.slug ? `/listings/${listing.slug}` : `/listings/${listing.id}`
  const status = listing.status ?? listing.moderationStatus
  const isPublic = listing.isPublic ?? canViewPublicListing(status)
  const editable = listing.canEdit ?? canEditListing(status)

  return (
    <article className="grid gap-3 rounded-lg border border-slate-200 bg-white p-3 sm:grid-cols-[112px_1fr] lg:grid-cols-[128px_1fr_auto] lg:items-center">
      <div className="relative aspect-[4/3] overflow-hidden rounded-lg bg-slate-100">
        {listing.mainImageUrl ? (
          <Image
            src={listing.mainImageUrl}
            alt={title}
            fill
            sizes="(max-width: 640px) 100vw, 128px"
            className="object-cover"
          />
        ) : (
          <div className="flex h-full items-center justify-center text-xs font-semibold text-slate-400">
            Şəkil yoxdur
          </div>
        )}
      </div>

      <div className="min-w-0 space-y-2">
        <div className="flex flex-wrap items-center gap-2">
          <h2 className="min-w-0 text-base font-bold text-slate-950">{title}</h2>
          <StatusBadge value={status} />
        </div>
        <p className="text-sm text-slate-600">
          {listing.partName || "Hissə"} · {listing.cityName || "Şəhər seçilməyib"}
        </p>
        <p className="text-sm text-slate-600">
          {getListingStatusDescription(status)}
        </p>
        {listing.rejectionReason ? (
          <p className="rounded-md border border-rose-100 bg-rose-50 px-3 py-2 text-sm text-rose-800">
            Səbəb: {listing.rejectionReason}
          </p>
        ) : null}
        {!isPublic ? (
          <p className="text-sm font-medium text-amber-700">
            Bu elan təsdiqlənənə qədər public səhifədə görünmür.
          </p>
        ) : null}
        {!editable ? (
          <p className="text-sm font-medium text-slate-500">
            Bu statusda redaktə bağlıdır.
          </p>
        ) : null}
        {listing.activePromotions?.length ? (
          <p className="text-sm font-medium text-blue-700">
            {formatPromotionSummary(listing.activePromotions)}
          </p>
        ) : null}
        <div className="grid gap-2 text-sm sm:grid-cols-3">
          <Info label="Qiymət" value={formatMoney(listing.price, listing.currencyCode)} />
          <Info label="Tarix" value={formatDate(listing.createdAt)} />
          <Info
            label="Baxış / seçilmiş"
            value={`${listing.viewCount ?? 0} / ${listing.favoriteCount ?? 0}`}
          />
        </div>
      </div>

      <div className="flex flex-col gap-2 sm:flex-row lg:flex-col">
        <Button asChild variant="outline" className="h-10">
          <Link href={publicHref}>
            <Eye className="size-4" />
            Ətraflı bax
          </Link>
        </Button>
        <Button asChild variant="outline" className="h-10">
          <Link href={`/account/listings/${listing.id}/edit`}>
            <Pencil className="size-4" />
            Redaktə et
          </Link>
        </Button>
        <Button asChild={isPublic} variant="outline" className="h-10">
          {isPublic ? (
            <Link href={`/account/listings/${listing.id}/promote`}>
              <Rocket className="size-4" />
              Elanı önə çıxar
            </Link>
          ) : (
            <span>
              <Rocket className="size-4" />
              Elanı önə çıxar
            </span>
          )}
        </Button>
      </div>
    </article>
  )
}

function EmptyState({ hasListings }: { hasListings: boolean }) {
  return (
    <div className="rounded-lg border border-dashed border-slate-300 bg-slate-50 p-8 text-center">
      <span className="mx-auto flex size-12 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
        <Tags className="size-6" />
      </span>
      <h2 className="mt-4 text-lg font-bold text-slate-950">
        {hasListings ? "Axtarışa uyğun elan tapılmadı" : "Hələ elan yoxdur"}
      </h2>
      <p className="mx-auto mt-2 max-w-md text-sm leading-6 text-slate-600">
        {hasListings
          ? "Axtarış sözünü dəyişib yenidən yoxlayın."
          : "İlk şəxsi elanınızı bir neçə dəqiqəyə yerləşdirə bilərsiniz."}
      </p>
      {!hasListings ? (
        <Button asChild className="mt-5 bg-red-600 text-white hover:bg-red-700">
          <Link href="/account/listings/create">
            <PlusCircle className="size-4" />
            Yeni elan yerləşdir
          </Link>
        </Button>
      ) : null}
    </div>
  )
}

function formatPromotionSummary(
  promotions: Array<{ packageName?: string | null; status?: string | null }>
) {
  const latest = promotions[0]
  const status = (latest?.status ?? "").trim().toLowerCase()
  const label =
    status === "active"
      ? "Aktiv önə çıxarma"
      : status === "rejected"
        ? "Önə çıxarma rədd edildi"
        : "Önə çıxarma yoxlamadadır"

  return latest?.packageName ? `${label}: ${latest.packageName}` : label
}

function StatusBadge({ value }: { value?: string | null }) {
  const normalized = (value ?? "").trim().toLowerCase()
  const badge =
    normalized === "approved" || normalized === "active"
      ? { label: "Aktiv", className: "bg-emerald-100 text-emerald-800" }
      : normalized === "rejected"
        ? { label: "Rədd edilib", className: "bg-rose-100 text-rose-800" }
        : normalized === "blocked"
          ? { label: "Bloklanıb", className: "bg-rose-100 text-rose-800" }
          : normalized === "draft"
            ? { label: "Qaralama", className: "bg-slate-100 text-slate-700" }
            : { label: "Yoxlamada", className: "bg-amber-100 text-amber-800" }

  return <Badge className={badge.className}>{badge.label}</Badge>
}

function Info({ label, value }: { label: string; value: string }) {
  return (
    <div className="rounded-md bg-slate-50 px-3 py-2">
      <p className="text-xs text-slate-500">{label}</p>
      <p className="mt-0.5 truncate font-semibold text-slate-900">{value}</p>
    </div>
  )
}

function ListingsSkeleton() {
  return (
    <div className="space-y-3">
      <Skeleton className="h-32 rounded-lg" />
      <Skeleton className="h-32 rounded-lg" />
      <Skeleton className="h-32 rounded-lg" />
    </div>
  )
}

function filterListings(listings: SellerListingItem[], query: string) {
  const normalized = query.trim().toLowerCase()
  if (!normalized) {
    return listings
  }

  return listings.filter((listing) =>
    [listing.title, listing.partName, listing.cityName, listing.slug]
      .filter(Boolean)
      .some((value) => value!.toLowerCase().includes(normalized))
  )
}
