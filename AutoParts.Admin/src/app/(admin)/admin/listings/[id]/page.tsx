"use client"

import { useMemo, useState } from "react"
import Link from "next/link"
import { useParams } from "next/navigation"
import {
  ArrowLeft,
  Ban,
  CheckCircle2,
  ExternalLink,
  FileSearch,
  ImageIcon,
  RefreshCcw,
  Rocket,
  Store,
  XCircle,
} from "lucide-react"

import { AdminImage } from "@/components/admin/admin-image"
import { EmptyState } from "@/components/admin/empty-state"
import { LoadingCard } from "@/components/admin/loading-card"
import { StatusBadge } from "@/components/admin/status-badge"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { ChangeListingStatusDialog } from "@/features/admin-listings/components/change-listing-status-dialog"
import { useAdminListingDetail } from "@/features/admin-listings/hooks"
import type {
  AdminListingDetail,
  AdminListingModerationItem,
  ListingModerationAction,
} from "@/features/admin-listings/types"
import { getApiErrorMessage } from "@/lib/api-client"
import { formatMoney } from "@/lib/format"

export default function AdminListingDetailPage() {
  const params = useParams<{ id: string }>()
  const listingId = Number(params.id)
  const detailQuery = useAdminListingDetail(Number.isFinite(listingId) ? listingId : null)
  const listing = detailQuery.data
  const [statusDialog, setStatusDialog] = useState<ListingModerationAction | null>(null)
  const moderationItem = useMemo(
    () => (listing ? toModerationItem(listing) : null),
    [listing]
  )

  if (!Number.isFinite(listingId) || listingId <= 0) {
    return (
      <EmptyState
        icon={FileSearch}
        title="Elan ID düzgün deyil"
        description="Admin listing detail üçün düzgün ID göndərin."
      />
    )
  }

  if (detailQuery.isLoading) {
    return <LoadingCard rows={8} />
  }

  if (detailQuery.isError) {
    return (
      <Alert variant="destructive">
        <AlertTitle>Elan yüklənmədi</AlertTitle>
        <AlertDescription>{getApiErrorMessage(detailQuery.error)}</AlertDescription>
      </Alert>
    )
  }

  if (!listing) {
    return (
      <EmptyState
        icon={FileSearch}
        title="Elan tapılmadı"
        description="Bu ID ilə admin listing detail tapılmadı."
      />
    )
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-3 lg:flex-row lg:items-start lg:justify-between">
        <div className="min-w-0">
          <Button variant="ghost" className="mb-3 px-0" asChild>
            <Link href="/admin/listings">
              <ArrowLeft className="size-4" />
              Listings
            </Link>
          </Button>
          <div className="flex flex-wrap items-center gap-2">
            <StatusBadge value={listing.moderationStatus ?? listing.status} />
            {listing.activePromotionTypes?.map((type) => (
              <Badge key={type} variant="outline">
                {type}
              </Badge>
            ))}
          </div>
          <h1 className="mt-2 text-2xl font-semibold tracking-normal text-slate-950">
            {listing.title || listing.partName || `Elan #${listing.id}`}
          </h1>
          <p className="mt-1 text-sm text-slate-500">ID: {listing.id}</p>
        </div>
        <div className="flex flex-col gap-2 sm:flex-row">
          <Button variant="outline" onClick={() => detailQuery.refetch()}>
            <RefreshCcw className="size-4" />
            Yenilə
          </Button>
          {listing.slug ? (
            <Button variant="outline" asChild>
              <Link href={`/listings/${listing.slug}`}>
                <ExternalLink className="size-4" />
                Public listing
              </Link>
            </Button>
          ) : null}
        </div>
      </div>

      <section className="grid gap-4 xl:grid-cols-[1.2fr_0.8fr]">
        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle>Overview</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <DetailGrid
              rows={[
                ["Qiymət", formatMoney(listing.price, listing.currencyCode)],
                ["Şəhər", listing.cityName],
                ["Yaradılma", formatDateTime(listing.createdAt)],
                ["Yenilənmə", formatDateTime(listing.updatedAt)],
                ["Bitmə tarixi", formatDateTime(listing.expiresAt)],
                ["Slug", listing.slug],
              ]}
            />
            <div>
              <h3 className="text-sm font-semibold text-slate-950">Təsvir</h3>
              <p className="mt-2 whitespace-pre-wrap rounded-lg border border-slate-100 bg-slate-50 p-3 text-sm text-slate-700">
                {listing.description || "-"}
              </p>
            </div>
            {listing.rejectionReason ? (
              <Alert variant="destructive">
                <AlertTitle>Rədd/blok səbəbi</AlertTitle>
                <AlertDescription>{listing.rejectionReason}</AlertDescription>
              </Alert>
            ) : null}
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle>Moderation actions</CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            <Button className="w-full justify-start" onClick={() => setStatusDialog("approve")}>
              <CheckCircle2 className="size-4" />
              Təsdiqlə
            </Button>
            <Button
              variant="outline"
              className="w-full justify-start"
              onClick={() => setStatusDialog("reject")}
            >
              <XCircle className="size-4" />
              Rədd et
            </Button>
            <Button
              variant="destructive"
              className="w-full justify-start"
              onClick={() => setStatusDialog("block")}
            >
              <Ban className="size-4" />
              Blokla
            </Button>
            <DetailGrid
              rows={[
                ["Status", listing.status],
                ["Təsdiq tarixi", formatDateTime(listing.approvedAt)],
                ["Rədd tarixi", formatDateTime(listing.rejectedAt)],
              ]}
            />
          </CardContent>
        </Card>
      </section>

      <section className="grid gap-4 xl:grid-cols-3">
        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Store className="size-5 text-blue-600" />
              Seller context
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            <DetailGrid
              rows={[
                ["Seller", listing.sellerName],
                ["Seller profile ID", listing.sellerProfileId?.toString()],
                ["Owner user", listing.ownerName],
                ["Owner user ID", listing.ownerUserId?.toString()],
                ["Guest listing", listing.isGuestListing ? "Bəli" : "Xeyr"],
                ["Guest contact", listing.guestContactName],
                ["Guest phone", listing.guestPhoneNumber],
                ["Guest WhatsApp", listing.guestWhatsAppNumber],
                ["Guest email", listing.guestEmail],
              ]}
            />
            {listing.sellerProfileId ? (
              <Button variant="outline" className="w-full" asChild>
                <Link href={`/admin/sellers/${listing.sellerProfileId}`}>
                  <ExternalLink className="size-4" />
                  Admin seller
                </Link>
              </Button>
            ) : listing.sellerSlug ? (
              <Button variant="outline" className="w-full" asChild>
                <Link href={`/sellers/${listing.sellerSlug}`}>
                  <ExternalLink className="size-4" />
                  Public seller
                </Link>
              </Button>
            ) : null}
            {listing.ownerUserId ? (
              <Button variant="outline" className="w-full" asChild>
                <Link href={`/admin/users/${listing.ownerUserId}`}>
                  <ExternalLink className="size-4" />
                  Admin user
                </Link>
              </Button>
            ) : null}
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle>Vehicle / part info</CardTitle>
          </CardHeader>
          <CardContent>
            <DetailGrid
              rows={[
                ["Hissə adı", listing.partName],
                ["Kateqoriya", listing.partCategoryName],
                ["Alt kateqoriya", listing.partSubCategoryName],
                ["Marka", listing.brandName],
                ["Model", listing.carModelName],
                ["Nəsil", listing.carGenerationName],
                ["Kuzov", listing.bodyCode],
                ["Mühərrik", listing.engineCode],
                ["İl", formatYearRange(listing.yearFrom, listing.yearTo)],
                ["OEM", listing.oemCode],
                ["Alternativ kod", listing.alternativeCode],
              ]}
            />
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Rocket className="size-5 text-blue-600" />
              Promotion / reports
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div>
              <h3 className="text-sm font-semibold text-slate-950">Active promotions</h3>
              {listing.activePromotions?.length ? (
                <div className="mt-2 space-y-2">
                  {listing.activePromotions.map((promotion) => (
                    <div key={promotion.id} className="rounded-lg border border-slate-100 bg-slate-50 p-3 text-sm">
                      <div className="font-medium text-slate-950">
                        {promotion.packageName || promotion.promotionTypeCode || `#${promotion.id}`}
                      </div>
                      <div className="mt-1 text-xs text-slate-500">
                        {formatDateTime(promotion.startsAt)} - {formatDateTime(promotion.endsAt)}
                      </div>
                    </div>
                  ))}
                </div>
              ) : (
                <p className="mt-2 text-sm text-slate-500">Aktiv promosiya yoxdur.</p>
              )}
            </div>
            <DetailGrid
              rows={[
                ["Report count", listing.reports?.totalCount?.toString()],
                ["Pending reports", listing.reports?.pendingCount?.toString()],
                ["Resolved reports", listing.reports?.resolvedCount?.toString()],
                ["Upload/image count", listing.uploadImageCount?.toString()],
              ]}
            />
          </CardContent>
        </Card>
      </section>

      <Card className="border-slate-200 bg-white shadow-sm">
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <ImageIcon className="size-5 text-blue-600" />
            Images
          </CardTitle>
        </CardHeader>
        <CardContent>
          {listing.images?.length ? (
            <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
              {listing.images.map((image) => (
                <div key={image.id} className="rounded-lg border border-slate-200 bg-white p-2">
                  <AdminImage
                    src={image.url}
                    alt={image.altText || listing.title || "Listing image"}
                    className="aspect-square w-full rounded-md border border-slate-100 object-cover"
                    width={320}
                    height={320}
                  />
                  <div className="mt-2 flex items-center justify-between text-xs text-slate-500">
                    <span>#{image.id}</span>
                    {image.isMain ? <Badge variant="outline">Main</Badge> : null}
                  </div>
                </div>
              ))}
            </div>
          ) : (
            <EmptyState
              icon={ImageIcon}
              title="Şəkil yoxdur"
              description="Bu elana bağlı upload şəkli görünmür."
            />
          )}
        </CardContent>
      </Card>

      <Card className="border-slate-200 bg-white shadow-sm">
        <CardHeader>
          <CardTitle>Technical info</CardTitle>
        </CardHeader>
        <CardContent>
          <DetailGrid
            rows={[
              ["Listing ID", listing.id.toString()],
              ["Seller profile ID", listing.sellerProfileId?.toString()],
              ["Owner user ID", listing.ownerUserId?.toString()],
              ["Status history", listing.statusHistory?.length ? listing.statusHistory.join("\n") : "-"],
            ]}
          />
        </CardContent>
      </Card>

      <ChangeListingStatusDialog
        key={`${listing.id}-${statusDialog ?? "none"}`}
        listing={moderationItem}
        action={statusDialog}
        open={Boolean(statusDialog)}
        onOpenChange={(open) => {
          if (!open) {
            setStatusDialog(null)
            void detailQuery.refetch()
          }
        }}
      />
    </div>
  )
}

