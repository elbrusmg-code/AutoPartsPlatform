"use client"

import Link from "next/link"
import {
  Bell,
  Edit3,
  ExternalLink,
  Eye,
  MapPin,
  MessageCircle,
  PackageSearch,
  PlusCircle,
  Store,
  Tags,
  Timer,
  UserRound,
} from "lucide-react"

import { LatestNotificationsCard } from "@/components/notifications/latest-notifications-card"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import { useUnreadCount } from "@/features/messaging/hooks"
import { getNotificationCountValue } from "@/features/notifications/api"
import { useNotificationUnreadCount } from "@/features/notifications/hooks"
import {
  getSellerDashboardName,
  getSellerStoreCoverUrl,
  resolveSellerDashboardStatus,
} from "@/features/seller-dashboard/api"
import {
  useMySellerListings,
  useSellerDashboardProfile,
} from "@/features/seller-dashboard/hooks"
import type {
  SellerDashboardProfile,
  SellerListingItem,
} from "@/features/seller-dashboard/types"
import { getApiBaseUrl } from "@/lib/runtime-config"

type ManagementTile = {
  title: string
  description: string
  href: string
  icon: typeof Store
}

export default function SellerDashboardPage() {
  const language = useCurrentLanguage()
  const profileQuery = useSellerDashboardProfile(true)
  const listingsQuery = useMySellerListings({ take: 100 }, true)
  const unreadMessagesQuery = useUnreadCount(true)
  const unreadNotificationsQuery = useNotificationUnreadCount(true)
  const profile = profileQuery.data
  const listings = listingsQuery.data?.items ?? []
  const sellerName = getSellerDashboardName(profile)
  const status = resolveSellerDashboardStatus(profile)
  const statusLabel = status === "approved"
    ? t("status.approved", language)
    : t("status.pending", language)
  const stats = getListingStats(listings)
  const unreadMessages =
    unreadMessagesQuery.data?.unreadCount ?? unreadMessagesQuery.data?.count ?? 0
  const unreadNotifications = getNotificationCountValue(unreadNotificationsQuery.data)
  const publicHref = profile?.slug ? `/sellers/${profile.slug}` : "/sellers"

  const managementTiles: ManagementTile[] = [
    {
      title: t("sellerMobile.myListings", language),
      description: t("sellerDashboard.allListings", language),
      href: "/seller/listings",
      icon: Tags,
    },
    {
      title: t("sellerMobile.partRequests", language),
      description: t("requests.subtitle", language),
      href: "/seller/requests",
      icon: PackageSearch,
    },
    {
      title: t("sellerMobile.messages", language),
      description: t("messages.placeholder", language),
      href: "/seller/messages",
      icon: MessageCircle,
    },
    {
      title: t("sellerMobile.storeProfile", language),
      description: t("sellerDashboard.profileHint", language),
      href: "/seller/profile",
      icon: Edit3,
    },
    {
      title: t("sellerMobile.publicStore", language),
      description: t("sellerProfile.openPublic", language),
      href: publicHref,
      icon: ExternalLink,
    },
    {
      title: t("sellerMobile.personalAccount", language),
      description: t("sellerDashboard.personalAccount", language),
      href: "/account",
      icon: UserRound,
    },
  ]

  if (profileQuery.isLoading || listingsQuery.isLoading) {
    return <DashboardSkeleton />
  }

  return (
    <div className="mx-auto max-w-6xl space-y-4 sm:space-y-5">
      {/* Tablet/desktop hero — professional layout preserved */}
      <div className="hidden sm:block">
        <StoreHero
          profile={profile}
          sellerName={sellerName}
          statusLabel={statusLabel}
          publicHref={publicHref}
          language={language}
        />
      </div>

      {/* Mobile compact store status card (no oversized cover) */}
      <div className="sm:hidden">
        <MobileStoreCard
          profile={profile}
          sellerName={sellerName}
          statusLabel={statusLabel}
          publicHref={publicHref}
          language={language}
        />
      </div>

      {/* Mobile primary actions */}
      <div className="grid grid-cols-2 gap-2 sm:hidden">
        <Button asChild className="h-12 bg-blue-700 text-white hover:bg-blue-800">
          <Link href="/seller/listings/create">
            <PlusCircle className="size-4" />
            {t("sellerMobile.newListing", language)}
          </Link>
        </Button>
        <Button asChild variant="outline" className="h-12">
          <Link href="/seller/requests">
            <PackageSearch className="size-4" />
            {t("sellerMobile.partRequests", language)}
          </Link>
        </Button>
      </div>

      {/* Compact stats grid: 2 columns on mobile, 4 on desktop */}
      <section className="grid grid-cols-2 gap-2.5 sm:gap-3 lg:grid-cols-4">
        <Metric
          label={t("sellerMobile.activeListings", language)}
          value={stats.active}
          icon={Eye}
        />
        <Metric
          label={t("sellerMobile.pendingListings", language)}
          value={stats.pending}
          icon={Timer}
        />
        <Metric
          label={t("sellerDashboard.messages", language)}
          value={unreadMessages}
          icon={MessageCircle}
        />
        <Metric
          label={t("sellerDashboard.notifications", language)}
          value={unreadNotifications}
          icon={Bell}
        />
      </section>

      {/* Quick management grid: app-like tiles */}
      <section>
        <h2 className="mb-2.5 px-0.5 text-sm font-bold text-slate-500">
          {t("sellerMobile.quickActions", language)}
        </h2>
        <div className="grid grid-cols-2 gap-2.5 sm:gap-3 lg:grid-cols-3">
          <NewListingTile language={language} />
          {managementTiles.map((tile) => (
            <ManagementCard key={tile.href} tile={tile} />
          ))}
        </div>
      </section>

      {/* Recent activity / notifications */}
      <section className="grid gap-4 lg:grid-cols-[1fr_0.9fr]">
        <LatestNotificationsCard area="seller" href="/seller/notifications" />
        <Card className="hidden rounded-lg border-slate-200 bg-white shadow-sm lg:block">
          <CardContent className="space-y-3 p-5">
            <h2 className="font-bold text-slate-950">
              {t("sellerMobile.recentActivity", language)}
            </h2>
            <ActivityLink
              title={t("sellerDashboard.requests", language)}
              description={t("requests.subtitle", language)}
              href="/seller/requests"
              icon={PackageSearch}
            />
            <ActivityLink
              title={t("sellerDashboard.notifications", language)}
              description={t("notifications.empty", language)}
              href="/seller/notifications"
              icon={Bell}
            />
          </CardContent>
        </Card>
      </section>
    </div>
  )
}

