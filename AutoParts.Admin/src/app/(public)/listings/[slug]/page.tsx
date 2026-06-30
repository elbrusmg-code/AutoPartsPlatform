"use client"

import Link from "next/link"
import { useMemo, useState } from "react"
import { useParams } from "next/navigation"
import {
  CalendarDays,
  ChevronLeft,
  Eye,
  MapPin,
  MessageCircle,
  Phone,
  ShieldCheck,
  Store,
} from "lucide-react"

import { FavoriteButton } from "@/components/public/favorite-button"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import {
  useListingDetailById,
  useListingDetailBySlug,
} from "@/features/public-listings/hooks"
import type { PublicListingDetail, PublicListingImage } from "@/features/public-listings/types"
import { formatDate, formatMoney } from "@/lib/format"
import { cn } from "@/lib/utils"

export default function PublicListingDetailPage() {
  const params = useParams<{ slug: string }>()
  const slug = decodeURIComponent(params.slug ?? "")
  const numericId = /^\d+$/.test(slug) ? Number(slug) : undefined
  const slugQuery = useListingDetailBySlug(numericId ? "" : slug)
  const idQuery = useListingDetailById(numericId)
  const query = numericId ? idQuery : slugQuery

  if (query.isLoading) {
    return <ListingDetailSkeleton />
  }

  if (query.isError || !query.data) {
    return (
      <div className="mx-auto max-w-4xl px-4 py-16 text-center sm:px-6 lg:px-8">
        <h1 className="text-2xl font-semibold text-slate-950">
          Elan tapılmadı
        </h1>
        <p className="mt-3 text-slate-600">
          Elan silinmiş, bloklanmış və ya link dəyişmiş ola bilər.
        </p>
        <Button asChild className="mt-6 bg-blue-700 text-white hover:bg-blue-800">
          <Link href="/listings">Elanlara qayıt</Link>
        </Button>
      </div>
    )
  }

  return <ListingDetailView listing={query.data} />
}

function ListingDetailView({ listing }: { listing: PublicListingDetail }) {
  const title = listing.title || listing.partName || "Adsız elan"
  const sellerName = listing.seller?.sellerName || listing.sellerName || "Satıcı"
  const sellerType = listing.seller?.sellerTypeName
  const sellerSlug = listing.seller?.sellerSlug
  const sellerProfileId =
    listing.sellerProfileId ?? listing.sellerId ?? listing.seller?.sellerProfileId
  const sellerHref = sellerSlug
    ? `/sellers/${sellerSlug}`
    : sellerProfileId
      ? `/sellers/${sellerProfileId}`
      : null
  const phone =
    listing.contactPhone || listing.sellerPhone || listing.contact?.phoneNumber
  const whatsApp =
    listing.contactWhatsApp || listing.contact?.whatsAppNumber || phone

  return (
    <div className="bg-slate-50">
      <div className="mx-auto max-w-7xl px-4 py-6 sm:px-6 lg:px-8">
        <nav className="mb-5 flex flex-wrap items-center gap-2 text-sm text-slate-500">
          <Link href="/" className="hover:text-blue-700">
            Ana səhifə
          </Link>
          <span>/</span>
          <Link href="/listings" className="hover:text-blue-700">
            Elanlar
          </Link>
          <span>/</span>
          <span className="max-w-sm truncate text-slate-700">{title}</span>
        </nav>

        <Link
          href="/listings"
          className="mb-5 inline-flex items-center gap-2 text-sm font-medium text-slate-600 hover:text-blue-700"
        >
          <ChevronLeft className="size-4" />
          Elanlara qayıt
        </Link>

        <div className="grid gap-6 lg:grid-cols-[minmax(0,1fr)_380px]">
          <div className="space-y-6">
            <ListingGallery listing={listing} title={title} />

            <Card className="border-slate-200 bg-white">
              <CardHeader>
                <CardTitle className="text-xl">Təsvir</CardTitle>
              </CardHeader>
              <CardContent>
                <p className="whitespace-pre-line leading-7 text-slate-700">
                  {listing.description || "Bu elan üçün əlavə təsvir daxil edilməyib."}
                </p>
              </CardContent>
            </Card>

            <CompatibilitySection listing={listing} />
          </div>

          <aside className="space-y-4 lg:sticky lg:top-20 lg:self-start">
            <Card className="border-slate-200 bg-white">
              <CardContent className="space-y-5 p-5">
                <div className="flex flex-wrap gap-2">
                  {listing.isVip ? (
                    <Badge className="bg-amber-100 text-amber-800">VIP</Badge>
                  ) : null}
                  {listing.isFeatured ? (
                    <Badge className="bg-blue-100 text-blue-800">Seçilmiş</Badge>
                  ) : null}
                </div>
                <div>
                  <h1 className="text-2xl font-semibold tracking-normal text-slate-950">
                    {title}
                  </h1>
                  <p className="mt-3 text-3xl font-semibold text-blue-700">
                    {formatMoney(listing.price, listing.currencyCode)}
                  </p>
                </div>
                <FavoriteButton listingId={listing.id} checkStatus />
                <div className="grid gap-3 text-sm text-slate-600">
                  <DetailLine icon={MapPin} label={listing.cityName || "-"} />
                  <DetailLine icon={CalendarDays} label={formatDate(listing.createdAt)} />
                  <DetailLine
                    icon={Eye}
                    label={
                      typeof listing.viewCount === "number"
                        ? `${listing.viewCount} baxış`
                        : "Baxış statistikası yoxdur"
                    }
                  />
                </div>
                <div className="grid gap-2">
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
                  <Button asChild variant="outline" className="h-11">
                    <Link href="#">
                      <MessageCircle className="size-4" />
                      Mesaj yaz
                    </Link>
                  </Button>
                </div>
              </CardContent>
            </Card>

            <Card className="border-slate-200 bg-white">
              <CardContent className="p-5">
                <div className="flex items-start gap-3">
                  <span className="flex size-12 items-center justify-center rounded-xl bg-blue-50 text-blue-700">
                    <Store className="size-6" />
                  </span>
                  <div className="min-w-0">
                    <h2 className="truncate font-semibold text-slate-950">
                      {sellerName}
                    </h2>
                    <p className="mt-1 text-sm text-slate-500">
                      {sellerType || "Satıcı"} · {listing.cityName || "-"}
                    </p>
                    {listing.seller?.isVerified ? (
                      <p className="mt-2 inline-flex items-center gap-1 text-sm font-medium text-emerald-700">
                        <ShieldCheck className="size-4" />
                        Yoxlanılmış satıcı
                      </p>
                    ) : null}
                  </div>
                </div>
                {sellerHref ? (
                  <Button asChild variant="outline" className="mt-5 w-full">
                    <Link href={sellerHref}>Satıcı səhifəsi</Link>
                  </Button>
                ) : (
                  <Button disabled variant="outline" className="mt-5 w-full">
                    Satıcı səhifəsi
                  </Button>
                )}
              </CardContent>
            </Card>
          </aside>
        </div>
      </div>
    </div>
  )
}

