"use client"

import { useMemo, useState } from "react"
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

    if (!normalized) {
      return items
    }

    return items.filter((item) =>
      [
        item.listingTitle,
        item.packageName,
        item.type,
        item.statusCode,
        item.paymentTransactionNumber,
      ]
        .filter(Boolean)
        .join(" ")
        .toLowerCase()
        .includes(normalized)
    )
  }, [promotionsQuery.data, query])

  async function approve(id: number) {
    try {
      await approvePromotion.mutateAsync(id)
      await queryClient.invalidateQueries({ queryKey: promotionKeys.admin })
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
      await queryClient.invalidateQueries({ queryKey: promotionKeys.admin })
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
      await queryClient.invalidateQueries({ queryKey: promotionKeys.admin })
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
            <p className="text-xs font-bold uppercase text-blue-700">Admin</p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950">
              Promosiyalar
            </h1>
            <p className="mt-2 text-sm text-slate-600">
              VIP və seçilmiş elan müraciətlərini təsdiqləyin və ya rədd edin.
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
            placeholder="Elan, paket, status və ya ödəniş nömrəsi üzrə axtar"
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
  const cancellable = status === "pending" || status === "active"
  const publicHref = promotion.listingSlug
    ? `/listings/${promotion.listingSlug}`
    : promotion.listingId
      ? `/listings/${promotion.listingId}`
      : "/listings"

  return (
    <article className="rounded-lg border border-slate-200 bg-white p-4">
      <div className="grid gap-4 lg:grid-cols-[1fr_auto] lg:items-start">
        <div className="min-w-0 space-y-2">
          <div className="flex flex-wrap items-center gap-2">
            <span className="flex size-9 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
              <Rocket className="size-5" />
            </span>
            <div className="min-w-0">
              <h2 className="truncate font-bold text-slate-950">
                {promotion.listingTitle || `Elan #${promotion.listingId ?? promotion.id}`}
              </h2>
              <p className="text-sm text-slate-500">
                {promotion.packageName || "-"} · {promotion.type || "-"}
              </p>
            </div>
            <StatusBadge value={promotion.statusCode} />
          </div>
          <div className="grid gap-2 text-sm sm:grid-cols-4">
            <Info label="Məbləğ" value={formatMoney(promotion.amount, promotion.currencyCode)} />
            <Info label="Yaradıldı" value={formatDate(promotion.createdAt)} />
            <Info label="Başlayır" value={formatDate(promotion.startsAt)} />
            <Info label="Bitir" value={formatDate(promotion.endsAt)} />
          </div>
          {promotion.rejectionReason ? (
            <p className="rounded-md border border-rose-100 bg-rose-50 px-3 py-2 text-sm text-rose-800">
              Səbəb: {promotion.rejectionReason}
            </p>
          ) : null}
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
                  Ləğv et
                </Button>
              </div>
            </div>
          ) : null}
        </div>

        <div className="flex flex-col gap-2 sm:flex-row lg:flex-col">
          <Button asChild variant="outline" className="h-10">
            <Link href={publicHref}>Elana bax</Link>
          </Button>
          <Button
            className="h-10 bg-emerald-600 text-white hover:bg-emerald-700"
            disabled={!pending || busy}
            onClick={onApprove}
          >
            <CheckCircle2 className="size-4" />
            Təsdiqlə
          </Button>
          <Button
            variant="outline"
            className="h-10"
            disabled={!pending || busy}
            onClick={onRejectStart}
          >
            <XCircle className="size-4" />
            Rədd et
          </Button>
          <Button
            variant="outline"
            className="h-10"
            disabled={!cancellable || busy}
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
      : normalized === "rejected" || normalized === "failed"
        ? "bg-rose-100 text-rose-800"
        : normalized === "expired"
          ? "bg-orange-100 text-orange-800"
          : normalized === "cancelled"
            ? "bg-slate-100 text-slate-700"
          : "bg-amber-100 text-amber-800"

  if (normalized === "cancelled") {
    return <Badge className={className}>Ləğv edilib</Badge>
  }

  const label =
    normalized === "active"
      ? "Aktiv"
      : normalized === "rejected" || normalized === "failed"
        ? "Rədd edilib"
        : normalized === "expired"
          ? "Vaxtı bitib"
          : "Gözləyir"

  return <Badge className={className}>{label}</Badge>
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

  if (normalized === "cancelled" || normalized === "canceled") {
    return "cancelled"
  }

  return normalized
}

function Info({ label, value }: { label: string; value: string }) {
  return (
    <div className="rounded-md bg-slate-50 px-3 py-2">
      <p className="text-xs text-slate-500">{label}</p>
      <p className="mt-0.5 truncate font-semibold text-slate-900">{value}</p>
    </div>
  )
}

function PromotionsSkeleton() {
  return (
    <div className="space-y-3">
      <Skeleton className="h-36 rounded-lg" />
      <Skeleton className="h-36 rounded-lg" />
      <Skeleton className="h-36 rounded-lg" />
    </div>
  )
}
