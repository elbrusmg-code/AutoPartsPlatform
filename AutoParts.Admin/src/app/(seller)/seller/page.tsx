"use client"

import Link from "next/link"
import {
  Bell,
  Eye,
  MessageCircle,
  PackageSearch,
  PlusCircle,
  Store,
  Tags,
  Timer,
} from "lucide-react"

import { LatestNotificationsCard } from "@/components/notifications/latest-notifications-card"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import {
  getSellerDashboardName,
  resolveSellerDashboardStatus,
} from "@/features/seller-dashboard/api"
import {
  useMySellerListings,
  useSellerDashboardProfile,
} from "@/features/seller-dashboard/hooks"
import type { SellerListingItem } from "@/features/seller-dashboard/types"

export default function SellerDashboardPage() {
  const profileQuery = useSellerDashboardProfile(true)
  const listingsQuery = useMySellerListings({ take: 100 }, true)
  const profile = profileQuery.data
  const listings = listingsQuery.data?.items ?? []
  const sellerName = getSellerDashboardName(profile)
  const status = resolveSellerDashboardStatus(profile)
  const stats = getListingStats(listings)

  if (profileQuery.isLoading || listingsQuery.isLoading) {
    return <DashboardSkeleton />
  }

  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <section className="rounded-lg border border-blue-100 bg-[linear-gradient(135deg,#ffffff_0%,#eff6ff_100%)] p-5 shadow-sm">
        <div className="flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
          <div className="min-w-0">
            <p className="text-xs font-bold uppercase text-blue-700">
              Professional mağaza paneli
            </p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950 sm:text-3xl">
              Salam, {sellerName}
            </h1>
            <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-600">
              Bu panel təsdiqlənmiş mağaza/professional satıcılar üçündür.
              Adi şəxsi elanlarınızı müştəri hesabınızdan da idarə edə
              bilərsiniz.
            </p>
          </div>
          <Button asChild className="h-11 bg-blue-600 text-white hover:bg-blue-700">
            <Link href="/seller/listings/create">
              <PlusCircle className="size-4" />
              Yeni elan
            </Link>
          </Button>
        </div>
      </section>

      <section className="grid gap-3 sm:grid-cols-2 xl:grid-cols-3">
        <DashboardCard
          title="Mağaza statusu"
          description={
            status === "approved"
              ? "Profil təsdiqlənib və panel aktivdir."
              : "Mağaza statusunuzu izləyin."
          }
          href="/account/seller/status"
          icon={Store}
          badge={status === "approved" ? "Təsdiqlənib" : "Status"}
        />
        <DashboardCard
          title="Elanlarım"
          description={`${stats.total} elan · ${stats.active} aktiv · ${stats.pending} yoxlamada`}
          href="/seller/listings"
          icon={Tags}
        />
        <DashboardCard
          title="Yeni elan"
          description="Mağaza adından yeni ehtiyat hissəsi elanı yaradın."
          href="/seller/listings/create"
          icon={PlusCircle}
          primary
        />
        <DashboardCard
          title="Public mağaza səhifəsi"
          description="Alıcıların gördüyü mağaza profilinə baxın."
          href={profile?.slug ? `/sellers/${profile.slug}` : "/sellers"}
          icon={Eye}
        />
        <DashboardCard
          title="Hissə sorğuları"
          description="Müştərilərin hissə sorğularına təklif göndərin."
          href="/seller/requests"
          icon={PackageSearch}
        />
        <DashboardCard
          title="Mesajlar"
          description="Musterilerle elan sohbetlerinizi oxuyun ve cavablandirin."
          href="/seller/messages"
          icon={MessageCircle}
        />
        <DashboardCard
          title="Bildirişlər"
          description="Təklif statusları, mesajlar və mağaza yeniliklərini izləyin."
          href="/seller/notifications"
          icon={Bell}
        />
      </section>

      <section className="grid gap-4 lg:grid-cols-[1fr_0.9fr]">
        <LatestNotificationsCard area="seller" href="/seller/notifications" />
        <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
          <CardContent className="space-y-3 p-5">
            <h2 className="font-bold text-slate-950">Aktivlik</h2>
            <ActivityLink
              title="Təklif statusları"
              description="Göndərdiyiniz təkliflərin qəbul və rədd statusunu izləyin."
              href="/seller/requests"
              icon={PackageSearch}
            />
            <ActivityLink
              title="Mesajlar"
              description="Müştərilərlə söhbətləri cavablandırın."
              href="/seller/messages"
              icon={MessageCircle}
            />
          </CardContent>
        </Card>
      </section>

      <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
        <CardContent className="grid gap-4 p-5 sm:grid-cols-3">
          <Metric label="Bütün elanlar" value={stats.total} icon={Tags} />
          <Metric label="Aktiv elanlar" value={stats.active} icon={Eye} />
          <Metric label="Yoxlamada" value={stats.pending} icon={Timer} />
        </CardContent>
      </Card>
    </div>
  )
}

