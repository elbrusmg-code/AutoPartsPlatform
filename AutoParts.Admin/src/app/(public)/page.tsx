"use client"

import Link from "next/link"
import { ArrowRight, BadgeCheck, CarFront, Search, ShieldCheck, Store, Zap } from "lucide-react"

import { ListingCard } from "@/components/public/listing-card"
import { SearchBar } from "@/components/public/search-bar"
import { SellerCard } from "@/components/public/seller-card"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import {
  useFeaturedListings,
  useLatestListings,
  useVipListings,
} from "@/features/public-listings/hooks"
import type { PublicListingCard } from "@/features/public-listings/types"
import { useCurrentUser } from "@/features/public-auth/hooks"
import { useLatestSellers } from "@/features/public-sellers/hooks"

const benefits = [
  { label: "Yoxlanılan elanlar", icon: BadgeCheck },
  { label: "Satıcı profilləri", icon: Store },
  { label: "Sürətli axtarış", icon: Zap },
  { label: "Təhlükəsiz əlaqə", icon: ShieldCheck },
]

export default function PublicHomePage() {
  const latestListings = useLatestListings(8)
  const featuredListings = useFeaturedListings(4)
  const vipListings = useVipListings(4)
  const latestSellers = useLatestSellers(4)
  const currentUserQuery = useCurrentUser(true)
  const requestCreateHref = currentUserQuery.data
    ? "/account/requests/create"
    : "/requests/create"
  const selectedListings: PublicListingCard[] =
    (featuredListings.data?.length ?? 0) > 0
      ? featuredListings.data ?? []
      : vipListings.data ?? []
  const selectedLoading = featuredListings.isLoading || vipListings.isLoading
  const selectedError = featuredListings.isError && vipListings.isError

  return (
    <div className="bg-slate-50">
      <section className="border-b border-slate-200 bg-white">
        <div className="mx-auto grid max-w-7xl gap-10 px-4 py-10 sm:px-6 lg:grid-cols-[1.1fr_0.9fr] lg:px-8 lg:py-16">
          <div className="flex flex-col justify-center">
            <div className="mb-5 inline-flex w-fit items-center gap-2 rounded-full border border-blue-100 bg-blue-50 px-3 py-1 text-sm font-medium text-blue-700">
              <CarFront className="size-4" />
              AvtoHissə marketplace
            </div>
            <h1 className="max-w-3xl text-4xl font-semibold tracking-normal text-slate-950 sm:text-5xl">
              Avtomobil ehtiyat hissələrini rahat tapın
            </h1>
            <p className="mt-5 max-w-2xl text-lg leading-8 text-slate-600">
              Satıcılardan real elanlar, uyğun hissələr və sürətli əlaqə imkanı.
            </p>
            <div className="mt-8">
              <SearchBar />
            </div>
          </div>

          <div className="rounded-2xl border border-slate-200 bg-slate-950 p-5 text-white shadow-xl shadow-slate-200/70">
            <div className="flex items-center justify-between border-b border-white/10 pb-4">
              <div>
                <p className="text-sm text-blue-100">Bu gün axtarılanlar</p>
                <p className="mt-1 text-2xl font-semibold">Fara, radiator, kapot</p>
              </div>
              <Search className="size-8 text-blue-200" />
            </div>
            <div className="grid gap-3 pt-5">
              {["BMW F30 fara", "Prius batareya", "W211 radiator"].map((item) => (
                <div
                  key={item}
                  className="flex items-center justify-between rounded-xl bg-white/8 px-4 py-3 text-sm"
                >
                  <span>{item}</span>
                  <ArrowRight className="size-4 text-blue-200" />
                </div>
              ))}
            </div>
          </div>
        </div>
      </section>

      <section className="mx-auto max-w-7xl px-4 py-6 sm:px-6 lg:px-8">
        <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
          {benefits.map((item) => {
            const Icon = item.icon

            return (
              <div
                key={item.label}
                className="flex items-center gap-3 rounded-xl border border-slate-200 bg-white px-4 py-4"
              >
                <span className="flex size-10 items-center justify-center rounded-lg bg-emerald-50 text-emerald-700">
                  <Icon className="size-5" />
                </span>
                <span className="font-medium text-slate-800">{item.label}</span>
              </div>
            )
          })}
        </div>
      </section>

      <ListingSection
        id="latest-listings"
        title="Son elanlar"
        isLoading={latestListings.isLoading}
        isError={latestListings.isError}
        listings={latestListings.data ?? []}
      />

      <ListingSection
        id="featured-listings"
        title="Seçilmiş elanlar"
        isLoading={selectedLoading}
        isError={selectedError}
        listings={selectedListings}
        emptyText="Hazırda seçilmiş elan yoxdur."
      />

      <section
        id="latest-sellers"
        className="mx-auto max-w-7xl px-4 py-10 sm:px-6 lg:px-8"
      >
        <SectionHeader title="Yeni satıcılar" />
        {latestSellers.isLoading ? (
          <CardSkeletonGrid />
        ) : latestSellers.isError ? (
          <FriendlyState text="Satıcıları yükləmək mümkün olmadı." />
        ) : (latestSellers.data?.length ?? 0) > 0 ? (
          <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
            {latestSellers.data?.map((seller) => (
              <SellerCard key={seller.id} seller={seller} />
            ))}
          </div>
        ) : (
          <FriendlyState text="Hazırda yeni satıcı yoxdur." />
        )}
      </section>

      <section className="mx-auto max-w-7xl px-4 pb-14 sm:px-6 lg:px-8">
        <div className="rounded-2xl border border-blue-100 bg-white px-6 py-8 shadow-sm sm:px-8 lg:flex lg:items-center lg:justify-between">
          <div>
            <h2 className="text-2xl font-semibold text-slate-950">
              Axtardığınız hissəni tapa bilmirsiniz?
            </h2>
            <p className="mt-2 text-slate-600">
              Sorğu yaradın, satıcılar sizə təklif göndərsin.
            </p>
          </div>
          <Link
            href={requestCreateHref}
            className="mt-5 inline-flex h-11 items-center justify-center rounded-lg bg-blue-700 px-5 text-sm font-semibold text-white hover:bg-blue-800 lg:mt-0"
          >
            Sorğu yarat
          </Link>
        </div>
      </section>
    </div>
  )
}

