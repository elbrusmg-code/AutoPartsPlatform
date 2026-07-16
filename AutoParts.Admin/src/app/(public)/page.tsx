"use client"

import { useMemo } from "react"
import Link from "next/link"
import {
  ArrowRight,
  CarFront,
  Gauge,
  PackageSearch,
  Search,
  Store,
  Wrench,
  Zap,
} from "lucide-react"

import { ListingCard } from "@/components/public/listing-card"
import { ListingCardSkeletonGrid } from "@/components/public/listing-card-skeleton"
import { LoadMoreControls } from "@/components/public/load-more"
import { RequestCard } from "@/components/public/request-card"
import { SearchBar } from "@/components/public/search-bar"
import { SellerCard } from "@/components/public/seller-card"
import { Button } from "@/components/ui/button"
import { Skeleton } from "@/components/ui/skeleton"
import { resolveApplicationStatus } from "@/features/customer-seller-application/api"
import { useMySellerProfile } from "@/features/customer-seller-application/hooks"
import { t } from "@/features/language/dictionary"
import { getLocalizedName } from "@/features/language/helpers"
import { useCurrentLanguage } from "@/features/language/hooks"
import { usePartCategories } from "@/features/public-catalog/hooks"
import { useInfiniteSearchListings, usePromotedListingBlocks } from "@/features/public-listings/hooks"
import type { PublicListingCard } from "@/features/public-listings/types"
import { useCurrentUser } from "@/features/public-auth/hooks"
import { usePublicPartRequests } from "@/features/public-requests/hooks"
import { useLatestSellers } from "@/features/public-sellers/hooks"
import { uniqueById } from "@/lib/utils"

const HOME_PAGE_SIZE = 4

// Search keywords (alias-driven), not catalog names — safe as static labels.
const popularSearches = [
  { label: "Fara", href: "/listings?query=far", icon: Search },
  { label: "Əyləc qəlibi", href: "/listings?query=nakladka", icon: Wrench },
  { label: "ABS blok", href: "/listings?query=ABS%20blok", icon: Gauge },
  { label: "Amortizator", href: "/listings?query=amortizator", icon: CarFront },
  { label: "Turbo", href: "/listings?query=turbo", icon: Zap },
]

