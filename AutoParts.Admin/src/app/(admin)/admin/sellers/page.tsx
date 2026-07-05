"use client"

import { useMemo, useState } from "react"
import { Ban, CheckCircle2, Clock, RefreshCcw, Store, XCircle } from "lucide-react"

import { EmptyState } from "@/components/admin/empty-state"
import { LoadingCard } from "@/components/admin/loading-card"
import { PageHeader } from "@/components/admin/page-header"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { ChangeSellerStatusDialog } from "@/features/admin-sellers/components/change-seller-status-dialog"
import { SellerDetailSheet } from "@/features/admin-sellers/components/seller-detail-sheet"
import { SellersModerationTable } from "@/features/admin-sellers/components/sellers-moderation-table"
import { useAdminSellersModeration } from "@/features/admin-sellers/hooks"
import {
  sellerModerationStatusOptions,
  type AdminSellerModerationItem,
  type SellerModerationAction,
} from "@/features/admin-sellers/types"
import { cn } from "@/lib/utils"

const takeOptions = [20, 50, 100]

export default function AdminSellersPage() {
  const [status, setStatus] = useState("all")
  const [take, setTake] = useState(50)
  const [detailSeller, setDetailSeller] =
    useState<AdminSellerModerationItem | null>(null)
  const [statusDialog, setStatusDialog] = useState<{
    seller: AdminSellerModerationItem
    action: SellerModerationAction
  } | null>(null)
  const moderationQuery = useAdminSellersModeration({ status: "all", take })
  const allSellers = useMemo(() => moderationQuery.data ?? [], [moderationQuery.data])
  const sellers = useMemo(() => filterSellersByStatus(allSellers, status), [allSellers, status])
  const statusCounts = useMemo(() => getStatusCounts(allSellers), [allSellers])

  function retry() {
    void moderationQuery.refetch()
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Satıcı moderasiyası"
        description="Satıcı profillərini yoxlayın, təsdiqləyin və ya bloklayın."
      />

      <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm shadow-slate-200/60">
        <div className="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
          <div className="flex min-w-0 flex-col gap-3">
            <div className="flex gap-2 overflow-x-auto pb-1">
              {sellerModerationStatusOptions.map((item) => (
                <button
                  key={item.value}
                  type="button"
                  onClick={() => setStatus(item.value)}
                  className={cn(
                    "flex min-h-10 shrink-0 items-center gap-2 rounded-lg border px-3 text-sm font-semibold",
                    status === item.value
                      ? "border-blue-200 bg-blue-50 text-blue-700"
                      : "border-slate-200 bg-white text-slate-600 hover:border-blue-200 hover:text-blue-700"
                  )}
                >
                  <StatusIcon status={item.value} />
                  <span>{item.label}</span>
                  <span className="rounded-full bg-slate-100 px-2 py-0.5 text-xs text-slate-600">
                    {item.value === "all" ? allSellers.length : statusCounts[item.value] ?? 0}
                  </span>
                </button>
              ))}
            </div>

            <Select
              value={String(take)}
              onValueChange={(value) => setTake(Number(value))}
            >
              <SelectTrigger className="h-10 w-full min-w-28 sm:w-28">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {takeOptions.map((item) => (
                  <SelectItem key={item} value={String(item)}>
                    {item}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>

          <Button
            type="button"
            variant="outline"
            className="h-10 w-full sm:w-fit"
            onClick={retry}
            disabled={moderationQuery.isFetching}
          >
            <RefreshCcw className="size-4" />
            Yenilə
          </Button>
        </div>
      </section>

      {moderationQuery.isLoading ? (
        <LoadingCard rows={take > 20 ? 8 : 5} />
      ) : moderationQuery.isError ? (
        <Alert variant="destructive">
          <AlertTitle>Satıcılar yüklənmədi</AlertTitle>
          <AlertDescription className="mt-2">
            Moderasiya siyahısını almaq mümkün olmadı. API bağlantısını və admin
            icazəsini yoxlayın.
          </AlertDescription>
          <Button
            type="button"
            variant="outline"
            className="mt-4 w-fit bg-white"
            onClick={retry}
          >
            Təkrar yoxla
          </Button>
        </Alert>
      ) : sellers.length ? (
        <SellersModerationTable
          sellers={sellers}
          onViewDetail={setDetailSeller}
          onChangeStatus={(seller, action) =>
            setStatusDialog({ seller, action })
          }
        />
      ) : (
        <EmptyState
          icon={Store}
          title="Satıcı tapılmadı"
          description="Seçilmiş filtrə uyğun moderasiya satıcısı yoxdur."
        />
      )}

      <SellerDetailSheet
        seller={detailSeller}
        open={Boolean(detailSeller)}
        onOpenChange={(open) => {
          if (!open) {
            setDetailSeller(null)
          }
        }}
      />

      <ChangeSellerStatusDialog
        key={`${statusDialog?.seller.id ?? "seller-empty"}-${statusDialog?.action ?? "action-empty"}`}
        seller={statusDialog?.seller}
        action={statusDialog?.action}
        open={Boolean(statusDialog)}
        onOpenChange={(open) => {
          if (!open) {
            setStatusDialog(null)
          }
        }}
      />
    </div>
  )
}

function filterSellersByStatus(sellers: AdminSellerModerationItem[], status: string) {
  if (status === "all") {
    return sellers
  }

  return sellers.filter((seller) => normalizeStatus(seller.moderationStatus ?? seller.status) === status)
}

function getStatusCounts(sellers: AdminSellerModerationItem[]) {
  return sellers.reduce<Record<string, number>>((counts, seller) => {
    const status = normalizeStatus(seller.moderationStatus ?? seller.status)
    counts[status] = (counts[status] ?? 0) + 1
    return counts
  }, {})
}

function normalizeStatus(value?: string | null) {
  return (value ?? "").trim().replace(/[\s_-]/g, "").toLowerCase()
}

function StatusIcon({ status }: { status: string }) {
  if (status === "pending") {
    return <Clock className="size-4" />
  }

  if (status === "approved") {
    return <CheckCircle2 className="size-4" />
  }

  if (status === "rejected") {
    return <XCircle className="size-4" />
  }

  if (status === "blocked") {
    return <Ban className="size-4" />
  }

  return <Store className="size-4" />
}
