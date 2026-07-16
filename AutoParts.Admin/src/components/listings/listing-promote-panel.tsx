"use client"

import Link from "next/link"
import { useMemo, useState } from "react"
import { ArrowLeft, BadgeCheck, Loader2, Rocket, Star } from "lucide-react"
import { useQueryClient } from "@tanstack/react-query"
import { useRouter } from "next/navigation"
import { toast } from "sonner"

import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import type { UiLanguage } from "@/features/language/types"
import {
  listingManagementKeys,
  useMyListingDetail,
} from "@/features/listing-management/hooks"
import type { ListingPromotionSummary } from "@/features/listing-management/types"
import {
  promotionKeys,
  useCreateListingPromotion,
  usePromotionPackages,
  useMyPromotionCredits,
  useManualBumpListing,
  useMyAutoBumps,
} from "@/features/promotions/hooks"
import type { PromotionPackage } from "@/features/promotions/types"
import { sellerDashboardKeys } from "@/features/seller-dashboard/hooks"
import { getApiErrorMessage } from "@/lib/api-client"
import { formatDate, formatMoney } from "@/lib/format"

const PAID_PROMOTION_UNAVAILABLE =
  "Bu promosiya paketi hələ ödəniş sistemi aktiv olmadığı üçün əlçatan deyil."

