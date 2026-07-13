"use client"

import {
  CalendarDays,
  ExternalLink,
  FileSearch,
  Flag,
  History,
  MessageSquareText,
  Target,
  UserRound,
} from "lucide-react"
import type { LucideIcon } from "lucide-react"
import Link from "next/link"

import { EmptyState } from "@/components/admin/empty-state"
import { StatusBadge } from "@/components/admin/status-badge"
import { Button } from "@/components/ui/button"
import { Separator } from "@/components/ui/separator"
import {
  Sheet,
  SheetContent,
  SheetDescription,
  SheetHeader,
  SheetTitle,
} from "@/components/ui/sheet"
import { Skeleton } from "@/components/ui/skeleton"
import { formatDate } from "@/lib/format"

import { normalizeReportStatus } from "../api"
import { useAdminReportDetail } from "../hooks"
import type { AdminReportDetail, AdminReportItem, AdminReportStatusHistory } from "../types"

export function ReportDetailSheet({
  reportId,
  fallbackReport,
  open,
  onOpenChange,
}: {
  reportId?: number | null
  fallbackReport?: AdminReportItem | null
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  const detailQuery = useAdminReportDetail(open ? reportId : null)
  const report = detailQuery.data ?? fallbackReport
  const histories =
    "statusHistory" in (report ?? {})
      ? ((report as AdminReportDetail).statusHistory ?? [])
      : []

  return (
    <Sheet open={open} onOpenChange={onOpenChange}>
      <SheetContent className="w-full overflow-y-auto sm:max-w-xl">
        <SheetHeader className="border-b border-slate-100 pr-12">
          <SheetTitle>Şikayət detalları</SheetTitle>
          <SheetDescription>
            Şikayət səbəbi, hədəf və status tarixçəsi.
          </SheetDescription>
        </SheetHeader>

        {detailQuery.isLoading && !report ? (
          <div className="space-y-4 p-4">
            <Skeleton className="h-20 w-full" />
            <Skeleton className="h-44 w-full" />
            <Skeleton className="h-32 w-full" />
          </div>
        ) : report ? (
          <div className="space-y-6 p-4">
            <div className="flex items-start gap-3">
              <span className="flex size-12 shrink-0 items-center justify-center rounded-xl bg-blue-50 text-blue-700">
                <FileSearch className="size-6" />
              </span>
              <div className="min-w-0 flex-1">
                <h3 className="truncate text-lg font-semibold text-slate-950">
                  {getReason(report)}
                </h3>
                <p className="mt-1 text-sm text-slate-500">ID: {report.id}</p>
                <div className="mt-3 flex flex-wrap gap-2">
                  <StatusBadge
                    value={normalizeReportStatus(report.statusCode ?? report.status)}
                  />
                  {report.targetType ? (
                    <StatusBadge value={report.targetType} />
                  ) : null}
                </div>
              </div>
            </div>

            <Button asChild variant="outline" className="w-full justify-center">
              <Link href={`/admin/reports/${report.id}`}>
                <ExternalLink className="size-4" />
                Tam admin detail səhifəsi
              </Link>
            </Button>

            <Separator />

            <dl className="grid gap-3 text-sm">
              <DetailRow icon={Flag} label="Səbəb" value={getReason(report)} />
              <DetailRow
                icon={Target}
                label="Hədəf"
                value={getTarget(report)}
              />
              <DetailRow
                icon={UserRound}
                label="Şikayət edən"
                value={getReporter(report)}
              />
              <DetailRow
                icon={CalendarDays}
                label="Yaradılma tarixi"
                value={formatDate(report.createdAt)}
              />
              <DetailText
                label="Admin qeydi"
                value={(report as AdminReportDetail).adminNote ?? (report as AdminReportDetail).reviewNote}
              />
              <DetailBlock
                icon={MessageSquareText}
                label="Təsvir"
                value={report.description}
              />
            </dl>

            <section className="space-y-3">
              <div>
                <h4 className="flex items-center gap-2 text-sm font-semibold text-slate-950">
                  <History className="size-4 text-blue-600" />
                  Status tarixçəsi
                </h4>
                <p className="text-sm text-slate-500">
                  Backend tərəfindən qaytarılan status dəyişiklikləri.
                </p>
              </div>
              {histories.length ? (
                <div className="space-y-2">
                  {histories.map((history, index) => (
                    <HistoryRow
                      key={`${index}-${formatHistory(history)}`}
                      history={history}
                    />
                  ))}
                </div>
              ) : (
                <div className="rounded-lg border border-dashed border-slate-200 p-4 text-sm text-slate-500">
                  Status tarixçəsi yoxdur.
                </div>
              )}
            </section>
          </div>
        ) : (
          <div className="p-4">
            <EmptyState
              icon={FileSearch}
              title="Şikayət seçilməyib"
              description="Detalları görmək üçün siyahıdan şikayət seçin."
            />
          </div>
        )}
      </SheetContent>
    </Sheet>
  )
}

function DetailRow({
  icon: Icon,
  label,
  value,
}: {
  icon: LucideIcon
  label: string
  value?: string | null
}) {
  return (
    <div className="flex items-center justify-between gap-4 rounded-lg border border-slate-100 bg-slate-50 px-3 py-2">
      <dt className="flex items-center gap-2 text-slate-500">
        <Icon className="size-4" />
        {label}
      </dt>
      <dd className="truncate text-right font-medium text-slate-800">
        {value || "-"}
      </dd>
    </div>
  )
}

function DetailText({
  label,
  value,
}: {
  label: string
  value?: string | null
}) {
  return (
    <div className="flex items-center justify-between gap-4 rounded-lg border border-slate-100 bg-slate-50 px-3 py-2">
      <dt className="text-slate-500">{label}</dt>
      <dd className="truncate text-right font-medium text-slate-800">
        {value || "-"}
      </dd>
    </div>
  )
}

function DetailBlock({
  icon: Icon,
  label,
  value,
}: {
  icon: LucideIcon
  label: string
  value?: string | null
}) {
  return (
    <div className="rounded-lg border border-slate-100 bg-slate-50 px-3 py-2">
      <dt className="flex items-center gap-2 text-slate-500">
        <Icon className="size-4" />
        {label}
      </dt>
      <dd className="mt-2 whitespace-pre-wrap text-sm font-medium text-slate-800">
        {value || "-"}
      </dd>
    </div>
  )
}

function HistoryRow({ history }: { history: AdminReportStatusHistory }) {
  return (
    <div className="rounded-lg border border-slate-100 bg-white p-3 text-sm text-slate-600">
      {formatHistory(history)}
    </div>
  )
}

function getReason(report: AdminReportItem) {
  return report.reasonTypeName || report.reasonName || report.reasonCode || "Şikayət"
}

function getTarget(report: AdminReportItem) {
  if (!report.targetType && !report.targetId) {
    return "-"
  }

  return `${report.targetType || "Hədəf"}${report.targetId ? ` #${report.targetId}` : ""}`
}

function getReporter(report: AdminReportItem) {
  return (
    report.reporterName ||
    report.reporterEmail ||
    (report.reporterUserId ? `İstifadəçi #${report.reporterUserId}` : "-")
  )
}

function formatHistory(history: AdminReportStatusHistory) {
  if (typeof history === "string") {
    return history
  }

  const transition =
    history.oldStatus || history.newStatus
      ? `${history.oldStatus || "-"} -> ${history.newStatus || "-"}`
      : "Status dəyişdi"
  const changedAt = history.changedAt ? `${formatDate(history.changedAt)}: ` : ""
  const reason = history.reason ? ` (${history.reason})` : ""

  return `${changedAt}${transition}${reason}`
}
