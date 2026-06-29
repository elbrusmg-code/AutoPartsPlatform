"use client"

import Link from "next/link"
import {
  Activity,
  AlertCircle,
  CheckCircle2,
  Clock3,
  CreditCard,
  ShieldCheck,
} from "lucide-react"

import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Badge } from "@/components/ui/badge"
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { useDashboardSummary } from "@/features/dashboard/hooks"
import type { DashboardRecentActivity } from "@/features/dashboard/types"

export default function AdminDashboardPage() {
  const dashboardQuery = useDashboardSummary()
  const summary = dashboardQuery.data

  if (dashboardQuery.isLoading) {
    return <DashboardSkeleton />
  }

  if (dashboardQuery.isError) {
    return (
      <Alert variant="destructive" className="max-w-3xl">
        <AlertCircle className="size-4" />
        <AlertTitle>Dashboard yüklənmədi</AlertTitle>
        <AlertDescription>
          Məlumatları almaq mümkün olmadı. API bağlantısını və admin icazəsini
          yoxlayın.
        </AlertDescription>
      </Alert>
    )
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-2">
        <Badge className="w-fit bg-blue-50 text-blue-700 hover:bg-blue-50">
          Backend freeze hazırdır
        </Badge>
        <div>
          <h1 className="text-2xl font-semibold tracking-normal text-slate-950">
            Dashboard
          </h1>
          <p className="mt-1 text-sm text-slate-500">
            Platform göstəriciləri, moderasiya və ödəniş icmalı.
          </p>
        </div>
      </div>

      <section className="grid gap-4 md:grid-cols-2 xl:grid-cols-4">
        {(summary?.counts ?? []).slice(0, 8).map((item) => (
          <Card
            key={item.code}
            className="border-slate-200 bg-white shadow-sm shadow-slate-200/60"
          >
            <CardHeader className="flex-row items-center justify-between space-y-0">
              <CardDescription>{item.label}</CardDescription>
              <Activity className="size-4 text-blue-600" />
            </CardHeader>
            <CardContent>
              <div className="text-3xl font-semibold text-slate-950">
                {formatNumber(item.count)}
              </div>
            </CardContent>
          </Card>
        ))}
      </section>

      <section className="grid gap-4 xl:grid-cols-[1.1fr_0.9fr]">
        <Card className="border-slate-200 bg-white shadow-sm shadow-slate-200/60">
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-slate-950">
              <ShieldCheck className="size-5 text-blue-600" />
              Moderasiya icmalı
            </CardTitle>
            <CardDescription>Elan və satıcı statuslarının vəziyyəti.</CardDescription>
          </CardHeader>
          <CardContent className="grid gap-3 sm:grid-cols-2">
            <ModerationRow label="Gözləyən elanlar" value={summary?.moderation.pendingListings} href="/admin/listings" />
            <ModerationRow label="Təsdiqlənmiş elanlar" value={summary?.moderation.approvedListings} href="/admin/listings" />
            <ModerationRow label="Rədd edilmiş elanlar" value={summary?.moderation.rejectedListings} href="/admin/listings" />
            <ModerationRow label="Bloklanmış elanlar" value={summary?.moderation.blockedListings} href="/admin/listings" />
            <ModerationRow label="Gözləyən satıcılar" value={summary?.moderation.pendingSellers} href="/admin/sellers" />
            <ModerationRow label="Təsdiqlənmiş satıcılar" value={summary?.moderation.approvedSellers} href="/admin/sellers" />
            <ModerationRow label="Rədd edilmiş satıcılar" value={summary?.moderation.rejectedSellers} href="/admin/sellers" />
            <ModerationRow label="Bloklanmış satıcılar" value={summary?.moderation.blockedSellers} href="/admin/sellers" />
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm shadow-slate-200/60">
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-slate-950">
              <CreditCard className="size-5 text-blue-600" />
              Ödənişlər
            </CardTitle>
            <CardDescription>Tranzaksiya və ödənilmiş məbləğ icmalı.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-4">
            <div>
              <div className="text-3xl font-semibold text-slate-950">
                {formatMoney(
                  summary?.payments.totalPaidAmount ?? 0,
                  summary?.payments.currencyCode ?? "AZN"
                )}
              </div>
              <p className="text-sm text-slate-500">Ümumi ödənilmiş məbləğ</p>
            </div>
            <div className="grid grid-cols-2 gap-3">
              <PaymentMetric label="Ümumi" value={summary?.payments.totalTransactions} href="/admin/payments" />
              <PaymentMetric label="Gözləyən" value={summary?.payments.pendingTransactions} href="/admin/payments" />
              <PaymentMetric label="Ödənilmiş" value={summary?.payments.paidTransactions} href="/admin/payments" />
              <PaymentMetric label="Uğursuz" value={summary?.payments.failedTransactions} href="/admin/payments" />
            </div>
          </CardContent>
        </Card>
      </section>

      <Card className="border-slate-200 bg-white shadow-sm shadow-slate-200/60">
        <CardHeader>
          <CardTitle className="flex items-center gap-2 text-slate-950">
            <Clock3 className="size-5 text-blue-600" />
            Son aktivlik
          </CardTitle>
          <CardDescription>Audit və admin hadisələrinin qısa xülasəsi.</CardDescription>
        </CardHeader>
        <CardContent>
          {summary?.recentActivities?.length ? (
            <div className="divide-y divide-slate-100">
              {summary.recentActivities.slice(0, 8).map((activity, index) => (
                <RecentActivityRow
                  key={`${activity.type}-${activity.createdAt}-${index}`}
                  activity={activity}
                />
              ))}
            </div>
          ) : (
            <div className="rounded-lg border border-dashed border-slate-200 p-6 text-sm text-slate-500">
              Hələ göstəriləcək aktivlik yoxdur.
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  )
}

function DashboardSkeleton() {
  return (
    <div className="space-y-6">
      <Skeleton className="h-7 w-52" />
      <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-4">
        {Array.from({ length: 4 }).map((_, index) => (
          <Skeleton key={index} className="h-32 rounded-xl" />
        ))}
      </div>
      <div className="grid gap-4 xl:grid-cols-2">
        <Skeleton className="h-80 rounded-xl" />
        <Skeleton className="h-80 rounded-xl" />
      </div>
    </div>
  )
}

function ModerationRow({
  label,
  value,
  href,
}: {
  label: string
  value?: number
  href?: string
}) {
  const content = (
    <div className="flex items-center justify-between rounded-lg border border-slate-100 bg-slate-50 px-3 py-2">
      <span className="text-sm text-slate-600">{label}</span>
      <span className="text-sm font-semibold text-slate-950">
        {formatNumber(value ?? 0)}
      </span>
    </div>
  )

  if (href) {
    return (
      <Link
        href={href}
        className="block rounded-lg focus-visible:outline-none focus-visible:ring-3 focus-visible:ring-blue-200"
      >
        {content}
      </Link>
    )
  }

  return content
}

function PaymentMetric({
  label,
  value,
  href,
}: {
  label: string
  value?: number
  href?: string
}) {
  const content = (
    <div className="rounded-lg border border-slate-100 bg-slate-50 p-3">
      <div className="text-lg font-semibold text-slate-950">
        {formatNumber(value ?? 0)}
      </div>
      <div className="text-xs text-slate-500">{label}</div>
    </div>
  )

  if (href) {
    return (
      <Link
        href={href}
        className="block rounded-lg focus-visible:outline-none focus-visible:ring-3 focus-visible:ring-blue-200"
      >
        {content}
      </Link>
    )
  }

  return content
}

function RecentActivityRow({
  activity,
}: {
  activity: DashboardRecentActivity
}) {
  return (
    <div className="flex items-center gap-3 py-3">
      <span className="flex size-9 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
        <CheckCircle2 className="size-4" />
      </span>
      <div className="min-w-0 flex-1">
        <p className="truncate text-sm font-medium text-slate-950">
          {activity.title ?? activity.type}
        </p>
        <p className="truncate text-xs text-slate-500">
          {activity.actor ?? "System"} · {formatDate(activity.createdAt)}
        </p>
      </div>
    </div>
  )
}

function formatNumber(value: number) {
  return new Intl.NumberFormat("az-AZ").format(value)
}

function formatMoney(value: number, currency: string) {
  return new Intl.NumberFormat("az-AZ", {
    style: "currency",
    currency,
    maximumFractionDigits: 2,
  }).format(value)
}

function formatDate(value: string) {
  return new Intl.DateTimeFormat("az-AZ", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(value))
}
