"use client"

import { Languages, MoreHorizontal, PencilLine, Trash2 } from "lucide-react"

import { AdminDataTable } from "@/components/admin/admin-data-table"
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

import type { EntityTranslation } from "../types"

export function EntityTranslationsTable({
  translations,
  onEdit,
  onDelete,
}: {
  translations: EntityTranslation[]
  onEdit: (translation: EntityTranslation) => void
  onDelete: (translation: EntityTranslation) => void
}) {
  return (
    <AdminDataTable>
      <div className="overflow-x-auto">
        <Table>
          <TableHeader>
            <TableRow className="bg-slate-50/80 hover:bg-slate-50/80">
              <TableHead className="min-w-56 px-4">Entity</TableHead>
              <TableHead className="min-w-36">Field</TableHead>
              <TableHead className="min-w-28">Language</TableHead>
              <TableHead className="min-w-72">Value</TableHead>
              <TableHead className="min-w-36">Updated date</TableHead>
              <TableHead className="w-20 text-right">Actions</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {translations.map((translation) => (
              <TableRow key={translation.id} className="hover:bg-slate-50">
                <TableCell className="px-4">
                  <div className="flex items-center gap-3">
                    <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
                      <Languages className="size-4" />
                    </span>
                    <div className="min-w-0">
                      <p className="truncate font-medium text-slate-950">
                        {translation.entityName}
                      </p>
                      <p className="text-xs text-slate-500">
                        ID: {translation.entityId}
                      </p>
                    </div>
                  </div>
                </TableCell>
                <TableCell className="text-slate-600">
                  {translation.fieldName}
                </TableCell>
                <TableCell className="text-slate-600">
                  {translation.languageCode || translation.languageId}
                </TableCell>
                <TableCell className="max-w-lg text-slate-600">
                  <span className="line-clamp-2 break-words">
                    {translation.value || "-"}
                  </span>
                </TableCell>
                <TableCell className="text-slate-600">
                  {formatDate(translation.updatedAt)}
                </TableCell>
                <TableCell className="text-right">
                  <DropdownMenu>
                    <DropdownMenuTrigger asChild>
                      <Button
                        variant="ghost"
                        size="icon"
                        aria-label="Translation actions"
                      >
                        <MoreHorizontal className="size-4" />
                      </Button>
                    </DropdownMenuTrigger>
                    <DropdownMenuContent align="end" className="w-44">
                      <DropdownMenuItem onClick={() => onEdit(translation)}>
                        <PencilLine className="size-4" />
                        Edit
                      </DropdownMenuItem>
                      <DropdownMenuSeparator />
                      <DropdownMenuItem
                        variant="destructive"
                        onClick={() => onDelete(translation)}
                      >
                        <Trash2 className="size-4" />
                        Delete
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
