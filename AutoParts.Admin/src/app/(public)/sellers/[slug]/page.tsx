"use client"

import Link from "next/link"
import type { LucideIcon } from "lucide-react"
import {
  BadgeCheck,
  Building2,
  ChevronLeft,
  Clock3,
  ExternalLink,
  Globe,
  Mail,
  MapPin,
  MessageCircle,
  Phone,
  ShieldCheck,
  Store,
} from "lucide-react"
import { useMemo } from "react"
import { useParams } from "next/navigation"

import { ListingCard } from "@/components/public/listing-card"
import { ListingCardSkeleton } from "@/components/public/listing-card-skeleton"
import { LoadMoreControls } from "@/components/public/load-more"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { ReportButton } from "@/features/public-reports/report-button"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import { useInfiniteSearchListings } from "@/features/public-listings/hooks"
import type { PublicListingCard } from "@/features/public-listings/types"
import {
  useSellerDetailById,
  useSellerDetailBySlug,
} from "@/features/public-sellers/hooks"
import type {
  PublicSellerBranch,
  PublicSellerDetail,
  PublicSellerWorkingHour,
} from "@/features/public-sellers/types"
import { formatDate } from "@/lib/format"
import { getApiBaseUrl } from "@/lib/runtime-config"
import { uniqueById } from "@/lib/utils"

export default function PublicSellerDetailPage() {
  const params = useParams<{ slug: string }>()
  const slug = decodeURIComponent(params.slug ?? "")
  const numericId = /^\d+$/.test(slug) ? Number(slug) : undefined
  const slugQuery = useSellerDetailBySlug(numericId ? "" : slug)
  const idQuery = useSellerDetailById(numericId)
  const query = numericId ? idQuery : slugQuery

  if (query.isLoading) {
    return <SellerDetailSkeleton />
  }

  if (query.isError || !query.data) {
    return <SellerNotFound />
  }

  return <SellerDetailView seller={query.data} />
}

