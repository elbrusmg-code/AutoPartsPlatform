"use client"

import Link from "next/link"
import { useParams } from "next/navigation"
import {
  ArrowLeft,
  ExternalLink,
  FileImage,
  FileSearch,
  ListChecks,
  RefreshCcw,
  Store,
  UserRound,
  Wrench,
} from "lucide-react"

import { AdminImage } from "@/components/admin/admin-image"
import { EmptyState } from "@/components/admin/empty-state"
import { LoadingCard } from "@/components/admin/loading-card"
import { StatusBadge } from "@/components/admin/status-badge"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { useAdminPartRequestDetail } from "@/features/admin-requests/hooks"
import type { AdminSellerOffer } from "@/features/admin-requests/types"
import { getApiErrorMessage } from "@/lib/api-client"
import { formatDate, formatMoney } from "@/lib/format"

export default function AdminPartRequestDetailPage() {
  const params = useParams<{ id: string }>()
  const requestId = Number(params.id)
  const detailQuery = useAdminPartRequestDetail(Number.isFinite(requestId) ? requestId : null)
  const request = detailQuery.data

  if (!Number.isFinite(requestId) || requestId <= 0) {
    return (
      <EmptyState
        icon={FileSearch}
        title="Request ID düzgün deyil"
        description="Admin part request detail üçün düzgün ID göndərin."
      />
    )
  }

  if (detailQuery.isLoading) {
    return <LoadingCard rows={8} />
  }

  if (detailQuery.isError) {
    return (
      <Alert variant="destructive">
        <AlertTitle>Part request yüklənmədi</AlertTitle>
        <AlertDescription>{getApiErrorMessage(detailQuery.error)}</AlertDescription>
      </Alert>
    )
  }

  if (!request) {
    return (
      <EmptyState
        icon={FileSearch}
        title="Sorğu tapılmadı"
        description="Bu ID ilə part request tapılmadı."
      />
    )
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-3 lg:flex-row lg:items-start lg:justify-between">
        <div className="min-w-0">
          <Button variant="ghost" className="mb-3 px-0" asChild>
            <Link href="/admin/requests">
              <ArrowLeft className="size-4" />
              Part Requests
            </Link>
          </Button>
          <div className="flex flex-wrap items-center gap-2">
            <StatusBadge value={request.status} />
            {request.isGuestRequest ? <Badge variant="outline">Guest request</Badge> : null}
          </div>
          <h1 className="mt-2 break-words text-2xl font-semibold tracking-normal text-slate-950">
            {request.title || request.partName || `Request #${request.id}`}
          </h1>
          <p className="mt-1 text-sm text-slate-500">Part request ID: {request.id}</p>
        </div>
        <Button variant="outline" onClick={() => detailQuery.refetch()}>
          <RefreshCcw className="size-4" />
          Yenilə
        </Button>
      </div>

      <section className="grid gap-4 xl:grid-cols-[1fr_0.8fr]">
        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <FileSearch className="size-5 text-blue-600" />
              Overview
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <DetailGrid
              rows={[
                ["Status", request.status],
                ["Part name", request.partName],
                ["Budget", formatMoney(request.maxBudget, request.currencyCode)],
                ["City", request.cityName],
                ["Created", formatDate(request.createdAt)],
                ["Updated", formatDate(request.updatedAt)],
                ["Expires", formatDate(request.expiresAt)],
              ]}
            />
            <p className="rounded-lg border border-slate-100 bg-slate-50 p-3 text-sm text-slate-700">
              {request.description || "Açıqlama yoxdur."}
            </p>
            <p className="rounded-md border border-amber-100 bg-amber-50 px-3 py-2 text-sm text-amber-800">
              Admin part request moderation action hələ ayrıca backend contract kimi yoxdur; bu səhifə read-only inspect üçündür.
            </p>
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <UserRound className="size-5 text-blue-600" />
              Customer context
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            <DetailGrid
              rows={[
                ["Customer user ID", request.customerUserId?.toString()],
                ["Name", request.customerName],
                ["Phone", request.phoneNumber],
                ["WhatsApp", request.whatsAppNumber],
                ["Email", request.email],
                ["Phone allowed", request.allowPhoneContact ? "Bəli" : "Xeyr"],
                ["WhatsApp allowed", request.allowWhatsAppContact ? "Bəli" : "Xeyr"],
              ]}
            />
            {request.customerUserId ? (
              <Button variant="outline" className="w-full" asChild>
                <Link href={`/admin/users/${request.customerUserId}`}>
                  <ExternalLink className="size-4" />
                  Admin user detail
                </Link>
              </Button>
            ) : null}
          </CardContent>
        </Card>
      </section>

      <section className="grid gap-4 xl:grid-cols-3">
        <Card className="border-slate-200 bg-white shadow-sm xl:col-span-2">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Wrench className="size-5 text-blue-600" />
              Vehicle / part info
            </CardTitle>
          </CardHeader>
          <CardContent>
            <DetailGrid
              rows={[
                ["Brand", request.brandName],
                ["Model", request.carModelName],
                ["Generation", request.carGenerationName],
                ["Body code", request.bodyCode],
                ["Engine code", request.engineCode],
                ["Vehicle year", request.vehicleYear?.toString()],
                ["Part category", request.partCategoryName],
                ["Part subcategory", request.partSubCategoryName],
                ["OEM", request.oemCode],
                ["Alternative code", request.alternativeCode],
                ["Preferred condition", request.preferredConditionName],
              ]}
            />
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle>Technical info</CardTitle>
          </CardHeader>
          <CardContent>
            <DetailGrid
              rows={[
                ["Request ID", request.id.toString()],
                ["Customer user ID", request.customerUserId?.toString()],
                ["Images", String(request.imageCount ?? request.images?.length ?? 0)],
                ["Offers", String(request.offerCount ?? request.offers?.length ?? 0)],
                ["Reports", String(request.reportCount ?? 0)],
              ]}
            />
          </CardContent>
        </Card>
      </section>

      <Card className="border-slate-200 bg-white shadow-sm">
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <FileImage className="size-5 text-blue-600" />
            Images / related uploads
          </CardTitle>
        </CardHeader>
        <CardContent>
          {request.images?.length ? (
            <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
              {request.images.map((image) => (
                <a
                  key={image.id}
                  href={image.url}
                  target="_blank"
                  rel="noreferrer"
                  className="group overflow-hidden rounded-lg border border-slate-200 bg-slate-50"
                >
                  <AdminImage
                    src={image.url}
                    alt={image.altText || `Part request image ${image.id}`}
                    className="aspect-video w-full object-cover"
                    width={640}
                    height={360}
                  />
                  <div className="p-2 text-xs text-slate-500">
                    Image #{image.id} {image.isMain ? "· Main" : ""}
                  </div>
                </a>
              ))}
            </div>
          ) : (
            <EmptyState
              icon={FileImage}
              title="Şəkil yoxdur"
              description="Bu sorğuya bağlı şəkil tapılmadı."
            />
          )}
        </CardContent>
      </Card>

      <Card className="border-slate-200 bg-white shadow-sm">
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <ListChecks className="size-5 text-blue-600" />
            Seller offers
          </CardTitle>
        </CardHeader>
        <CardContent>
          {request.offers?.length ? (
            <div className="space-y-3">
              {request.offers.map((offer) => (
                <OfferCard key={offer.id} offer={offer} />
              ))}
            </div>
          ) : (
            <EmptyState
              icon={Store}
              title="Seller təklifi yoxdur"
              description="Bu sorğu üçün seller offer tapılmadı."
            />
          )}
        </CardContent>
      </Card>
    </div>
  )
}

