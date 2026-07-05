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
import { listingManagementKeys, useMyListingDetail } from "@/features/listing-management/hooks"
import {
  promotionKeys,
  useCreateListingPromotion,
  usePromotionPackages,
} from "@/features/promotions/hooks"
import type { PromotionPackage } from "@/features/promotions/types"
import { sellerDashboardKeys } from "@/features/seller-dashboard/hooks"
import { getApiErrorMessage } from "@/lib/api-client"
import { formatDate, formatMoney } from "@/lib/format"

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

  const listing = listingQuery.data
  const packages = useMemo(
    () => (packagesQuery.data ?? []).filter((item) => item.isActive !== false),
    [packagesQuery.data]
  )
  const selectedPackage = packages.find((item) => item.id === selectedPackageId)

  async function submitRequest() {
    if (!selectedPackageId) {
      toast.error(t("promotions.selectPackage", language))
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

      {listing.activePromotions?.length ? (
        <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="text-lg">{t("promotions.active", language)}</CardTitle>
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
                    {formatPromotionStatus(promotion.status, language)}
                  </p>
                </div>
                <p className="text-slate-500">
                  {promotion.endsAt ? formatDate(promotion.endsAt) : "-"}
                </p>
              </div>
            ))}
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
              onSelect={() => setSelectedPackageId(item.id)}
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
              ? `${selectedPackage.durationDays ?? 0} ${t("promotions.days", language)}`
              : t("promotions.pendingApproval", language)}
          </p>
        </div>
        <Button
          className="h-11 bg-red-600 text-white hover:bg-red-700"
          disabled={!canPromote || !selectedPackageId || createPromotion.isPending}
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

  return (
    <button
      type="button"
      className={`rounded-lg border bg-white p-4 text-left shadow-sm transition hover:border-blue-300 ${
        selected ? "border-blue-500 ring-2 ring-blue-100" : "border-slate-200"
      }`}
      onClick={onSelect}
    >
      <div className="flex items-start justify-between gap-3">
        <div className="min-w-0">
          <p className="font-bold text-slate-950">{item.name}</p>
          <p className="mt-1 text-sm leading-6 text-slate-600">
            {item.description || formatPromotionType(item.type, language)}
          </p>
        </div>
        {selected ? <BadgeCheck className="size-5 shrink-0 text-blue-600" /> : null}
      </div>
      <div className="mt-4 flex flex-wrap gap-2">
        <Badge className="bg-blue-50 text-blue-700">
          {formatPromotionType(item.type, language)}
        </Badge>
        <Badge className="bg-slate-100 text-slate-700">
          <Star className="size-3" />
          {item.durationDays ?? 0} {t("promotions.days", language)}
        </Badge>
        <Badge className="bg-emerald-50 text-emerald-700">
          {formatMoney(item.price, item.currencyCode)}
        </Badge>
      </div>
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

function formatPromotionType(value?: string | null, language: UiLanguage = "az") {
  const normalized = (value ?? "").trim().toLowerCase()
  if (normalized === "vip") return t("promotions.vip", language)
  if (normalized === "homepage") return t("promotions.homepage", language)
  if (normalized === "searchboost") return t("promotions.searchBoost", language)
  return t("promotions.featured", language)
}

function formatPromotionStatus(value?: string | null, language: UiLanguage = "az") {
  const normalized = (value ?? "").trim().toLowerCase()
  if (normalized === "active") return t("promotions.active", language)
  if (normalized === "rejected") return t("promotions.rejected", language)
  if (normalized === "expired") return t("promotions.expired", language)
  return t("promotions.pendingApproval", language)
}
