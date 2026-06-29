"use client"

import { MoreHorizontal, PencilLine, Search } from "lucide-react"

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

import type { SeoMetadata } from "../types"

export function SeoMetadataTable({
  items,
  onEdit,
}: {
  items: SeoMetadata[]
  onEdit: (metadata: SeoMetadata) => void
}) {
  return (
    <AdminDataTable>
      <div className="overflow-x-auto">
        <Table>
          <TableHeader>
            <TableRow className="bg-slate-50/80 hover:bg-slate-50/80">
              <TableHead className="min-w-56 px-4">Page</TableHead>
              <TableHead className="min-w-24">Dil</TableHead>
              <TableHead className="min-w-56">Title</TableHead>
              <TableHead className="min-w-72">Description</TableHead>
              <TableHead className="min-w-56">Canonical</TableHead>
              <TableHead className="min-w-36">Updated</TableHead>
              <TableHead className="w-20 text-right">Actions</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {items.map((metadata) => (
              <TableRow key={metadata.id} className="hover:bg-slate-50">
                <TableCell className="px-4">
                  <div className="flex items-center gap-3">
                    <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
                      <Search className="size-4" />
                    </span>
                    <div className="min-w-0">
                      <p className="truncate font-medium text-slate-950">
                        {metadata.pageCode}
                      </p>
                      <p className="text-xs text-slate-500">
                        {metadata.entityName
                          ? `${metadata.entityName} #${metadata.entityId ?? "-"}`
                          : "Global page"}
                      </p>
                    </div>
                  </div>
                </TableCell>
                <TableCell className="text-slate-600">
                  {metadata.languageCode || metadata.languageId || "Global"}
                </TableCell>
                <TableCell className="max-w-sm text-slate-600">
                  <span className="line-clamp-2 break-words">
                    {metadata.metaTitle || "-"}
                  </span>
                </TableCell>
                <TableCell className="max-w-lg text-slate-600">
                  <span className="line-clamp-2 break-words">
                    {metadata.metaDescription || "-"}
                  </span>
                </TableCell>
                <TableCell className="max-w-sm text-slate-600">
                  <span className="line-clamp-2 break-all">
                    {metadata.canonicalUrl || "-"}
                  </span>
                </TableCell>
                <TableCell className="text-slate-600">
                  {formatDate(metadata.updatedAt)}
                </TableCell>
                <TableCell className="text-right">
                  <DropdownMenu>
                    <DropdownMenuTrigger asChild>
                      <Button
                        variant="ghost"
                        size="icon"
                        aria-label="SEO actions"
                      >
                        <MoreHorizontal className="size-4" />
                      </Button>
                    </DropdownMenuTrigger>
                    <DropdownMenuContent align="end" className="w-40">
                      <DropdownMenuItem onClick={() => onEdit(metadata)}>
                        <PencilLine className="size-4" />
                        Edit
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