function SellerDetailView({ seller }: { seller: PublicSellerDetail }) {
  const language = useCurrentLanguage()
  const name = getSellerName(seller, language)
  const type = seller.profileType || seller.sellerTypeName || t("sellers.seller", language)
  const address = seller.address || seller.addressLine
  const mapsHref = buildGoogleMapsHref(seller.latitude, seller.longitude)
  const coverUrl = resolveImageUrl(seller.coverUrl || seller.bannerUrl)
  const logoUrl = resolveImageUrl(seller.logoUrl)
  const phone = seller.phoneNumber
  const whatsApp = seller.whatsappNumber || phone
  const sellerListings = useInfiniteSearchListings(
    {
      sellerProfileId: seller.id,
      sortBy: "Newest",
    },
    4
  )
  const listingItems = useMemo(
    () =>
      uniqueById(
        (sellerListings.data?.pages ?? []).flatMap((page) => page.items ?? [])
      ),
    [sellerListings.data]
  )
  const listingsTotalCount =
    sellerListings.data?.pages[0]?.totalCount ?? listingItems.length

  return (
    <div className="bg-slate-50">
      <div className="mx-auto max-w-7xl px-4 py-6 sm:px-6 lg:px-8">
        <nav className="mb-5 flex flex-wrap items-center gap-2 text-sm text-slate-500">
          <Link href="/" className="hover:text-blue-700">
            AvtoHisse
          </Link>
          <span>/</span>
          <Link href="/sellers" className="hover:text-blue-700">
            {t("sellers.title", language)}
          </Link>
          <span>/</span>
          <span className="max-w-sm truncate text-slate-700">{name}</span>
        </nav>

        <Link
          href="/sellers"
          className="mb-5 inline-flex items-center gap-2 text-sm font-medium text-slate-600 hover:text-blue-700"
        >
          <ChevronLeft className="size-4" />
          {t("sellers.backToSellers", language)}
        </Link>

        <section className="overflow-hidden rounded-lg border border-slate-200 bg-white shadow-sm">
          <div
            className="h-44 bg-slate-950 bg-cover bg-center sm:h-60"
            style={
              coverUrl
                ? { backgroundImage: `url("${coverUrl}")` }
                : {
                    backgroundImage:
                      "linear-gradient(135deg, #0f172a 0%, #2563eb 55%, #059669 100%)",
                  }
            }
          />
          <div className="p-4 sm:p-6">
            <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
              <div className="flex min-w-0 flex-col gap-4 sm:flex-row sm:items-center">
                <SellerLogo src={logoUrl} name={name} />
                <div className="min-w-0">
                  <h1 className="break-words text-2xl font-bold tracking-normal text-slate-950 sm:text-3xl">
                    {name}
                  </h1>
                  <div className="mt-2 flex flex-wrap items-center gap-2 text-sm text-slate-600">
                    <Badge variant="secondary">{type}</Badge>
                    {seller.isStorePremium?<Badge className="bg-violet-700 text-white">{seller.storeBadgeLabel||"Premium mağaza"}</Badge>:null}
                    {seller.cityName ? (
                      <span className="inline-flex items-center gap-1">
                        <MapPin className="size-4" />
                        {seller.cityName}
                      </span>
                    ) : null}
                    {seller.isVerified ? (
                      <span className="inline-flex items-center gap-1 font-medium text-emerald-700">
                        <ShieldCheck className="size-4" />
                        {t("sellers.verified", language)}
                      </span>
                    ) : null}
                  </div>
                </div>
              </div>
              <div className="shrink-0 text-sm text-slate-500 sm:text-right">
                {t("sellers.joined", language, {
                  date: formatDate(seller.createdAt),
                })}
              </div>
            </div>
          </div>
        </section>

        <div className="mt-6 grid gap-6 lg:grid-cols-[minmax(0,1fr)_360px]">
          <main className="space-y-6">
            <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
              <CardHeader>
                <CardTitle className="text-xl">
                  {t("sellers.about", language)}
                </CardTitle>
              </CardHeader>
              <CardContent>
                <p className="whitespace-pre-line leading-7 text-slate-700">
                  {seller.about || seller.description || t("sellers.noAbout", language)}
                </p>
              </CardContent>
            </Card>

            <SellerBrands brands={seller.brands ?? []} language={language} />
            <SellerBranches branches={seller.branches ?? []} language={language} />
            <SellerWorkingHours
              workingHours={seller.workingHours ?? []}
              language={language}
            />
          </main>

          <aside className="space-y-4 lg:sticky lg:top-20 lg:self-start">
            <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
              <CardHeader>
                <CardTitle className="text-xl">
                  {t("sellers.contact", language)}
                </CardTitle>
              </CardHeader>
              <CardContent className="space-y-4">
                <ContactLine icon={Phone} label={t("sellerProfile.phone", language)} value={phone} />
                <ContactLine
                  icon={MessageCircle}
                  label={t("sellerProfile.whatsapp", language)}
                  value={seller.whatsappNumber}
                />
                <ContactLine icon={Mail} label={t("sellerProfile.email", language)} value={seller.email} />
                <ContactLine icon={MapPin} label={t("sellerProfile.address", language)} value={address} />
                <ContactLine icon={Globe} label={t("sellerProfile.website", language)} value={seller.websiteUrl} />

                {!phone && !seller.whatsappNumber && !seller.email ? (
                  <p className="rounded-lg bg-slate-50 p-3 text-sm leading-6 text-slate-500">
                    {t("sellers.messageUnavailable", language)}
                  </p>
                ) : null}

                <div className="grid gap-2 pt-2">
                  {phone ? (
                    <Button asChild className="h-11 bg-blue-700 text-white hover:bg-blue-800">
                      <a href={`tel:${phone}`}>
                        <Phone className="size-4" />
                        {t("sellers.call", language)}
                      </a>
                    </Button>
                  ) : null}
                  {whatsApp ? (
                    <Button asChild variant="outline" className="h-11">
                      <a href={`https://wa.me/${normalizePhone(whatsApp)}`}>
                        <MessageCircle className="size-4" />
                        WhatsApp
                      </a>
                    </Button>
                  ) : null}
                  {mapsHref ? (
                    <Button asChild variant="outline" className="h-11">
                      <a href={mapsHref} target="_blank" rel="noreferrer">
                        <ExternalLink className="size-4" />
                        Xəritədə bax
                      </a>
                    </Button>
                  ) : null}
                  <Button disabled variant="outline" className="h-11">
                    <MessageCircle className="size-4" />
                    {t("sellers.messageUnavailable", language)}
                  </Button>
                  <ReportButton
                    targetType="SellerProfile"
                    targetId={seller.id}
                    label="Mağazadan şikayət et"
                    className="h-10 w-full justify-center"
                  />
                </div>
              </CardContent>
            </Card>
          </aside>
        </div>
        <div className="mt-6">
          <SellerListingsSection
            isLoading={sellerListings.isLoading}
            isError={sellerListings.isError}
            listings={listingItems}
            totalCount={listingsTotalCount}
            sellerId={seller.id}
            language={language}
            hasNextPage={Boolean(sellerListings.hasNextPage)}
            isFetchingNextPage={sellerListings.isFetchingNextPage}
            onLoadMore={() => sellerListings.fetchNextPage()}
          />
        </div>
      </div>
    </div>
  )
}