function ListingSection({
  id,
  title,
  listings,
  isLoading,
  isError,
  emptyText = "Hazırda elan yoxdur.",
}: {
  id: string
  title: string
  listings: PublicListingCard[]
  isLoading: boolean
  isError: boolean
  emptyText?: string
}) {
  return (
    <section id={id} className="mx-auto max-w-7xl px-4 py-10 sm:px-6 lg:px-8">
      <SectionHeader title={title} />
      {isLoading ? (
        <CardSkeletonGrid />
      ) : isError ? (
        <FriendlyState text="Elanları yükləmək mümkün olmadı." />
      ) : listings.length > 0 ? (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
          {listings.map((listing) => (
            <ListingCard key={listing.id} listing={listing} />
          ))}
        </div>
      ) : (
        <FriendlyState text={emptyText} />
      )}
    </section>
  )
}

function SectionHeader({ title }: { title: string }) {
  return (
    <div className="mb-5 flex items-end justify-between gap-4">
      <h2 className="text-2xl font-semibold tracking-normal text-slate-950">
        {title}
      </h2>
    </div>
  )
}

function CardSkeletonGrid() {
  return (
    <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
      {Array.from({ length: 4 }).map((_, index) => (
        <Card key={index} className="overflow-hidden border-slate-200">
          <Skeleton className="h-40 rounded-none" />
          <CardContent className="space-y-3 p-4">
            <Skeleton className="h-5 w-4/5" />
            <Skeleton className="h-4 w-2/3" />
            <Skeleton className="h-9 w-full" />
          </CardContent>
        </Card>
      ))}
    </div>
  )
}

function FriendlyState({ text }: { text: string }) {
  return (
    <div className="rounded-xl border border-dashed border-slate-200 bg-white px-5 py-10 text-center text-sm text-slate-500">
      {text}
    </div>
  )
}