function OfferCard({ offer }: { offer: AdminSellerOffer }) {
  return (
    <div className="rounded-lg border border-slate-200 bg-slate-50 p-3">
      <div className="flex flex-col gap-3 lg:flex-row lg:items-start lg:justify-between">
        <div className="min-w-0">
          <div className="flex flex-wrap items-center gap-2">
            <p className="break-words font-semibold text-slate-950">
              {offer.title || `Offer #${offer.id}`}
            </p>
            <StatusBadge value={offer.status} />
          </div>
          <p className="mt-1 text-sm text-slate-500">
            {offer.description || "Açıqlama yoxdur."}
          </p>
          <div className="mt-2 flex flex-wrap gap-2">
            <Badge variant="outline">{formatMoney(offer.price, offer.currencyCode)}</Badge>
            {offer.conditionName ? <Badge variant="outline">{offer.conditionName}</Badge> : null}
            {offer.hasWarranty ? <Badge variant="outline">Warranty</Badge> : null}
            {offer.canDeliver ? <Badge variant="outline">Delivery</Badge> : null}
          </div>
        </div>
        <div className="flex shrink-0 flex-col gap-2 sm:flex-row lg:flex-col">
          <Button variant="outline" asChild>
            <Link href={`/admin/sellers/${offer.sellerProfileId}`}>
              <ExternalLink className="size-4" />
              Seller #{offer.sellerProfileId}
            </Link>
          </Button>
        </div>
      </div>
      <DetailGrid
        rows={[
          ["Seller", offer.sellerName],
          ["Created", formatDate(offer.createdAt)],
          ["Updated", formatDate(offer.updatedAt)],
          ["Expires", formatDate(offer.expiresAt)],
          ["OEM", offer.oemCode],
          ["Alternative", offer.alternativeCode],
          ["Delivery note", offer.deliveryNote],
          ["Warranty note", offer.warrantyNote],
        ]}
      />
      {offer.images?.length ? (
        <div className="mt-3 flex gap-2 overflow-x-auto pb-1">
          {offer.images.map((image) => (
            <a key={image.id} href={image.url} target="_blank" rel="noreferrer" className="shrink-0">
              <AdminImage
                src={image.url}
                alt={image.altText || `Offer image ${image.id}`}
                className="size-24 rounded-md border border-slate-200 object-cover"
                width={96}
                height={96}
              />
            </a>
          ))}
        </div>
      ) : null}
    </div>
  )
}

function DetailGrid({ rows }: { rows: Array<[string, string | number | null | undefined]> }) {
  return (
    <dl className="grid gap-2 text-sm">
      {rows.map(([label, value]) => (
        <div
          key={label}
          className="flex items-start justify-between gap-4 rounded-md border border-slate-100 bg-slate-50 px-3 py-2"
        >
          <dt className="shrink-0 text-slate-500">{label}</dt>
          <dd className="min-w-0 break-words text-right font-medium text-slate-900">
            {value || "—"}
          </dd>
        </div>
      ))}
    </dl>
  )
}
