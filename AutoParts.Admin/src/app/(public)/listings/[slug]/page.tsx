"use client"

import Link from "next/link"
import { useMemo, useState } from "react"
import { useParams, usePathname, useRouter } from "next/navigation"
import {
  CalendarDays,
  ChevronLeft,
  ExternalLink,
  Eye,
  Flag,
  ImageIcon,
  MapPin,
  MessageCircle,
  Phone,
  Share2,
  ShieldCheck,
  Store,
  Tag,
  UserRound,
  Wrench,
} from "lucide-react"
import { toast } from "sonner"

import { FavoriteButton } from "@/components/public/favorite-button"
import { ListingCard } from "@/components/public/listing-card"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import { useStartListingConversation } from "@/features/messaging/hooks"
import {
  useListingDetailById,
  useListingDetailBySlug,
  useRelatedListings,
  useSameSellerListings,
} from "@/features/public-listings/hooks"
import type {
  PublicListingCard,
  PublicListingCompatibility,
  PublicListingDetail,
  PublicListingImage,
} from "@/features/public-listings/types"
import { useCurrentUser } from "@/features/public-auth/hooks"
import { formatDate, formatMoney } from "@/lib/format"
import { getApiBaseUrl } from "@/lib/runtime-config"
import { cn } from "@/lib/utils"

export default function PublicListingDetailPage() {
  const params = useParams<{ slug: string }>()
  const language = useCurrentLanguage()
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
          {t("listings.noResults", language)}
        </h1>
        <p className="mt-3 text-slate-600">
          {t("listings.noResultsCta", language)}
        </p>
        <Button asChild className="mt-6 bg-blue-700 text-white hover:bg-blue-800">
          <Link href="/listings">{t("listings.viewAll", language)}</Link>
        </Button>
      </div>
    )
  }

  return <ListingDetailView listing={query.data} />
}

