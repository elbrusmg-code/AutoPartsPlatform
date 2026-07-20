"use client"

import { useMemo, useState, useSyncExternalStore } from "react"
import Link from "next/link"
import { useParams, usePathname } from "next/navigation"
import {
  CalendarDays,
  CarFront,
  ChevronLeft,
  ImageIcon,
  MapPin,
  MessageSquareQuote,
  PackageSearch,
  Send,
  ShieldCheck,
} from "lucide-react"

import { StatusBadge } from "@/components/public/request-card"
import { AuthRequiredState } from "@/components/public/public-error-state"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { ReportButton } from "@/features/public-reports/report-button"
import { resolveApplicationStatus } from "@/features/customer-seller-application/api"
import { useMySellerProfile } from "@/features/customer-seller-application/hooks"
import { useCurrentUser } from "@/features/public-auth/hooks"
import { usePublicPartRequestDetail } from "@/features/public-requests/hooks"
import type {
  PublicPartRequestDetail,
  PublicPartRequestImage,
} from "@/features/public-requests/types"
import { formatDate, formatMoney } from "@/lib/format"
import { cn } from "@/lib/utils"
import { getApiBaseUrl } from "@/lib/runtime-config"

export default function PublicRequestDetailPage() {
  const params = useParams<{ id: string }>()
  const requestId = Number(params.id)
  const currentUserQuery = useCurrentUser(true)
  const isAuthenticated = Boolean(currentUserQuery.data)
  const query = usePublicPartRequestDetail(requestId, isAuthenticated)
  const hasMounted = useHasHydrated()

  if (!hasMounted || currentUserQuery.isLoading || (isAuthenticated && query.isLoading)) {
    return <RequestDetailSkeleton />
  }

  if (!isAuthenticated) {
    return <AuthRequiredState />
  }

  if (query.isError || !query.data) {
    return (
      <div className="mx-auto max-w-4xl px-4 py-16 text-center sm:px-6 lg:px-8">
        <h1 className="text-2xl font-semibold text-slate-950">
          Sorğu tapılmadı
        </h1>
        <p className="mt-3 text-slate-600">
          Sorğu bağlanmış, silinmiş və ya artıq public görünmür.
        </p>
        <Button asChild className="mt-6 bg-blue-700 text-white hover:bg-blue-800">
          <Link href="/requests">Sorğulara qayıt</Link>
        </Button>
      </div>
    )
  }

  return <RequestDetailView request={query.data} />
}

function useHasHydrated() {
  return useSyncExternalStore(
    () => () => undefined,
    () => true,
    () => false
  )
}