export function ListingPromotePanel({
  listingId,
  backHref,
  successHref,
}: {
  listingId: number
  backHref: string
  successHref: string
}) {
  const language = useCurrentLanguage()
  const router = useRouter()
  const queryClient = useQueryClient()
  const [selectedPackageId, setSelectedPackageId] = useState<number | null>(null)
  const listingQuery = useMyListingDetail(listingId, Number.isFinite(listingId))
  const packagesQuery = usePromotionPackages()
  const createPromotion = useCreateListingPromotion()
  const creditsQuery = useMyPromotionCredits()
  const manualBump = useManualBumpListing()
  const autoBumps = useMyAutoBumps()

  const listing = listingQuery.data
  const packages = useMemo(
    () => (packagesQuery.data ?? []).filter((item) => item.isActive !== false),
    [packagesQuery.data]
  )
  const selectedPackage = packages.find((item) => item.id === selectedPackageId)
  const selectedPackageUnavailable = selectedPackage
    ? isPackageUnavailable(selectedPackage)
    : false
  const blockingPromotion = listing?.activePromotions?.find((promotion) =>
    isBlockingPromotionStatus(promotion.status)
  )
  const canCreatePromotion = !blockingPromotion
  const bumpBalance = creditsQuery.data?.manualListingBumpBalance ?? 0
  const autoBump = autoBumps.data?.find((item) => item.listingId === listingId && ["Active", "Suspended"].includes(item.status))

  async function bumpListing() {
    try {
      const result = await manualBump.mutateAsync({ listingId, idempotencyKey: crypto.randomUUID() })
      await Promise.all([
        queryClient.invalidateQueries({ queryKey: promotionKeys.credits }),
        queryClient.invalidateQueries({ queryKey: listingManagementKeys.detail(listingId) }),
        queryClient.invalidateQueries({ queryKey: sellerDashboardKeys.listings({ take: 100 }) }),
        queryClient.invalidateQueries({ queryKey: ["public-listings"] }),
      ])
      toast.success(`Elan irəli çəkildi. Qalıq balans: ${result?.remainingBalance ?? bumpBalance - 1}`)
    } catch (error) { toast.error(getApiErrorMessage(error) || "Elanı irəli çəkmək mümkün olmadı.") }
  }

  async function submitRequest() {
    if (!selectedPackageId) {
      toast.error(t("promotions.selectPackage", language))
      return
    }

    if (!canCreatePromotion) {
      toast.error("Bu elanda artıq gözləyən və ya aktiv promosiya var.")
      return
    }

    if (selectedPackageUnavailable) {
      toast.error(PAID_PROMOTION_UNAVAILABLE)
      return
    }

    try {
      await createPromotion.mutateAsync({
        listingId,
        payload: {
          packageId: selectedPackageId,
          paymentMethod: "Manual",
        },
      })
      await Promise.all([
        queryClient.invalidateQueries({ queryKey: listingManagementKeys.detail(listingId) }),
        queryClient.invalidateQueries({ queryKey: sellerDashboardKeys.listings({ take: 100 }) }),
        queryClient.invalidateQueries({ queryKey: promotionKeys.admin }),
      ])
      toast.success(t("promotions.requestSuccess", language))
      router.replace(successHref)
    } catch (error) {
      toast.error(getApiErrorMessage(error) || t("promotions.requestError", language))
    }
  }

  if (!Number.isFinite(listingId) || listingId <= 0) {
    return <PromoteError backHref={backHref} message="Elan tapılmadı." />
  }

  if (listingQuery.isLoading || packagesQuery.isLoading) {
    return <PromoteSkeleton />
  }

  if (listingQuery.isError || !listing) {
    return (
      <PromoteError
        backHref={backHref}
        message={getApiErrorMessage(listingQuery.error) || "Elan tapılmadı."}
      />
    )
  }

  const canPromote = listing.canPromote ?? listing.isPublic

  return (
    <div className="mx-auto max-w-5xl space-y-5">
      <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
          <div className="min-w-0">
            <p className="text-xs font-bold uppercase text-blue-700">
              {t("promotions.title", language)}
            </p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950 sm:text-3xl">
              {listing.title || listing.partName || `Elan #${listing.id}`}
            </h1>
            <p className="mt-2 text-sm leading-6 text-slate-600">
              {t("promotions.selectPackage", language)}
            </p>
          </div>
          <Button asChild variant="outline" className="h-10">
            <Link href={backHref}>
              <ArrowLeft className="size-4" />
              {t("common.back", language)}
            </Link>
          </Button>
        </div>
      </section>

      {!canPromote ? (
        <Alert className="border-amber-200 bg-amber-50 text-amber-950">
          <Rocket className="size-4" />
          <AlertTitle>{t("promotions.pendingApproval", language)}</AlertTitle>
          <AlertDescription>
            Yalnız təsdiqlənmiş və public görünən elanlar önə çıxarıla bilər.
          </AlertDescription>
        </Alert>
      ) : null}

      <Card className="rounded-lg border-blue-200 bg-blue-50/50 shadow-sm">
        <CardHeader><CardTitle className="flex items-center justify-between gap-3 text-lg"><span>Manual irəli çəkmə</span><Badge className="bg-blue-600 text-white">{bumpBalance} kredit</Badge></CardTitle></CardHeader>
        <CardContent className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div><p className="text-sm text-slate-700">1 kredit istifadə edərək elanı ən yeni elanlar sırasında yuxarı çəkin.</p>{listing.lastBumpedAt ? <p className="mt-1 text-xs text-slate-500">Son irəli çəkmə: {formatDate(listing.lastBumpedAt)}</p> : null}{!creditsQuery.isLoading && bumpBalance <= 0 ? <p className="mt-1 text-sm font-medium text-amber-700">İrəli çəkmə haqqınız yoxdur. Paket alın və ya admin test krediti əlavə etsin.</p> : null}</div>
          <Button className="h-11 bg-blue-600 text-white hover:bg-blue-700" disabled={!canPromote || bumpBalance <= 0 || manualBump.isPending || creditsQuery.isLoading} onClick={bumpListing}>{manualBump.isPending ? <Loader2 className="size-4 animate-spin" /> : <Rocket className="size-4" />}Elanı irəli çək</Button>
        </CardContent>
      </Card>

      {autoBump ? <Card className="rounded-lg border-indigo-200 bg-indigo-50/40 shadow-sm"><CardHeader><CardTitle className="flex items-center justify-between gap-3 text-lg"><span>Auto Bump</span><Badge variant="outline">{autoBump.status}</Badge></CardTitle></CardHeader><CardContent className="grid gap-2 text-sm sm:grid-cols-3"><p>Növbəti bump: <b>{formatDate(autoBump.nextRunAt)}</b></p><p>İcra: <b>{autoBump.completedBumpCount}/{autoBump.maxBumpCount}</b></p><p>Bitir: <b>{formatDate(autoBump.endsAt)}</b></p>{autoBump.lastError?<p className="text-red-700 sm:col-span-3">{autoBump.lastError}</p>:null}</CardContent></Card>:null}

      {listing.activePromotions?.length ? (
        <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="text-lg">Cari promosiya statusu</CardTitle>
          </CardHeader>
          <CardContent className="grid gap-2">
            {listing.activePromotions.map((promotion) => (
              <div
                key={promotion.id}
                className="flex flex-col gap-1 rounded-lg border border-slate-100 bg-slate-50 px-3 py-2 text-sm sm:flex-row sm:items-center sm:justify-between"
              >
                <div>
                  <p className="font-semibold text-slate-950">
                    {promotion.packageName || promotion.type || "-"}
                  </p>
                  <p className="text-slate-500">
                    {formatPromotionStatus(promotion.status)}
                  </p>
                </div>
                <p className="text-slate-500">
                  {formatPromotionTiming(promotion)}
                </p>
              </div>
            ))}
            {blockingPromotion ? (
              <Alert className="border-amber-200 bg-amber-50 text-amber-950">
                <Rocket className="size-4" />
                <AlertTitle>Yeni müraciət hələ göndərilə bilməz</AlertTitle>
                <AlertDescription>
                  Bu elanda artıq{" "}
                  {formatPromotionStatus(blockingPromotion.status).toLowerCase()}{" "}
                  statusunda promosiya var. Yeni paket üçün əvvəlcə mövcud
                  müraciətin tamamlanmasını və ya aktiv promosiya müddətinin
                  bitməsini gözləyin.
                </AlertDescription>
              </Alert>
            ) : null}
          </CardContent>
        </Card>
      ) : null}

      <div className="grid gap-3 md:grid-cols-2">
        {packages.length === 0 ? (
          <Alert className="md:col-span-2">
            <AlertTitle>{t("promotions.noPackages", language)}</AlertTitle>
          </Alert>
        ) : (
          packages.map((item) => (
            <PackageCard
              key={item.id}
              item={item}
              selected={item.id === selectedPackageId}
              onSelect={() => {
                if (!isPackageUnavailable(item)) {
                  setSelectedPackageId(item.id)
                }
              }}
            />
          ))
        )}
      </div>

      <div className="flex flex-col gap-3 rounded-lg border border-slate-200 bg-white p-4 shadow-sm sm:flex-row sm:items-center sm:justify-between">
        <div>
          <p className="font-semibold text-slate-950">
            {selectedPackage?.name || t("promotions.selectPackage", language)}
          </p>
          <p className="text-sm text-slate-500">
            {selectedPackage
              ? `${selectedPackage.durationDays ?? 0} ${t("promotions.days", language)} · ${formatPriceState(selectedPackage)}`
              : t("promotions.pendingApproval", language)}
          </p>
          {selectedPackageUnavailable ? (
            <p className="mt-1 text-xs font-medium text-amber-700">
              {PAID_PROMOTION_UNAVAILABLE}
            </p>
          ) : null}
        </div>
        <Button
          className="h-11 bg-red-600 text-white hover:bg-red-700"
          disabled={
            !canPromote ||
            !canCreatePromotion ||
            selectedPackageUnavailable ||
            !selectedPackageId ||
            createPromotion.isPending
          }
          onClick={submitRequest}
        >
          {createPromotion.isPending ? <Loader2 className="size-4 animate-spin" /> : null}
          {t("promotions.submitRequest", language)}
        </Button>
      </div>
    </div>
  )
}