function ListingGallery({
  listing,
  title,
}: {
  listing: PublicListingDetail
  title: string
}) {
  const images = useMemo(() => getGalleryImages(listing), [listing])
  const [selectedImage, setSelectedImage] = useState(images[0])

  if (!selectedImage) {
    return (
      <div className="flex aspect-[4/3] items-center justify-center rounded-2xl border border-dashed border-slate-200 bg-white text-slate-400">
        Şəkil yoxdur
      </div>
    )
  }

  return (
    <div className="space-y-3">
      <div
        role="img"
        aria-label={title}
        className="aspect-[4/3] rounded-2xl border border-slate-200 bg-slate-100 bg-cover bg-center"
        style={{ backgroundImage: `url("${resolveImageUrl(selectedImage)}")` }}
      />
      {images.length > 1 ? (
        <div className="grid grid-cols-5 gap-2">
          {images.map((image) => (
            <button
              key={image}
              type="button"
              onClick={() => setSelectedImage(image)}
              className={cn(
                "aspect-square rounded-lg border bg-slate-100 bg-cover bg-center",
                image === selectedImage ? "border-blue-500" : "border-slate-200"
              )}
              style={{ backgroundImage: `url("${resolveImageUrl(image)}")` }}
              aria-label="Şəkli seç"
            />
          ))}
        </div>
      ) : null}
    </div>
  )
}

function CompatibilitySection({ listing }: { listing: PublicListingDetail }) {
  const specs = [
    listing.brandName,
    listing.carModelName,
    listing.carGenerationName,
    listing.bodyCode,
    listing.engineCode,
    listing.partCategoryName,
    listing.partSubCategoryName,
  ].filter(Boolean)
  const oemValues = [
    ...(listing.oemNumbers ?? []),
    ...(listing.alternativeNumbers ?? []),
    ...(listing.compatibility ?? []),
  ]

  if (specs.length === 0 && oemValues.length === 0) {
    return null
  }

  return (
    <Card className="border-slate-200 bg-white">
      <CardHeader>
        <CardTitle className="text-xl">Uyğunluq və OEM</CardTitle>
      </CardHeader>
      <CardContent className="space-y-4">
        {specs.length > 0 ? (
          <div className="flex flex-wrap gap-2">
            {specs.map((item) => (
              <Badge key={item} variant="secondary" className="text-slate-700">
                {item}
              </Badge>
            ))}
          </div>
        ) : null}
        {oemValues.length > 0 ? (
          <div className="grid gap-2 text-sm text-slate-600">
            {oemValues.map((item) => (
              <span key={item}>{item}</span>
            ))}
          </div>
        ) : null}
      </CardContent>
    </Card>
  )
}

function DetailLine({
  icon: Icon,
  label,
}: {
  icon: typeof MapPin
  label: string
}) {
  return (
    <span className="flex items-center gap-2">
      <Icon className="size-4 text-slate-400" />
      {label}
    </span>
  )
}

function ListingDetailSkeleton() {
  return (
    <div className="mx-auto grid max-w-7xl gap-6 px-4 py-8 sm:px-6 lg:grid-cols-[minmax(0,1fr)_380px] lg:px-8">
      <Skeleton className="aspect-[4/3] rounded-2xl" />
      <Card className="border-slate-200">
        <CardContent className="space-y-4 p-5">
          <Skeleton className="h-8 w-4/5" />
          <Skeleton className="h-9 w-1/2" />
          <Skeleton className="h-11 w-full" />
          <Skeleton className="h-11 w-full" />
        </CardContent>
      </Card>
    </div>
  )
}

function getGalleryImages(listing: PublicListingDetail) {
  const images = (listing.images ?? [])
    .sort(sortImages)
    .map((image) => image.imageUrl || image.url)
    .filter(Boolean) as string[]

  if (listing.mainImageUrl && !images.includes(listing.mainImageUrl)) {
    return [listing.mainImageUrl, ...images]
  }

  return images
}

function sortImages(a: PublicListingImage, b: PublicListingImage) {
  if (a.isMain && !b.isMain) {
    return -1
  }

  if (!a.isMain && b.isMain) {
    return 1
  }

  return (a.displayOrder ?? 0) - (b.displayOrder ?? 0)
}

function resolveImageUrl(value?: string | null) {
  if (!value?.trim()) {
    return ""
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