function ListingDetailView({ listing }: { listing: PublicListingDetail }) {
  const language = useCurrentLanguage()
  const router = useRouter()
  const pathname = usePathname()
  const currentUserQuery = useCurrentUser(true)
  const startConversation = useStartListingConversation()
  const relatedQuery = useRelatedListings(listing.id, 4)
  const sameSellerQuery = useSameSellerListings(listing.id, 4)
  const [messageError, setMessageError] = useState<string | null>(null)
  const title = listing.title || listing.partName || t("listings.noName", language)
  const promotionBadges = getActivePromotionBadges(listing)

  async function handleStartConversation() {
    setMessageError(null)

    if (!currentUserQuery.data) {
      router.push(`/login?returnUrl=${encodeURIComponent(pathname || "/listings")}`)
      return
    }

    try {
      const conversation = await startConversation.mutateAsync({
        listingId: listing.id,
        initialMessage: t("contact.whatsappMessage", language, { listingTitle: title }),
      })
      router.push(`/account/messages/${conversation.id}`)
    } catch {
      setMessageError(t("errors.requestFailed", language))
    }
  }

  async function handleCopyLink() {
    const url = typeof window !== "undefined" ? window.location.href : ""
    try {
      if (navigator.clipboard && url) {
        await navigator.clipboard.writeText(url)
      }
      toast.success(t("common.linkCopied", language))
    } catch {
      toast.info(url || t("common.copyLink", language))
    }
  }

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
          <span className="max-w-sm truncate text-slate-700">{title}</span>
        </nav>

        <Link
          href="/listings"
          className="mb-5 inline-flex items-center gap-2 text-sm font-medium text-slate-600 hover:text-blue-700"
        >
          <ChevronLeft className="size-4" />
          {t("listings.viewAll", language)}
        </Link>

        <div className="grid gap-6 lg:grid-cols-[minmax(0,1fr)_380px]">
          <div className="space-y-6">
            <ListingGallery listing={listing} title={title} />

            <Card className="border-slate-200 bg-white">
              <CardContent className="space-y-5 p-5">
                <div className="flex flex-wrap gap-2">
                  {promotionBadges.map((badge) => (
                    <PromotionBadge key={badge} value={badge} />
                  ))}
                  <Badge className="bg-slate-100 text-slate-700">
                    {listing.partCategoryName || t("common.category", language)}
                  </Badge>
                </div>
                <div className="grid gap-3 lg:hidden">
                  <h1 className="break-words text-3xl font-bold tracking-normal text-slate-950">
                    {title}
                  </h1>
                  <p className="text-3xl font-bold text-blue-700">
                    {formatMoney(listing.price, listing.currencyCode)}
                  </p>
                </div>
                <ListingFacts listing={listing} />
              </CardContent>
            </Card>

            <Card className="border-slate-200 bg-white">
              <CardHeader>
                <CardTitle className="text-xl">{t("listingDetail.description", language)}</CardTitle>
              </CardHeader>
              <CardContent>
                <p className="whitespace-pre-line leading-7 text-slate-700">
                  {listing.description || t("common.empty", language)}
                </p>
              </CardContent>
            </Card>

            <CompatibilitySection listing={listing} />

            <ListingRail
              title={t(
                normalizeSellerKind(listing.sellerType) === "Store"
                  ? "listingDetail.storeOtherListings"
                  : normalizeSellerKind(listing.sellerType) === "Individual"
                    ? "listingDetail.individualOtherListings"
                    : "listingDetail.sameSellerListings",
                language
              )}
              listings={sameSellerQuery.data ?? []}
              isLoading={sameSellerQuery.isLoading}
              railKey="same-seller"
            />
            <ListingRail
              title={t("listingDetail.relatedListings", language)}
              listings={relatedQuery.data ?? []}
              isLoading={relatedQuery.isLoading}
              railKey="related"
            />
          </div>

          <aside className="space-y-4 lg:sticky lg:top-20 lg:self-start">
            <Card className="border-slate-200 bg-white">
              <CardContent className="space-y-5 p-5">
                <div className="flex flex-wrap gap-2">
                  {promotionBadges.map((badge) => (
                    <PromotionBadge key={badge} value={badge} />
                  ))}
                </div>
                <div>
                  <h1 className="hidden break-words text-2xl font-semibold tracking-normal text-slate-950 lg:block">
                    {title}
                  </h1>
                  <p className="mt-3 hidden text-3xl font-semibold text-blue-700 lg:block">
                    {formatMoney(listing.price, listing.currencyCode)}
                  </p>
                </div>
                <div className="grid grid-cols-2 gap-2">
                  <FavoriteButton listingId={listing.id} checkStatus />
                  <Button type="button" variant="outline" onClick={() => void handleCopyLink()}>
                    <Share2 className="size-4" />
                    {t("common.share", language)}
                  </Button>
                </div>
                <Button
                  type="button"
                  variant="outline"
                  className="w-full justify-center"
                  onClick={() => toast.info(t("reports.reportListing", language))}
                >
                  <Flag className="size-4" />
                  {t("reports.reportListing", language)}
                </Button>
                <div className="grid gap-3 text-sm text-slate-600">
                  <DetailLine icon={MapPin} label={listing.cityName || "-"} />
                  <DetailLine icon={CalendarDays} label={formatDate(listing.createdAt)} />
                  <DetailLine
                    icon={Eye}
                    label={
                      typeof listing.viewCount === "number"
                        ? String(listing.viewCount)
                        : t("common.empty", language)
                    }
                  />
                </div>
              </CardContent>
            </Card>

            <ListingContactCard
              listing={listing}
              title={title}
              messagePending={startConversation.isPending || currentUserQuery.isLoading}
              messageError={messageError}
              onMessage={() => void handleStartConversation()}
            />
          </aside>
        </div>
      </div>
    </div>
  )
}

