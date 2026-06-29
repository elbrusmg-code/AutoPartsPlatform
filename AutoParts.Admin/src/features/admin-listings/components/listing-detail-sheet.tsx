"use client"

import {
  CalendarDays,
  CircleDollarSign,
  Link2,
  MapPin,
  PackageSearch,
  UserRound,
} from "lucide-react"

import { EmptyState } from "@/components/admin/empty-state"
import { StatusBadge } from "@/components/admin/status-badge"
import { Separator } from "@/components/ui/separator"
import {
  Sheet,
  SheetContent,
  SheetDescription,
  SheetHeader,
  SheetTitle,
} from "@/components/ui/sheet"

import type { AdminListingModerationItem } from "../types"

export function ListingDetailSheet({
  listing,
  open,
  onOpenChange,
}: {
  listing?: AdminListingModerationItem | null
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  return (
    <Sheet open={open} onOpenChange={onOpenChange}>
      <SheetContent className="w-full overflow-y-auto sm:max-w-xl">
        <SheetHeader className="border-b border-slate-100 pr-12">
          <SheetTitle>Elan detalları</SheetTitle>
          <SheetDescription>
            Moderasiya qərarından əvvəl əsas elan məlumatlarına baxın.
          </SheetDescription>
        </SheetHeader>

        {listing ? (
          <div className="space-y-6 p-4">
            <ListingHero listing={listing} />

            <div className="space-y-2">
              <h3 className="text-lg font-semibold text-slate-950">
                {listing.title || listing.partName || "Adsız elan"}
              </h3>
              <div className="flex flex-wrap gap-2">
                <StatusBadge value={listing.moderationStatus ?? listing.status} />
                {listing.targetType ? (
                  <StatusBadge value={listing.targetType} />
                ) : null}
              </div>
            </div>

            <Separator />

            <dl className="grid gap-3 text-sm">
              <DetailRow
                icon={UserRound}
                label="Satıcı"
                value={getSellerName(listing)}
              />
              <DetailRow
                icon={CircleDollarSign}
                label="Qiymət"
                value={formatMoney(listing.price, listing.currencyCode)}
              />
              <DetailRow
                icon={MapPin}
                label="Şəhər"
                value={listing.cityName}
              />
              <DetailRow
                icon={CalendarDays}
                label="Yaradılma tarixi"
                value={formatDateTime(listing.createdAt)}
              />
              <DetailRow icon={Link2} label="Slug" value={listing.slug} />
              <DetailText label="Elan ID" value={String(listing.id)} />
              <DetailText
                label="Sahib istifadəçi ID"
                value={
                  listing.ownerUserId ? String(listing.ownerUserId) : undefined
                }
              />
            </dl>
          </div>
        ) : (
          <div className="p-4">
            <EmptyState
              icon={PackageSearch}
              title="Elan seçilməyib"
              description="Detalları görmək üçün siyahıdan elan seçin."
            />
          </div>
        )}
      </SheetContent>
    </Sheet>
  )
}

function ListingHero({ listing }: { listing: AdminListingModerationItem }) {
  const imageUrl = listing.mainImageUrl ?? listing.imageUrl

  if (imageUrl) {
    return (
      <img
        src={resolveImageUrl(imageUrl)}
        alt=""
        className="aspect-[16/9] w-full rounded-lg border border-slate-200 object-cover"
      />
    )
  }

  return (
    <div className="flex aspect-[16/9] w-full items-center justify-center rounded-lg border border-dashed border-slate-200 bg-slate-50 text-slate-400">
      <PackageSearch className="size-10" />
    </div>
  )
}

function DetailRow({
  icon: Icon,
  label,
  value,
}: {
  icon: typeof UserRound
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

function formatDateTime(value?: string | null) {
  if (!value) {
    return "-"
  }

  return new Intl.DateTimeFormat("az-AZ", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(value))
}

function resolveImageUrl(value: string) {
  if (/^https?:\/\//i.test(value)) {
    return value
  }

  const baseUrl = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5000"
  return `${baseUrl.replace(/\/$/, "")}/${value.replace(/^\//, "")}`
}