function SellerListingsSection({
  isLoading,
  isError,
  listings,
  totalCount,
  sellerId,
  language,
  hasNextPage,
  isFetchingNextPage,
  onLoadMore,
}: {
  isLoading: boolean
  isError: boolean
  listings: PublicListingCard[]
  totalCount: number
  sellerId: number
  language: ReturnType<typeof useCurrentLanguage>
  hasNextPage: boolean
  isFetchingNextPage: boolean
  onLoadMore: () => void
}) {
  if (isLoading) {
    return (
      <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
        <CardHeader>
          <CardTitle className="text-xl">
            {t("seller.storeListings", language)}
          </CardTitle>
        </CardHeader>
        <CardContent>
          <div className="grid grid-cols-2 gap-2.5 sm:gap-3 lg:grid-cols-4">
            {Array.from({ length: 4 }).map((_, index) => (
              <ListingCardSkeleton key={index} />
            ))}
          </div>
        </CardContent>
      </Card>
    )
  }

  if (isError) {
    return (
      <InfoCard
        title={t("seller.storeListings", language)}
        text={t("sellers.sellerListingsError", language)}
      />
    )
  }

  if (!Array.isArray(listings) || listings.length === 0) {
    return (
      <InfoCard
        title={t("seller.storeListings", language)}
        text={t("sellers.sellerListingsEmpty", language)}
      />
    )
  }

  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardHeader className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <CardTitle className="flex items-center gap-2 text-xl">
          {t("seller.storeListings", language)}
          <span className="rounded-full bg-blue-50 px-2 py-0.5 text-xs font-bold text-blue-700">
            {t("listings.resultsCount", language, { count: totalCount })}
          </span>
        </CardTitle>
        <Button asChild variant="outline" size="sm">
          <Link href={`/listings?sellerProfileId=${sellerId}`}>
            {t("sellers.viewAllSellerListings", language)}
          </Link>
        </Button>
      </CardHeader>
      <CardContent>
        <div className="grid grid-cols-2 gap-2.5 sm:gap-3 lg:grid-cols-4">
          {listings.map((listing) => (
            <ListingCard key={`store-${sellerId}-${listing.id}`} listing={listing} />
          ))}
          {isFetchingNextPage
            ? Array.from({ length: 2 }).map((_, index) => (
                <ListingCardSkeleton key={`store-${sellerId}-next-${index}`} />
              ))
            : null}
        </div>
        <LoadMoreControls
          hasNextPage={hasNextPage}
          isFetchingNextPage={isFetchingNextPage}
          onLoadMore={onLoadMore}
          showEndState={listings.length > 4}
          autoLoadOnScroll
        />
      </CardContent>
    </Card>
  )
}

function SellerBrands({
  brands,
  language,
}: {
  brands: NonNullable<PublicSellerDetail["brands"]>
  language: ReturnType<typeof useCurrentLanguage>
}) {
  const brandNames = brands
    .map((brand) => brand.brandName)
    .filter(Boolean) as string[]

  if (brandNames.length === 0) {
    return null
  }

  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardHeader>
        <CardTitle className="text-xl">{t("sellers.brands", language)}</CardTitle>
      </CardHeader>
      <CardContent className="flex flex-wrap gap-2">
        {brandNames.map((brand) => (
          <Badge key={brand} variant="secondary">
            {brand}
          </Badge>
        ))}
      </CardContent>
    </Card>
  )
}