function ListingContactCard({
  listing,
  title,
  messagePending,
  messageError,
  onMessage,
}: {
  listing: PublicListingDetail
  title: string
  messagePending: boolean
  messageError: string | null
  onMessage: () => void
}) {
  const language = useCurrentLanguage()
  const [phoneRevealed, setPhoneRevealed] = useState(false)
  const contact = resolveContact(listing, language)
  const whatsappHref = contact.whatsapp
    ? buildWhatsappHref(contact.whatsapp, t("contact.whatsappMessage", language, { listingTitle: title }))
    : null
  const Icon = contact.kind === "Store" ? Store : UserRound

  return (
    <Card className="border-slate-200 bg-white">
      <CardContent className="space-y-4 p-5">
        <div className="flex min-w-0 items-start gap-3">
          <span
            className="flex size-12 shrink-0 items-center justify-center rounded-xl bg-blue-50 bg-cover bg-center text-blue-700 ring-1 ring-blue-100"
            style={contact.logoUrl ? { backgroundImage: `url("${resolveImageUrl(contact.logoUrl)}")` } : undefined}
          >
            {contact.logoUrl ? null : <Icon className="size-6" />}
          </span>
          <div className="min-w-0">
            <p className="text-xs font-bold uppercase text-blue-700">
              {contact.heading}
            </p>
            {contact.profileHref ? (
              <Link
                href={contact.profileHref}
                className="mt-1 line-clamp-2 break-words font-semibold text-slate-950 hover:text-blue-700"
              >
                {contact.name}
              </Link>
            ) : (
              <h2 className="mt-1 line-clamp-2 break-words font-semibold text-slate-950">
                {contact.name}
              </h2>
            )}
            <p className="mt-1 flex min-w-0 items-center gap-1 text-sm text-slate-500">
              <MapPin className="size-3.5 shrink-0" />
              <span className="truncate">{contact.city || "-"}</span>
            </p>
            {contact.verified ? (
              <p className="mt-2 inline-flex items-center gap-1 text-sm font-medium text-emerald-700">
                <ShieldCheck className="size-4" />
                {t("contact.verifiedStore", language)}
              </p>
            ) : null}
            {listing.seller?.isStorePremium?<Badge className="mt-2 bg-violet-700 text-white">{listing.seller.storeBadgeLabel||"Premium mağaza"}</Badge>:null}
          </div>
        </div>

        <div className="grid gap-2">
          {contact.phone ? (
            phoneRevealed ? (
              <Button asChild className="h-11 min-w-0 bg-blue-700 text-white hover:bg-blue-800">
                <a href={`tel:${toTelHref(contact.phone)}`} className="min-w-0">
                  <Phone className="size-4 shrink-0" />
                  <span className="truncate">{contact.phone}</span>
                </a>
              </Button>
            ) : (
              <Button
                type="button"
                className="h-11 bg-blue-700 text-white hover:bg-blue-800"
                onClick={() => setPhoneRevealed(true)}
              >
                <Phone className="size-4" />
                {contact.maskedPhone || t("contact.showNumber", language)}
              </Button>
            )
          ) : (
            <div className="rounded-lg border border-dashed border-slate-200 px-3 py-2 text-sm text-slate-500">
              {t("contact.noPhone", language)}
            </div>
          )}
          {phoneRevealed && contact.phone ? (
            <Button asChild variant="outline" className="h-11">
              <a href={`tel:${toTelHref(contact.phone)}`}>
                <Phone className="size-4" />
                {t("contact.call", language)}
              </a>
            </Button>
          ) : null}
          {whatsappHref ? (
            <Button asChild variant="outline" className="h-11 border-emerald-200 text-emerald-700 hover:bg-emerald-50">
              <a href={whatsappHref} target="_blank" rel="noreferrer">
                <MessageCircle className="size-4" />
                {t("contact.whatsapp", language)}
              </a>
            </Button>
          ) : null}
          <Button
            type="button"
            variant="outline"
            className="h-11"
            onClick={onMessage}
            disabled={messagePending}
          >
            <MessageCircle className="size-4" />
            {t("contact.message", language)}
          </Button>
          {contact.publicStoreHref ? (
            <Button asChild variant="outline" className="h-11">
              <Link href={contact.publicStoreHref}>
                <Store className="size-4" />
                {t("contact.publicStore", language)}
              </Link>
            </Button>
          ) : null}
          {contact.mapsHref ? (
            <Button asChild variant="outline" className="h-11">
              <a href={contact.mapsHref} target="_blank" rel="noreferrer">
                <ExternalLink className="size-4" />
                Google Maps-də aç
              </a>
            </Button>
          ) : null}
          {contact.profileHref ? (
            <Button asChild variant="outline" className="h-11">
              <Link href={contact.profileHref}>
                <UserRound className="size-4" />
                {t("seller.allListings", language)}
              </Link>
            </Button>
          ) : null}
        </div>
        {messageError ? (
          <p className="text-sm font-medium text-rose-600">{messageError}</p>
        ) : null}
      </CardContent>
    </Card>
  )
}