function DetailGrid({ rows }: { rows: Array<[string, string | null | undefined]> }) {
  return (
    <dl className="grid gap-2 text-sm">
      {rows.map(([label, value]) => (
        <div
          key={label}
          className="flex items-start justify-between gap-4 rounded-lg border border-slate-100 bg-slate-50 px-3 py-2"
        >
          <dt className="shrink-0 text-slate-500">{label}</dt>
          <dd className="min-w-0 whitespace-pre-wrap break-words text-right font-medium text-slate-800">
            {value || "-"}
          </dd>
        </div>
      ))}
    </dl>
  )
}

function toModerationItem(listing: AdminListingDetail): AdminListingModerationItem {
  return {
    id: listing.id,
    title: listing.title,
    partName: listing.partName,
    slug: listing.slug,
    ownerUserId: listing.ownerUserId,
    sellerProfileId: listing.sellerProfileId,
    sellerName: listing.sellerName,
    ownerName: listing.ownerName,
    price: listing.price,
    currencyCode: listing.currencyCode,
    status: listing.status,
    moderationStatus: listing.moderationStatus,
    rejectionReason: listing.rejectionReason,
    cityName: listing.cityName,
    imageUrls: listing.images?.map((image) => image.url),
    createdAt: listing.createdAt,
    updatedAt: listing.updatedAt,
    approvedAt: listing.approvedAt,
    rejectedAt: listing.rejectedAt,
  }
}

function formatDateTime(value?: string | null) {
  if (!value) {
    return "-"
  }

  return new Intl.DateTimeFormat("az-AZ", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(value))
}

function formatYearRange(from?: number | null, to?: number | null) {
  if (from && to) return `${from}-${to}`
  return from || to ? String(from ?? to) : undefined
}
