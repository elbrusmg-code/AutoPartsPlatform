"use client"

import Link from "next/link"
import {
  ArrowRight,
  BadgeCheck,
  CarFront,
  Gauge,
  PackageSearch,
  Search,
  ShieldCheck,
  Store,
  Wrench,
  Zap,
} from "lucide-react"

import { ListingCard } from "@/components/public/listing-card"
import { RequestCard } from "@/components/public/request-card"
import { SearchBar } from "@/components/public/search-bar"
import { SellerCard } from "@/components/public/seller-card"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { resolveApplicationStatus } from "@/features/customer-seller-application/api"
import { useMySellerProfile } from "@/features/customer-seller-application/hooks"
import {
  useFeaturedListings,
  useLatestListings,
  useVipListings,
} from "@/features/public-listings/hooks"
import type { PublicListingCard } from "@/features/public-listings/types"
import { useCurrentUser } from "@/features/public-auth/hooks"
import { usePublicPartRequests } from "@/features/public-requests/hooks"
import { useLatestSellers } from "@/features/public-sellers/hooks"

const benefits = [
  { label: "Yoxlanılan elanlar", icon: BadgeCheck },
  { label: "Mağaza profilləri", icon: Store },
  { label: "OEM və alias axtarışı", icon: Zap },
  { label: "Təhlükəsiz əlaqə", icon: ShieldCheck },
]

const quickSearches = [
  { label: "Fara", href: "/listings?query=far", icon: Search },
  { label: "Əyləc qəlibi", href: "/listings?query=nakladka", icon: Wrench },
  { label: "ABS blok", href: "/listings?query=ABS%20blok", icon: Gauge },
  { label: "Turbo", href: "/listings?query=turbo", icon: Zap },
]