function ListingFacts({ listing }: { listing: PublicListingDetail }) {
  const language = useCurrentLanguage()
  const facts = [
    { icon: MapPin, label: t("common.city", language), value: listing.cityName },
    { icon: CalendarDays, label: t("common.date", language), value: formatDate(listing.createdAt) },
    { icon: Wrench, label: t("listingDetail.fitment", language), value: formatFitment(listing) },
    { icon: Tag, label: t("listingDetail.codes", language), value: formatCodes(listing) },
  ].filter((item) => item.value)

  return (
    <div className="grid gap-3 sm:grid-cols-2">
      {facts.map(({ icon: Icon, label, value }) => (
        <div key={label} className="flex min-w-0 items-start gap-3 rounded-lg bg-slate-50 p-3">
          <Icon className="mt-0.5 size-4 shrink-0 text-blue-700" />
          <div className="min-w-0">
            <p className="text-xs font-medium text-slate-500">{label}</p>
            <p className="mt-1 break-words text-sm font-semibold text-slate-900">{value}</p>
          </div>
        </div>
      ))}
    </div>
  )
}

function ListingRail({
  title,
  listings,
  isLoading,
  railKey,
}: {
  title: string
  listings: PublicListingCard[]
  isLoading: boolean
  railKey: string
}) {
  if (isLoading) {
    return (
      <Card className="border-slate-200 bg-white">
        <CardHeader>
          <CardTitle className="text-xl">{title}</CardTitle>
        </CardHeader>
        <CardContent className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
          {Array.from({ length: 4 }).map((_, index) => (
            <Skeleton key={`${railKey}-skeleton-${index}`} className="h-72 rounded-lg" />
          ))}
        </CardContent>
      </Card>
    )
  }

  if (listings.length === 0) {
    return null
  }

  return (
    <Card className="border-slate-200 bg-white">
      <CardHeader>
        <CardTitle className="text-xl">{title}</CardTitle>
      </CardHeader>
      <CardContent className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        {listings.map((item) => (
          <ListingCard key={`${railKey}-${item.id}`} listing={item} />
        ))}
      </CardContent>
    </Card>
  )
}

function ListingGallery({
  listing,
  title,
}: {
  listing: PublicListingDetail
  title: string
}) {
  const language = useCurrentLanguage()
  const images = useMemo(() => getGalleryImages(listing), [listing])
  const [selectedImage, setSelectedImage] = useState(images[0])

  if (!selectedImage) {
    return (
      <div className="flex aspect-[4/3] flex-col items-center justify-center gap-2 rounded-lg border border-dashed border-slate-200 bg-white text-slate-400">
        <ImageIcon className="size-8" />
        {t("common.noImage", language)}
      </div>
    )
  }

  return (
    <div className="space-y-3">
      <div
        role="img"
        aria-label={title}
        className="aspect-[4/3] rounded-lg border border-slate-200 bg-slate-100 bg-cover bg-center"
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
              aria-label={t("common.show", language)}
            />
          ))}
        </div>
      ) : null}
    </div>
  )
}

