"use client"

import Link from "next/link"
import {
  AlertCircle,
  ArrowRight,
  Ban,
  BookOpen,
  CheckCircle2,
  Clock3,
  CreditCard,
  FileSearch,
  ListChecks,
  Logs,
  Rocket,
  Settings,
  ShieldCheck,
  Store,
  Users,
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

type AttentionItem = {
  label: string
  value: number
  href: string
  icon: typeof ListChecks
  tone?: "default" | "warning"
}

const quickActions = [
  {
    title: "Review listings",
    description: "Gözləyən elanları yoxlayın",
    href: "/admin/listings",
    icon: ListChecks,
  },
  {
    title: "Review sellers",
    description: "Satıcı müraciətlərini yoxlayın",
    href: "/admin/sellers",
    icon: Store,
  },
  {
    title: "Review reports",
    description: "Şikayətləri nəzərdən keçirin",
    href: "/admin/reports",
    icon: FileSearch,
  },
  {
    title: "Blocked keywords",
    description: "Qadağan sözləri idarə edin",
    href: "/admin/blocked-keywords",
    icon: Ban,
  },
  {
    title: "Open catalog",
    description: "Kataloq datasını idarə edin",
    href: "/admin/catalog",
    icon: BookOpen,
  },
  {
    title: "Settings",
    description: "Platform ayarlarına baxın",
    href: "/admin/settings",
    icon: Settings,
  },
  {
    title: "Logs",
    description: "Audit və admin logları",
    href: "/admin/logs",
    icon: Logs,
  },
]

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

  const pendingWork: AttentionItem[] = [
    {
      label: "Pending listings",
      value: summary?.moderation.pendingListings ?? 0,
      href: "/admin/listings",
      icon: ListChecks,
      tone: "warning",
    },
    {
      label: "Pending seller applications",
      value: summary?.moderation.pendingSellers ?? 0,
      href: "/admin/sellers",
      icon: Store,
      tone: "warning",
    },
    {
      label: "Pending reports",
      value: getCount(summary?.counts, "reports_pending"),
      href: "/admin/reports",
      icon: FileSearch,
      tone: "warning",
    },
    {
      label: "Pending payments",
      value: summary?.payments.pendingTransactions ?? 0,
      href: "/admin/payments",
      icon: CreditCard,
    },
  ]

  const totalPending = pendingWork.reduce((sum, item) => sum + item.value, 0)

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-3 lg:flex-row lg:items-end lg:justify-between">
        <div className="space-y-2">
          <Badge className="w-fit bg-blue-50 text-blue-700 hover:bg-blue-50">
            Control center
          </Badge>
          <div>
            <h1 className="text-2xl font-semibold tracking-normal text-slate-950">
              Admin dashboard
            </h1>
            <p className="mt-1 max-w-3xl text-sm text-slate-500">
              Bu gün diqqət tələb edən işlər, moderasiya vəziyyəti və sistem
              aktivliyi.
            </p>
          </div>
        </div>

        <div className="rounded-lg border border-slate-200 bg-white px-4 py-3 shadow-sm">
          <div className="text-xs font-medium uppercase tracking-wide text-slate-500">
            Attention needed
          </div>
          <div className="mt-1 text-2xl font-semibold text-slate-950">
            {formatNumber(totalPending)}
          </div>
        </div>
      </div>

      <section className="grid gap-4 lg:grid-cols-[1.1fr_0.9fr]">
        <Card className="border-slate-200 bg-white shadow-sm shadow-slate-200/60">
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-slate-950">
              <Clock3 className="size-5 text-blue-600" />
              Pending work
            </CardTitle>
            <CardDescription>
              Adminin indi baxmalı olduğu real queue-lar.
            </CardDescription>
          </CardHeader>
          <CardContent className="grid gap-3 sm:grid-cols-2">
            {pendingWork.map((item) => (
              <AttentionCard key={item.label} item={item} />
            ))}
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm shadow-slate-200/60">
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-slate-950">
              <Users className="size-5 text-blue-600" />
              Today / growth
            </CardTitle>
            <CardDescription>
              Mövcud endpoint growth metrikləri qaytarmır.
            </CardDescription>
          </CardHeader>
          <CardContent className="space-y-3">
            <MetricUnavailable
              label="Today new users"
              href="/admin/users"
              action="Users səhifəsini aç"
            />
            <MetricUnavailable
              label="Today new listings"
              href="/admin/listings"
              action="Listings səhifəsini aç"
            />
            <MetricUnavailable
              label="Today seller applications"
              href="/admin/sellers"
              action="Sellers səhifəsini aç"
            />
          </CardContent>
        </Card>
      </section>

      <section className="grid gap-4 xl:grid-cols-[1fr_0.9fr]">
        <Card className="border-slate-200 bg-white shadow-sm shadow-slate-200/60">
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-slate-950">
              <ShieldCheck className="size-5 text-blue-600" />
              Moderation
            </CardTitle>
            <CardDescription>
              Elan və satıcı statuslarının idarə paneli.
            </CardDescription>
          </CardHeader>
          <CardContent className="grid gap-3 sm:grid-cols-2">
            <StatusMetric
              label="Rejected listings"
              value={summary?.moderation.rejectedListings ?? 0}
              href="/admin/listings"
            />
            <StatusMetric
              label="Blocked listings"
              value={summary?.moderation.blockedListings ?? 0}
              href="/admin/listings"
            />
            <StatusMetric
              label="Rejected sellers"
              value={summary?.moderation.rejectedSellers ?? 0}
              href="/admin/sellers"
            />
            <StatusMetric
              label="Blocked sellers"
              value={summary?.moderation.blockedSellers ?? 0}
              href="/admin/sellers"
            />
            <MetricUnavailable
              label="Blocked keyword hits"
              href="/admin/blocked-keywords"
              action="Qadağan sözləri aç"
            />
            <MetricUnavailable
              label="Report details"
              href="/admin/reports"
              action="Şikayətləri aç"
            />
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm shadow-slate-200/60">
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-slate-950">
              <CreditCard className="size-5 text-blue-600" />
              Business
            </CardTitle>
            <CardDescription>Ödəniş icmalı və promotion keçidləri.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-4">
            <Link
              href="/admin/payments"
              className="block rounded-lg border border-slate-100 bg-slate-50 p-4 transition-colors hover:border-blue-200 hover:bg-blue-50"
            >
              <div className="text-3xl font-semibold text-slate-950">
                {formatMoney(
                  summary?.payments.totalPaidAmount ?? 0,
                  summary?.payments.currencyCode ?? "AZN"
                )}
              </div>
              <p className="mt-1 text-sm text-slate-500">
                Ümumi ödənilmiş məbləğ
              </p>
            </Link>
            <div className="grid grid-cols-2 gap-3">
              <StatusMetric
                label="Transactions"
                value={summary?.payments.totalTransactions ?? 0}
                href="/admin/payments"
              />
              <StatusMetric
                label="Paid"
                value={summary?.payments.paidTransactions ?? 0}
                href="/admin/payments"
              />
              <StatusMetric
                label="Pending"
                value={summary?.payments.pendingTransactions ?? 0}
                href="/admin/payments"
              />
              <StatusMetric
                label="Failed"
                value={summary?.payments.failedTransactions ?? 0}
                href="/admin/payments"
              />
            </div>
            <MetricUnavailable
              label="Active promotions"
              href="/admin/promotions"
              action="Promotions səhifəsini aç"
              icon={Rocket}
            />
          </CardContent>
        </Card>
      </section>

      <section className="grid gap-4 xl:grid-cols-[1fr_0.9fr]">
        <Card className="border-slate-200 bg-white shadow-sm shadow-slate-200/60">
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-slate-950">
              <Logs className="size-5 text-blue-600" />
              System / audit
            </CardTitle>
            <CardDescription>
              Son admin və audit aktivliyi. Warning/error count endpoint-i yoxdur.
            </CardDescription>
          </CardHeader>
          <CardContent>
            {summary?.recentActivities?.length ? (
              <div className="divide-y divide-slate-100">
                {summary.recentActivities.slice(0, 6).map((activity, index) => (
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
            <Link
              href="/admin/logs"
              className="mt-4 inline-flex items-center gap-2 text-sm font-medium text-blue-700 hover:text-blue-800"
            >
              Bütün logları aç
              <ArrowRight className="size-4" />
            </Link>
          </CardContent>
        </Card>

        <Card className="border-slate-200 bg-white shadow-sm shadow-slate-200/60">
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-slate-950">
              <CheckCircle2 className="size-5 text-blue-600" />
              Quick actions
            </CardTitle>
            <CardDescription>Tez-tez istifadə olunan admin keçidləri.</CardDescription>
          </CardHeader>
          <CardContent className="grid gap-3 sm:grid-cols-2">
            {quickActions.map((action) => {
              const Icon = action.icon

              return (
                <Link
                  key={action.href}
                  href={action.href}
                  className="group rounded-lg border border-slate-100 bg-slate-50 p-3 transition-colors hover:border-blue-200 hover:bg-blue-50"
                >
                  <div className="flex items-start gap-3">
                    <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-white text-blue-700 ring-1 ring-slate-200 group-hover:ring-blue-200">
                      <Icon className="size-4" />
                    </span>
                    <div className="min-w-0">
                      <div className="text-sm font-semibold text-slate-950">
                        {action.title}
                      </div>
                      <p className="mt-1 text-xs leading-5 text-slate-500">
                        {action.description}
                      </p>
                    </div>
                  </div>
                </Link>
              )
            })}
          </CardContent>
        </Card>
      </section>
    </div>
  )
}

function DashboardSkeleton() {
  return (
    <div className="space-y-6">
      <Skeleton className="h-7 w-52" />
      <div className="grid gap-4 lg:grid-cols-2">
        <Skeleton className="h-72 rounded-xl" />
        <Skeleton className="h-72 rounded-xl" />
      </div>
      <div className="grid gap-4 xl:grid-cols-2">
        <Skeleton className="h-96 rounded-xl" />
        <Skeleton className="h-96 rounded-xl" />
      </div>
    </div>
  )
}

function AttentionCard({ item }: { item: AttentionItem }) {
  const Icon = item.icon
  const hasWork = item.value > 0

  return (
    <Link
      href={item.href}
      className="block rounded-lg border border-slate-100 bg-slate-50 p-4 transition-colors hover:border-blue-200 hover:bg-blue-50"
    >
      <div className="flex items-start justify-between gap-3">
        <div className="min-w-0">
          <div className="text-sm font-medium text-slate-600">{item.label}</div>
          <div className="mt-2 text-3xl font-semibold text-slate-950">
            {formatNumber(item.value)}
          </div>
        </div>
        <span
          className={
            hasWork
              ? "flex size-10 shrink-0 items-center justify-center rounded-lg bg-amber-50 text-amber-700"
              : "flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700"
          }
        >
          <Icon className="size-5" />
        </span>
      </div>
    </Link>
  )
}

function StatusMetric({
  label,
  value,
  href,
}: {
  label: string
  value: number
  href: string
}) {
  return (
    <Link
      href={href}
      className="block rounded-lg border border-slate-100 bg-slate-50 p-3 transition-colors hover:border-blue-200 hover:bg-blue-50"
    >
      <div className="text-lg font-semibold text-slate-950">
        {formatNumber(value)}
      </div>
      <div className="mt-1 text-xs text-slate-500">{label}</div>
    </Link>
  )
}

function MetricUnavailable({
  label,
  href,
  action,
  icon: Icon = ArrowRight,
}: {
  label: string
  href: string
  action: string
  icon?: typeof ArrowRight
}) {
  return (
    <Link
      href={href}
      className="flex items-center justify-between gap-3 rounded-lg border border-dashed border-slate-200 bg-slate-50 px-3 py-3 text-sm transition-colors hover:border-blue-200 hover:bg-blue-50"
    >
      <div className="min-w-0">
        <div className="font-medium text-slate-700">{label}</div>
        <div className="mt-1 text-xs text-slate-500">{action}</div>
      </div>
      <Icon className="size-4 shrink-0 text-slate-400" />
    </Link>
  )
}

function RecentActivityRow({
  activity,
}: {
  activity: DashboardRecentActivity
}) {
  return (
    <div className="flex items-center gap-3 py-3">
      <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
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

function getCount(
  counts: { code: string; count: number }[] | undefined,
  code: string
) {
  return counts?.find((item) => item.code === code)?.count ?? 0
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
