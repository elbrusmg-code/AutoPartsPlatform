"use client"

import { Eye, FileClock, MoreHorizontal } from "lucide-react"

import { AdminDataTable } from "@/components/admin/admin-data-table"
import { Button } from "@/components/ui/button"
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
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

import type { AdminLogItem } from "../types"

export function LogsTable({
  logs,
  onViewDetail,
}: {
  logs: AdminLogItem[]
  onViewDetail: (log: AdminLogItem) => void
}) {
  return (
    <AdminDataTable>
      <div className="overflow-x-auto">
        <Table>
          <TableHeader>
            <TableRow className="bg-slate-50/80 hover:bg-slate-50/80">
              <TableHead className="min-w-72 px-4">Hadisə</TableHead>
              <TableHead className="min-w-44">Entity</TableHead>
              <TableHead className="min-w-44">İstifadəçi/Admin</TableHead>
              <TableHead className="min-w-36">IP</TableHead>
              <TableHead className="min-w-40">Tarix</TableHead>
              <TableHead className="w-20 text-right">Əməliyyatlar</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {logs.map((log) => (
              <TableRow key={`${log.type}-${log.id}`} className="hover:bg-slate-50">
                <TableCell className="px-4">
                  <div className="flex items-center gap-3">
                    <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
                      <FileClock className="size-5" />
                    </span>
                    <div className="min-w-0">
                      <p className="truncate font-medium text-slate-950">
                        {getAction(log)}
                      </p>
                      <p className="line-clamp-1 text-xs text-slate-500">
                        {log.description || log.changedColumns || `ID: ${log.id}`}
                      </p>
                    </div>
                  </div>
                </TableCell>
                <TableCell className="text-slate-600">
                  {getEntity(log)}
                </TableCell>
                <TableCell className="text-slate-600">
                  {getActor(log)}
                </TableCell>
                <TableCell className="text-slate-600">
                  {log.ipAddress || "-"}
                </TableCell>
                <TableCell className="text-slate-600">
                  {formatDate(log.createdAt)}
                </TableCell>
                <TableCell className="text-right">
                  <DropdownMenu>
                    <DropdownMenuTrigger asChild>
                      <Button
                        variant="ghost"
                        size="icon"
                        aria-label="Log əməliyyatları"
                      >
                        <MoreHorizontal className="size-4" />
                      </Button>
                    </DropdownMenuTrigger>
                    <DropdownMenuContent align="end" className="w-40">
                      <DropdownMenuItem onClick={() => onViewDetail(log)}>
                        <Eye className="size-4" />
                        Detala bax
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

export function getAction(log: AdminLogItem) {
  return log.action || log.actionCode || "Hadisə"
}

export function getEntity(log: AdminLogItem) {
  if (!log.entityName && !log.entityId) {
    return "-"
  }

  return `${log.entityName || "Entity"}${log.entityId ? ` #${log.entityId}` : ""}`
}

export function getActor(log: AdminLogItem) {
  if (log.adminUserId) {
    return `Admin #${log.adminUserId}`
  }

  if (log.userId) {
    return `İstifadəçi #${log.userId}`
  }

  return "-"
}