function CompatibilitySection({ listing }: { listing: PublicListingDetail }) {
  const compatibilityRows = getCompatibilityRows(listing)
  const oemValues = uniqueCodes([
    ...(listing.oemNumbers ?? []),
    ...(listing.oemCode ? splitCodes(listing.oemCode) : []),
  ])
  const alternativeValues = uniqueCodes([
    ...(listing.alternativePartNumbers ?? []),
    ...(listing.alternativeNumbers ?? []),
    ...(listing.alternativeCode ? splitCodes(listing.alternativeCode) : []),
  ])

  return (
    <div className="space-y-6">
      <Card className="border-slate-200 bg-white">
        <CardHeader>
          <CardTitle className="text-xl">Bu ehtiyat hissəsi hansı avtomobilə uyğundur?</CardTitle>
        </CardHeader>
        <CardContent>
          {compatibilityRows.length > 0 ? (
            <CompatibilityRows rows={compatibilityRows} listing={listing} />
          ) : (
            <EmptyDetailState text="Uyğunluq məlumatı tam qeyd olunmayıb." />
          )}
        </CardContent>
      </Card>

      <Card className="border-slate-200 bg-white">
        <CardHeader>
          <CardTitle className="text-xl">OEM və alternativ kodlar</CardTitle>
        </CardHeader>
        <CardContent>
          {oemValues.length > 0 || alternativeValues.length > 0 ? (
            <div className="grid gap-4 sm:grid-cols-2">
              <CodeList title="OEM nömrələri" values={oemValues} />
              <CodeList title="Alternativ / əvəzləyici kodlar" values={alternativeValues} />
            </div>
          ) : (
            <EmptyDetailState text="Kod məlumatı qeyd olunmayıb." />
          )}
        </CardContent>
      </Card>
    </div>
  )
}

function CodeList({ title, values }: { title: string; values: string[] }) {
  return (
    <div className="min-w-0 rounded-lg border border-slate-200 bg-slate-50 p-4">
      <h3 className="text-sm font-semibold text-slate-800">{title}</h3>
      {values.length > 0 ? (
        <ul className="mt-3 grid gap-2">
          {values.map((item) => (
            <li
              key={item.toLocaleLowerCase()}
              className="min-w-0 overflow-hidden rounded-md border border-slate-200 bg-white px-3 py-2 font-mono text-sm text-slate-700"
              title={item}
            >
              <span className="block break-all">{item}</span>
            </li>
          ))}
        </ul>
      ) : (
        <p className="mt-3 text-sm text-slate-500">Qeyd olunmayıb.</p>
      )}
    </div>
  )
}

const compatibilityLabels = [
  ["brandName", "Marka"],
  ["carModelName", "Model"],
  ["carGenerationName", "Nəsil"],
  ["bodyCode", "Kuzov"],
  ["engineCode", "Motor"],
] as const

function CompatibilityRows({
  rows,
  listing,
}: {
  rows: PublicListingCompatibility[]
  listing: PublicListingDetail
}) {
  return (
    <div className="grid gap-3">
      {rows.map((row) => {
        const cells = getCompatibilityCells(row, listing)
        const rowKey = cells.map((cell) => `${cell.label}:${cell.value}`).join("|")

        return (
          <dl
            key={rowKey}
            className="grid gap-3 rounded-lg border border-slate-200 bg-slate-50 p-4 sm:grid-cols-2 lg:grid-cols-3"
          >
            {cells.map((cell) => (
              <div key={cell.label} className="min-w-0">
                <dt className="text-xs font-medium uppercase tracking-wide text-slate-500">
                  {cell.label}
                </dt>
                <dd className="mt-1 break-words text-sm font-medium text-slate-800">
                  {cell.value}
                </dd>
              </div>
            ))}
          </dl>
        )
      })}
    </div>
  )
}

function getCompatibilityCells(
  row: PublicListingCompatibility,
  listing: PublicListingDetail
) {
  const cells: Array<{ label: string; value: string }> = compatibilityLabels
    .map(([field, label]) => ({ label, value: cleanValue(row[field]) }))
    .filter((cell) => Boolean(cell.value))
  const yearRange = formatYearRange(row.yearFrom, row.yearTo)
  const category = [listing.partCategoryName, listing.partSubCategoryName]
    .map(cleanValue)
    .filter(Boolean)
    .join(" / ")

  if (yearRange) cells.push({ label: "İl aralığı", value: yearRange })
  if (category) cells.push({ label: "Kateqoriya", value: category })

  return cells
}

