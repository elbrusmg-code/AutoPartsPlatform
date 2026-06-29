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
import { ChangeReportStatusDialog } from "@/features/admin-reports/components/change-report-status-dialog"
import { ReportDetailSheet } from "@/features/admin-reports/components/report-detail-sheet"
import { ReportsTable } from "@/features/admin-reports/components/reports-table"
import { usePendingAdminReports } from "@/features/admin-reports/hooks"
import {
  reportStatusFilterOptions,
  type AdminReportItem,
} from "@/features/admin-reports/types"

const takeOptions = [20, 50, 100]

export default function AdminReportsPage() {
  const [status, setStatus] = useState("all")
  const [take, setTake] = useState(50)
  const [detailReport, setDetailReport] = useState<AdminReportItem | null>(null)
  const [statusReport, setStatusReport] = useState<AdminReportItem | null>(null)
  const reportsQuery = usePendingAdminReports({ status, take })
  const reports = useMemo(() => reportsQuery.data ?? [], [reportsQuery.data])

  function retry() {
    void reportsQuery.refetch()
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Şikayətlər"
        description="İstifadəçi şikayətlərini yoxlayın və idarə edin."
      />

      <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm shadow-slate-200/60">
        <div className="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
          <div className="grid gap-3 sm:grid-cols-2">
            <Select value={status} onValueChange={setStatus}>
              <SelectTrigger className="h-10 w-full min-w-44 sm:w-44">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {reportStatusFilterOptions.map((item) => (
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
            disabled={reportsQuery.isFetching}
          >
            <RefreshCcw className="size-4" />
            Yenilə
          </Button>
        </div>
      </section>

      {reportsQuery.isLoading ? (
        <LoadingCard rows={take > 20 ? 8 : 5} />
      ) : reportsQuery.isError ? (
        <Alert variant="destructive">
          <AlertTitle>Şikayətlər yüklənmədi</AlertTitle>
          <AlertDescription className="mt-2">
            Pending şikayət siyahısını almaq mümkün olmadı. API bağlantısını və
            admin icazəsini yoxlayın.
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
      ) : reports.length ? (
        <ReportsTable
          reports={reports}
          onViewDetail={setDetailReport}
          onChangeStatus={setStatusReport}
        />
      ) : (
        <EmptyState
          icon={FileSearch}
          title="Şikayət tapılmadı"
          description="Seçilmiş filtrə uyğun pending şikayət yoxdur."
        />
      )}

      <ReportDetailSheet
        reportId={detailReport?.id}
        fallbackReport={detailReport}
        open={Boolean(detailReport)}
        onOpenChange={(open) => {
          if (!open) {
            setDetailReport(null)
          }
        }}
      />

      <ChangeReportStatusDialog
        key={`${statusReport?.id ?? "report-empty"}-${statusReport?.statusCode ?? statusReport?.status ?? "status-empty"}`}
        report={statusReport}
        open={Boolean(statusReport)}
        onOpenChange={(open) => {
          if (!open) {
            setStatusReport(null)
          }
        }}
      />
    </div>
  )
}
