"use client"

import { useState } from "react"
import Link from "next/link"
import { useParams } from "next/navigation"
import {
  Activity,
  ArrowLeft,
  Ban,
  ExternalLink,
  FileText,
  ListChecks,
  RefreshCcw,
  Shield,
  ShieldCheck,
  Store,
  UserCog,
  UserRound,
} from "lucide-react"

import { EmptyState } from "@/components/admin/empty-state"
import { LoadingCard } from "@/components/admin/loading-card"
import { StatusBadge } from "@/components/admin/status-badge"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { ChangeUserBlockStatusDialog } from "@/features/admin-users/components/change-user-block-status-dialog"
import { ChangeUserRoleDialog } from "@/features/admin-users/components/change-user-role-dialog"
import { useAdminUserDetail } from "@/features/admin-users/hooks"
import type { AdminUserActivityLog, AdminUserDetail } from "@/features/admin-users/types"
import { getApiErrorMessage } from "@/lib/api-client"
import { formatDate, formatMoney } from "@/lib/format"

export default function AdminUserDetailPage() {
  const params = useParams<{ id: string }>()
  const userId = Number(params.id)
  const detailQuery = useAdminUserDetail(Number.isFinite(userId) ? userId : null)
  const user = detailQuery.data
  const [roleOpen, setRoleOpen] = useState(false)
  const [blockOpen, setBlockOpen] = useState(false)

  if (!Number.isFinite(userId) || userId <= 0) {
    return (
      <EmptyState
        icon={UserRound}
        title="İstifadəçi ID düzgün deyil"
        description="Admin user detail üçün düzgün ID göndərin."
      />
    )
  }

  if (detailQuery.isLoading) {
    return <LoadingCard rows={8} />
  }

  if (detailQuery.isError) {
    return (
      <Alert variant="destructive">
        <AlertTitle>İstifadəçi yüklənmədi</AlertTitle>
        <AlertDescription>{getApiErrorMessage(detailQuery.error)}</AlertDescription>
      </Alert>
    )
  }

  if (!user) {
    return (
      <EmptyState
        icon={UserRound}
        title="İstifadəçi tapılmadı"
        description="Bu ID ilə admin user detail tapılmadı."
      />
    )
  }

  const isBlocked = Boolean(user.isBlocked ?? user.isBanned)
  const logs = user.recentActivityLogs ?? user.activityLogs ?? []

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-3 lg:flex-row lg:items-start lg:justify-between">
        <div className="min-w-0">
          <Button variant="ghost" className="mb-3 px-0" asChild>
            <Link href="/admin/users">
              <ArrowLeft className="size-4" />
              Users
            </Link>
          </Button>
          <div className="flex flex-wrap items-center gap-2">
            <StatusBadge value={user.role} />
            <StatusBadge value={user.isActive ?? false} />
            {isBlocked ? <StatusBadge value="banned" /> : null}
          </div>
          <h1 className="mt-2 text-2xl font-semibold tracking-normal text-slate-950">
            {getUserName(user)}
          </h1>
          <p className="mt-1 text-sm text-slate-500">User ID: {user.id}</p>
        </div>
        <div className="flex flex-col gap-2 sm:flex-row">
          <Button variant="outline" onClick={() => detailQuery.refetch()}>
            <RefreshCcw className="size-4" />
            Yenilə
          </Button>
          <Button variant="outline" onClick={() => setRoleOpen(true)}>
            <UserCog className="size-4" />
            Rolu dəyiş
          </Button>
          <Button variant={isBlocked ? "outline" : "destructive"} onClick={() => setBlockOpen(true)}>
            {isBlocked ? <ShieldCheck className="size-4" /> : <Ban className="size-4" />}
            {isBlocked ? "Bloku aç" : "Blokla"}
          </Button>
        </div>
      </div>

      <section className="grid gap-4 xl:grid-cols-[1fr_0.8fr]">
        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <UserRound className="size-5 text-blue-600" />
              Overview
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <DetailGrid
              rows={[
                ["Full name", user.fullName],
                ["Email", user.email],
                ["Phone", user.phoneNumber],
                ["Role", user.role],
                ["Created", formatDate(user.createdAt)],
                ["Updated", formatDate(user.updatedAt)],
                ["Last login", formatDate(user.lastLoginAt)],
              ]}
            />
            {isBlocked ? (
              <Alert variant="destructive">
                <AlertTitle>Hesab bloklanıb</AlertTitle>
                <AlertDescription>
                  {user.banReason || "Blok səbəbi qeyd edilməyib."}
                  {user.bannedAt ? ` Blok tarixi: ${formatDate(user.bannedAt)}.` : ""}
                </AlertDescription>
              </Alert>
            ) : null}
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Shield className="size-5 text-blue-600" />
              Roles & permissions
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            <DetailGrid
              rows={[
                ["Current role", user.role],
                ["Active", user.isActive ? "Bəli" : "Xeyr"],
                ["Blocked", isBlocked ? "Bəli" : "Xeyr"],
              ]}
            />
            <p className="rounded-md border border-amber-100 bg-amber-50 px-3 py-2 text-sm text-amber-800">
              Admin və SuperAdmin rolları yüksək səlahiyyət verir. Rol dəyişikliyini yalnız təsdiqlənmiş istifadəçilər üçün edin.
            </p>
          </CardContent>
        </Card>
      </section>

      <section className="grid gap-4 xl:grid-cols-3">
        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Store className="size-5 text-blue-600" />
              Seller profile
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            {user.sellerProfile ? (
              <>
                <DetailGrid
                  rows={[
                    ["Seller profile ID", user.sellerProfile.id.toString()],
                    ["Name", user.sellerProfile.name],
                    ["Slug", user.sellerProfile.slug],
                    ["Status", user.sellerProfile.status],
                    ["Active", user.sellerProfile.isActive ? "Bəli" : "Xeyr"],
                  ]}
                />
                <Button variant="outline" className="w-full" asChild>
                  <Link href={`/admin/sellers/${user.sellerProfile.id}`}>
                    <ExternalLink className="size-4" />
                    Admin seller detail
                  </Link>
                </Button>
              </>
            ) : (
              <EmptyState
                icon={Store}
                title="Seller profili yoxdur"
                description="Bu istifadəçiyə bağlı satıcı profili tapılmadı."
              />
            )}
          </CardContent>
        </Card>

        <SummaryCard
          icon={ListChecks}
          title="Listings summary"
          rows={[
            ["Total", user.listingSummary?.totalListings],
            ["Active", user.listingSummary?.activeListings],
            ["Pending", user.listingSummary?.pendingListings],
            ["Rejected", user.listingSummary?.rejectedListings],
            ["Blocked", user.listingSummary?.blockedListings],
          ]}
        />

        <SummaryCard
          icon={FileText}
          title="Reports & promotions"
          rows={[
            ["Reports by user", user.reports?.reportedByUserCount],
            ["Reports about user", user.reports?.reportsAboutUserCount],
            ["Pending reports", user.reports?.pendingCount],
            ["Active promotions", user.promotionSummary?.activePromotionsCount],
            ["Pending promotions", user.promotionSummary?.pendingPromotionsCount],
          ]}
        />
      </section>

      <section className="grid gap-4 xl:grid-cols-2">
        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle>Latest listings</CardTitle>
          </CardHeader>
          <CardContent>
            {user.latestListings?.length ? (
              <div className="space-y-2">
                {user.latestListings.map((listing) => (
                  <Link
                    key={listing.id}
                    href={`/admin/listings/${listing.id}`}
                    className="block rounded-lg border border-slate-100 bg-slate-50 p-3 transition hover:border-blue-200 hover:bg-blue-50/60"
                  >
                    <div className="flex flex-col gap-2 sm:flex-row sm:items-start sm:justify-between">
                      <div className="min-w-0">
                        <p className="break-words font-medium text-slate-950">
                          {listing.title || `Listing #${listing.id}`}
                        </p>
                        <p className="text-xs text-slate-500">
                          #{listing.id} · {formatDate(listing.createdAt)}
                        </p>
                      </div>
                      <div className="flex shrink-0 flex-wrap items-center gap-2">
                        <StatusBadge value={listing.status} />
                        <Badge variant="outline">
                          {formatMoney(listing.price ?? 0, listing.currencyCode)}
                        </Badge>
                      </div>
                    </div>
                  </Link>
                ))}
              </div>
            ) : (
              <EmptyState
                icon={ListChecks}
                title="Elan yoxdur"
                description="Bu istifadəçiyə bağlı elan tapılmadı."
              />
            )}
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle>Latest promotions</CardTitle>
          </CardHeader>
          <CardContent>
            {user.latestPromotions?.length ? (
              <div className="space-y-2">
                {user.latestPromotions.map((promotion) => (
                  <Link
                    key={promotion.id}
                    href={`/admin/listings/${promotion.listingId}`}
                    className="block rounded-lg border border-slate-100 bg-slate-50 p-3 transition hover:border-blue-200 hover:bg-blue-50/60"
                  >
                    <div className="flex flex-col gap-2 sm:flex-row sm:items-start sm:justify-between">
                      <div className="min-w-0">
                        <p className="break-words font-medium text-slate-950">
                          {promotion.packageName || `Promotion #${promotion.id}`}
                        </p>
                        <p className="text-xs text-slate-500">
                          Listing #{promotion.listingId} · {promotion.promotionTypeCode || "-"}
                        </p>
                      </div>
                      <StatusBadge value={promotion.statusCode} />
                    </div>
                  </Link>
                ))}
              </div>
            ) : (
              <EmptyState
                icon={FileText}
                title="Promosiya yoxdur"
                description="Bu istifadəçinin elanlarına bağlı promosiya tapılmadı."
              />
            )}
          </CardContent>
        </Card>
      </section>

      <Card className="border-slate-200 bg-white shadow-sm">
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <Activity className="size-5 text-blue-600" />
            Activity / technical info
          </CardTitle>
        </CardHeader>
        <CardContent>
          {logs.length ? (
            <div className="grid gap-2 md:grid-cols-2">
              {logs.map((log, index) => (
                <ActivityLogRow key={`${log.id ?? index}-${log.createdAt ?? index}`} log={log} />
              ))}
            </div>
          ) : (
            <EmptyState
              icon={Activity}
              title="Aktivlik qeydi yoxdur"
              description="Bu istifadəçi üçün son aktivlik qeydi tapılmadı."
            />
          )}
        </CardContent>
      </Card>

      <ChangeUserRoleDialog
        user={user}
        open={roleOpen}
        onOpenChange={setRoleOpen}
      />
      <ChangeUserBlockStatusDialog
        user={user}
        open={blockOpen}
        onOpenChange={setBlockOpen}
      />
    </div>
  )
}