function SellerBranches({
  branches,
  language,
}: {
  branches: PublicSellerBranch[]
  language: ReturnType<typeof useCurrentLanguage>
}) {
  if (branches.length === 0) {
    return null
  }

  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardHeader>
        <CardTitle className="text-xl">{t("sellers.branches", language)}</CardTitle>
      </CardHeader>
      <CardContent className="grid gap-3 sm:grid-cols-2">
        {branches.map((branch) => (
          <div
            key={branch.id ?? `${branch.name}-${branch.address}`}
            className="rounded-lg border border-slate-200 p-4"
          >
            <div className="flex items-start justify-between gap-3">
              <h3 className="font-semibold text-slate-950">
                {branch.name || t("sellers.branches", language)}
              </h3>
              {branch.isMain ? (
                <Badge className="bg-emerald-100 text-emerald-800">
                  <BadgeCheck className="size-3" />
                  {t("sellers.mainBranch", language)}
                </Badge>
              ) : null}
            </div>
            <div className="mt-3 grid gap-2 text-sm text-slate-600">
              <InlineInfo icon={MapPin} value={branch.cityName} />
              <InlineInfo
                icon={Building2}
                value={branch.address || branch.addressLine}
              />
              <InlineInfo icon={Phone} value={branch.phoneNumber} />
            </div>
          </div>
        ))}
      </CardContent>
    </Card>
  )
}

function SellerWorkingHours({
  workingHours,
  language,
}: {
  workingHours: PublicSellerWorkingHour[]
  language: ReturnType<typeof useCurrentLanguage>
}) {
  const sortedHours = useMemo(
    () =>
      [...workingHours].sort(
        (a, b) => Number(a.dayOfWeek ?? 0) - Number(b.dayOfWeek ?? 0)
      ),
    [workingHours]
  )

  if (sortedHours.length === 0) {
    return (
      <InfoCard
        title={t("sellers.workingHours", language)}
        text={t("sellerProfile.noWorkingHours", language)}
      />
    )
  }

  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardHeader>
        <CardTitle className="flex items-center gap-2 text-xl">
          <Clock3 className="size-5 text-blue-700" />
          {t("sellers.workingHours", language)}
        </CardTitle>
      </CardHeader>
      <CardContent className="grid gap-2">
        {sortedHours.map((item) => (
          <div
            key={item.id ?? `${item.dayOfWeek}-${item.openTime}`}
            className="flex items-center justify-between gap-4 rounded-lg border border-slate-200 px-4 py-3 text-sm"
          >
            <span className="font-medium text-slate-700">
              {formatDayOfWeek(item.dayOfWeek, language)}
            </span>
            <span className="text-slate-600">
              {item.isClosed
                ? t("sellers.closed", language)
                : `${formatTime(item.openTime || item.opensAt)} - ${formatTime(
                    item.closeTime || item.closesAt
                  )}`}
            </span>
          </div>
        ))}
      </CardContent>
    </Card>
  )
}

function ContactLine({
  icon: Icon,
  label,
  value,
}: {
  icon: LucideIcon
  label: string
  value?: string | null
}) {
  if (!value) {
    return null
  }

  return (
    <div className="flex items-start gap-3 text-sm">
      <Icon className="mt-0.5 size-4 shrink-0 text-slate-400" />
      <div className="min-w-0">
        <p className="font-medium text-slate-700">{label}</p>
        <p className="mt-1 break-words text-slate-600">{value}</p>
      </div>
    </div>
  )
}

function InlineInfo({
  icon: Icon,
  value,
}: {
  icon: LucideIcon
  value?: string | null
}) {
  if (!value) {
    return null
  }

  return (
    <span className="flex items-center gap-2">
      <Icon className="size-4 text-slate-400" />
      {value}
    </span>
  )
}

function InfoCard({ title, text }: { title: string; text: string }) {
  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardHeader>
        <CardTitle className="text-xl">{title}</CardTitle>
      </CardHeader>
      <CardContent>
        <div className="rounded-lg border border-dashed border-slate-200 px-5 py-10 text-center text-sm text-slate-500">
          {text}
        </div>
      </CardContent>
    </Card>
  )
}

