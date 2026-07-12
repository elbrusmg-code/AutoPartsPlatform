"use client"

import { useMemo, useState, type ReactNode } from "react"
import Link from "next/link"
import { CheckCircle2, RefreshCcw, Rocket, XCircle } from "lucide-react"
import { useQueryClient } from "@tanstack/react-query"
import { toast } from "sonner"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Input } from "@/components/ui/input"
import { Skeleton } from "@/components/ui/skeleton"
import { Textarea } from "@/components/ui/textarea"
import {
  promotionKeys,
  useAdminPromotions,
  useApproveAdminPromotion,
  useCancelAdminPromotion,
  useRejectAdminPromotion,
} from "@/features/promotions/hooks"
import type { ListingPromotion } from "@/features/promotions/types"
import { getApiErrorMessage } from "@/lib/api-client"
import { formatDate, formatMoney } from "@/lib/format"

const PAID_PROMOTION_UNAVAILABLE =
  "Ödəniş sistemi aktiv olmadığı üçün paid paket təsdiqlənə bilməz."

export default function AdminPromotionsPage() {
  const queryClient = useQueryClient()
  const promotionsQuery = useAdminPromotions()
  const approvePromotion = useApproveAdminPromotion()
  const rejectPromotion = useRejectAdminPromotion()
  const cancelPromotion = useCancelAdminPromotion()
  const [query, setQuery] = useState("")
  const [rejectingId, setRejectingId] = useState<number | null>(null)
  const [reason, setReason] = useState("")

  const promotions = useMemo(() => {
    const normalized = query.trim().toLowerCase()
    const items = promotionsQuery.data ?? []

    if (!normalized) return items

    return items.filter((item) =>
      [
        item.id,
        item.listingId,
        item.listingTitle,
        item.packageName,
        item.packageCode,
        item.type,
        item.statusCode,
        item.paymentTransactionNumber,
        item.ownerUserId,
        item.sellerProfileId,
      ]
        .filter(Boolean)
        .join(" ")
        .toLowerCase()
        .includes(normalized)
    )
  }, [promotionsQuery.data, query])

  async function refreshPromotions() {
    await queryClient.invalidateQueries({ queryKey: promotionKeys.admin })
  }

  async function approve(id: number) {
    try {
      await approvePromotion.mutateAsync(id)
      await refreshPromotions()
      toast.success("Önə çıxarma təsdiqləndi.")
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  async function reject(id: number) {
    if (!reason.trim()) {
      toast.error("Rədd səbəbi daxil edin.")
      return
    }

    try {
      await rejectPromotion.mutateAsync({ id, payload: { reason } })
      await refreshPromotions()
      setRejectingId(null)
      setReason("")
      toast.success("Önə çıxarma rədd edildi.")
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  async function cancel(id: number) {
    try {
      await cancelPromotion.mutateAsync(id)
      await refreshPromotions()
      toast.success("Promosiya ləğv edildi.")
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <div className="space-y-5">
      <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-col gap-4 md:flex-row md:items-center md:justify-between">
          <div>
            <p className="text-xs font-bold uppercase text-blue-700">Moderasiya</p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950">
              Promosiyalar
            </h1>
            <p className="mt-2 text-sm text-slate-600">
              Gözləyən önə çıxarma müraciətlərini yoxlayın, aktivləri izləyin və
              yalnız icazəli statuslarda əməliyyat edin.
            </p>
          </div>
          <Button
            variant="outline"
            className="h-10"
            onClick={() => promotionsQuery.refetch()}
          >
            <RefreshCcw className="size-4" />
            Yenilə
          </Button>
        </div>
      </section>

      <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
        <CardContent className="space-y-4 p-4">
          <Input
            value={query}
            onChange={(event) => setQuery(event.target.value)}
            placeholder="Elan, paket, status, istifadəçi və ya ödəniş nömrəsi üzrə axtar"
            className="h-11"
          />

          {promotionsQuery.isLoading ? (
            <PromotionsSkeleton />
          ) : promotionsQuery.isError ? (
            <div className="rounded-lg border border-rose-200 bg-rose-50 p-4 text-sm text-rose-800">
              Promosiyalar yüklənmədi.
            </div>
          ) : promotions.length === 0 ? (
            <div className="rounded-lg border border-dashed border-slate-300 bg-slate-50 p-8 text-center text-sm text-slate-500">
              Promosiya müraciəti yoxdur.
            </div>
          ) : (
            <div className="grid gap-3">
              {promotions.map((promotion) => (
                <PromotionRow
                  key={promotion.id}
                  promotion={promotion}
                  rejecting={rejectingId === promotion.id}
                  reason={reason}
                  onReasonChange={setReason}
                  onRejectStart={() => {
                    setRejectingId(promotion.id)
                    setReason("")
                  }}
                  onRejectCancel={() => {
                    setRejectingId(null)
                    setReason("")
                  }}
                  onReject={() => reject(promotion.id)}
                  onApprove={() => approve(promotion.id)}
                  onCancel={() => cancel(promotion.id)}
                  busy={
                    approvePromotion.isPending ||
                    rejectPromotion.isPending ||
                    cancelPromotion.isPending
                  }
                />
              ))}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  )
}

function PromotionRow({
  promotion,
  rejecting,
  reason,
  busy,
  onReasonChange,
  onRejectStart,
  onRejectCancel,
  onReject,
  onApprove,
  onCancel,
}: {
  promotion: ListingPromotion
  rejecting: boolean
  reason: string
  busy: boolean
  onReasonChange: (value: string) => void
  onRejectStart: () => void
  onRejectCancel: () => void
  onReject: () => void
  onApprove: () => void
  onCancel: () => void
}) {
  const status = normalizePromotionStatus(promotion.statusCode)
  const pending = status === "pending"
  const active = status === "active"
  const cancellable = pending || active
  const unsafePaidPromotion = isPaidPromotionUnavailable(promotion)
  const listingHref = promotion.listingId
    ? `/admin/listings/${promotion.listingId}`
    : promotion.listingSlug
      ? `/listings/${promotion.listingSlug}`
      : "/admin/listings"
  const sellerHref = promotion.sellerProfileId
    ? `/admin/sellers/${promotion.sellerProfileId}`
    : null

  return (
    <article className="rounded-lg border border-slate-200 bg-white p-4">
      <div className="grid gap-4 xl:grid-cols-[1fr_auto] xl:items-start">
        <div className="min-w-0 space-y-3">
          <div className="flex flex-wrap items-start gap-3">
            <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
              <Rocket className="size-5" />
            </span>
            <div className="min-w-0 flex-1">
              <div className="flex flex-wrap items-center gap-2">
                <h2 className="min-w-0 break-words font-bold text-slate-950">
                  {promotion.listingTitle || `Elan #${promotion.listingId ?? promotion.id}`}
                </h2>
                <StatusBadge value={promotion.statusCode} />
              </div>
              <p className="mt-1 text-sm text-slate-500">
                Elan #{promotion.listingId ?? "-"} · Promosiya #{promotion.id}
              </p>
            </div>
          </div>

          <div className="grid gap-2 text-sm md:grid-cols-2 xl:grid-cols-4">
            <Info label="Paket" value={promotion.packageName || "-"} />
            <Info label="Tip" value={formatPromotionType(promotion)} />
            <Info
              label="Müddət"
              value={promotion.durationDays ? `${promotion.durationDays} gün` : "-"}
            />
            <Info label="Cari qiymət" value={formatCurrentPrice(promotion)} />
            <Info label="Gələcək qiymət" value={formatFuturePrice(promotion)} />
            <Info label="Yaradıldı" value={formatDate(promotion.createdAt)} />
            <Info label="Başlayır" value={formatDate(promotion.startsAt)} />
            <Info label="Bitir" value={formatDate(promotion.endsAt)} />
          </div>

          <div className="grid gap-2 text-sm md:grid-cols-3">
            <Info label="Owner user" value={formatId(promotion.ownerUserId)} />
            <Info
              label="Seller profile"
              value={
                sellerHref ? (
                  <Link
                    href={sellerHref}
                    className="font-medium text-blue-700 hover:text-blue-900"
                  >
                    {formatId(promotion.sellerProfileId)}
                  </Link>
                ) : (
                  formatId(promotion.sellerProfileId)
                )
              }
            />
            <Info label="Requested by" value={formatId(promotion.requestedByUserId)} />
          </div>

          <p className="rounded-md border border-slate-100 bg-slate-50 px-3 py-2 text-sm text-slate-700">
            {formatPromotionEffect(promotion)}
          </p>

          {promotion.rejectionReason ? (
            <p className="rounded-md border border-rose-100 bg-rose-50 px-3 py-2 text-sm text-rose-800">
              Səbəb: {promotion.rejectionReason}
            </p>
          ) : null}

          {!pending && !active ? (
            <p className="text-xs text-slate-500">
              Bu statusda təsdiq, rədd və ləğv əməliyyatı bağlıdır.
            </p>
          ) : active ? (
            <p className="text-xs text-slate-500">
              Aktiv promosiya yalnız ləğv edilə bilər.
            </p>
          ) : unsafePaidPromotion ? (
            <p className="text-xs text-amber-700">
              Bu paket ödəniş sistemi aktiv olmadığı üçün təsdiqlənə bilməz.
            </p>
          ) : (
            <p className="text-xs text-slate-500">
              Gözləyən müraciət təsdiqlənə, rədd edilə və ya ləğv edilə bilər.
            </p>
          )}

          {rejecting ? (
            <div className="space-y-2">
              <Textarea
                value={reason}
                onChange={(event) => onReasonChange(event.target.value)}
                placeholder="Rədd səbəbi"
                className="min-h-24"
              />
              <div className="flex flex-wrap gap-2">
                <Button
                  className="bg-rose-600 text-white hover:bg-rose-700"
                  disabled={busy}
                  onClick={onReject}
                >
                  <XCircle className="size-4" />
                  Rədd et
                </Button>
                <Button variant="outline" disabled={busy} onClick={onRejectCancel}>
                  İmtina et
                </Button>
              </div>
            </div>
          ) : null}
        </div>

        <div className="flex flex-col gap-2 sm:flex-row xl:flex-col">
          <Button asChild variant="outline" className="h-10">
            <Link href={listingHref}>Elana bax</Link>
          </Button>
          {sellerHref ? (
            <Button asChild variant="outline" className="h-10">
              <Link href={sellerHref}>Satıcıya bax</Link>
            </Button>
          ) : null}
          <Button
            className="h-10 bg-emerald-600 text-white hover:bg-emerald-700"
            disabled={!pending || unsafePaidPromotion || busy}
            title={getApproveDisabledReason(pending, unsafePaidPromotion)}
            onClick={onApprove}
          >
            <CheckCircle2 className="size-4" />
            Təsdiqlə
          </Button>
          <Button
            variant="outline"
            className="h-10"
            disabled={!pending || busy}
            title={pending ? "Rədd səbəbi daxil et" : "Yalnız Pending statusu rədd edilə bilər"}
            onClick={onRejectStart}
          >
            <XCircle className="size-4" />
            Rədd et
          </Button>
          <Button
            variant="outline"
            className="h-10"
            disabled={!cancellable || busy}
            title={cancellable ? "Promosiyanı ləğv et" : "Yalnız Pending və Active statusu ləğv edilə bilər"}
            onClick={onCancel}
          >
            <XCircle className="size-4" />
            Ləğv et
          </Button>
        </div>
      </div>
    </article>
  )
}

function StatusBadge({ value }: { value?: string | null }) {
  const normalized = normalizePromotionStatus(value)
  const className =
    normalized === "active"
      ? "bg-emerald-100 text-emerald-800"
      : normalized === "rejected"
        ? "bg-rose-100 text-rose-800"
        : normalized === "expired"
          ? "bg-orange-100 text-orange-800"
          : normalized === "cancelled"
            ? "bg-slate-100 text-slate-700"
            : "bg-amber-100 text-amber-800"

  return <Badge className={className}>{formatStatusLabel(normalized)}</Badge>
}

function normalizePromotionStatus(value?: string | null) {
  const normalized = (value ?? "").trim().toLowerCase()

  if (
    normalized === "pending" ||
    normalized === "pendingapproval" ||
    normalized === "pending_approval" ||
    normalized === "pending-payment" ||
    normalized === "pending_payment"
  ) {
    return "pending"
  }

  if (normalized === "cancelled" || normalized === "canceled") return "cancelled"
  if (normalized === "failed") return "rejected"

  return normalized
}

function formatStatusLabel(status: string) {
  if (status === "active") return "Aktiv"
  if (status === "rejected") return "Rədd edilib"
  if (status === "cancelled") return "Ləğv edilib"
  if (status === "expired") return "Müddəti bitib"
  return "Təsdiq gözləyir"
}

function getApproveDisabledReason(pending: boolean, unsafePaidPromotion: boolean) {
  if (unsafePaidPromotion) return PAID_PROMOTION_UNAVAILABLE

  return pending
    ? "Gözləyən müraciəti təsdiqlə"
    : "Yalnız Pending statusu təsdiqlənə bilər"
}

function formatCurrentPrice(promotion: ListingPromotion) {
  if (promotion.isFreeCurrently && (promotion.amount ?? 0) <= 0 && promotion.isFree) {
    return "Hazırda pulsuz"
  }

  return formatMoney(promotion.amount, promotion.currencyCode)
}

function isPaidPromotionUnavailable(promotion: ListingPromotion) {
  return promotion.isFree !== true ||
    promotion.isFreeCurrently !== true ||
    (promotion.amount ?? 0) > 0
}

function formatFuturePrice(promotion: ListingPromotion) {
  if (promotion.futurePrice && promotion.futurePrice > 0) {
    return formatMoney(promotion.futurePrice, promotion.currencyCode)
  }

  return "-"
}

function formatPromotionType(promotion: ListingPromotion) {
  return promotion.promotionTypeCode || promotion.type || promotion.packageCode || "-"
}

function formatPromotionEffect(promotion: ListingPromotion) {
  const effects: string[] = []

  if (promotion.makesVip) effects.push("VIP badge və daha yuxarı görünmə")
  if (promotion.makesFeatured) effects.push("Seçilmiş elan görünüşü")
  if (promotion.movesToTop) effects.push("Axtarış/siyahıda yuxarı çəkmə")
  if (promotion.highlightsListing) effects.push("Vizual vurğulama")

  return effects.length > 0
    ? effects.join(" · ")
    : "Paket effekti backend məlumatına görə ayrıca göstərilmir."
}

function formatId(value?: number | null) {
  return value ? `#${value}` : "-"
}

function Info({ label, value }: { label: string; value: ReactNode }) {
  return (
    <div className="min-w-0 rounded-md bg-slate-50 px-3 py-2">
      <p className="text-xs text-slate-500">{label}</p>
      <div className="mt-0.5 break-words font-semibold text-slate-900">{value}</div>
    </div>
  )
}

function PromotionsSkeleton() {
  return (
    <div className="space-y-3">
      <Skeleton className="h-48 rounded-lg" />
      <Skeleton className="h-48 rounded-lg" />
      <Skeleton className="h-48 rounded-lg" />
    </div>
  )
}