function DetailGrid({ rows }: { rows: Array<[string, string | number | null | undefined]> }) {
  return (
    <dl className="grid gap-2 text-sm">
      {rows.map(([label, value]) => (
        <div
          key={label}
          className="flex items-start justify-between gap-4 rounded-md border border-slate-100 bg-slate-50 px-3 py-2"
        >
          <dt className="shrink-0 text-slate-500">{label}</dt>
          <dd className="min-w-0 break-words text-right font-medium text-slate-900">
            {value || "—"}
          </dd>
        </div>
      ))}
    </dl>
  )
}

function SummaryCard({
  icon: Icon,
  title,
  rows,
}: {
  icon: typeof ListChecks
  title: string
  rows: Array<[string, number | null | undefined]>
}) {
  return (
    <Card className="border-slate-200 bg-white shadow-sm">
      <CardHeader>
        <CardTitle className="flex items-center gap-2">
          <Icon className="size-5 text-blue-600" />
          {title}
        </CardTitle>
      </CardHeader>
      <CardContent>
        <DetailGrid rows={rows.map(([label, value]) => [label, value ?? 0])} />
      </CardContent>
    </Card>
  )
}

function ActivityLogRow({ log }: { log: AdminUserActivityLog }) {
  return (
    <div className="rounded-lg border border-slate-100 bg-slate-50 p-3">
      <div className="flex flex-col gap-2 sm:flex-row sm:items-start sm:justify-between">
        <div className="min-w-0">
          <p className="break-words text-sm font-medium text-slate-950">
            {log.action || "Aktivlik"}
          </p>
          <p className="text-xs text-slate-500">{formatDate(log.createdAt)}</p>
        </div>
        {log.ipAddress ? <Badge variant="outline">{log.ipAddress}</Badge> : null}
      </div>
      {log.userAgent ? (
        <p className="mt-2 line-clamp-2 break-words text-xs text-slate-500">
          {log.userAgent}
        </p>
      ) : null}
    </div>
  )
}

function getUserName(user: AdminUserDetail) {
  return user.fullName || user.email || `User #${user.id}`
}