function MobileStoreCard({
  profile,
  sellerName,
  statusLabel,
  publicHref,
  language,
}: {
  profile: SellerDashboardProfile | null | undefined
  sellerName: string
  statusLabel: string
  publicHref: string
  language: ReturnType<typeof useCurrentLanguage>
}) {
  const logoUrl = resolveImageUrl(profile?.logoUrl)
  const city = profile?.cityName
  const type = profile?.sellerTypeName

  return (
    <section className="rounded-xl border border-slate-200 bg-white p-3 shadow-sm">
      <div className="flex items-center gap-3">
        <span
          className="flex size-14 shrink-0 items-center justify-center rounded-xl bg-blue-50 bg-cover bg-center text-blue-700 ring-1 ring-slate-200"
          style={logoUrl ? { backgroundImage: `url("${logoUrl}")` } : undefined}
        >
          {logoUrl ? null : <Store className="size-6" />}
        </span>
        <div className="min-w-0 flex-1">
          <div className="flex min-w-0 items-center gap-2">
            <h1 className="min-w-0 truncate text-lg font-bold text-slate-950">
              {sellerName}
            </h1>
          </div>
          <div className="mt-1 flex flex-wrap items-center gap-x-2 gap-y-1">
            <span className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-2 py-0.5 text-[11px] font-bold text-emerald-700">
              {statusLabel}
            </span>
            {city ? (
              <span className="inline-flex items-center gap-1 text-xs text-slate-500">
                <MapPin className="size-3" />
                {city}
              </span>
            ) : null}
            {type ? (
              <span className="truncate text-xs text-slate-400">{type}</span>
            ) : null}
          </div>
        </div>
      </div>

      <div className="mt-3 grid grid-cols-2 gap-2">
        <Button asChild variant="outline" className="h-10">
          <Link href={publicHref}>
            <ExternalLink className="size-4" />
            {t("sellerMobile.publicStore", language)}
          </Link>
        </Button>
        <Button asChild variant="outline" className="h-10">
          <Link href="/seller/profile">
            <Edit3 className="size-4" />
            {t("sellerMobile.editProfile", language)}
          </Link>
        </Button>
      </div>
    </section>
  )
}

function NewListingTile({
  language,
}: {
  language: ReturnType<typeof useCurrentLanguage>
}) {
  return (
    <Link href="/seller/listings/create" className="hidden h-full sm:block">
      <Card className="h-full rounded-xl border-blue-200 bg-blue-700 text-white shadow-sm transition hover:bg-blue-800">
        <CardContent className="flex h-full flex-col items-center justify-center gap-2 p-4 text-center sm:flex-row sm:items-start sm:justify-start sm:text-left">
          <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-white/15 text-white sm:size-11">
            <PlusCircle className="size-5" />
          </span>
          <span className="min-w-0">
            <span className="block text-sm font-bold sm:text-base">
              {t("sellerMobile.newListing", language)}
            </span>
            <span className="mt-1 hidden text-sm leading-6 text-blue-50 sm:block">
              {t("listings.create", language)}
            </span>
          </span>
        </CardContent>
      </Card>
    </Link>
  )
}

function ManagementCard({ tile }: { tile: ManagementTile }) {
  const Icon = tile.icon

  return (
    <Link href={tile.href} className="block h-full">
      <Card className="h-full rounded-xl border-slate-200 bg-white shadow-sm transition hover:border-blue-200 hover:shadow-md">
        <CardContent className="flex h-full flex-col items-center justify-center gap-2 p-3 text-center sm:flex-row sm:items-start sm:justify-start sm:gap-3 sm:p-4 sm:text-left">
          <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700 sm:size-11">
            <Icon className="size-5" />
          </span>
          <span className="min-w-0">
            <span className="block text-sm font-bold text-slate-950 sm:text-base">
              {tile.title}
            </span>
            <span className="mt-1 hidden text-sm leading-6 text-slate-600 sm:line-clamp-2 sm:block">
              {tile.description}
            </span>
          </span>
        </CardContent>
      </Card>
    </Link>
  )
}

