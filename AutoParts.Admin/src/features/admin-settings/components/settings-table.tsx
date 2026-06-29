"use client"

import { MoreHorizontal, PencilLine, Settings } from "lucide-react"

import { AdminDataTable } from "@/components/admin/admin-data-table"
import { StatusBadge } from "@/components/admin/status-badge"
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

import type { AdminSetting } from "../types"

export function SettingsTable({
  settings,
  onEdit,
}: {
  settings: AdminSetting[]
  onEdit: (setting: AdminSetting) => void
}) {
  return (
    <AdminDataTable>
      <div className="overflow-x-auto">
        <Table>
          <TableHeader>
            <TableRow className="bg-slate-50/80 hover:bg-slate-50/80">
              <TableHead className="min-w-72 px-4">Açar</TableHead>
              <TableHead className="min-w-64">Dəyər</TableHead>
              <TableHead className="min-w-28">Tip</TableHead>
              <TableHead className="min-w-32">Qrup</TableHead>
              <TableHead className="min-w-24">Public</TableHead>
              <TableHead className="min-w-40">Son yenilənmə</TableHead>
              <TableHead className="w-20 text-right">Əməliyyatlar</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {settings.map((setting) => (
              <TableRow key={setting.key} className="hover:bg-slate-50">
                <TableCell className="px-4">
                  <div className="flex items-center gap-3">
                    <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
                      <Settings className="size-5" />
                    </span>
                    <div className="min-w-0">
                      <p className="truncate font-medium text-slate-950">
                        {setting.key}
                      </p>
                      <p className="line-clamp-1 text-xs text-slate-500">
                        {setting.description || "Sistem ayarı"}
                      </p>
                    </div>
                  </div>
                </TableCell>
                <TableCell className="max-w-sm text-slate-600">
                  <span className="line-clamp-2 break-all">
                    {setting.value || "-"}
                  </span>
                </TableCell>
                <TableCell className="text-slate-600">
                  {setting.valueType || setting.type || "-"}
                </TableCell>
                <TableCell className="text-slate-600">
                  {setting.groupName || setting.group || "-"}
                </TableCell>
                <TableCell>
                  <StatusBadge value={setting.isPublic ?? false} />
                </TableCell>
                <TableCell className="text-slate-600">
                  {formatDate(setting.updatedAt)}
                </TableCell>
                <TableCell className="text-right">
                  <DropdownMenu>
                    <DropdownMenuTrigger asChild>
                      <Button
                        variant="ghost"
                        size="icon"
                        aria-label="Ayar əməliyyatları"
                      >
                        <MoreHorizontal className="size-4" />
                      </Button>
                    </DropdownMenuTrigger>
                    <DropdownMenuContent align="end" className="w-40">
                      <DropdownMenuItem onClick={() => onEdit(setting)}>
                        <PencilLine className="size-4" />
                        Redaktə et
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
