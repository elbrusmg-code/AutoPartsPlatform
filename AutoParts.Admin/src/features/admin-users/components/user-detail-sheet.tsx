"use client"

import { Activity, ExternalLink, Mail, Phone, UserRound } from "lucide-react"
import Link from "next/link"

import { EmptyState } from "@/components/admin/empty-state"
import { StatusBadge } from "@/components/admin/status-badge"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Separator } from "@/components/ui/separator"
import {
  Sheet,
  SheetContent,
  SheetDescription,
  SheetHeader,
  SheetTitle,
} from "@/components/ui/sheet"
import { Skeleton } from "@/components/ui/skeleton"

import { useAdminUserDetail } from "../hooks"
import type { AdminUserActivityLog } from "../types"

export function UserDetailSheet({
  userId,
  open,
  onOpenChange,
}: {
  userId?: number | null
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  const detailQuery = useAdminUserDetail(open ? userId : null)
  const user = detailQuery.data
  const logs = user?.recentActivityLogs ?? user?.activityLogs ?? []

  return (
    <Sheet open={open} onOpenChange={onOpenChange}>
      <SheetContent className="w-full overflow-y-auto sm:max-w-xl">
        <SheetHeader className="border-b border-slate-100 pr-12">
          <SheetTitle>İstifadəçi detalları</SheetTitle>
          <SheetDescription>
            Hesab məlumatları, status və son aktivlik qeydləri.
          </SheetDescription>
        </SheetHeader>

        {detailQuery.isLoading ? (
          <div className="space-y-4 p-4">
            <Skeleton className="h-16 w-full" />
            <Skeleton className="h-32 w-full" />
            <Skeleton className="h-48 w-full" />
          </div>
        ) : user ? (
          <div className="space-y-6 p-4">
            <div className="flex items-start gap-3">
              <span className="flex size-12 shrink-0 items-center justify-center rounded-xl bg-blue-50 text-blue-700">
                <UserRound className="size-5" />
              </span>
              <div className="min-w-0 flex-1">
                <h3 className="truncate text-lg font-semibold text-slate-950">
                  {user.fullName || "Adsız istifadəçi"}
                </h3>
                <p className="text-sm text-slate-500">ID: {user.id}</p>
                <div className="mt-3 flex flex-wrap gap-2">
                  <StatusBadge value={user.role} />
                  <StatusBadge value={user.isActive ?? false} />
                  {user.isBlocked ?? user.isBanned ? (
                    <StatusBadge value="banned" />
                  ) : null}
                </div>
              </div>
            </div>

            <Button asChild variant="outline" className="w-full justify-center">
              <Link href={`/admin/users/${user.id}`}>
                <ExternalLink className="size-4" />
                Tam admin detail səhifəsi
              </Link>
            </Button>

            <Separator />

            <dl className="grid gap-3 text-sm">
              <DetailRow icon={Mail} label="Email" value={user.email} />
              <DetailRow icon={Phone} label="Telefon" value={user.phoneNumber} />
              <DetailText label="Yaradılma tarixi" value={formatDateTime(user.createdAt)} />
              <DetailText label="Son giriş" value={formatDateTime(user.lastLoginAt)} />
              <DetailText label="Blok səbəbi" value={user.banReason} />
              <DetailText label="Blok tarixi" value={formatDateTime(user.bannedAt)} />
            </dl>

            <section className="space-y-3">
              <div>
                <h4 className="text-sm font-semibold text-slate-950">
                  Latest activity logs
                </h4>
                <p className="text-sm text-slate-500">
                  İstifadəçinin son sistem aktivliyi.
                </p>
              </div>
              {logs.length ? (
                <div className="space-y-2">
                  {logs.map((log, index) => (
                    <ActivityLogRow
                      key={`${log.id ?? index}-${log.createdAt ?? index}`}
                      log={log}
                    />
                  ))}
                </div>
              ) : (
                <EmptyState
                  icon={Activity}
                  title="Aktivlik qeydi yoxdur."
                  description="Bu istifadəçi üçün son aktivlik qeydi tapılmadı."
                />
              )}
            </section>
          </div>
        ) : (
          <div className="p-4">
            <EmptyState
              icon={UserRound}
              title="İstifadəçi tapılmadı"
              description="Seçilmiş istifadəçinin detalları yüklənmədi."
            />
          </div>
        )}
      </SheetContent>
    </Sheet>
  )
}

function DetailRow({
  icon: Icon,
  label,
  value,
}: {
  icon: typeof Mail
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
        {value || "—"}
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
        {value || "—"}
      </dd>
    </div>
  )
}

function ActivityLogRow({ log }: { log: AdminUserActivityLog }) {
  return (
    <div className="rounded-lg border border-slate-100 bg-white p-3">
      <div className="flex items-start justify-between gap-3">
        <div className="min-w-0">
          <p className="truncate text-sm font-medium text-slate-950">
            {log.action || "Aktivlik"}
          </p>
          <p className="mt-1 text-xs text-slate-500">
            {formatDateTime(log.createdAt)}
          </p>
        </div>
        {log.ipAddress ? (
          <Badge variant="outline" className="shrink-0">
            {log.ipAddress}
          </Badge>
        ) : null}
      </div>
      {log.userAgent ? (
        <p className="mt-2 line-clamp-2 text-xs text-slate-500">
          {log.userAgent}
        </p>
      ) : null}
    </div>
  )
}

function formatDateTime(value?: string | null) {
  if (!value) {
    return "—"
  }

  return new Intl.DateTimeFormat("az-AZ", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(value))
}