export default function PublicHomePage() {
  const language = useCurrentLanguage()
  const categoriesQuery = usePartCategories()
  const latestListings = useInfiniteSearchListings({ sortBy: "Newest" }, HOME_PAGE_SIZE)
  const promotedBlocks = usePromotedListingBlocks(8)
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

  // Infinite scroll may append the same listing twice when the backend order
  // shifts between page fetches (VIP-first ordering, expiring promotions).
  // Dedupe by id so keys stay unique and no duplicate cards render.
  const latestItems = useMemo(
    () =>
      uniqueById(
        (latestListings.data?.pages ?? []).flatMap((page) => page.items ?? [])
      ),
    [latestListings.data]
  )

  const quickCategories = (categoriesQuery.data ?? []).slice(0, 8)

  return (
    <div className="bg-slate-50">
      {/* Compact marketplace hero: search-first, no oversized empty space. */}
      <section className="border-b border-slate-200 bg-[linear-gradient(160deg,#0f172a_0%,#1e3a8a_55%,#1d4ed8_100%)]">
        <div className="mx-auto max-w-7xl px-4 py-7 sm:px-6 lg:px-8 lg:py-9">
          <div className="mx-auto max-w-3xl text-center">
            <h1 className="text-2xl font-bold tracking-normal text-white sm:text-3xl">
              {t("homepage.searchPartsFast", language)}
            </h1>
            <p className="mt-2 text-sm leading-6 text-blue-100 sm:text-base">
              {t("homepage.searchByBrandModelCategory", language)}
            </p>
          </div>

          <div className="mx-auto mt-5 max-w-3xl">
            <SearchBar />
          </div>

          <div className="mx-auto mt-4 flex max-w-3xl flex-wrap items-center justify-center gap-2">
            <span className="text-xs font-semibold uppercase tracking-wide text-blue-200">
              {t("homepage.popularSearches", language)}
            </span>
            {popularSearches.map((item) => {
              const Icon = item.icon

              return (
                <Link
                  key={item.label}
                  href={item.href}
                  className="inline-flex items-center gap-1.5 rounded-full border border-white/15 bg-white/10 px-3 py-1 text-xs font-semibold text-white transition hover:bg-white/20"
                >
                  <Icon className="size-3" />
                  {item.label}
                </Link>
              )
            })}
          </div>

          <div className="mx-auto mt-5 flex max-w-3xl flex-col justify-center gap-2 sm:flex-row">
            <Button
              asChild
              className="h-10 bg-white text-blue-800 hover:bg-blue-50"
            >
              <Link href="/listings">
                {t("homepage.browseListings", language)}
                <ArrowRight className="size-4" />
              </Link>
            </Button>
            <Button
              asChild
              variant="outline"
              className="h-10 border-white/30 bg-transparent text-white hover:bg-white/10 hover:text-white"
            >
              <Link href={requestCreateHref}>{t("homepage.createRequest", language)}</Link>
            </Button>
            <Button
              asChild
              variant="outline"
              className="h-10 border-white/30 bg-transparent text-white hover:bg-white/10 hover:text-white"
            >
              <Link href={listingCreateHref}>{t("homepage.postListing", language)}</Link>
            </Button>
          </div>
        </div>
      </section>

      {/* DB-driven quick category chips */}
      <section className="border-b border-slate-200 bg-white">
        <div className="mx-auto max-w-7xl px-4 py-3.5 sm:px-6 lg:px-8">
          <div className="flex items-center gap-2 overflow-x-auto pb-1 [-ms-overflow-style:none] [scrollbar-width:none] [&::-webkit-scrollbar]:hidden">
            <span className="shrink-0 text-xs font-bold uppercase tracking-wide text-slate-400">
              {t("homepage.categoryShortcuts", language)}
            </span>
            {categoriesQuery.isLoading
              ? Array.from({ length: 6 }).map((_, index) => (
                  <Skeleton key={index} className="h-8 w-28 shrink-0 rounded-full" />
                ))
              : quickCategories.map((category) => (
                  <Link
                    key={category.id}
                    href={`/listings?categoryId=${category.id}`}
                    className="shrink-0 rounded-full border border-slate-200 bg-slate-50 px-3.5 py-1.5 text-sm font-semibold text-slate-700 transition hover:border-blue-200 hover:bg-blue-50 hover:text-blue-700"
                  >
                    {getLocalizedName(category, language)}
                  </Link>
                ))}
          </div>
        </div>
      </section>

      <div className="mx-auto max-w-7xl space-y-7 px-4 pt-7 sm:px-6 lg:px-8">
        <PromotedBlock title="Premium elanlar" description="Ən güclü görünürlük paketinə sahib elanlar" listings={promotedBlocks.data?.premiumListings ?? []} tone="premium" />
        <PromotedBlock title="VIP elanlar" description="VIP olaraq önə çıxarılan elanlar" listings={promotedBlocks.data?.vipListings ?? []} tone="vip" />
        <PromotedBlock title="Seçilmiş elanlar" description="Alıcılar üçün seçilmiş təkliflər" listings={promotedBlocks.data?.featuredListings ?? []} tone="featured" />
      </div>

      <section className="mx-auto max-w-7xl px-4 pt-7 sm:px-6 lg:px-8">
        <SectionHeader
          title={t("listings.latest", language)}
          actionHref="/listings"
          actionLabel={t("listings.viewAll", language)}
        />
        {latestListings.isLoading ? (
          <ListingCardSkeletonGrid count={HOME_PAGE_SIZE} />
        ) : latestListings.isError ? (
          <FriendlyState text={t("listings.loadError", language)} />
        ) : latestItems.length > 0 ? (
          <>
            <ListingGrid listings={latestItems} />
            <LoadMoreControls
              hasNextPage={Boolean(latestListings.hasNextPage)}
              isFetchingNextPage={latestListings.isFetchingNextPage}
              onLoadMore={() => latestListings.fetchNextPage()}
              showEndState={latestItems.length > HOME_PAGE_SIZE}
              autoLoadOnScroll
            />
          </>
        ) : (
          <FriendlyState text={t("listings.empty", language)} />
        )}
      </section>

      <section id="latest-requests" className="mx-auto max-w-7xl px-4 pt-8 sm:px-6 lg:px-8">
        <SectionHeader
          title={t("requests.latest", language)}
          actionHref="/requests"
          actionLabel={t("requests.viewAll", language)}
        />
        {latestRequests.isLoading ? (
          <RequestSkeletonList />
        ) : latestRequests.isError ? (
          <FriendlyState text={t("requests.loadError", language)} />
        ) : (latestRequests.data?.length ?? 0) > 0 ? (
          <div className="grid gap-3">
            {latestRequests.data?.map((request) => (
              <RequestCard
                key={request.id}
                request={request}
                offerHref={`/requests/${request.id}`}
              />
            ))}
          </div>
        ) : (
          <FriendlyState text={t("requests.noResults", language)} />
        )}
      </section>

      <section id="latest-sellers" className="mx-auto max-w-7xl px-4 pt-8 sm:px-6 lg:px-8">
        <SectionHeader
          title={t("sellers.title", language)}
          actionHref="/sellers"
          actionLabel={t("sellers.viewAllSellerListings", language)}
        />
        {latestSellers.isLoading ? (
          <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
            {Array.from({ length: 4 }).map((_, index) => (
              <Skeleton key={index} className="h-40 rounded-lg" />
            ))}
          </div>
        ) : latestSellers.isError ? (
          <FriendlyState text={t("sellers.loadError", language)} />
        ) : (latestSellers.data?.length ?? 0) > 0 ? (
          <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
            {latestSellers.data?.map((seller) => (
              <SellerCard key={seller.id} seller={seller} />
            ))}
          </div>
        ) : (
          <FriendlyState text={t("sellers.noResults", language)} />
        )}
      </section>

      <section className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
        <div className="rounded-lg border border-blue-100 bg-blue-700 px-5 py-5 text-white shadow-lg shadow-blue-950/10 sm:px-8 lg:flex lg:items-center lg:justify-between">
          <div>
            <h2 className="text-xl font-bold">{t("requests.noResults", language)}</h2>
            <p className="mt-1.5 text-sm text-blue-50">
              {t("requests.noResultsCta", language)}
            </p>
          </div>
          <div className="mt-4 flex flex-col gap-2 sm:flex-row lg:mt-0">
            <Button asChild variant="secondary" className="h-10 bg-white text-blue-700 hover:bg-blue-50">
              <Link href={requestCreateHref}>
                <PackageSearch className="size-4" />
                {t("requests.create", language)}
              </Link>
            </Button>
            <Button asChild variant="outline" className="h-10 border-white/40 bg-blue-700 text-white hover:bg-blue-800">
              <Link href="/sellers">
                <Store className="size-4" />
                {t("sellers.title", language)}
              </Link>
            </Button>
          </div>
        </div>
      </section>
    </div>
  )
}

