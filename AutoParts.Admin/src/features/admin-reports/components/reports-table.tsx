"use client"

import { ExternalLink, Eye, FileSearch, MoreHorizontal, PencilLine } from "lucide-react"
import Link from "next/link"

import { AdminDataTable } from "@/components/admin/admin-data-table"
import { StatusBadge } from "@/components/admin/status-badge"
import { Button } from "@/components/ui/button"
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { formatDate } from "@/lib/format"

import { normalizeReportStatus } from "../api"
import type { AdminReportItem } from "../types"

export function ReportsTable({
  reports,
  onViewDetail,
  onChangeStatus,
}: {
  reports: AdminReportItem[]
  onViewDetail: (report: AdminReportItem) => void
  onChangeStatus: (report: AdminReportItem) => void
}) {
  return (
    <AdminDataTable>
      <div className="overflow-x-auto">
        <Table>
          <TableHeader>
            <TableRow className="bg-slate-50/80 hover:bg-slate-50/80">
              <TableHead className="min-w-72 px-4">Şikayət</TableHead>
              <TableHead className="min-w-44">Hədəf</TableHead>
              <TableHead className="min-w-52">Şikayət edən</TableHead>
              <TableHead className="min-w-32">Status</TableHead>
              <TableHead className="min-w-40">Tarix</TableHead>
              <TableHead className="w-20 text-right">Əməliyyatlar</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {reports.map((report) => (
              <TableRow key={report.id} className="hover:bg-slate-50">
                <TableCell className="px-4">
                  <div className="flex items-center gap-3">
                    <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
                      <FileSearch className="size-5" />
                    </span>
                    <div className="min-w-0">
                      <p className="truncate font-medium text-slate-950">
                        {getReason(report)}
                      </p>
                      <p className="line-clamp-1 text-xs text-slate-500">
                        {report.description || `ID: ${report.id}`}
                      </p>
                    </div>
                  </div>
                </TableCell>
                <TableCell className="text-slate-600">
                  {getTarget(report)}
                </TableCell>
                <TableCell className="text-slate-600">
                  <div className="min-w-0">
                    <p className="truncate">
                      {report.reporterName ||
                        report.reporterEmail ||
                        (report.reporterUserId
                          ? `İstifadəçi #${report.reporterUserId}`
                          : "-")}
                    </p>
                    {report.reporterEmail ? (
                      <p className="truncate text-xs text-slate-500">
                        {report.reporterEmail}
                      </p>
                    ) : null}
                  </div>
                </TableCell>
                <TableCell>
                  <StatusBadge
                    value={normalizeReportStatus(report.statusCode ?? report.status)}
                  />
                </TableCell>
                <TableCell className="text-slate-600">
                  {formatDate(report.createdAt)}
                </TableCell>
                <TableCell className="text-right">
                  <DropdownMenu>
                    <DropdownMenuTrigger asChild>
                      <Button
                        variant="ghost"
                        size="icon"
                        aria-label="Şikayət əməliyyatları"
                      >
                        <MoreHorizontal className="size-4" />
                      </Button>
                    </DropdownMenuTrigger>
                    <DropdownMenuContent align="end" className="w-44">
                      <DropdownMenuItem onClick={() => onViewDetail(report)}>
                        <Eye className="size-4" />
                        Detala bax
                      </DropdownMenuItem>
                      <DropdownMenuItem asChild>
                        <Link href={`/admin/reports/${report.id}`}>
                          <ExternalLink className="size-4" />
                          Detail page
                        </Link>
                      </DropdownMenuItem>
                      <DropdownMenuSeparator />
                      <DropdownMenuItem onClick={() => onChangeStatus(report)}>
                        <PencilLine className="size-4" />
                        Statusu dəyiş
                      </DropdownMenuItem>
                    </DropdownMenuContent>
                  </DropdownMenu>
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </div>
    </AdminDataTable>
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