function DashboardCard({
  title,
  description,
  href,
  icon: Icon,
  primary = false,
  disabled = false,
  badge,
}: {
  title: string
  description: string
  href?: string
  icon: typeof Store
  primary?: boolean
  disabled?: boolean
  badge?: string
}) {
  const content = (
    <Card
      className={
        primary
          ? "h-full rounded-lg border-blue-200 bg-blue-700 text-white shadow-sm transition hover:bg-blue-800"
          : disabled
            ? "h-full rounded-lg border-slate-200 bg-slate-50 shadow-none"
            : "h-full rounded-lg border-slate-200 bg-white shadow-sm transition hover:border-blue-200 hover:shadow-md"
      }
    >
      <CardContent className="flex h-full gap-4 p-5">
        <span
          className={
            primary
              ? "flex size-11 shrink-0 items-center justify-center rounded-lg bg-white/15 text-white"
              : disabled
                ? "flex size-11 shrink-0 items-center justify-center rounded-lg bg-slate-100 text-slate-400"
                : "flex size-11 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700"
          }
        >
          <Icon className="size-5" />
        </span>
        <span className="min-w-0">
          <span className={disabled ? "block font-bold text-slate-500" : "block font-bold"}>
            {title}
          </span>
          <span
            className={
              primary
                ? "mt-1 block text-sm leading-6 text-blue-50"
                : disabled
                  ? "mt-1 block text-sm leading-6 text-slate-400"
                  : "mt-1 block text-sm leading-6 text-slate-600"
            }
          >
            {description}
          </span>
          {badge ? (
            <Badge className="mt-3 bg-emerald-100 text-emerald-800">{badge}</Badge>
          ) : null}
          {disabled ? (
            <Badge className="mt-3 bg-slate-200 text-slate-600">Gələcək</Badge>
          ) : null}
        </span>
      </CardContent>
    </Card>
  )

  if (disabled || !href) {
    return <div aria-disabled="true">{content}</div>
  }

  return (
    <Link href={href} className="block h-full">
      {content}
    </Link>
  )
}

function ActivityLink({
  title,
  description,
  href,
  icon: Icon,
}: {
  title: string
  description: string
  href: string
  icon: typeof PackageSearch
}) {
  return (
    <Link
      href={href}
      className="flex gap-3 rounded-lg border border-slate-200 p-4 transition hover:border-blue-200 hover:bg-blue-50/40"
    >
      <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
        <Icon className="size-5" />
      </span>
      <span className="min-w-0">
        <span className="block font-bold text-slate-950">{title}</span>
        <span className="mt-1 block text-sm leading-6 text-slate-600">
          {description}
        </span>
      </span>
    </Link>
  )
}

function Metric({
  label,
  value,
  icon: Icon,
}: {
  label: string
  value: number
  icon: typeof Tags
}) {
  return (
    <div className="flex items-center gap-3 rounded-lg bg-slate-50 p-4">
      <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
        <Icon className="size-5" />
      </span>
      <div>
        <p className="text-sm text-slate-500">{label}</p>
        <p className="mt-1 text-2xl font-bold text-slate-950">{value}</p>
      </div>
    </div>
  )
}

function getListingStats(listings: SellerListingItem[]) {
  return listings.reduce(
    (acc, listing) => {
      const status = (listing.status ?? listing.moderationStatus ?? "")
        .trim()
        .toLowerCase()

      acc.total += 1

      if (status === "approved" || status === "active") {
        acc.active += 1
      }

      if (status === "pending" || status === "pendingapproval") {
        acc.pending += 1
      }

      return acc
    },
    { total: 0, active: 0, pending: 0 }
  )
}

function DashboardSkeleton() {
  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <Skeleton className="h-36 rounded-lg" />
      <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-3">
        <Skeleton className="h-36 rounded-lg" />
        <Skeleton className="h-36 rounded-lg" />
        <Skeleton className="h-36 rounded-lg" />
      </div>
      <Skeleton className="h-32 rounded-lg" />
    </div>
  )
}
