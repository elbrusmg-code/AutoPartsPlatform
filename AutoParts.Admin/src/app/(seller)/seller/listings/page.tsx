"use client"

import Image from "next/image"
import Link from "next/link"
import { useMemo, useState } from "react"
import { Eye, Pencil, PlusCircle, Search, Trash2 } from "lucide-react"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Input } from "@/components/ui/input"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { Skeleton } from "@/components/ui/skeleton"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { useMySellerListings } from "@/features/seller-dashboard/hooks"
import type { SellerListingItem } from "@/features/seller-dashboard/types"
import { formatDate, formatMoney } from "@/lib/format"

const allStatusesValue = "all"

export default function SellerListingsPage() {
  const [query, setQuery] = useState("")
  const [status, setStatus] = useState(allStatusesValue)
  const listingsQuery = useMySellerListings({ take: 100 }, true)
  const listings = useMemo(
    () => listingsQuery.data?.items ?? [],
    [listingsQuery.data?.items]
  )
  const filteredListings = useMemo(
    () => filterListings(listings, query, status),
    [listings, query, status]
  )
  const statuses = useMemo(() => getStatuses(listings), [listings])

  return (
    <div className="mx-auto max-w-7xl space-y-5">
      <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
          <div>
            <p className="text-xs font-bold uppercase text-blue-700">
              Satıcı paneli
            </p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950 sm:text-3xl">
              Elanlarım
            </h1>
            <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-600">
              Yerləşdirdiyiniz elanları buradan izləyə və idarə edə bilərsiniz.
            </p>
          </div>
          <Button disabled className="h-10 bg-slate-300 text-slate-600">
            <PlusCircle className="size-4" />
            Yeni elan
          </Button>
        </div>
      </section>

      <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
        <CardContent className="space-y-4 p-4 sm:p-5">
          <div className="grid gap-3 md:grid-cols-[1fr_auto]">
            <div className="relative">
              <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-slate-400" />
              <Input
                value={query}
                onChange={(event) => setQuery(event.target.value)}
                className="h-10 pl-9"
                placeholder="Elan və ya hissə adı üzrə axtar"
              />
            </div>
            <Select value={status} onValueChange={setStatus}>
              <SelectTrigger className="h-10 w-full md:w-52">
                <SelectValue placeholder="Status" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value={allStatusesValue}>Bütün statuslar</SelectItem>
                {statuses.map((item) => (
                  <SelectItem key={item} value={item}>
                    {formatStatus(item)}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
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
            <>
              <DesktopListingsTable listings={filteredListings} />
              <MobileListingsCards listings={filteredListings} />
            </>
          )}
        </CardContent>
      </Card>
    </div>
  )
}

function DesktopListingsTable({ listings }: { listings: SellerListingItem[] }) {
  return (
    <div className="hidden overflow-hidden rounded-lg border border-slate-200 md:block">
      <Table>
        <TableHeader className="bg-slate-50">
          <TableRow>
            <TableHead className="px-4">Elan</TableHead>
            <TableHead>Qiymət</TableHead>
            <TableHead>Şəhər</TableHead>
            <TableHead>Status</TableHead>
            <TableHead>Moderasiya</TableHead>
            <TableHead>Baxış</TableHead>
            <TableHead>Tarix</TableHead>
            <TableHead className="text-right">Əməliyyatlar</TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {listings.map((listing) => (
            <TableRow key={listing.id}>
              <TableCell className="max-w-80 px-4">
                <ListingIdentity listing={listing} />
              </TableCell>
              <TableCell>{formatMoney(listing.price, listing.currencyCode)}</TableCell>
              <TableCell>{listing.cityName || "-"}</TableCell>
              <TableCell>
                <StatusBadge value={listing.status} />
              </TableCell>
              <TableCell>
                <StatusBadge value={listing.moderationStatus} />
              </TableCell>
              <TableCell>
                {(listing.viewCount ?? 0).toLocaleString("az-AZ")} /{" "}
                {(listing.favoriteCount ?? 0).toLocaleString("az-AZ")}
              </TableCell>
              <TableCell>{formatDate(listing.createdAt)}</TableCell>
              <TableCell>
                <ListingActions listing={listing} align="end" />
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </div>
  )
}

function MobileListingsCards({ listings }: { listings: SellerListingItem[] }) {
  return (
    <div className="grid gap-3 md:hidden">
      {listings.map((listing) => (
        <Card key={listing.id} className="rounded-lg border-slate-200 shadow-sm">
          <CardContent className="space-y-4 p-4">
            <ListingIdentity listing={listing} />
            <div className="grid grid-cols-2 gap-3 text-sm">
              <Info label="Qiymət" value={formatMoney(listing.price, listing.currencyCode)} />
              <Info label="Şəhər" value={listing.cityName || "-"} />
              <Info label="Baxış/seçilmiş" value={`${listing.viewCount ?? 0} / ${listing.favoriteCount ?? 0}`} />
              <Info label="Tarix" value={formatDate(listing.createdAt)} />
            </div>
            <div className="flex flex-wrap gap-2">
              <StatusBadge value={listing.status} />
              <StatusBadge value={listing.moderationStatus} />
            </div>
            <ListingActions listing={listing} />
          </CardContent>
        </Card>
      ))}
    </div>
  )
}

function ListingIdentity({ listing }: { listing: SellerListingItem }) {
  const title = listing.title || listing.partName || `Elan #${listing.id}`

  return (
    <div className="flex min-w-0 items-center gap-3">
      <div className="relative size-14 shrink-0 overflow-hidden rounded-lg bg-slate-100">
        {listing.mainImageUrl ? (
          <Image
            src={listing.mainImageUrl}
            alt={title}
            fill
            sizes="56px"
            className="object-cover"
          />
        ) : (
          <div className="flex size-full items-center justify-center text-xs font-bold text-slate-400">
            IMG
          </div>
        )}
      </div>
      <div className="min-w-0">
        <p className="truncate font-semibold text-slate-950">{title}</p>
        <p className="truncate text-xs text-slate-500">
          {listing.partName && listing.partName !== title ? listing.partName : `ID ${listing.id}`}
        </p>
      </div>
    </div>
  )
}

function ListingActions({
  listing,
  align = "start",
}: {
  listing: SellerListingItem
  align?: "start" | "end"
}) {
  const publicHref = `/listings/${listing.slug || listing.id}`

  return (
    <div
      className={`flex flex-wrap gap-2 ${
        align === "end" ? "justify-end" : "justify-start"
      }`}
    >
      <Button asChild size="sm" variant="outline">
        <Link href={publicHref}>
          <Eye className="size-4" />
          Public bax
        </Link>
      </Button>
      <Button size="sm" variant="outline" disabled title="Növbəti mərhələ">
        <Pencil className="size-4" />
        Redaktə et
      </Button>
      <Button size="sm" variant="outline" disabled title="Növbəti mərhələ">
        <Trash2 className="size-4" />
        Sil
      </Button>
    </div>
  )
}

function StatusBadge({ value }: { value?: string | null }) {
  if (!value) {
    return <Badge className="bg-slate-100 text-slate-600">-</Badge>
  }

  const normalized = value.trim().toLowerCase()
  const className =
    normalized === "approved" || normalized === "active"
      ? "bg-emerald-100 text-emerald-800"
      : normalized === "pending" || normalized === "pendingapproval"
        ? "bg-amber-100 text-amber-800"
        : normalized === "rejected" || normalized === "blocked"
          ? "bg-rose-100 text-rose-800"
          : "bg-slate-100 text-slate-700"

  return <Badge className={className}>{formatStatus(value)}</Badge>
}

function Info({ label, value }: { label: string; value: string }) {
  return (
    <div>
      <p className="text-xs text-slate-500">{label}</p>
      <p className="mt-0.5 font-semibold text-slate-900">{value}</p>
    </div>
  )
}

function EmptyState({ hasListings }: { hasListings: boolean }) {
  return (
    <div className="rounded-lg border border-dashed border-slate-300 bg-slate-50 p-8 text-center">
      <h2 className="text-lg font-bold text-slate-950">
        {hasListings ? "Uyğun elan tapılmadı" : "Hələ elan yoxdur"}
      </h2>
      <p className="mx-auto mt-2 max-w-md text-sm leading-6 text-slate-600">
        {hasListings
          ? "Axtarış və status filtrini dəyişərək yenidən yoxlayın."
          : "Yeni elan formu növbəti mərhələdə aktiv olacaq. Bu səhifə hazırda mövcud elanları izləmək üçündür."}
      </p>
    </div>
  )
}

function ListingsSkeleton() {
  return (
    <div className="space-y-3">
      <Skeleton className="h-16 rounded-lg" />
      <Skeleton className="h-16 rounded-lg" />
      <Skeleton className="h-16 rounded-lg" />
    </div>
  )
}

function filterListings(
  listings: SellerListingItem[],
  query: string,
  status: string
) {
  const normalizedQuery = query.trim().toLowerCase()

  return listings.filter((listing) => {
    const listingStatus = (listing.status ?? listing.moderationStatus ?? "")
      .trim()
      .toLowerCase()
    const matchesStatus = status === allStatusesValue || listingStatus === status
    const searchable = [listing.title, listing.partName, listing.cityName, listing.slug]
      .filter(Boolean)
      .join(" ")
      .toLowerCase()

    return matchesStatus && (!normalizedQuery || searchable.includes(normalizedQuery))
  })
}

function getStatuses(listings: SellerListingItem[]) {
  return Array.from(
    new Set(
      listings
        .map((listing) => (listing.status ?? listing.moderationStatus ?? "").trim().toLowerCase())
        .filter(Boolean)
    )
  )
}

function formatStatus(value?: string | null) {
  const normalized = (value ?? "").trim().toLowerCase()

  switch (normalized) {
    case "approved":
    case "active":
      return "Aktiv"
    case "pending":
    case "pendingapproval":
      return "Yoxlamada"
    case "rejected":
      return "Rədd edilib"
    case "blocked":
      return "Bloklanıb"
    case "draft":
      return "Qaralama"
    case "expired":
      return "Vaxtı bitib"
    case "deleted":
      return "Silinib"
    default:
      return value || "-"
  }
}