function RequestDetailView({ request }: { request: PublicPartRequestDetail }) {
  const pathname = usePathname()
  const currentUserQuery = useCurrentUser(true)
  const sellerProfileQuery = useMySellerProfile(Boolean(currentUserQuery.data))
  const sellerStatus = resolveApplicationStatus(sellerProfileQuery.data)
  const title =
    request.title || request.partName || request.description || `Sorğu #${request.id}`
  const offerHref = getOfferHref(
    currentUserQuery.data,
    sellerStatus,
    pathname || `/requests/${request.id}`,
    request.id
  )
  const budget = request.budgetMax ?? request.maxBudget
  const offersCount = request.offersCount ?? request.offerCount ?? 0
  const vehicle = [
    request.brandName,
    request.carModelName,
    request.carGenerationName,
    request.bodyCode,
    request.engineCode,
  ].filter(Boolean)
  const partInfo = [
    request.partCategoryName || request.categoryName,
    request.partSubCategoryName || request.subCategoryName,
    request.oemCode ? `OEM: ${request.oemCode}` : null,
    request.alternativeCode ? `Alt: ${request.alternativeCode}` : null,
  ].filter(Boolean)

  return (
    <div className="bg-slate-50">
      <div className="mx-auto max-w-7xl px-4 py-6 sm:px-6 lg:px-8">
        <nav className="mb-5 flex flex-wrap items-center gap-2 text-sm text-slate-500">
          <Link href="/" className="hover:text-blue-700">
            Ana səhifə
          </Link>
          <span>/</span>
          <Link href="/requests" className="hover:text-blue-700">
            Hissə sorğuları
          </Link>
          <span>/</span>
          <span className="max-w-sm truncate text-slate-700">{title}</span>
        </nav>

        <Link
          href="/requests"
          className="mb-5 inline-flex items-center gap-2 text-sm font-medium text-slate-600 hover:text-blue-700"
        >
          <ChevronLeft className="size-4" />
          Sorğulara qayıt
        </Link>

        <div className="grid gap-6 lg:grid-cols-[minmax(0,1fr)_380px]">
          <div className="min-w-0 space-y-6">
            <RequestGallery request={request} title={title} />

            <Card className="border-slate-200 bg-white">
              <CardHeader>
                <CardTitle className="text-xl">Sorğu xülasəsi</CardTitle>
              </CardHeader>
              <CardContent>
                <p className="whitespace-pre-line leading-7 text-slate-700">
                  {request.description || "Bu sorğu üçün əlavə təsvir daxil edilməyib."}
                </p>
              </CardContent>
            </Card>

            <Card className="border-slate-200 bg-white">
              <CardHeader>
                <CardTitle className="text-xl">Avtomobil və hissə məlumatı</CardTitle>
              </CardHeader>
              <CardContent className="grid gap-3 sm:grid-cols-2">
                <DetailBox
                  icon={CarFront}
                  label="Avtomobil"
                  values={vehicle.length > 0 ? vehicle : ["Seçilməyib"]}
                />
                <DetailBox
                  icon={PackageSearch}
                  label="Kateqoriya / kodlar"
                  values={partInfo.length > 0 ? partInfo : ["Seçilməyib"]}
                />
              </CardContent>
            </Card>
          </div>

          <aside className="space-y-4 lg:sticky lg:top-20 lg:self-start">
            <Card className="border-slate-200 bg-white">
              <CardContent className="space-y-5 p-5">
                <div className="flex flex-wrap gap-2">
                  <StatusBadge value={request.status} />
                  <Badge variant="outline" className="bg-slate-50 text-slate-600">
                    {request.isGuestRequest ? "Qonaq sorğusu" : "İstifadəçi sorğusu"}
                  </Badge>
                </div>
                <div>
                  <h1 className="text-2xl font-semibold tracking-normal text-slate-950">
                    {title}
                  </h1>
                  <p className="mt-3 text-3xl font-semibold text-blue-700">
                    {formatMoney(budget, request.currencyCode)}
                  </p>
                </div>
                <div className="grid gap-3 text-sm text-slate-600">
                  <DetailLine icon={MapPin} label={request.cityName || "-"} />
                  <DetailLine icon={CalendarDays} label={formatDate(request.createdAt)} />
                  <DetailLine
                    icon={MessageSquareQuote}
                    label={`${offersCount} təklif`}
                  />
                </div>
                <div className="rounded-lg border border-blue-100 bg-blue-50 px-4 py-4">
                  <h2 className="font-semibold text-slate-950">
                    Bu hissə sizdə var?
                  </h2>
                  <p className="mt-1 text-sm leading-6 text-slate-600">
                    Təklif göndərmək üçün mağaza hesabı ilə daxil olun.
                  </p>
                  <Button
                    asChild
                    className="mt-4 w-full bg-blue-700 text-white hover:bg-blue-800"
                  >
                    <Link href={offerHref}>
                      <Send className="size-4" />
                      Təklif göndərin
                    </Link>
                  </Button>
                </div>
              </CardContent>
            </Card>

            <Card className="border-slate-200 bg-white">
              <CardHeader>
                <CardTitle className="flex items-center gap-2 text-base">
                  <ShieldCheck className="size-4 text-blue-700" />
                  Əlaqə və məxfilik
                </CardTitle>
              </CardHeader>
              <CardContent className="text-sm leading-6 text-slate-600">
                {request.contactPreview ? (
                  <p>
                    Qonaq əlaqə nömrəsi public səhifədə maskalanır:{" "}
                    <span className="font-semibold text-slate-900">
                      {request.contactPreview}
                    </span>
                  </p>
                ) : (
                  <p>
                    Təklif göndərmək üçün mağaza hesabı ilə daxil olun. Public
                    səhifədə istifadəçi e-poçtu, daxili istifadəçi id-si və təklif
                    siyahısı göstərilmir.
                  </p>
                )}
              </CardContent>
            </Card>
            <ReportButton
              targetType="PartRequest"
              targetId={request.id}
              label="Sorğudan şikayət et"
              className="w-full justify-center"
            />
          </aside>
        </div>
      </div>
    </div>
  )
}