function PackageCard({
  item,
  selected,
  onSelect,
}: {
  item: PromotionPackage
  selected: boolean
  onSelect: () => void
}) {
  const language = useCurrentLanguage()
  const unavailable = isPackageUnavailable(item)

  return (
    <button
      type="button"
      disabled={unavailable}
      className={`rounded-lg border bg-white p-4 text-left shadow-sm transition ${
        unavailable ? "cursor-not-allowed opacity-70" : "hover:border-blue-300"
      } ${
        selected ? "border-blue-500 ring-2 ring-blue-100" : "border-slate-200"
      }`}
      onClick={onSelect}
    >
      <div className="flex items-start justify-between gap-3">
        <div className="min-w-0">
          <p className="font-bold text-slate-950">{item.name}</p>
          <p className="mt-1 text-sm leading-6 text-slate-600">
            {item.description || formatPromotionEffect(item)}
          </p>
        </div>
        {selected ? <BadgeCheck className="size-5 shrink-0 text-blue-600" /> : null}
      </div>
      <div className="mt-4 flex flex-wrap gap-2">
        <Badge className="bg-blue-50 text-blue-700">
          {formatPromotionType(item)}
        </Badge>
        <Badge className="bg-slate-100 text-slate-700">
          <Star className="size-3" />
          {item.durationDays ?? 0} {t("promotions.days", language)}
        </Badge>
        <Badge className="bg-emerald-50 text-emerald-700">
          {formatPriceState(item)}
        </Badge>
        {unavailable ? (
          <Badge className="bg-amber-50 text-amber-800">
            Hələ əlçatan deyil
          </Badge>
        ) : null}
      </div>
      {item.futurePrice && item.futurePrice > 0 ? (
        <p className="mt-3 text-xs font-medium text-slate-500">
          Gələcək qiymət: {formatMoney(item.futurePrice, item.currencyCode)}
        </p>
      ) : null}
      {unavailable ? (
        <p className="mt-3 text-xs font-medium text-amber-700">
          Ödəniş sistemi aktiv ediləndə bu paket müraciət üçün açılacaq.
        </p>
      ) : null}
      <ul className="mt-3 space-y-1 text-xs leading-5 text-slate-600">
        {formatPromotionEffects(item).map((effect) => (
          <li key={effect}>{effect}</li>
        ))}
      </ul>
    </button>
  )
}

