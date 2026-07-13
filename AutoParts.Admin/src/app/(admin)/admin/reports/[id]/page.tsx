"use client"

import { useState } from "react"
import Link from "next/link"
import { useParams } from "next/navigation"
import {
  ArrowLeft,
  CheckCircle2,
  ExternalLink,
  FileSearch,
  History,
  LockKeyhole,
  RefreshCcw,
  RotateCcw,
  ShieldX,
  Target,
  UserRound,
} from "lucide-react"
import { toast } from "sonner"

import { EmptyState } from "@/components/admin/empty-state"
import { LoadingCard } from "@/components/admin/loading-card"
import { StatusBadge } from "@/components/admin/status-badge"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Textarea } from "@/components/ui/textarea"
import { normalizeReportStatus } from "@/features/admin-reports/api"
import {
  useAdminReportDetail,
  useChangeAdminReportStatus,
} from "@/features/admin-reports/hooks"
import type {
  AdminReportDetail,
  AdminReportStatusHistory,
  AdminReportTargetContext,
} from "@/features/admin-reports/types"
import { getApiErrorMessage } from "@/lib/api-client"
import { formatDate } from "@/lib/format"

export default function AdminReportDetailPage() {
  const params = useParams<{ id: string }>()
  const reportId = Number(params.id)
  const detailQuery = useAdminReportDetail(Number.isFinite(reportId) ? reportId : null)
  const report = detailQuery.data
  const statusMutation = useChangeAdminReportStatus()
  const [note, setNote] = useState("")

  async function changeStatus(status: string) {
    if (!report?.id) {
      return
    }

    if ((status === "resolved" || status === "rejected" || status === "closed") && !note.trim()) {
      toast.error("Status dəyişikliyi üçün admin qeydi daxil edin.")
      return
    }

    try {
      await statusMutation.mutateAsync({
        reportId: report.id,
        payload: { status, note: note.trim() || undefined },
      })
      toast.success("Şikayət statusu yeniləndi.")
      setNote("")
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  if (!Number.isFinite(reportId) || reportId <= 0) {
    return (
      <EmptyState
        icon={FileSearch}
        title="Şikayət ID düzgün deyil"
        description="Admin report detail üçün düzgün ID göndərin."
      />
    )
  }

  if (detailQuery.isLoading) {
    return <LoadingCard rows={8} />
  }

  if (detailQuery.isError) {
    return (
      <Alert variant="destructive">
        <AlertTitle>Şikayət yüklənmədi</AlertTitle>
        <AlertDescription>{getApiErrorMessage(detailQuery.error)}</AlertDescription>
      </Alert>
    )
  }

  if (!report) {
    return (
      <EmptyState
        icon={FileSearch}
        title="Şikayət tapılmadı"
        description="Bu ID ilə report tapılmadı."
      />
    )
  }

  const status = normalizeReportStatus(report.statusCode ?? report.status)

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-3 lg:flex-row lg:items-start lg:justify-between">
        <div className="min-w-0">
          <Button variant="ghost" className="mb-3 px-0" asChild>
            <Link href="/admin/reports">
              <ArrowLeft className="size-4" />
              Reports
            </Link>
          </Button>
          <div className="flex flex-wrap items-center gap-2">
            <StatusBadge value={status} />
            {report.targetType ? <Badge variant="outline">{report.targetType}</Badge> : null}
          </div>
          <h1 className="mt-2 break-words text-2xl font-semibold tracking-normal text-slate-950">
            {getReason(report)}
          </h1>
          <p className="mt-1 text-sm text-slate-500">Report ID: {report.id}</p>
        </div>
        <Button variant="outline" onClick={() => detailQuery.refetch()}>
          <RefreshCcw className="size-4" />
          Yenilə
        </Button>
      </div>

      <section className="grid gap-4 xl:grid-cols-[1fr_0.85fr]">
        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <FileSearch className="size-5 text-blue-600" />
              Report overview
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <DetailGrid
              rows={[
                ["Reason", getReason(report)],
                ["Status", status],
                ["Target", getTarget(report)],
                ["Created", formatDate(report.createdAt)],
                ["Updated", formatDate(report.updatedAt)],
                ["Reviewed", formatDate(report.reviewedAt)],
                ["Reviewed by", report.reviewedByUserId?.toString()],
              ]}
            />
            <TextBlock label="Description" value={report.description} />
            <TextBlock label="Admin review note" value={report.reviewNote ?? report.adminNote} />
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <UserRound className="size-5 text-blue-600" />
              Reporter
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            <DetailGrid
              rows={[
                ["Reporter user ID", report.reporterUserId?.toString()],
                ["Name", report.reporterName],
                ["Email", report.reporterEmail],
                ["Phone", report.reporterPhoneNumber],
              ]}
            />
            {report.reporterUserId ? (
              <Button variant="outline" className="w-full" asChild>
                <Link href={`/admin/users/${report.reporterUserId}`}>
                  <ExternalLink className="size-4" />
                  Admin user detail
                </Link>
              </Button>
            ) : null}
          </CardContent>
        </Card>
      </section>

      <section className="grid gap-4 xl:grid-cols-[1fr_0.85fr]">
        <TargetContextCard context={report.targetContext} report={report} />

        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle>Status / resolution</CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            <Textarea
              value={note}
              onChange={(event) => setNote(event.target.value)}
              placeholder="Admin qeydi..."
              className="min-h-28"
            />
            <div className="grid gap-2 sm:grid-cols-2">
              <Button
                className="bg-emerald-600 text-white hover:bg-emerald-700"
                disabled={statusMutation.isPending}
                onClick={() => changeStatus("resolved")}
              >
                <CheckCircle2 className="size-4" />
                Resolve
              </Button>
              <Button
                variant="destructive"
                disabled={statusMutation.isPending}
                onClick={() => changeStatus("rejected")}
              >
                <ShieldX className="size-4" />
                Dismiss
              </Button>
              <Button
                variant="outline"
                disabled={statusMutation.isPending || status === "pending"}
                onClick={() => changeStatus("pending")}
              >
                <RotateCcw className="size-4" />
                Reopen
              </Button>
              <Button
                variant="outline"
                disabled={statusMutation.isPending}
                onClick={() => changeStatus("closed")}
              >
                Close
              </Button>
            </div>
            <p className="text-xs text-slate-500">
              Resolve, dismiss və close əməliyyatları mövcud report status endpoint-i ilə aparılır.
            </p>
          </CardContent>
        </Card>
      </section>

      <Card className="border-slate-200 bg-white shadow-sm">
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <History className="size-5 text-blue-600" />
            Status history
          </CardTitle>
        </CardHeader>
        <CardContent>
          {report.statusHistory?.length ? (
            <div className="space-y-2">
              {report.statusHistory.map((history, index) => (
                <HistoryRow key={`${index}-${formatHistory(history)}`} history={history} />
              ))}
            </div>
          ) : (
            <EmptyState
              icon={History}
              title="Status tarixçəsi yoxdur"
              description="Bu report üçün status dəyişikliyi qeydi tapılmadı."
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
              ["Report ID", report.id.toString()],
              ["Target type", report.targetType],
              ["Target ID", report.targetId?.toString()],
              ["Reporter user ID", report.reporterUserId?.toString()],
            ]}
          />
        </CardContent>
      </Card>
    </div>
  )
}

function TargetContextCard({
  context,
  report,
}: {
  context?: AdminReportTargetContext | null
  report: AdminReportDetail
}) {
  const isMessage =
    (context?.targetType ?? report.targetType ?? "").toLowerCase().includes("message")
  const adminPath = context?.adminPath ?? getFallbackAdminPath(report)

  return (
    <Card className="border-slate-200 bg-white shadow-sm">
      <CardHeader>
        <CardTitle className="flex items-center gap-2">
          <Target className="size-5 text-blue-600" />
          Reported target
        </CardTitle>
      </CardHeader>
      <CardContent className="space-y-3">
        <DetailGrid
          rows={[
            ["Target type", context?.targetType ?? report.targetType],
            ["Target ID", (context?.targetId ?? report.targetId)?.toString()],
            ["Title/name", context?.title ?? context?.name],
            ["Status", context?.status],
            ["Owner user ID", context?.ownerUserId?.toString()],
            ["Seller profile ID", context?.sellerProfileId?.toString()],
            ["Customer user ID", context?.customerUserId?.toString()],
            ["Email", context?.email],
          ]}
        />
        {isMessage || context?.isPrivateContentRedacted ? (
          <Alert>
            <LockKeyhole className="size-4" />
            <AlertTitle>Privacy-safe message handling</AlertTitle>
            <AlertDescription>
              {context?.privacyNote ||
                "Message report detail does not expose full private conversations."}
            </AlertDescription>
          </Alert>
        ) : null}
        {adminPath && !isMessage ? (
          <Button variant="outline" className="w-full" asChild>
            <Link href={adminPath}>
              <ExternalLink className="size-4" />
              Open admin target
            </Link>
          </Button>
        ) : null}
        {context?.publicPath && !isMessage ? (
          <Button variant="outline" className="w-full" asChild>
            <Link href={context.publicPath}>
              <ExternalLink className="size-4" />
              Open public target
            </Link>
          </Button>
        ) : null}
      </CardContent>
    </Card>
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

function TextBlock({ label, value }: { label: string; value?: string | null }) {
  return (
    <div className="rounded-lg border border-slate-100 bg-slate-50 p-3">
      <p className="text-xs font-medium uppercase text-slate-500">{label}</p>
      <p className="mt-1 whitespace-pre-wrap break-words text-sm text-slate-800">
        {value || "—"}
      </p>
    </div>
  )
}

function HistoryRow({ history }: { history: AdminReportStatusHistory }) {
  if (typeof history === "string") {
    return (
      <div className="rounded-lg border border-slate-100 bg-slate-50 p-3 text-sm text-slate-700">
        {history}
      </div>
    )
  }

  return (
    <div className="rounded-lg border border-slate-100 bg-slate-50 p-3">
      <div className="flex flex-wrap items-center gap-2">
        <StatusBadge value={history.oldStatus} />
        <span className="text-xs text-slate-400">→</span>
        <StatusBadge value={history.newStatus} />
      </div>
      <p className="mt-2 text-xs text-slate-500">
        {formatDate(history.changedAt)}
        {history.changedByUserId ? ` · Admin #${history.changedByUserId}` : ""}
      </p>
      {history.reason ? <p className="mt-1 text-sm text-slate-700">{history.reason}</p> : null}
    </div>
  )
}

function getReason(report: AdminReportDetail) {
  return report.reasonTypeName || report.reasonName || report.reasonCode || "Şikayət"
}

function getTarget(report: AdminReportDetail) {
  return `${report.targetType || "Target"}${report.targetId ? ` #${report.targetId}` : ""}`
}

function getFallbackAdminPath(report: AdminReportDetail) {
  const targetType = (report.targetType ?? "").toLowerCase()
  const targetId = report.targetId

  if (!targetId) {
    return null
  }

  if (targetType.includes("listing")) return `/admin/listings/${targetId}`
  if (targetType.includes("seller")) return `/admin/sellers/${targetId}`
  if (targetType.includes("user")) return `/admin/users/${targetId}`
  if (targetType.includes("partrequest") || targetType.includes("request")) {
    return `/admin/requests/${targetId}`
  }

  return null
}

function formatHistory(history: AdminReportStatusHistory) {
  return typeof history === "string"
    ? history
    : `${history.changedAt}-${history.oldStatus}-${history.newStatus}`
}
