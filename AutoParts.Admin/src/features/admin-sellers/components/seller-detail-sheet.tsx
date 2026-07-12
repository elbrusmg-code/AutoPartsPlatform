"use client"

import {
  CalendarDays,
  ExternalLink,
  Mail,
  MapPin,
  Phone,
  Store,
  Tag,
  UserRound,
} from "lucide-react"
import Link from "next/link"

import { AdminImage } from "@/components/admin/admin-image"
import { EmptyState } from "@/components/admin/empty-state"
import { StatusBadge } from "@/components/admin/status-badge"
import { Button } from "@/components/ui/button"
import { Separator } from "@/components/ui/separator"
import {
  Sheet,
  SheetContent,
  SheetDescription,
  SheetHeader,
  SheetTitle,
} from "@/components/ui/sheet"

import type { AdminSellerModerationItem } from "../types"

export function SellerDetailSheet({
  seller,
  open,
  onOpenChange,
}: {
  seller?: AdminSellerModerationItem | null
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  return (
    <Sheet open={open} onOpenChange={onOpenChange}>
      <SheetContent className="w-full overflow-y-auto sm:max-w-xl">
        <SheetHeader className="border-b border-slate-100 pr-12">
          <SheetTitle>Satıcı detalları</SheetTitle>
          <SheetDescription>
            Moderasiya qərarından əvvəl satıcı profilini yoxlayın.
          </SheetDescription>
        </SheetHeader>

        {seller ? (
          <div className="space-y-6 p-4">
            <SellerHero seller={seller} />

            <Button asChild variant="outline" className="w-full justify-center">
              <Link href={`/admin/sellers/${getSellerProfileId(seller)}`}>
                <ExternalLink className="size-4" />
                Tam admin detail səhifəsi
              </Link>
            </Button>

            <div className="space-y-2">
              <h3 className="text-lg font-semibold text-slate-950">
                {getSellerName(seller)}
              </h3>
              <div className="flex flex-wrap gap-2">
                <StatusBadge value={seller.moderationStatus ?? seller.status} />
                {seller.targetType ? (
                  <StatusBadge value={seller.targetType} />
                ) : null}
              </div>
            </div>

            <Separator />

            <dl className="grid gap-3 text-sm">
              <DetailRow
                icon={Tag}
                label="Profil tipi"
                value={seller.profileType}
              />
              <DetailRow icon={Mail} label="Email" value={seller.email} />
              <DetailRow
                icon={Phone}
                label="Telefon"
                value={seller.phoneNumber}
              />
              <DetailRow
                icon={MapPin}
                label="Şəhər"
                value={seller.cityName}
              />
              <DetailRow
                icon={CalendarDays}
                label="Yaradılma tarixi"
                value={formatDateTime(seller.createdAt)}
              />
              <DetailRow
                icon={UserRound}
                label="Sahib istifadəçi ID"
                value={
                  seller.ownerUserId ?? seller.userId
                    ? String(seller.ownerUserId ?? seller.userId)
                    : undefined
                }
              />
              <DetailText
                label="Satıcı profili ID"
                value={String(getSellerProfileId(seller))}
              />
              <DetailText label="Göstərilən ad" value={seller.displayName} />
              <DetailText label="Mağaza adı" value={seller.storeName} />
              <DetailText label="Şirkət adı" value={seller.companyName} />
            </dl>
          </div>
        ) : (
          <div className="p-4">
            <EmptyState
              icon={Store}
              title="Satıcı seçilməyib"
              description="Detalları görmək üçün siyahıdan satıcı seçin."
            />
          </div>
        )}
      </SheetContent>
    </Sheet>
  )
}

function SellerHero({ seller }: { seller: AdminSellerModerationItem }) {
  const coverUrl = seller.coverUrl
  const logoUrl = seller.logoUrl

  return (
    <div className="overflow-hidden rounded-lg border border-slate-200 bg-white">
      {coverUrl ? (
        <AdminImage
          src={coverUrl}
          alt={`${getSellerName(seller)} cover`}
          className="h-32 w-full object-cover"
          width={900}
          height={288}
        />
      ) : (
        <div className="h-32 bg-slate-50" />
      )}
      <div className="-mt-8 flex items-end gap-3 px-4 pb-4">
        {logoUrl ? (
          <AdminImage
            src={logoUrl}
            alt={getSellerName(seller)}
            className="size-16 rounded-xl border-4 border-white bg-white object-cover shadow-sm"
            width={64}
            height={64}
          />
        ) : (
          <span className="flex size-16 items-center justify-center rounded-xl border-4 border-white bg-blue-50 text-blue-700 shadow-sm">
            <Store className="size-7" />
          </span>
        )}
        <div className="min-w-0 pb-1">
          <p className="truncate text-sm font-semibold text-slate-950">
            {getSellerName(seller)}
          </p>
          <p className="text-xs text-slate-500">
            ID: {getSellerProfileId(seller)}
          </p>
        </div>
      </div>
    </div>
  )
}

function DetailRow({
  icon: Icon,
  label,
  value,
}: {
  icon: typeof Store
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

function formatDateTime(value?: string | null) {
  if (!value) {
    return "-"
  }

  return new Intl.DateTimeFormat("az-AZ", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(value))
}
