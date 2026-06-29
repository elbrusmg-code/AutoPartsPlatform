"use client"

import Link from "next/link"
import type { LucideIcon } from "lucide-react"
import {
  BadgeCheck,
  Building2,
  ChevronLeft,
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
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { useSearchListings } from "@/features/public-listings/hooks"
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
  const name = getSellerName(seller)
  const type = seller.profileType || seller.sellerTypeName || "Satıcı"
  const address = seller.address || seller.addressLine
  const coverUrl = resolveImageUrl(seller.coverUrl || seller.bannerUrl)
  const logoUrl = resolveImageUrl(seller.logoUrl)
  const phone = seller.phoneNumber
  const whatsApp = seller.whatsappNumber || phone
  const sellerListings = useSearchListings({
    sellerProfileId: seller.id,
    page: 1,
    pageSize: 6,
    sortBy: "Newest",
  })
  const listingItems = sellerListings.data?.items ?? []

  return (
    <div className="bg-slate-50">
      <div className="mx-auto max-w-7xl px-4 py-6 sm:px-6 lg:px-8">
        <nav className="mb-5 flex flex-wrap items-center gap-2 text-sm text-slate-500">
          <Link href="/" className="hover:text-blue-700">
            Ana səhifə
          </Link>
          <span>/</span>
          <Link href="/sellers" className="hover:text-blue-700">
            Satıcılar
          </Link>
          <span>/</span>
          <span className="max-w-sm truncate text-slate-700">{name}</span>
        </nav>

        <Link
          href="/sellers"
          className="mb-5 inline-flex items-center gap-2 text-sm font-medium text-slate-600 hover:text-blue-700"
        >
          <ChevronLeft className="size-4" />
          Satıcılara qayıt
        </Link>

        <section className="overflow-hidden rounded-xl border border-slate-200 bg-white">
          <div
            className="h-44 bg-slate-950 bg-cover bg-center sm:h-56"
            style={
              coverUrl
                ? { backgroundImage: `url("${coverUrl}")` }
                : {
                    backgroundImage:
                      "linear-gradient(135deg, #0f172a 0%, #1d4ed8 55%, #059669 100%)",
                  }
            }
          />
          <div className="px-5 pb-6 sm:px-6">
            <div className="-mt-12 flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between">
              <div className="flex items-end gap-4">
                <SellerLogo src={logoUrl} name={name} />
                <div className="min-w-0 pb-1">
                  <h1 className="truncate text-3xl font-semibold tracking-normal text-slate-950">
                    {name}
                  </h1>
                  <div className="mt-2 flex flex-wrap items-center gap-2 text-sm text-slate-600">
                    <Badge variant="secondary">{type}</Badge>
                    {seller.cityName ? (
                      <span className="inline-flex items-center gap-1">
                        <MapPin className="size-4" />
                        {seller.cityName}
                      </span>
                    ) : null}
                    {seller.isVerified ? (
                      <span className="inline-flex items-center gap-1 font-medium text-emerald-700">
                        <ShieldCheck className="size-4" />
                        Yoxlanılmış satıcı
                      </span>
                    ) : null}
                  </div>
                </div>
              </div>
              <div className="pb-1 text-sm text-slate-500">
                Qoşulma tarixi: {formatDate(seller.createdAt)}
              </div>
            </div>
          </div>
        </section>

        <div className="mt-6 grid gap-6 lg:grid-cols-[minmax(0,1fr)_360px]">
          <main className="space-y-6">
            <Card className="border-slate-200 bg-white">
              <CardHeader>
                <CardTitle className="text-xl">Satıcı haqqında</CardTitle>
              </CardHeader>
              <CardContent>
                <p className="whitespace-pre-line leading-7 text-slate-700">
                  {seller.about ||
                    seller.description ||
                    "Bu satıcı haqqında əlavə məlumat daxil edilməyib."}
                </p>
              </CardContent>
            </Card>

            <SellerBrands brands={seller.brands ?? []} />
            <SellerBranches branches={seller.branches ?? []} />
            <SellerWorkingHours workingHours={seller.workingHours ?? []} />
            <SellerListingsSection
              isLoading={sellerListings.isLoading}
              isError={sellerListings.isError}
              listings={listingItems}
              sellerId={seller.id}
            />
          </main>

          <aside className="space-y-4 lg:sticky lg:top-20 lg:self-start">
            <Card className="border-slate-200 bg-white">
              <CardHeader>
                <CardTitle className="text-xl">Əlaqə</CardTitle>
              </CardHeader>
              <CardContent className="space-y-4">
                <ContactLine icon={Phone} label="Telefon" value={phone} />
                <ContactLine
                  icon={MessageCircle}
                  label="WhatsApp"
                  value={seller.whatsappNumber}
                />
                <ContactLine icon={Mail} label="Email" value={seller.email} />
                <ContactLine icon={MapPin} label="Ünvan" value={address} />
                <ContactLine icon={Globe} label="Vebsayt" value={seller.websiteUrl} />

                <div className="grid gap-2 pt-2">
                  {phone ? (
                    <Button asChild className="h-11 bg-blue-700 text-white hover:bg-blue-800">
                      <a href={`tel:${phone}`}>
                        <Phone className="size-4" />
                        Zəng et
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
                  <Button disabled variant="outline" className="h-11">
                    <MessageCircle className="size-4" />
                    Mesaj yaz
                  </Button>
                </div>
              </CardContent>
            </Card>
          </aside>
        </div>
      </div>
    </div>
  )
}

function SellerListingsSection({
  isLoading,
  isError,
  listings,
  sellerId,
}: {
  isLoading: boolean
  isError: boolean
  listings: PublicListingCard[]
  sellerId: number
}) {
  if (isLoading) {
    return (
      <Card className="border-slate-200 bg-white">
        <CardHeader>
          <CardTitle className="text-xl">Satıcının elanları</CardTitle>
        </CardHeader>
        <CardContent>
          <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
            {Array.from({ length: 3 }).map((_, index) => (
              <Skeleton key={index} className="h-64 rounded-xl" />
            ))}
          </div>
        </CardContent>
      </Card>
    )
  }

  if (isError) {
    return (
      <InfoCard
        title="Satıcının elanları"
        text="Bu satıcının elanları ayrıca səhifədə göstəriləcək."
      />
    )
  }

  if (!Array.isArray(listings) || listings.length === 0) {
    return (
      <InfoCard
        title="Satıcının elanları"
        text="Bu satıcının aktiv elanı hələ görünmür."
      />
    )
  }

  return (
    <Card className="border-slate-200 bg-white">
      <CardHeader className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <CardTitle className="text-xl">Satıcının elanları</CardTitle>
        <Button asChild variant="outline" size="sm">
          <Link href={`/listings?sellerProfileId=${sellerId}`}>
            Bütün elanlara bax
          </Link>
        </Button>
      </CardHeader>
      <CardContent>
        <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
          {listings.map((listing) => (
            <ListingCard key={listing.id} listing={listing} />
          ))}
        </div>
      </CardContent>
    </Card>
  )
}

function SellerBrands({
  brands,
}: {
  brands: NonNullable<PublicSellerDetail["brands"]>
}) {
  const brandNames = brands
    .map((brand) => brand.brandName)
    .filter(Boolean) as string[]

  if (brandNames.length === 0) {
    return null
  }

  return (
    <Card className="border-slate-200 bg-white">
      <CardHeader>
        <CardTitle className="text-xl">Brendlər</CardTitle>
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

function SellerBranches({ branches }: { branches: PublicSellerBranch[] }) {
  if (branches.length === 0) {
    return null
  }

  return (
    <Card className="border-slate-200 bg-white">
      <CardHeader>
        <CardTitle className="text-xl">Filiallar</CardTitle>
      </CardHeader>
      <CardContent className="grid gap-3 sm:grid-cols-2">
        {branches.map((branch) => (
          <div
            key={branch.id ?? `${branch.name}-${branch.address}`}
            className="rounded-lg border border-slate-200 p-4"
          >
            <div className="flex items-start justify-between gap-3">
              <h3 className="font-semibold text-slate-950">
                {branch.name || "Filial"}
              </h3>
              {branch.isMain ? (
                <BadgeCheck className="size-4 shrink-0 text-emerald-700" />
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
}: {
  workingHours: PublicSellerWorkingHour[]
}) {
  const sortedHours = useMemo(
    () =>
      [...workingHours].sort(
        (a, b) => Number(a.dayOfWeek ?? 0) - Number(b.dayOfWeek ?? 0)
      ),
    [workingHours]
  )

  if (sortedHours.length === 0) {
    return null
  }

  return (
    <Card className="border-slate-200 bg-white">
      <CardHeader>
        <CardTitle className="text-xl">İş saatları</CardTitle>
      </CardHeader>
      <CardContent className="grid gap-2">
        {sortedHours.map((item) => (
          <div
            key={item.id ?? `${item.dayOfWeek}-${item.openTime}`}
            className="flex items-center justify-between gap-4 rounded-lg border border-slate-200 px-4 py-3 text-sm"
          >
            <span className="font-medium text-slate-700">
              {formatDayOfWeek(item.dayOfWeek)}
            </span>
            <span className="text-slate-600">
              {item.isClosed
                ? "Bağlıdır"
                : `${item.openTime || item.opensAt || "--"} - ${
                    item.closeTime || item.closesAt || "--"
                  }`}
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
    <Card className="border-slate-200 bg-white">
      <CardHeader>
        <CardTitle className="text-xl">{title}</CardTitle>
      </CardHeader>
      <CardContent>
        <div className="rounded-xl border border-dashed border-slate-200 px-5 py-10 text-center text-sm text-slate-500">
          {text}
        </div>
      </CardContent>
    </Card>
  )
}

function SellerLogo({ src, name }: { src?: string | null; name: string }) {
  if (!src) {
    return (
      <span className="flex size-24 shrink-0 items-center justify-center rounded-2xl border-4 border-white bg-blue-50 text-blue-700 shadow-sm">
        <Store className="size-10" />
      </span>
    )
  }

  return (
    <span
      role="img"
      aria-label={name}
      className="size-24 shrink-0 rounded-2xl border-4 border-white bg-slate-100 bg-cover bg-center shadow-sm"
      style={{ backgroundImage: `url("${src}")` }}
    />
  )
}

function SellerNotFound() {
  return (
    <div className="mx-auto max-w-4xl px-4 py-16 text-center sm:px-6 lg:px-8">
      <h1 className="text-2xl font-semibold text-slate-950">
        Satıcı tapılmadı.
      </h1>
      <p className="mt-3 text-slate-600">
        Satıcı profili silinmiş, bloklanmış və ya link dəyişmiş ola bilər.
      </p>
      <Button asChild className="mt-6 bg-blue-700 text-white hover:bg-blue-800">
        <Link href="/sellers">Satıcılara qayıt</Link>
      </Button>
    </div>
  )
}

function SellerDetailSkeleton() {
  return (
    <div className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
      <Skeleton className="h-72 rounded-xl" />
      <div className="mt-6 grid gap-6 lg:grid-cols-[minmax(0,1fr)_360px]">
        <div className="space-y-6">
          <Skeleton className="h-44 rounded-xl" />
          <Skeleton className="h-64 rounded-xl" />
        </div>
        <Skeleton className="h-80 rounded-xl" />
      </div>
    </div>
  )
}

function getSellerName(seller: PublicSellerDetail) {
  return (
    seller.displayName ||
    seller.storeName ||
    seller.companyName ||
    seller.name ||
    "Adsız satıcı"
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

function normalizePhone(value: string) {
  return value.replace(/[^\d]/g, "")
}

function formatDayOfWeek(value?: string | number | null) {
  const days = [
    "Bazar",
    "Bazar ertəsi",
    "Çərşənbə axşamı",
    "Çərşənbə",
    "Cümə axşamı",
    "Cümə",
    "Şənbə",
  ]
  const numeric = typeof value === "number" ? value : Number(value)

  if (Number.isInteger(numeric) && numeric >= 0 && numeric < days.length) {
    return days[numeric]
  }

  return value ? String(value) : "-"
}
