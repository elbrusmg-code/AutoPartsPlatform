"use client"

import Link from "next/link"
import {
  Ban,
  CheckCircle2,
  Eye,
  ExternalLink,
  MoreHorizontal,
  PackageSearch,
  XCircle,
} from "lucide-react"

import { AdminImage } from "@/components/admin/admin-image"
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
  AdminListingModerationItem,
  ListingModerationAction,
} from "../types"

export function ListingsModerationTable({
  listings,
  onViewDetail,
  onChangeStatus,
}: {
  listings: AdminListingModerationItem[]
  onViewDetail: (listing: AdminListingModerationItem) => void
  onChangeStatus: (
    listing: AdminListingModerationItem,
    action: ListingModerationAction
  ) => void
}) {
  return (
    <AdminDataTable>
      <div className="overflow-x-auto">
        <Table>
          <TableHeader>
            <TableRow className="bg-slate-50/80 hover:bg-slate-50/80">
              <TableHead className="min-w-72 px-4">Elan</TableHead>
              <TableHead className="min-w-44">Satıcı</TableHead>
              <TableHead className="min-w-32">Qiymət</TableHead>
              <TableHead className="min-w-32">Şəhər</TableHead>
              <TableHead className="min-w-32">Status</TableHead>
              <TableHead className="min-w-40">Yaradılma tarixi</TableHead>
              <TableHead className="w-20 text-right">Əməliyyatlar</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {listings.map((listing) => (
              <TableRow key={listing.id} className="hover:bg-slate-50">
                <TableCell className="px-4">
                  <div className="flex items-center gap-3">
                    <ListingThumb listing={listing} />
                    <div className="min-w-0">
                      <p className="truncate font-medium text-slate-950">
                        {getListingTitle(listing)}
                      </p>
                      <p className="text-xs text-slate-500">ID: {listing.id}</p>
                    </div>
                  </div>
                </TableCell>
                <TableCell className="text-slate-600">
                  {getSellerName(listing)}
                </TableCell>
                <TableCell className="font-medium text-slate-700">
                  {formatMoney(listing.price, listing.currencyCode)}
                </TableCell>
                <TableCell className="text-slate-600">
                  {listing.cityName || "-"}
                </TableCell>
                <TableCell>
                  <StatusBadge
                    value={listing.moderationStatus ?? listing.status}
                  />
                </TableCell>
                <TableCell className="text-slate-600">
                  {formatDate(listing.createdAt)}
                </TableCell>
                <TableCell className="text-right">
                  <DropdownMenu>
                    <DropdownMenuTrigger asChild>
                      <Button
                        variant="ghost"
                        size="icon"
                        aria-label="Elan əməliyyatları"
                      >
                        <MoreHorizontal className="size-4" />
                      </Button>
                    </DropdownMenuTrigger>
                    <DropdownMenuContent align="end" className="w-44">
                      <DropdownMenuItem onClick={() => onViewDetail(listing)}>
                        <Eye className="size-4" />
                        Sheet detail
                      </DropdownMenuItem>
                      <DropdownMenuItem asChild>
                        <Link href={`/admin/listings/${listing.id}`}>
                          <ExternalLink className="size-4" />
                          Detail page
                        </Link>
                      </DropdownMenuItem>
                      <DropdownMenuSeparator />
                      <DropdownMenuItem
                        onClick={() => onChangeStatus(listing, "approve")}
                      >
                        <CheckCircle2 className="size-4" />
                        Təsdiqlə
                      </DropdownMenuItem>
                      <DropdownMenuItem
                        onClick={() => onChangeStatus(listing, "reject")}
                      >
                        <XCircle className="size-4" />
                        Rədd et
                      </DropdownMenuItem>
                      <DropdownMenuItem
                        variant="destructive"
                        onClick={() => onChangeStatus(listing, "block")}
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

function ListingThumb({ listing }: { listing: AdminListingModerationItem }) {
  const imageUrl = listing.mainImageUrl ?? listing.imageUrl

  if (imageUrl) {
    return (
      <AdminImage
        src={imageUrl}
        alt={getListingTitle(listing)}
        className="size-11 rounded-lg border border-slate-200 object-cover"
        width={44}
        height={44}
      />
    )
  }

  return (
    <span className="flex size-11 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
      <PackageSearch className="size-5" />
    </span>
  )
}

function getListingTitle(listing: AdminListingModerationItem) {
  return listing.title || listing.partName || "Adsız elan"
}

function getSellerName(listing: AdminListingModerationItem) {
  return listing.sellerName || listing.ownerName || listing.ownerUserId
    ? listing.sellerName || listing.ownerName || `İstifadəçi #${listing.ownerUserId}`
    : "-"
}

function formatMoney(value?: number | null, currency?: string | null) {
  if (typeof value !== "number") {
    return "-"
  }

  return new Intl.NumberFormat("az-AZ", {
    style: "currency",
    currency: currency || "AZN",
    maximumFractionDigits: 2,
  }).format(value)
}

function formatDate(value?: string | null) {
  if (!value) {
    return "-"
  }

  return new Intl.DateTimeFormat("az-AZ", {
    dateStyle: "medium",
  }).format(new Date(value))
}
