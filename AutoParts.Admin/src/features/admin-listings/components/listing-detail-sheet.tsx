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
import { AdminImage } from "@/components/admin/admin-image"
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
              {listing.rejectionReason ? (
                <div className="rounded-lg border border-rose-100 bg-rose-50 px-3 py-2 text-sm text-rose-800">
                  Səbəb: {listing.rejectionReason}
                </div>
              ) : null}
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
              <DetailText label="Hissə adı" value={listing.partName} />
              <DetailText label="Kateqoriya" value={listing.partCategoryName} />
              <DetailText label="Alt kateqoriya" value={listing.partSubCategoryName} />
              <DetailText label="Marka" value={listing.brandName} />
              <DetailText label="Model" value={listing.carModelName} />
              <DetailText label="Nəsil" value={listing.carGenerationName} />
              <DetailText label="Kuzov" value={listing.bodyCode} />
              <DetailText label="Mühərrik" value={listing.engineCode} />
              <DetailText
                label="İl aralığı"
                value={formatYearRange(listing.yearFrom, listing.yearTo)}
              />
              <DetailText label="OEM kodu" value={listing.oemCode} />
              <DetailText label="Alternativ kod" value={listing.alternativeCode} />
              <DetailText label="Elan ID" value={String(listing.id)} />
              <DetailText
                label="Sahib istifadəçi ID"
                value={
                  listing.ownerUserId ? String(listing.ownerUserId) : undefined
                }
              />
              <DetailText
                label="Satıcı profil ID"
                value={
                  listing.sellerProfileId ? String(listing.sellerProfileId) : undefined
                }
              />
              <DetailText
                label="Qonaq əlaqə adı"
                value={listing.guestContactName}
              />
              <DetailText
                label="Qonaq telefon"
                value={listing.guestPhoneNumber}
              />
              <DetailText
                label="Qonaq WhatsApp"
                value={listing.guestWhatsAppNumber}
              />
              <DetailText label="Qonaq email" value={listing.guestEmail} />
              <DetailText
                label="Yenilənmə tarixi"
                value={formatDateTime(listing.updatedAt)}
              />
              <DetailText
                label="Təsdiq tarixi"
                value={formatDateTime(listing.approvedAt)}
              />
              <DetailText
                label="Rədd tarixi"
                value={formatDateTime(listing.rejectedAt)}
              />
            </dl>

            <ImageGallery listing={listing} />
            <StatusHistory items={listing.statusHistory} />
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
      <AdminImage
        src={imageUrl}
        alt={listing.title || listing.partName || "Listing image"}
        className="aspect-[16/9] w-full rounded-lg border border-slate-200 object-cover"
        width={900}
        height={506}
      />
    )
  }

  return (
    <div className="flex aspect-[16/9] w-full items-center justify-center rounded-lg border border-dashed border-slate-200 bg-slate-50 text-slate-400">
      <PackageSearch className="size-10" />
    </div>
  )
}

function ImageGallery({ listing }: { listing: AdminListingModerationItem }) {
  const imageUrls = [
    listing.mainImageUrl ?? listing.imageUrl,
    ...(listing.imageUrls ?? []),
  ]
    .filter(Boolean)
    .filter((url, index, items) => items.indexOf(url) === index) as string[]

  if (imageUrls.length <= 1) {
    return null
  }

  return (
    <section className="space-y-3">
      <h4 className="text-sm font-semibold text-slate-950">Şəkillər</h4>
      <div className="grid grid-cols-3 gap-2">
        {imageUrls.map((imageUrl) => (
          <AdminImage
            key={imageUrl}
            src={imageUrl}
            alt={listing.title || listing.partName || "Listing image"}
            className="aspect-square rounded-lg border border-slate-200 object-cover"
            width={180}
            height={180}
          />
        ))}
      </div>
    </section>
  )
}

function StatusHistory({ items }: { items?: string[] | null }) {
  if (!items?.length) {
    return null
  }

  return (
    <section className="space-y-3">
      <h4 className="text-sm font-semibold text-slate-950">Status tarixçəsi</h4>
      <ul className="space-y-2 text-sm">
        {items.map((item, index) => (
          <li
            key={`${item}-${index}`}
            className="rounded-lg border border-slate-100 bg-slate-50 px-3 py-2 text-slate-700"
          >
            {item}
          </li>
        ))}
      </ul>
    </section>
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

function formatYearRange(yearFrom?: number | null, yearTo?: number | null) {
  if (yearFrom && yearTo) {
    return `${yearFrom}-${yearTo}`
  }

  return yearFrom || yearTo ? String(yearFrom ?? yearTo) : undefined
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