function RequestGallery({
  request,
  title,
}: {
  request: PublicPartRequestDetail
  title: string
}) {
  const images = useMemo(() => getGalleryImages(request.images), [request.images])
  const [selectedImage, setSelectedImage] = useState(images[0])

  if (!selectedImage) {
    return (
      <div className="flex aspect-[4/3] items-center justify-center rounded-lg border border-dashed border-slate-200 bg-white text-slate-400">
        <div className="text-center">
          <ImageIcon className="mx-auto size-10" />
          <p className="mt-2 text-sm">Şəkil yoxdur</p>
        </div>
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
        <div className="grid grid-cols-4 gap-2 sm:grid-cols-6">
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

function DetailBox({
  icon: Icon,
  label,
  values,
}: {
  icon: typeof CarFront
  label: string
  values: Array<string | null | undefined>
}) {
  return (
    <div className="min-w-0 rounded-lg border border-slate-200 bg-slate-50 p-4">
      <div className="flex items-center gap-2 text-sm font-semibold text-slate-950">
        <Icon className="size-4 text-blue-700" />
        {label}
      </div>
      <div className="mt-3 flex flex-wrap gap-2">
        {values.filter(Boolean).map((value) => (
          <Badge key={value} variant="outline" className="bg-white">
            {value}
          </Badge>
        ))}
      </div>
    </div>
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
    <div className="flex items-center gap-2">
      <Icon className="size-4 text-blue-700" />
      <span>{label}</span>
    </div>
  )
}

function RequestDetailSkeleton() {
  return (
    <div className="mx-auto grid max-w-7xl gap-6 px-4 py-8 sm:px-6 lg:grid-cols-[minmax(0,1fr)_380px] lg:px-8">
      <div className="space-y-4">
        <Skeleton className="aspect-[4/3] rounded-lg" />
        <Skeleton className="h-44 rounded-lg" />
      </div>
      <Skeleton className="h-96 rounded-lg" />
    </div>
  )
}

function getGalleryImages(images?: PublicPartRequestImage[]) {
  return (
    images
      ?.map((image) => image.imageUrl || image.url)
      .filter((value): value is string => Boolean(value)) ?? []
  )
}

function resolveImageUrl(value: string) {
  if (value.startsWith("http://") || value.startsWith("https://")) {
    return value
  }

  const baseUrl =
    getApiBaseUrl()

  return `${baseUrl}${value.startsWith("/") ? value : `/${value}`}`
}

function getOfferHref(
  currentUser: unknown,
  sellerStatus: ReturnType<typeof resolveApplicationStatus>,
  returnUrl: string,
  requestId: number
) {
  if (!currentUser) {
    return `/login?returnUrl=${encodeURIComponent(returnUrl)}`
  }

  if (sellerStatus === "approved") {
    return `/seller/requests/${requestId}`
  }

  if (sellerStatus === "none") {
    return "/account/seller/apply"
  }

  return "/account/seller/status"
}