export default function PublicHomePage() {
  const latestListings = useLatestListings(8)
  const featuredListings = useFeaturedListings(4)
  const vipListings = useVipListings(4)
  const latestSellers = useLatestSellers(4)
  const latestRequests = usePublicPartRequests({ take: 3 })
  const currentUserQuery = useCurrentUser(true)
  const sellerProfileQuery = useMySellerProfile(Boolean(currentUserQuery.data))
  const sellerStatus = resolveApplicationStatus(sellerProfileQuery.data)
  const requestCreateHref = currentUserQuery.data
    ? "/account/requests/create"
    : "/requests/create"
  const listingCreateHref = !currentUserQuery.data
    ? "/listings/create"
    : sellerStatus === "approved"
      ? "/seller/listings/create"
      : "/account/listings/create"
  const selectedListings: PublicListingCard[] =
    (featuredListings.data?.length ?? 0) > 0
      ? featuredListings.data ?? []
      : vipListings.data ?? []
  const selectedLoading = featuredListings.isLoading || vipListings.isLoading
  const selectedError = featuredListings.isError && vipListings.isError

  return (
    <div className="bg-slate-50">
      <section className="border-b border-slate-200 bg-[radial-gradient(circle_at_top_left,#dbeafe_0,#ffffff_38%,#f8fafc_100%)]">
        <div className="mx-auto grid max-w-7xl gap-8 px-4 py-8 sm:px-6 lg:grid-cols-[minmax(0,1.08fr)_420px] lg:px-8 lg:py-14">
          <div className="flex min-w-0 flex-col justify-center">
            <div className="mb-5 inline-flex w-fit items-center gap-2 rounded-full border border-blue-100 bg-white px-3 py-1 text-sm font-semibold text-blue-700 shadow-sm">
              <CarFront className="size-4" />
              AvtoHissə marketplace
            </div>
            <h1 className="max-w-3xl text-4xl font-bold tracking-normal text-slate-950 sm:text-5xl">
              Avto hissəni tez tapın
            </h1>
            <p className="mt-4 max-w-2xl text-lg leading-8 text-slate-600">
              OEM kod, hissə adı, marka/model və ya kateqoriya ilə axtarın.
              Satıcı elanlarını müqayisə edin və tapılmayan hissə üçün sorğu yaradın.
            </p>
            <div className="mt-7">
              <SearchBar />
            </div>
            <div className="mt-5 flex flex-col gap-2 sm:flex-row">
              <Button asChild className="h-11 bg-blue-700 text-white hover:bg-blue-800">
                <Link href="/listings">Elanlara bax</Link>
              </Button>
              <Button asChild variant="outline" className="h-11 border-blue-200 bg-white text-blue-700">
                <Link href={requestCreateHref}>Sorğu yarat</Link>
              </Button>
              <Button asChild variant="outline" className="h-11 bg-white">
                <Link href={listingCreateHref}>Elan yerləşdir</Link>
              </Button>
            </div>
          </div>

          <div className="rounded-xl border border-slate-200 bg-slate-950 p-5 text-white shadow-xl shadow-blue-950/15">
            <div className="flex items-start justify-between gap-4 border-b border-white/10 pb-4">
              <div>
                <p className="text-sm text-blue-100">Sürətli axtarış</p>
                <p className="mt-1 text-2xl font-semibold">OEM, alias və model uyğunluğu</p>
              </div>
              <Search className="size-8 shrink-0 text-blue-200" />
            </div>
            <div className="grid gap-3 pt-5">
              {quickSearches.map((item) => {
                const Icon = item.icon

                return (
                  <Link
                    key={item.label}
                    href={item.href}
                    className="flex items-center justify-between rounded-lg bg-white/8 px-4 py-3 text-sm font-semibold transition hover:bg-white/14"
                  >
                    <span className="flex items-center gap-2">
                      <Icon className="size-4 text-blue-200" />
                      {item.label}
                    </span>
                    <ArrowRight className="size-4 text-blue-200" />
                  </Link>
                )
              })}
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
                className="flex items-center gap-3 rounded-lg border border-slate-200 bg-white px-4 py-4 shadow-sm"
              >
                <span className="flex size-10 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
                  <Icon className="size-5" />
                </span>
                <span className="font-semibold text-slate-800">{item.label}</span>
              </div>
            )
          })}
        </div>
      </section>

      <ListingSection
        id="latest-listings"
        title="Son elanlar"
        actionHref="/listings"
        actionLabel="Bütün elanlara bax"
        isLoading={latestListings.isLoading}
        isError={latestListings.isError}
        listings={latestListings.data ?? []}
      />

      <ListingSection
        id="featured-listings"
        title="Seçilmiş və VIP elanlar"
        actionHref="/listings?sortBy=VipFirst"
        actionLabel="Seçilmişlərə bax"
        isLoading={selectedLoading}
        isError={selectedError}
        listings={selectedListings}
        emptyText="Hazırda seçilmiş elan yoxdur."
      />

      <section
        id="latest-requests"
        className="mx-auto max-w-7xl px-4 py-10 sm:px-6 lg:px-8"
      >
        <SectionHeader
          title="Son hissə sorğuları"
          actionHref="/requests"
          actionLabel="Bütün sorğulara bax"
        />
        {latestRequests.isLoading ? (
          <RequestSkeletonGrid />
        ) : latestRequests.isError ? (
          <FriendlyState text="Sorğuları yükləmək mümkün olmadı." />
        ) : (latestRequests.data?.length ?? 0) > 0 ? (
          <div className="grid gap-4">
            {latestRequests.data?.map((request) => (
              <RequestCard
                key={request.id}
                request={request}
                offerHref={`/requests/${request.id}`}
              />
            ))}
          </div>
        ) : (
          <FriendlyState text="Hazırda açıq hissə sorğusu yoxdur." />
        )}
      </section>

      <section
        id="latest-sellers"
        className="mx-auto max-w-7xl px-4 py-10 sm:px-6 lg:px-8"
      >
        <SectionHeader
          title="Mağaza və satıcılar"
          actionHref="/sellers"
          actionLabel="Bütün mağazalara bax"
        />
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

      <section className="mx-auto max-w-7xl px-4 py-10 sm:px-6 lg:px-8">
        <div className="grid gap-4 lg:grid-cols-3">
          <TrustCard
            icon={ShieldCheck}
            title="Yoxlanmış axın"
            text="Elan moderasiyası, satıcı profilləri və təhlükəsiz mesajlaşma bir yerdədir."
          />
          <TrustCard
            icon={PackageSearch}
            title="Tapılmayan hissə üçün sorğu"
            text="Hissəni tapmadınızsa, sorğu yaradın və mağazalardan təklif alın."
          />
          <TrustCard
            icon={Store}
            title="Mağazalar üçün marketplace"
            text="Satıcılar elanları, sorğuları, təklifləri və mesajları bir paneldən idarə edir."
          />
        </div>
      </section>

      <section className="mx-auto max-w-7xl px-4 pb-14 sm:px-6 lg:px-8">
        <div className="rounded-xl border border-blue-100 bg-blue-700 px-5 py-6 text-white shadow-lg shadow-blue-950/10 sm:px-8 lg:flex lg:items-center lg:justify-between">
          <div>
            <h2 className="text-2xl font-bold">Axtardığınız hissəni tapa bilmirsiniz?</h2>
            <p className="mt-2 text-blue-50">
              Sorğu yaradın, satıcılar sizə uyğun təklif göndərsin.
            </p>
          </div>
          <div className="mt-5 flex flex-col gap-2 sm:flex-row lg:mt-0">
            <Button asChild variant="secondary" className="h-11 bg-white text-blue-700 hover:bg-blue-50">
              <Link href={requestCreateHref}>Hissə sorğusu yarat</Link>
            </Button>
            <Button asChild variant="outline" className="h-11 border-white/40 bg-blue-700 text-white hover:bg-blue-800">
              <Link href="/requests">Sorğulara bax</Link>
            </Button>
          </div>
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
  actionHref,
  actionLabel,
  emptyText = "Hazırda elan yoxdur.",
}: {
  id: string
  title: string
  listings: PublicListingCard[]
  isLoading: boolean
  isError: boolean
  actionHref?: string
  actionLabel?: string
  emptyText?: string
}) {
  return (
    <section id={id} className="mx-auto max-w-7xl px-4 py-10 sm:px-6 lg:px-8">
      <SectionHeader title={title} actionHref={actionHref} actionLabel={actionLabel} />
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

function SectionHeader({
  title,
  actionHref,
  actionLabel,
}: {
  title: string
  actionHref?: string
  actionLabel?: string
}) {
  return (
    <div className="mb-5 flex items-end justify-between gap-4">
      <h2 className="text-2xl font-bold tracking-normal text-slate-950">
        {title}
      </h2>
      {actionHref && actionLabel ? (
        <Link
          href={actionHref}
          className="hidden text-sm font-semibold text-blue-700 hover:text-blue-800 sm:inline"
        >
          {actionLabel}
        </Link>
      ) : null}
    </div>
  )
}

function TrustCard({
  icon: Icon,
  title,
  text,
}: {
  icon: typeof ShieldCheck
  title: string
  text: string
}) {
  return (
    <div className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
      <span className="flex size-11 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
        <Icon className="size-5" />
      </span>
      <h3 className="mt-4 font-bold text-slate-950">{title}</h3>
      <p className="mt-2 text-sm leading-6 text-slate-600">{text}</p>
    </div>
  )
}

function CardSkeletonGrid() {
  return (
    <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
      {Array.from({ length: 4 }).map((_, index) => (
        <Card key={index} className="overflow-hidden border-slate-200">
          <Skeleton className="h-44 rounded-none" />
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

function RequestSkeletonGrid() {
  return (
    <div className="grid gap-4">
      {Array.from({ length: 3 }).map((_, index) => (
        <Card key={index} className="border-slate-200">
          <CardContent className="grid gap-4 p-4 sm:grid-cols-[156px_1fr]">
            <Skeleton className="aspect-[4/3] rounded-lg" />
            <div className="space-y-3">
              <Skeleton className="h-5 w-2/3" />
              <Skeleton className="h-4 w-full" />
              <Skeleton className="h-4 w-4/5" />
              <div className="grid gap-2 sm:grid-cols-3">
                <Skeleton className="h-12" />
                <Skeleton className="h-12" />
                <Skeleton className="h-12" />
              </div>
            </div>
          </CardContent>
        </Card>
      ))}
    </div>
  )
}

function FriendlyState({ text }: { text: string }) {
  return (
    <div className="rounded-lg border border-dashed border-slate-300 bg-white px-5 py-10 text-center text-sm text-slate-500">
      {text}
    </div>
  )
}

