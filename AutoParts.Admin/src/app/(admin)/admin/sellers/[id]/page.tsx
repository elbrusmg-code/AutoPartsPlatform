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
  MapPin,
  RefreshCcw,
  ShieldCheck,
  Store,
  UserRound,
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
import { ChangeSellerStatusDialog } from "@/features/admin-sellers/components/change-seller-status-dialog"
import { useAdminSellerDetail } from "@/features/admin-sellers/hooks"
import type {
  AdminSellerDetail,
  AdminSellerModerationItem,
  SellerModerationAction,
} from "@/features/admin-sellers/types"
import { getApiErrorMessage } from "@/lib/api-client"
import { formatDate, formatMoney } from "@/lib/format"

export default function AdminSellerDetailPage() {
  const params = useParams<{ id: string }>()
  const sellerId = Number(params.id)
  const detailQuery = useAdminSellerDetail(Number.isFinite(sellerId) ? sellerId : null)
  const seller = detailQuery.data
  const [statusDialog, setStatusDialog] = useState<SellerModerationAction | null>(null)
  const moderationItem = useMemo(
    () => (seller ? toModerationItem(seller) : null),
    [seller]
  )

  if (!Number.isFinite(sellerId) || sellerId <= 0) {
    return (
      <EmptyState
        icon={Store}
        title="Satıcı ID düzgün deyil"
        description="Admin seller detail üçün düzgün ID göndərin."
      />
    )
  }

  if (detailQuery.isLoading) {
    return <LoadingCard rows={8} />
  }

  if (detailQuery.isError) {
    return (
      <Alert variant="destructive">
        <AlertTitle>Satıcı yüklənmədi</AlertTitle>
        <AlertDescription>{getApiErrorMessage(detailQuery.error)}</AlertDescription>
      </Alert>
    )
  }

  if (!seller) {
    return (
      <EmptyState
        icon={Store}
        title="Satıcı tapılmadı"
        description="Bu ID ilə admin seller detail tapılmadı."
      />
    )
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-3 lg:flex-row lg:items-start lg:justify-between">
        <div className="min-w-0">
          <Button variant="ghost" className="mb-3 px-0" asChild>
            <Link href="/admin/sellers">
              <ArrowLeft className="size-4" />
              Sellers
            </Link>
          </Button>
          <div className="flex flex-wrap items-center gap-2">
            <StatusBadge value={seller.moderationStatus ?? seller.status} />
            {seller.profileType ? <Badge variant="outline">{seller.profileType}</Badge> : null}
          </div>
          <h1 className="mt-2 text-2xl font-semibold tracking-normal text-slate-950">
            {getSellerName(seller)}
          </h1>
          <p className="mt-1 text-sm text-slate-500">Seller profile ID: {seller.sellerProfileId}</p>
        </div>
        <div className="flex flex-col gap-2 sm:flex-row">
          <Button variant="outline" onClick={() => detailQuery.refetch()}>
            <RefreshCcw className="size-4" />
            Yenilə
          </Button>
          {seller.slug ? (
            <Button variant="outline" asChild>
              <Link href={`/sellers/${seller.slug}`}>
                <ExternalLink className="size-4" />
                Public store
              </Link>
            </Button>
          ) : null}
        </div>
      </div>

      <section className="grid gap-4 xl:grid-cols-[1.2fr_0.8fr]">
        <Card className="overflow-hidden border-slate-200 bg-white shadow-sm">
          <SellerHero seller={seller} />
          <CardHeader>
            <CardTitle>Overview</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <DetailGrid
              rows={[
                ["Store name", seller.storeName],
                ["Slug", seller.slug],
                ["Status", seller.status],
                ["Created", formatDate(seller.createdAt)],
                ["Updated", formatDate(seller.updatedAt)],
                ["Approved", formatDate(seller.approvedAt)],
                ["Rejected", formatDate(seller.rejectedAt)],
              ]}
            />
            {seller.rejectionReason ? (
              <Alert variant="destructive">
                <AlertTitle>Rədd/blok səbəbi</AlertTitle>
                <AlertDescription>{seller.rejectionReason}</AlertDescription>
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
            <Button variant="outline" className="w-full justify-start" onClick={() => setStatusDialog("reject")}>
              <XCircle className="size-4" />
              Rədd et
            </Button>
            <Button variant="destructive" className="w-full justify-start" onClick={() => setStatusDialog("block")}>
              <Ban className="size-4" />
              Blokla
            </Button>
            <Button variant="outline" className="w-full justify-start" onClick={() => setStatusDialog("unblock")}>
              <ShieldCheck className="size-4" />
              Bloku aç
            </Button>
          </CardContent>
        </Card>
      </section>

      <section className="grid gap-4 xl:grid-cols-3">
        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <UserRound className="size-5 text-blue-600" />
              Owner user
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            <DetailGrid
              rows={[
                ["Owner user ID", seller.ownerUserId?.toString()],
                ["Name", seller.ownerName],
                ["Email", seller.ownerEmail],
                ["Phone", seller.ownerPhoneNumber],
              ]}
            />
            {seller.ownerUserId ? (
              <Button variant="outline" className="w-full" asChild>
                <Link href={`/admin/users/${seller.ownerUserId}`}>
                  <ExternalLink className="size-4" />
                  Admin user detail
                </Link>
              </Button>
            ) : null}
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <MapPin className="size-5 text-blue-600" />
              Contact & location
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            <DetailGrid
              rows={[
                ["Phone", seller.phoneNumber],
                ["WhatsApp", seller.whatsAppNumber],
                ["Email", seller.email],
                ["City", seller.cityName],
                ["Address", seller.addressLine],
                ["Latitude", seller.latitude?.toString()],
                ["Longitude", seller.longitude?.toString()],
              ]}
            />
            {seller.latitude && seller.longitude ? (
              <Button variant="outline" className="w-full" asChild>
                <a
                  href={`https://www.google.com/maps?q=${seller.latitude},${seller.longitude}`}
                  target="_blank"
                  rel="noreferrer"
                >
                  <ExternalLink className="size-4" />
                  Google Maps
                </a>
              </Button>
            ) : null}
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle>Working hours</CardTitle>
          </CardHeader>
          <CardContent>
            {seller.workingHours?.length ? (
              <div className="space-y-2">
                {seller.workingHours.map((hour) => (
                  <div
                    key={hour.dayOfWeek}
                    className="flex items-center justify-between rounded-lg border border-slate-100 bg-slate-50 px-3 py-2 text-sm"
                  >
                    <span className="font-medium text-slate-700">{dayName(hour.dayOfWeek)}</span>
                    <span className="text-slate-600">
                      {hour.isClosed ? "Bağlı" : `${hour.opensAt || "-"} - ${hour.closesAt || "-"}`}
                    </span>
                  </div>
                ))}
              </div>
            ) : (
              <EmptyState icon={FileSearch} title="İş saatı yoxdur" description="Bu satıcı üçün iş saatları görünmür." />
            )}
          </CardContent>
        </Card>
      </section>

      <section className="grid gap-4 xl:grid-cols-[1.4fr_0.8fr]">
        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle>Listings summary / latest listings</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="grid gap-2 sm:grid-cols-5">
              <Metric label="Total" value={seller.listingSummary?.totalListings} />
              <Metric label="Pending" value={seller.listingSummary?.pendingListings} />
              <Metric label="Active" value={seller.listingSummary?.activeListings} />
              <Metric label="Rejected" value={seller.listingSummary?.rejectedListings} />
              <Metric label="Blocked" value={seller.listingSummary?.blockedListings} />
            </div>
            {seller.latestListings?.length ? (
              <div className="space-y-2">
                {seller.latestListings.map((listing) => (
                  <Link
                    key={listing.id}
                    href={`/admin/listings/${listing.id}`}
                    className="flex items-center gap-3 rounded-lg border border-slate-100 bg-slate-50 p-3 hover:border-blue-200 hover:bg-blue-50/40"
                  >
                    <AdminImage
                      src={listing.mainImageUrl}
                      alt={listing.title || `Listing #${listing.id}`}
                      className="size-12 rounded-md border border-slate-200 object-cover"
                      width={48}
                      height={48}
                    />
                    <div className="min-w-0 flex-1">
                      <div className="truncate font-medium text-slate-950">{listing.title || `Listing #${listing.id}`}</div>
                      <div className="text-xs text-slate-500">
                        {formatMoney(listing.price, listing.currencyCode)} · {formatDate(listing.createdAt)}
                      </div>
                    </div>
                    <StatusBadge value={listing.status} />
                  </Link>
                ))}
              </div>
            ) : (
              <EmptyState icon={FileSearch} title="Elan yoxdur" description="Bu satıcı üçün son elan görünmür." />
            )}
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle>Promotions / reports / uploads</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <DetailGrid
              rows={[
                ["Active promotions", seller.promotionSummary?.activePromotionsCount?.toString()],
                ["Pending promotions", seller.promotionSummary?.pendingPromotionsCount?.toString()],
                ["Reports", seller.reports?.totalCount?.toString()],
                ["Pending reports", seller.reports?.pendingCount?.toString()],
                ["Logo", seller.uploads?.hasLogo ? "Var" : "Yoxdur"],
                ["Cover", seller.uploads?.hasCover ? "Var" : "Yoxdur"],
                ["Listing images", seller.uploads?.listingImageCount?.toString()],
              ]}
            />
          </CardContent>
        </Card>
      </section>

      <Card className="border-slate-200 bg-white shadow-sm">
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <ImageIcon className="size-5 text-blue-600" />
            Uploads / media
          </CardTitle>
        </CardHeader>
        <CardContent>
          <div className="grid gap-3 sm:grid-cols-2">
            <MediaPreview title="Logo" url={seller.logoUrl} />
            <MediaPreview title="Cover" url={seller.coverImageUrl} wide />
          </div>
        </CardContent>
      </Card>

      <Card className="border-slate-200 bg-white shadow-sm">
        <CardHeader>
          <CardTitle>Technical info</CardTitle>
        </CardHeader>
        <CardContent>
          <DetailGrid
            rows={[
              ["Seller profile ID", seller.sellerProfileId.toString()],
              ["Owner user ID", seller.ownerUserId?.toString()],
              ["Slug", seller.slug],
              ["Profile type", seller.profileType],
              ["Status", seller.status],
            ]}
          />
        </CardContent>
      </Card>

      <ChangeSellerStatusDialog
        key={`${seller.sellerProfileId}-${statusDialog ?? "none"}`}
        seller={moderationItem}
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

function SellerHero({ seller }: { seller: AdminSellerDetail }) {
  return (
    <div className="relative h-48 bg-slate-100">
      <AdminImage
        src={seller.coverImageUrl}
        alt={`${getSellerName(seller)} cover`}
        className="h-full w-full object-cover"
        width={1000}
        height={320}
      />
      <div className="absolute bottom-4 left-4 flex items-end gap-3">
        <AdminImage
          src={seller.logoUrl}
          alt={getSellerName(seller)}
          className="size-16 rounded-xl border-4 border-white bg-white object-cover shadow-sm"
          width={64}
          height={64}
        />
        <div className="rounded-lg bg-white/95 px-3 py-2 shadow-sm">
          <div className="font-semibold text-slate-950">{getSellerName(seller)}</div>
          <div className="text-xs text-slate-500">{seller.slug || "slug yoxdur"}</div>
        </div>
      </div>
    </div>
  )
}

function DetailGrid({ rows }: { rows: Array<[string, string | null | undefined]> }) {
  return (
    <dl className="grid gap-2 text-sm">
      {rows.map(([label, value]) => (
        <div key={label} className="flex items-start justify-between gap-4 rounded-lg border border-slate-100 bg-slate-50 px-3 py-2">
          <dt className="shrink-0 text-slate-500">{label}</dt>
          <dd className="min-w-0 break-words text-right font-medium text-slate-800">{value || "-"}</dd>
        </div>
      ))}
    </dl>
  )
}

function Metric({ label, value }: { label: string; value?: number }) {
  return (
    <div className="rounded-lg border border-slate-100 bg-slate-50 p-3">
      <div className="text-xs text-slate-500">{label}</div>
      <div className="mt-1 text-xl font-semibold text-slate-950">{value ?? 0}</div>
    </div>
  )
}

function MediaPreview({ title, url, wide = false }: { title: string; url?: string | null; wide?: boolean }) {
  return (
    <div className="rounded-lg border border-slate-100 bg-slate-50 p-3">
      <div className="mb-2 text-sm font-semibold text-slate-950">{title}</div>
      <AdminImage
        src={url}
        alt={title}
        className={`${wide ? "aspect-[16/6]" : "aspect-square"} w-full rounded-md border border-slate-200 object-cover`}
        width={wide ? 720 : 320}
        height={wide ? 270 : 320}
      />
      <div className="mt-2 break-all text-xs text-slate-500">{url || "URL yoxdur"}</div>
    </div>
  )
}

function toModerationItem(seller: AdminSellerDetail): AdminSellerModerationItem {
  return {
    id: seller.id,
    sellerProfileId: seller.sellerProfileId,
    title: seller.storeName,
    displayName: seller.displayName,
    storeName: seller.storeName,
    ownerName: seller.ownerName,
    ownerUserId: seller.ownerUserId,
    profileType: seller.profileType,
    phoneNumber: seller.phoneNumber,
    email: seller.email,
    cityName: seller.cityName,
    status: seller.status,
    moderationStatus: seller.moderationStatus,
    logoUrl: seller.logoUrl,
    coverUrl: seller.coverImageUrl,
    createdAt: seller.createdAt,
  }
}

function getSellerName(seller: AdminSellerDetail) {
  return seller.displayName || seller.storeName || `Satıcı #${seller.sellerProfileId}`
}

function dayName(day: number) {
  const days: Record<number, string> = {
    1: "Bazar ertəsi",
    2: "Çərşənbə axşamı",
    3: "Çərşənbə",
    4: "Cümə axşamı",
    5: "Cümə",
    6: "Şənbə",
    7: "Bazar",
  }

  return days[day] || `Gün ${day}`
}
