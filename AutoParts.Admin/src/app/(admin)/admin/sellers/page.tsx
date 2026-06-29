"use client"

import { useMemo, useState } from "react"
import { RefreshCcw, Store } from "lucide-react"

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
  const moderationQuery = useAdminSellersModeration({ status, take })
  const sellers = useMemo(
    () => moderationQuery.data ?? [],
    [moderationQuery.data]
  )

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
          <div className="grid gap-3 sm:grid-cols-2">
            <Select value={status} onValueChange={setStatus}>
              <SelectTrigger className="h-10 w-full min-w-44 sm:w-44">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {sellerModerationStatusOptions.map((item) => (
                  <SelectItem key={item.value} value={item.value}>
                    {item.label}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>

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