function getCompatibilityRows(listing: PublicListingDetail) {
  const structuredRows = (listing.compatibilities ?? []).filter(hasCompatibilityValue)
  const legacyRow: PublicListingCompatibility = {
    brandId: listing.brandId,
    brandName: listing.brandName,
    carModelId: listing.carModelId,
    carModelName: listing.carModelName,
    carGenerationId: listing.carGenerationId,
    carGenerationName: listing.carGenerationName,
    bodyCodeId: listing.bodyCodeId,
    bodyCode: listing.bodyCode,
    engineCodeId: listing.engineCodeId,
    engineCode: listing.engineCode,
    yearFrom: listing.yearFrom,
    yearTo: listing.yearTo,
  }
  const rows = structuredRows.length > 0
    ? structuredRows
    : hasCompatibilityValue(legacyRow) || listing.partCategoryName || listing.partSubCategoryName
      ? [legacyRow]
      : []
  const seen = new Set<string>()

  return rows.filter((row) => {
    const key = compatibilityKey(row, listing)
    if (seen.has(key)) return false
    seen.add(key)
    return true
  })
}

function hasCompatibilityValue(item: PublicListingCompatibility) {
  return Boolean(
    item.brandName ||
      item.carModelName ||
      item.carGenerationName ||
      item.bodyCode ||
      item.engineCode ||
      item.yearFrom ||
      item.yearTo
  )
}

function compatibilityKey(
  row: PublicListingCompatibility,
  listing: PublicListingDetail
) {
  return getCompatibilityCells(row, listing)
    .map((cell) => `${cell.label}:${cell.value.toLocaleLowerCase()}`)
    .join("|")
}

function uniqueCodes(values: Array<string | null | undefined>) {
  const seen = new Set<string>()

  return values.flatMap(splitCodes).filter((value) => {
    const key = value.toLocaleLowerCase()
    if (seen.has(key)) return false
    seen.add(key)
    return true
  })
}

function splitCodes(value?: string | null) {
  return (value ?? "")
    .split(/[,;\n]+/)
    .map((item) => item.trim())
    .filter(Boolean)
}

function cleanValue(value?: string | null) {
  return value?.trim() || ""
}

function EmptyDetailState({ text }: { text: string }) {
  return (
    <p className="rounded-lg border border-dashed border-slate-200 bg-slate-50 px-4 py-5 text-sm text-slate-500">
      {text}
    </p>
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
    <span className="flex min-w-0 items-center gap-2">
      <Icon className="size-4 shrink-0 text-slate-400" />
      <span className="truncate">{label}</span>
    </span>
  )
}

