"use client"

import { FileText, PencilLine } from "lucide-react"

import { AdminDataTable } from "@/components/admin/admin-data-table"
import { StatusBadge } from "@/components/admin/status-badge"
import { Button } from "@/components/ui/button"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { formatDate } from "@/lib/format"

import type { StaticContent, StaticContentTranslation } from "../types"

export function StaticContentTable({
  content,
  translation,
  canEditTranslation,
  onEditTranslation,
}: {
  content: StaticContent
  translation?: StaticContentTranslation | null
  canEditTranslation: boolean
  onEditTranslation: () => void
}) {
  return (
    <AdminDataTable>
      <div className="overflow-x-auto">
        <Table>
          <TableHeader>
            <TableRow className="bg-slate-50/80 hover:bg-slate-50/80">
              <TableHead className="min-w-56 px-4">Kod</TableHead>
              <TableHead className="min-w-28">Dil</TableHead>
              <TableHead className="min-w-56">Başlıq</TableHead>
              <TableHead className="min-w-72">Mətn</TableHead>
              <TableHead className="min-w-28">Status</TableHead>
              <TableHead className="min-w-36">Updated date</TableHead>
              <TableHead className="w-20 text-right">Actions</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            <TableRow className="hover:bg-slate-50">
              <TableCell className="px-4">
                <div className="flex items-center gap-3">
                  <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
                    <FileText className="size-4" />
                  </span>
                  <div className="min-w-0">
                    <p className="truncate font-medium text-slate-950">
                      {content.code}
                    </p>
                    <p className="text-xs text-slate-500">ID: {content.id}</p>
                  </div>
                </div>
              </TableCell>
              <TableCell className="text-slate-600">Default</TableCell>
              <TableCell className="max-w-sm text-slate-600">
                <span className="line-clamp-2 break-words">
                  {content.defaultTitle || "-"}
                </span>
              </TableCell>
              <TableCell className="max-w-lg text-slate-600">
                <span className="line-clamp-2 break-words">
                  {content.defaultBody || "-"}
                </span>
              </TableCell>
              <TableCell>
                <StatusBadge value={content.isActive} />
              </TableCell>
              <TableCell className="text-slate-600">
                {formatDate(content.updatedAt)}
              </TableCell>
              <TableCell className="text-right">
                <Button
                  type="button"
                  variant="ghost"
                  size="icon"
                  aria-label="Static content translation edit"
                  disabled={!canEditTranslation}
                  onClick={onEditTranslation}
                >
                  <PencilLine className="size-4" />
                </Button>
              </TableCell>
            </TableRow>
            {translation ? (
              <TableRow className="hover:bg-slate-50">
                <TableCell className="px-4 text-sm text-slate-600">
                  {content.code}
                </TableCell>
                <TableCell className="text-slate-600">
                  {translation.languageCode || translation.languageId}
                </TableCell>
                <TableCell className="max-w-sm text-slate-600">
                  <span className="line-clamp-2 break-words">
                    {translation.title || "-"}
                  </span>
                </TableCell>
                <TableCell className="max-w-lg text-slate-600">
                  <span className="line-clamp-2 break-words">
                    {translation.body || "-"}
                  </span>
                </TableCell>
                <TableCell>
                  <StatusBadge value="localized" />
                </TableCell>
                <TableCell className="text-slate-600">
                  {formatDate(translation.updatedAt)}
                </TableCell>
                <TableCell className="text-right">
                  <Button
                    type="button"
                    variant="ghost"
                    size="icon"
                    aria-label="Static content translation edit"
                    onClick={onEditTranslation}
                  >
                    <PencilLine className="size-4" />
                  </Button>
                </TableCell>
              </TableRow>
            ) : null}
          </TableBody>
        </Table>
      </div>
    </AdminDataTable>
  )
}
