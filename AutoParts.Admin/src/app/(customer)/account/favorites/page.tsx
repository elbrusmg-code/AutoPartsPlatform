"use client"

import { useMemo, useState } from "react"
import Link from "next/link"
import { Heart, Search } from "lucide-react"

import { ListingCard } from "@/components/public/listing-card"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { useMyFavorites } from "@/features/customer-favorites/hooks"
import type { FavoriteListing } from "@/features/customer-favorites/types"
import type { PublicListingCard } from "@/features/public-listings/types"
import { publicText } from "@/lib/public-texts"

export default function AccountFavoritesPage() {
  const favoritesQuery = useMyFavorites(true, 50)
  const [removedIds, setRemovedIds] = useState<number[]>([])
  const listings = useMemo(
    () =>
      (favoritesQuery.data ?? [])
        .map(toListingCard)
        .filter((listing) => listing.id > 0)
        .filter((listing) => !removedIds.includes(listing.id)),
    [favoritesQuery.data, removedIds]
  )

  function handleFavoriteChange(listingId: number, isFavorite: boolean) {
    if (!isFavorite) {
      setRemovedIds((current) =>
        current.includes(listingId) ? current : [...current, listingId]
      )
    }
  }

  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <div className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <p className="text-xs font-bold uppercase text-blue-700">Müştəri siyahısı</p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950 sm:text-3xl">
              {publicText.favorites.title}
            </h1>
            <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-600">
              {publicText.favorites.description}
            </p>
          </div>
          <Button asChild variant="outline" className="border-slate-300">
            <Link href="/listings">
              <Search className="size-4" />
              {publicText.account.viewListings}
            </Link>
          </Button>
        </div>
      </div>

      {favoritesQuery.isLoading ? (
        <FavoritesSkeleton />
      ) : favoritesQuery.isError ? (
        <StateCard
          title={publicText.favorites.loadError}
          description={publicText.favorites.retryLater}
          action={
            <Button variant="outline" onClick={() => favoritesQuery.refetch()}>
              {publicText.favorites.retry}
            </Button>
          }
        />
      ) : listings.length > 0 ? (
        <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
          {listings.map((listing) => (
            <ListingCard
              key={listing.id}
              listing={listing}
              initialIsFavorite
              onFavoriteChange={(isFavorite) =>
                handleFavoriteChange(listing.id, isFavorite)
              }
            />
          ))}
        </div>
      ) : (
        <StateCard
          title={publicText.favorites.emptyTitle}
          description={publicText.favorites.emptyDescription}
          action={
            <Button asChild className="bg-blue-700 text-white hover:bg-blue-800">
              <Link href="/listings">{publicText.account.viewListings}</Link>
            </Button>
          }
        />
      )}
    </div>
  )
}

function FavoritesSkeleton() {
  return (
    <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
      {Array.from({ length: 6 }).map((_, index) => (
        <Card key={index} className="rounded-lg border-slate-200 bg-white py-0 shadow-sm">
          <Skeleton className="h-40 rounded-t-lg rounded-b-none" />
          <CardContent className="space-y-3 p-4">
            <Skeleton className="h-5 w-4/5" />
            <Skeleton className="h-4 w-2/3" />
            <Skeleton className="h-10 w-full" />
          </CardContent>
        </Card>
      ))}
    </div>
  )
}

function StateCard({
  title,
  description,
  action,
}: {
  title: string
  description: string
  action?: React.ReactNode
}) {
  return (
    <div className="rounded-lg border border-dashed border-slate-300 bg-white px-5 py-12 text-center shadow-sm">
      <span className="mx-auto flex size-12 items-center justify-center rounded-lg bg-rose-50 text-rose-600">
        <Heart className="size-6" />
      </span>
      <h2 className="mt-4 text-lg font-bold text-slate-950">{title}</h2>
      <p className="mx-auto mt-2 max-w-md text-sm leading-6 text-slate-500">
        {description}
      </p>
      {action ? <div className="mt-5">{action}</div> : null}
    </div>
  )
}

function toListingCard(favorite: FavoriteListing): PublicListingCard {
  return {
    id: favorite.listingId ?? favorite.id ?? 0,
    title: favorite.title,
    partName: favorite.partName,
    slug: favorite.slug,
    price: favorite.price,
    currencyCode: favorite.currencyCode,
    cityName: favorite.cityName,
    sellerName: favorite.sellerName,
    mainImageUrl: favorite.mainImageUrl,
    createdAt: favorite.createdAt ?? favorite.addedAt,
    isVip: favorite.isVip,
    isFeatured: favorite.isFeatured,
  }
}
