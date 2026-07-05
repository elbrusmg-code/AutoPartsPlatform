"use client"

import Link from "next/link"
import { CalendarDays, ChevronLeft, MapPin, UserRound } from "lucide-react"
import { useParams } from "next/navigation"

import { ListingCard } from "@/components/public/listing-card"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import { useIndividualSellerDetail } from "@/features/public-sellers/hooks"
import { formatDate } from "@/lib/format"

export default function PublicIndividualSellerPage() {
  const params = useParams<{ slug: string }>()
  const language = useCurrentLanguage()
  const slug = decodeURIComponent(params.slug ?? "")
  const query = useIndividualSellerDetail(slug)

  if (query.isLoading) {
    return <IndividualSellerSkeleton />
  }

  if (query.isError || !query.data) {
    return (
      <div className="mx-auto max-w-4xl px-4 py-16 text-center sm:px-6 lg:px-8">
        <h1 className="text-2xl font-semibold text-slate-950">
          {t("sellers.notFoundTitle", language)}
        </h1>
        <p className="mt-3 text-slate-600">
          {t("sellers.notFoundDescription", language)}
        </p>
        <Button asChild className="mt-6 bg-blue-700 text-white hover:bg-blue-800">
          <Link href="/listings">{t("listings.viewAll", language)}</Link>
        </Button>
      </div>
    )
  }

  const seller = query.data
  const listings = seller.listings ?? []

  return (
    <div className="bg-slate-50">
      <div className="mx-auto max-w-7xl px-4 py-6 sm:px-6 lg:px-8">
        <nav className="mb-5 flex flex-wrap items-center gap-2 text-sm text-slate-500">
          <Link href="/" className="hover:text-blue-700">
            {t("home.eyebrow", language)}
          </Link>
          <span>/</span>
          <Link href="/listings" className="hover:text-blue-700">
            {t("listings.title", language)}
          </Link>
          <span>/</span>
          <span className="max-w-sm truncate text-slate-700">
            {seller.displayName || t("seller.individualSeller", language)}
          </span>
        </nav>

        <Link
          href="/listings"
          className="mb-5 inline-flex items-center gap-2 text-sm font-medium text-slate-600 hover:text-blue-700"
        >
          <ChevronLeft className="size-4" />
          {t("listings.viewAll", language)}
        </Link>

        <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm sm:p-6">
          <div className="flex flex-col gap-5 sm:flex-row sm:items-center sm:justify-between">
            <div className="flex min-w-0 items-center gap-4">
              <span className="flex size-16 shrink-0 items-center justify-center rounded-lg bg-sky-50 text-sky-700 ring-1 ring-sky-100">
                <UserRound className="size-8" />
              </span>
              <div className="min-w-0">
                <Badge className="bg-sky-100 text-sky-800">
                  {t("seller.individualSeller", language)}
                </Badge>
                <h1 className="mt-2 break-words text-3xl font-bold tracking-normal text-slate-950">
                  {seller.displayName || t("seller.individualSeller", language)}
                </h1>
                <div className="mt-2 flex flex-wrap gap-3 text-sm text-slate-600">
                  {seller.cityName ? (
                    <span className="inline-flex items-center gap-1">
                      <MapPin className="size-4" />
                      {seller.cityName}
                    </span>
                  ) : null}
                  {seller.memberSince ? (
                    <span className="inline-flex items-center gap-1">
                      <CalendarDays className="size-4" />
                      {t("seller.memberSince", language, {
                        date: formatDate(seller.memberSince),
                      })}
                    </span>
                  ) : null}
                </div>
              </div>
            </div>
            <div className="rounded-lg bg-slate-50 px-4 py-3 text-sm font-semibold text-slate-700">
              {t("seller.listingsCount", language, {
                count: seller.listingsCount ?? listings.length,
              })}
            </div>
          </div>
        </section>

        <section className="mt-6">
          <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
            <h2 className="text-2xl font-bold text-slate-950">
              {t("seller.allListings", language)}
            </h2>
          </div>

          {listings.length === 0 ? (
            <Card className="border-slate-200 bg-white">
              <CardContent className="p-8 text-center text-sm text-slate-500">
                {t("seller.noPublicListings", language)}
              </CardContent>
            </Card>
          ) : (
            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">
              {listings.map((listing) => (
                <ListingCard
                  key={`individual-${slug}-${listing.id}`}
                  listing={listing}
                />
              ))}
            </div>
          )}
        </section>
      </div>
    </div>
  )
}

function IndividualSellerSkeleton() {
  return (
    <div className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
      <Skeleton className="h-40 rounded-lg" />
      <div className="mt-6 grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        {Array.from({ length: 4 }).map((_, index) => (
          <Skeleton key={index} className="h-72 rounded-lg" />
        ))}
      </div>
    </div>
  )
}