function StoreHero({
  profile,
  sellerName,
  statusLabel,
  publicHref,
  language,
}: {
  profile: SellerDashboardProfile | null | undefined
  sellerName: string
  statusLabel: string
  publicHref: string
  language: ReturnType<typeof useCurrentLanguage>
}) {
  const coverUrl = resolveImageUrl(getSellerStoreCoverUrl(profile))
  const logoUrl = resolveImageUrl(profile?.logoUrl)

  return (
    <section className="overflow-hidden rounded-lg border border-slate-200 bg-white shadow-sm">
      <div
        className="h-28 bg-slate-900 bg-cover bg-center sm:h-44"
        style={
          coverUrl
            ? { backgroundImage: `url("${coverUrl}")` }
            : {
                backgroundImage:
                  "linear-gradient(135deg, #0f172a 0%, #2563eb 55%, #059669 100%)",
              }
        }
      />
      <div className="px-4 pb-4 sm:px-5 sm:pb-5">
        <div className="-mt-10 flex flex-col gap-4 md:flex-row md:items-end md:justify-between">
          <div className="flex min-w-0 items-end gap-3 sm:gap-4">
            <span
              className="flex size-16 shrink-0 items-center justify-center rounded-lg border-4 border-white bg-blue-50 bg-cover bg-center text-blue-700 shadow-sm sm:size-20"
              style={logoUrl ? { backgroundImage: `url("${logoUrl}")` } : undefined}
            >
              {logoUrl ? null : <Store className="size-8" />}
            </span>
            <div className="min-w-0 pb-1">
              <p className="text-xs font-bold uppercase text-blue-700">
                {t("sellerDashboard.welcomeEyebrow", language)}
              </p>
              <div className="mt-1 flex min-w-0 flex-wrap items-center gap-2">
                <h1 className="min-w-0 truncate text-xl font-bold text-slate-950 sm:text-3xl">
                  {t("sellerDashboard.welcomeTitle", language, { name: sellerName })}
                </h1>
                <span className="rounded-full bg-emerald-50 px-2.5 py-1 text-xs font-bold text-emerald-700">
                  {statusLabel}
                </span>
              </div>
              <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-600">
                {t("sellerDashboard.welcomeSubtitle", language)}
              </p>
            </div>
          </div>
          <div className="grid gap-2 sm:grid-cols-2 md:pb-1">
            <Button asChild className="h-11 bg-blue-700 text-white hover:bg-blue-800">
              <Link href="/seller/listings/create">
                <PlusCircle className="size-4" />
                {t("sellerDashboard.newListing", language)}
              </Link>
            </Button>
            <Button asChild variant="outline" className="h-11">
              <Link href={publicHref}>
                <Eye className="size-4" />
                {t("sellerDashboard.publicStore", language)}
              </Link>
            </Button>
          </div>
        </div>
      </div>
    </section>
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
        <span className="mt-1 line-clamp-2 block text-sm leading-6 text-slate-600">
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
  value: number | string
  icon: typeof Tags
}) {
  return (
    <Card className="rounded-xl border-slate-200 bg-white shadow-sm">
      <CardContent className="flex items-center gap-2.5 p-3 sm:gap-3 sm:p-4">
        <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700 sm:size-10">
          <Icon className="size-4 sm:size-5" />
        </span>
        <div className="min-w-0">
          <p className="truncate text-xs text-slate-500 sm:text-sm">{label}</p>
          <p className="mt-0.5 truncate text-xl font-bold text-slate-950 sm:text-2xl">
            {value}
          </p>
        </div>
      </CardContent>
    </Card>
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
    <div className="mx-auto max-w-6xl space-y-4 sm:space-y-5">
      <Skeleton className="h-28 rounded-xl sm:h-72" />
      <div className="grid grid-cols-2 gap-2.5 sm:gap-3 lg:grid-cols-4">
        <Skeleton className="h-20 rounded-xl" />
        <Skeleton className="h-20 rounded-xl" />
        <Skeleton className="h-20 rounded-xl" />
        <Skeleton className="h-20 rounded-xl" />
      </div>
      <div className="grid grid-cols-2 gap-2.5 sm:gap-3 lg:grid-cols-3">
        {Array.from({ length: 6 }).map((_, index) => (
          <Skeleton key={index} className="h-24 rounded-xl" />
        ))}
      </div>
    </div>
  )
}

function resolveImageUrl(value?: string | null) {
  if (!value?.trim()) {
    return null
  }

  if (/^https?:\/\//i.test(value)) {
    return value
  }

  const baseUrl = getApiBaseUrl()
  return `${baseUrl.replace(/\/$/, "")}/${value.replace(/^\//, "")}`
}