function SellerLogo({ src, name }: { src?: string | null; name: string }) {
  if (!src) {
    return (
      <span className="flex size-20 shrink-0 items-center justify-center rounded-lg border border-slate-200 bg-blue-50 text-blue-700 shadow-sm sm:size-24">
        <Store className="size-10" />
      </span>
    )
  }

  return (
    <span
      role="img"
      aria-label={name}
      className="size-20 shrink-0 rounded-lg border border-slate-200 bg-slate-100 bg-cover bg-center shadow-sm sm:size-24"
      style={{ backgroundImage: `url("${src}")` }}
    />
  )
}

function SellerNotFound() {
  const language = useCurrentLanguage()

  return (
    <div className="mx-auto max-w-4xl px-4 py-16 text-center sm:px-6 lg:px-8">
      <h1 className="text-2xl font-semibold text-slate-950">
        {t("sellers.notFoundTitle", language)}
      </h1>
      <p className="mt-3 text-slate-600">
        {t("sellers.notFoundDescription", language)}
      </p>
      <Button asChild className="mt-6 bg-blue-700 text-white hover:bg-blue-800">
        <Link href="/sellers">{t("sellers.backToSellers", language)}</Link>
      </Button>
    </div>
  )
}

function SellerDetailSkeleton() {
  return (
    <div className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
      <Skeleton className="h-72 rounded-lg" />
      <div className="mt-6 grid gap-6 lg:grid-cols-[minmax(0,1fr)_360px]">
        <div className="space-y-6">
          <Skeleton className="h-44 rounded-lg" />
          <Skeleton className="h-64 rounded-lg" />
        </div>
        <Skeleton className="h-80 rounded-lg" />
      </div>
    </div>
  )
}

function getSellerName(
  seller: PublicSellerDetail,
  language: ReturnType<typeof useCurrentLanguage>
) {
  return (
    seller.displayName ||
    seller.storeName ||
    seller.companyName ||
    seller.name ||
    t("sellers.noName", language)
  )
}

function resolveImageUrl(value?: string | null) {
  if (!value?.trim()) {
    return null
  }

  if (/^https?:\/\//i.test(value)) {
    return value
  }

  const baseUrl = getApiBaseUrl()
  return `${baseUrl.replace(/\/$/, "")}/${value.replace(/^\//, "")}`
}

function normalizePhone(value: string) {
  return value.replace(/[^\d]/g, "")
}

function buildGoogleMapsHref(latitude?: number | null, longitude?: number | null) {
  if (
    typeof latitude !== "number" ||
    typeof longitude !== "number" ||
    latitude < -90 ||
    latitude > 90 ||
    longitude < -180 ||
    longitude > 180
  ) {
    return null
  }

  return `https://www.google.com/maps?q=${encodeURIComponent(`${latitude},${longitude}`)}`
}

function formatTime(value?: string | null) {
  if (!value) {
    return "--"
  }

  return value.slice(0, 5)
}

function formatDayOfWeek(
  value: string | number | null | undefined,
  language: ReturnType<typeof useCurrentLanguage>
) {
  const days: Record<string, string[]> = {
    az: [
      "Bazar ertesi",
      "Cersenbe axsami",
      "Cersenbe",
      "Cume axsami",
      "Cume",
      "Senbe",
      "Bazar",
    ],
    ru: [
      "\u041f\u043e\u043d\u0435\u0434\u0435\u043b\u044c\u043d\u0438\u043a",
      "\u0412\u0442\u043e\u0440\u043d\u0438\u043a",
      "\u0421\u0440\u0435\u0434\u0430",
      "\u0427\u0435\u0442\u0432\u0435\u0440\u0433",
      "\u041f\u044f\u0442\u043d\u0438\u0446\u0430",
      "\u0421\u0443\u0431\u0431\u043e\u0442\u0430",
      "\u0412\u043e\u0441\u043a\u0440\u0435\u0441\u0435\u043d\u044c\u0435",
    ],
    en: [
      "Monday",
      "Tuesday",
      "Wednesday",
      "Thursday",
      "Friday",
      "Saturday",
      "Sunday",
    ],
  }
  const numeric = typeof value === "number" ? value : Number(value)
  const index = numeric - 1
  const localeDays = days[language] ?? days.az

  if (Number.isInteger(index) && index >= 0 && index < localeDays.length) {
    return localeDays[index]
  }

  return value ? String(value) : "-"
}