function PromoteError({ backHref, message }: { backHref: string; message: string }) {
  return (
    <div className="mx-auto max-w-3xl">
      <Alert variant="destructive" className="bg-white">
        <AlertTitle>Önə çıxarma açılmadı</AlertTitle>
        <AlertDescription className="mt-2">{message}</AlertDescription>
        <Button asChild variant="outline" className="mt-4 bg-white">
          <Link href={backHref}>
            <ArrowLeft className="size-4" />
            Geri
          </Link>
        </Button>
      </Alert>
    </div>
  )
}

function PromoteSkeleton() {
  return (
    <div className="mx-auto max-w-5xl space-y-5">
      <Skeleton className="h-32 rounded-lg" />
      <div className="grid gap-3 md:grid-cols-2">
        <Skeleton className="h-40 rounded-lg" />
        <Skeleton className="h-40 rounded-lg" />
      </div>
    </div>
  )
}

function formatPromotionType(item: PromotionPackage, language: UiLanguage = "az") {
  const normalized = (item.promotionTypeCode || item.type || "").trim().toLowerCase()
  if (normalized === "premium") return "Premium"
  if (normalized === "bump") return t("promotions.searchBoost", language)
  if (normalized === "vip") return t("promotions.vip", language)
  if (normalized === "homepage") return t("promotions.homepage", language)
  if (normalized === "searchboost") return t("promotions.searchBoost", language)
  return t("promotions.featured", language)
}

function formatPromotionStatus(value?: string | null) {
  const normalized = (value ?? "").trim().toLowerCase()
  if (normalized === "active") return "Aktivdir"
  if (normalized === "rejected") return "Rədd edilib"
  if (normalized === "cancelled" || normalized === "canceled") return "Ləğv edilib"
  if (normalized === "expired") return "Müddəti bitib"
  return "Admin təsdiqi gözləyir"
}

function formatPromotionTiming(promotion: ListingPromotionSummary) {
  const normalized = (promotion.status ?? "").trim().toLowerCase()

  if (normalized === "active" && promotion.endsAt) {
    return `Bitir: ${formatDate(promotion.endsAt)}`
  }

  if (promotion.endsAt) {
    return formatDate(promotion.endsAt)
  }

  return "-"
}

function isBlockingPromotionStatus(value?: string | null) {
  const normalized = (value ?? "").trim().toLowerCase()
  return normalized === "pending" || normalized === "pendingapproval" || normalized === "active"
}

function formatPriceState(item: PromotionPackage) {
  if (item.isFreeCurrently && (item.price ?? 0) <= 0) {
    return "Hazırda pulsuz"
  }

  return formatMoney(item.price, item.currencyCode)
}

function isPackageUnavailable(item: PromotionPackage) {
  return item.isFreeCurrently !== true || (item.price ?? 0) > 0
}

function formatPromotionEffect(item: PromotionPackage) {
  return formatPromotionEffects(item)[0] ?? "Elanın görünməsini artırır."
}

function formatPromotionEffects(item: PromotionPackage) {
  const effects: string[] = []

  if (item.makesVip) {
    effects.push("VIP badge göstərir və elan sıralamada daha yuxarı görünə bilər.")
  }

  if (item.makesFeatured) {
    effects.push("Elanı seçilmiş elan kimi göstərir.")
  }

  if (item.movesToTop) {
    effects.push("Axtarış və siyahı sıralamasında elanı yuxarı çəkir.")
  }

  if (item.highlightsListing) {
    effects.push("Elanı vizual olaraq daha seçilən edir.")
  }

  return effects.length > 0 ? effects : ["Elanın görünməsini artırır."]
}
