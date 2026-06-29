"use client"

import { useMemo, useState } from "react"
import { FileSearch, RefreshCcw } from "lucide-react"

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
import { ChangeListingStatusDialog } from "@/features/admin-listings/components/change-listing-status-dialog"
import { ListingDetailSheet } from "@/features/admin-listings/components/listing-detail-sheet"
import { ListingsModerationTable } from "@/features/admin-listings/components/listings-moderation-table"
import { useAdminListingsModeration } from "@/features/admin-listings/hooks"
import {
  listingModerationStatusOptions,
  type AdminListingModerationItem,
  type ListingModerationAction,
} from "@/features/admin-listings/types"

const takeOptions = [20, 50, 100]

export default function AdminListingsPage() {
  const [status, setStatus] = useState("all")
  const [take, setTake] = useState(50)
  const [detailListing, setDetailListing] =
    useState<AdminListingModerationItem | null>(null)
  const [statusDialog, setStatusDialog] = useState<{
    listing: AdminListingModerationItem
    action: ListingModerationAction
  } | null>(null)
  const moderationQuery = useAdminListingsModeration({ status, take })
  const listings = useMemo(
    () => moderationQuery.data ?? [],
    [moderationQuery.data]
  )

  function retry() {
    void moderationQuery.refetch()
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Elan moderasiyası"
        description="Yeni və mövcud elanları yoxlayın, təsdiqləyin və ya bloklayın."
      />

      <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm shadow-slate-200/60">
        <div className="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
          <div className="grid gap-3 sm:grid-cols-2">
            <Select value={status} onValueChange={setStatus}>
              <SelectTrigger className="h-10 w-full min-w-44 sm:w-44">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {listingModerationStatusOptions.map((item) => (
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
          <AlertTitle>Elanlar yüklənmədi</AlertTitle>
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
      ) : listings.length ? (
        <ListingsModerationTable
          listings={listings}
          onViewDetail={setDetailListing}
          onChangeStatus={(listing, action) =>
            setStatusDialog({ listing, action })
          }
        />
      ) : (
        <EmptyState
          icon={FileSearch}
          title="Elan tapılmadı"
          description="Seçilmiş filtrə uyğun moderasiya elanı yoxdur."
        />
      )}

      <ListingDetailSheet
        listing={detailListing}
        open={Boolean(detailListing)}
        onOpenChange={(open) => {
          if (!open) {
            setDetailListing(null)
          }
        }}
      />

      <ChangeListingStatusDialog
        key={`${statusDialog?.listing.id ?? "listing-empty"}-${statusDialog?.action ?? "action-empty"}`}
        listing={statusDialog?.listing}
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