function PromotedBlock({title,description,listings,tone}:{title:string;description:string;listings:PublicListingCard[];tone:"premium"|"vip"|"featured"}){
  if(!listings.length)return null
  const border=tone==="premium"?"border-violet-200 bg-violet-50/40":tone==="vip"?"border-amber-200 bg-amber-50/40":"border-blue-200 bg-blue-50/30"
  return <section className={`rounded-lg border p-3 sm:p-4 ${border}`}><div className="mb-3 flex items-end justify-between gap-3"><div><h2 className="text-lg font-bold text-slate-950 sm:text-xl">{title}</h2><p className="text-xs text-slate-600 sm:text-sm">{description}</p></div><Link href="/listings" className="shrink-0 text-sm font-semibold text-blue-700">Hamısına bax</Link></div><ListingGrid listings={listings} section={`home-${tone}`} /></section>
}

function ListingGrid({
  listings,
  section = "home-latest",
}: {
  listings: PublicListingCard[]
  section?: string
}) {
  return (
    <div className="grid grid-cols-2 gap-2.5 sm:gap-3 md:grid-cols-3 lg:grid-cols-4">
      {listings.map((listing) => (
        <ListingCard key={`${section}-${listing.id}`} listing={listing} />
      ))}
    </div>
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
    <div className="mb-4 flex items-end justify-between gap-4">
      <h2 className="text-xl font-bold tracking-normal text-slate-950 sm:text-2xl">
        {title}
      </h2>
      {actionHref && actionLabel ? (
        <Link
          href={actionHref}
          className="text-sm font-semibold text-blue-700 hover:text-blue-800"
        >
          {actionLabel}
        </Link>
      ) : null}
    </div>
  )
}

function RequestSkeletonList() {
  return (
    <div className="grid gap-3">
      {Array.from({ length: 3 }).map((_, index) => (
        <Skeleton key={index} className="h-36 rounded-lg" />
      ))}
    </div>
  )
}

function FriendlyState({ text }: { text: string }) {
  return (
    <div className="rounded-lg border border-dashed border-slate-300 bg-white px-5 py-8 text-center text-sm text-slate-500">
      {text}
    </div>
  )
}
