"use client"

import {
  Ban,
  CheckCircle2,
  Eye,
  MoreHorizontal,
  Store,
  XCircle,
} from "lucide-react"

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

import type {
  AdminSellerModerationItem,
  SellerModerationAction,
} from "../types"

export function SellersModerationTable({
  sellers,
  onViewDetail,
  onChangeStatus,
}: {
  sellers: AdminSellerModerationItem[]
  onViewDetail: (seller: AdminSellerModerationItem) => void
  onChangeStatus: (
    seller: AdminSellerModerationItem,
    action: SellerModerationAction
  ) => void
}) {
  return (
    <AdminDataTable>
      <div className="overflow-x-auto">
        <Table>
          <TableHeader>
            <TableRow className="bg-slate-50/80 hover:bg-slate-50/80">
              <TableHead className="min-w-72 px-4">Satıcı</TableHead>
              <TableHead className="min-w-32">Tip</TableHead>
              <TableHead className="min-w-56">Əlaqə</TableHead>
              <TableHead className="min-w-32">Şəhər</TableHead>
              <TableHead className="min-w-32">Status</TableHead>
              <TableHead className="min-w-40">Yaradılma tarixi</TableHead>
              <TableHead className="w-20 text-right">Əməliyyatlar</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {sellers.map((seller) => (
              <TableRow key={seller.id} className="hover:bg-slate-50">
                <TableCell className="px-4">
                  <div className="flex items-center gap-3">
                    <SellerLogo seller={seller} />
                    <div className="min-w-0">
                      <p className="truncate font-medium text-slate-950">
                        {getSellerName(seller)}
                      </p>
                      <p className="text-xs text-slate-500">
                        ID: {getSellerProfileId(seller)}
                      </p>
                    </div>
                  </div>
                </TableCell>
                <TableCell className="text-slate-600">
                  {seller.profileType || "-"}
                </TableCell>
                <TableCell className="text-slate-600">
                  <div className="min-w-0">
                    <p className="truncate">{seller.email || "-"}</p>
                    <p className="truncate text-xs text-slate-500">
                      {seller.phoneNumber || "-"}
                    </p>
                  </div>
                </TableCell>
                <TableCell className="text-slate-600">
                  {seller.cityName || "-"}
                </TableCell>
                <TableCell>
                  <StatusBadge
                    value={seller.moderationStatus ?? seller.status}
                  />
                </TableCell>
                <TableCell className="text-slate-600">
                  {formatDate(seller.createdAt)}
                </TableCell>
                <TableCell className="text-right">
                  <DropdownMenu>
                    <DropdownMenuTrigger asChild>
                      <Button
                        variant="ghost"
                        size="icon"
                        aria-label="Satıcı əməliyyatları"
                      >
                        <MoreHorizontal className="size-4" />
                      </Button>
                    </DropdownMenuTrigger>
                    <DropdownMenuContent align="end" className="w-44">
                      <DropdownMenuItem onClick={() => onViewDetail(seller)}>
                        <Eye className="size-4" />
                        Detala bax
                      </DropdownMenuItem>
                      <DropdownMenuSeparator />
                      <DropdownMenuItem
                        onClick={() => onChangeStatus(seller, "approve")}
                      >
                        <CheckCircle2 className="size-4" />
                        Təsdiqlə
                      </DropdownMenuItem>
                      <DropdownMenuItem
                        onClick={() => onChangeStatus(seller, "reject")}
                      >
                        <XCircle className="size-4" />
                        Rədd et
                      </DropdownMenuItem>
                      <DropdownMenuItem
                        variant="destructive"
                        onClick={() => onChangeStatus(seller, "block")}
                      >
                        <Ban className="size-4" />
                        Blokla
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

function SellerLogo({ seller }: { seller: AdminSellerModerationItem }) {
  if (seller.logoUrl) {
    return (
      <img
        src={resolveImageUrl(seller.logoUrl)}
        alt=""
        className="size-11 rounded-lg border border-slate-200 object-cover"
      />
    )
  }

  return (
    <span className="flex size-11 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
      <Store className="size-5" />
    </span>
  )
}

function getSellerName(seller: AdminSellerModerationItem) {
  return (
    seller.displayName ||
    seller.storeName ||
    seller.companyName ||
    seller.title ||
    seller.ownerName ||
    "Adsız satıcı"
  )
}

function getSellerProfileId(seller: AdminSellerModerationItem) {
  return seller.sellerProfileId ?? seller.id
}

function formatDate(value?: string | null) {
  if (!value) {
    return "-"
  }

  return new Intl.DateTimeFormat("az-AZ", {
    dateStyle: "medium",
  }).format(new Date(value))
}

function resolveImageUrl(value: string) {
  if (/^https?:\/\//i.test(value)) {
    return value
  }

  const baseUrl = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5000"
  return `${baseUrl.replace(/\/$/, "")}/${value.replace(/^\//, "")}`
}