function ListingDetailSkeleton() {
  return (
    <div className="mx-auto grid max-w-7xl gap-6 px-4 py-8 sm:px-6 lg:grid-cols-[minmax(0,1fr)_380px] lg:px-8">
      <Skeleton className="aspect-[4/3] rounded-lg" />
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

function resolveContact(
  listing: PublicListingDetail,
  language: ReturnType<typeof useCurrentLanguage>
) {
  const kind = normalizeSellerKind(listing.sellerType)
  const isStore = kind === "Store"
  const sellerSlug = listing.sellerSlug || listing.seller?.sellerSlug
  const sellerProfileId =
    listing.sellerProfileId ?? listing.sellerId ?? listing.seller?.sellerProfileId
  const publicStoreHref = isStore
    ? sellerSlug
      ? `/sellers/${sellerSlug}`
      : sellerProfileId
        ? `/sellers/${sellerProfileId}`
        : null
    : null
  const individualSellerHref =
    kind === "Individual" && listing.individualSellerSlug
      ? `/individual-sellers/${listing.individualSellerSlug}`
      : null
  const mapsHref = isStore
    ? buildGoogleMapsHref(listing.sellerLatitude, listing.sellerLongitude)
    : null
  const phone =
    listing.contactPhone ||
    (listing.contact?.showPhone ? listing.contact.phoneNumber : null)
  const whatsapp =
    listing.whatsappNumber ||
    listing.contactWhatsApp ||
    (listing.contact?.showWhatsApp ? listing.contact.whatsAppNumber : null) ||
    (listing.canOpenWhatsapp ? phone : null)

  return {
    kind,
    heading: isStore
      ? t("contact.store", language)
      : kind === "Guest"
        ? t("contact.guestListing", language)
        : t("contact.individualSeller", language),
    name:
      listing.sellerDisplayName ||
      listing.contactName ||
      listing.contact?.contactName ||
      listing.seller?.sellerName ||
      listing.sellerName ||
      (isStore ? t("contact.store", language) : t("contact.seller", language)),
    city: listing.sellerCityName || listing.cityName,
    logoUrl: listing.sellerLogoUrl || listing.seller?.sellerLogoUrl,
    verified: listing.isVerifiedSeller || listing.seller?.isVerified,
    phone,
    maskedPhone: listing.contactPhoneMasked,
    whatsapp,
    profileHref: publicStoreHref || individualSellerHref,
    publicStoreHref,
    mapsHref,
  }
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

function normalizeSellerKind(value?: string | null) {
  const normalized = (value ?? "").trim().toLowerCase()
  if (normalized === "store") return "Store"
  if (normalized === "guest") return "Guest"
  return "Individual"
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
  if (a.isMain && !b.isMain) return -1
  if (!a.isMain && b.isMain) return 1
  return (a.displayOrder ?? 0) - (b.displayOrder ?? 0)
}

function resolveImageUrl(value?: string | null) {
  if (!value?.trim()) {
    return ""
  }

  if (/^https?:\/\//i.test(value)) {
    return value
  }

  const baseUrl = getApiBaseUrl()
  return `${baseUrl.replace(/\/$/, "")}/${value.replace(/^\//, "")}`
}

function toTelHref(value: string) {
  return value.replace(/[^\d+]/g, "")
}

function normalizeWhatsappNumber(value: string) {
  const digits = value.replace(/[^\d]/g, "")
  if (digits.startsWith("994")) return digits
  if (digits.startsWith("0") && digits.length === 10) return `994${digits.slice(1)}`
  return digits
}

function buildWhatsappHref(value: string, message: string) {
  return `https://wa.me/${normalizeWhatsappNumber(value)}?text=${encodeURIComponent(message)}`
}

function formatYearRange(yearFrom?: number | null, yearTo?: number | null) {
  if (yearFrom && yearTo) {
    return `${yearFrom}-${yearTo}`
  }

  return yearFrom || yearTo ? String(yearFrom ?? yearTo) : null
}

function formatFitment(listing: PublicListingDetail) {
  return [
    listing.brandName,
    listing.carModelName,
    listing.carGenerationName,
    listing.bodyCode,
    listing.engineCode,
    formatYearRange(listing.yearFrom, listing.yearTo),
  ]
    .filter(Boolean)
    .join(" / ")
}

function formatCodes(listing: PublicListingDetail) {
  return uniqueCodes([
    ...(listing.oemNumbers ?? []),
    ...(listing.oemCode ? [listing.oemCode] : []),
    ...(listing.alternativePartNumbers ?? []),
    ...(listing.alternativeNumbers ?? []),
    ...(listing.alternativeCode ? [listing.alternativeCode] : []),
  ])
    .slice(0, 4)
    .join(" / ")
}

function getActivePromotionBadges(listing: PublicListingDetail) {
  const badges = new Set<string>()

  ;(listing.activePromotionTypes ?? []).forEach((type) => {
    const normalized = type.trim().toLowerCase()
    if (normalized === "premium") badges.add("Premium")
    else if (normalized === "vip") badges.add("VIP")
    else if (normalized === "featured") badges.add("Featured")
    else if (normalized === "searchboost" || normalized === "bump") badges.add("SearchBoost")
  })

  return ["Premium", "VIP", "Featured", "SearchBoost"].filter((badge) => badges.has(badge)).filter((badge) => badge !== "VIP" || !badges.has("Premium")).slice(0, 2)
}

function PromotionBadge({ value }: { value: string }) {
  const language = useCurrentLanguage()

  if (value === "Premium") return <Badge className="bg-violet-700 text-white">Premium</Badge>

  if (value === "VIP") {
    return (
      <Badge className="bg-amber-100 text-amber-800">
        {t("promotions.vip", language)}
      </Badge>
    )
  }

  if (value === "SearchBoost") {
    return (
      <Badge className="bg-emerald-100 text-emerald-800">
        {t("promotions.searchBoost", language)}
      </Badge>
    )
  }

  return (
    <Badge className="bg-blue-100 text-blue-800">
      {t("listings.selected", language)}
    </Badge>
  )
}
