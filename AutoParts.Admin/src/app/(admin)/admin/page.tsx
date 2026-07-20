"use client"

import Link from "next/link"
import { AlertCircle, ArrowRight, BellRing, ChartNoAxesColumnIncreasing, CircleCheck, Clock3, FileSearch, Gauge, PackageSearch, RefreshCcw, ShieldCheck, Store, Users } from "lucide-react"

import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { useDashboardSummary } from "@/features/dashboard/hooks"
import type { DashboardAttentionItem, DashboardMetrics, DashboardRecentActivity } from "@/features/dashboard/types"

const metricCards: { key: keyof DashboardMetrics; label: string; href: string; tone?: "attention" | "good" }[] = [
  { key: "totalListings", label: "Ümumi elanlar", href: "/admin/listings" },
  { key: "pendingListings", label: "Gözləyən elanlar", href: "/admin/listings?status=pending", tone: "attention" },
  { key: "approvedListings", label: "Təsdiqlənmiş elanlar", href: "/admin/listings?status=approved", tone: "good" },
  { key: "rejectedListings", label: "Rədd edilmiş elanlar", href: "/admin/listings?status=rejected" },
  { key: "activeSellerProfiles", label: "Aktiv mağazalar", href: "/admin/sellers?status=approved", tone: "good" },
  { key: "pendingSellerProfiles", label: "Gözləyən mağazalar", href: "/admin/sellers?status=pending", tone: "attention" },
  { key: "totalUsers", label: "Ümumi istifadəçilər", href: "/admin/users" },
  { key: "newUsersLast7Days", label: "Son 7 gün istifadəçi", href: "/admin/users", tone: "good" },
  { key: "openReports", label: "Açıq şikayətlər", href: "/admin/reports?status=pending", tone: "attention" },
  { key: "reportsPendingReview", label: "Yoxlanacaq şikayətlər", href: "/admin/reports?status=pending", tone: "attention" },
  { key: "totalPartRequests", label: "Hissə sorğuları", href: "/admin/requests" },
  { key: "openPartRequests", label: "Açıq sorğular", href: "/admin/requests", tone: "attention" },
  { key: "activePromotionPackages", label: "Aktiv doping paketləri", href: "/admin/promotions/packages", tone: "good" },
  { key: "activePremiumListings", label: "Premium elanlar", href: "/admin/promotions", tone: "good" },
  { key: "activeVipListings", label: "VIP elanlar", href: "/admin/promotions", tone: "good" },
  { key: "activeAutoBumpSubscriptions", label: "Auto-bump abunəlikləri", href: "/admin/promotions/auto-bump", tone: "good" },
  { key: "oemCatalogItems", label: "OEM kataloq", href: "/admin/part-codes" },
  { key: "oemCatalogUnverifiedItems", label: "Yoxlanmamış OEM məlumatı", href: "/admin/part-codes?status=unverified", tone: "attention" },
]

export default function AdminDashboardPage() {
  const query = useDashboardSummary()
  if (query.isLoading) return <DashboardSkeleton />
  if (query.isError || !query.data) return <DashboardError retry={() => void query.refetch()} />

  const { metrics, trends, attentionQueue, recentActivities } = query.data
  const attentionTotal = attentionQueue.reduce((sum, item) => sum + item.count, 0)

  return <div className="min-w-0 space-y-6 overflow-x-hidden">
    <header className="flex flex-col gap-3 lg:flex-row lg:items-end lg:justify-between">
      <div><Badge className="mb-2 bg-blue-50 text-blue-700 hover:bg-blue-50">Marketplace control center</Badge><h1 className="text-2xl font-semibold text-slate-950">İdarəetmə paneli</h1><p className="mt-1 text-sm text-slate-500">Marketplace vəziyyəti, moderasiya növbəsi və son əməliyyatlar.</p></div>
      <div className="flex items-center gap-3 rounded-xl border bg-white px-4 py-3 shadow-sm"><BellRing className="size-5 text-amber-600" /><div><p className="text-xs text-slate-500">Diqqət tələb edir</p><p className="text-xl font-semibold text-slate-950">{formatNumber(attentionTotal)}</p></div></div>
    </header>

    <section aria-labelledby="summary-title"><div className="mb-3 flex items-center gap-2"><Gauge className="size-5 text-blue-700" /><h2 id="summary-title" className="font-semibold text-slate-950">Əsas göstəricilər</h2></div><div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3 2xl:grid-cols-6">{metricCards.map((card) => <MetricCard key={card.key} label={card.label} value={metrics[card.key]} href={card.href} tone={card.tone} />)}</div></section>

    <section className="grid min-w-0 gap-5 xl:grid-cols-[0.9fr_1.1fr]">
      <Card className="min-w-0 border-slate-200"><CardHeader><CardTitle className="flex items-center gap-2 text-base"><BellRing className="size-5 text-amber-600" />Diqqət tələb edir</CardTitle></CardHeader><CardContent className="space-y-2">{attentionQueue.length ? attentionQueue.map((item) => <AttentionRow key={item.type} item={item} />) : <EmptyState text="Hazırda diqqət tələb edən növbə yoxdur." />}</CardContent></Card>
      <Card className="min-w-0 border-slate-200"><CardHeader><CardTitle className="flex items-center gap-2 text-base"><Clock3 className="size-5 text-blue-700" />Son aktivlik</CardTitle></CardHeader><CardContent>{recentActivities.length ? <div className="divide-y divide-slate-100">{recentActivities.map((item, index) => <ActivityRow key={`${item.type}-${item.createdAt}-${index}`} item={item} />)}</div> : <EmptyState text="Göstəriləcək aktivlik yoxdur." />}</CardContent></Card>
    </section>

    <section aria-labelledby="health-title"><div className="mb-3 flex items-center gap-2"><ChartNoAxesColumnIncreasing className="size-5 text-blue-700" /><h2 id="health-title" className="font-semibold text-slate-950">Son 7 gün</h2></div><div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-4"><TrendCard label="Yeni elanlar" value={trends.newListingsLast7Days} icon={PackageSearch} /><TrendCard label="Yeni istifadəçilər" value={trends.newUsersLast7Days} icon={Users} /><TrendCard label="Yeni şikayətlər" value={trends.newReportsLast7Days} icon={FileSearch} /><TrendCard label="Yeni hissə sorğuları" value={trends.newPartRequestsLast7Days} icon={Store} /></div></section>
  </div>
}

function MetricCard({ label, value, href, tone }: { label: string; value: number; href: string; tone?: "attention" | "good" }) {
  const color = tone === "attention" && value > 0 ? "text-amber-700" : tone === "good" ? "text-emerald-700" : "text-slate-950"
  return <Link href={href} className="min-w-0 rounded-xl border border-slate-200 bg-white p-4 shadow-sm transition hover:border-blue-200 hover:shadow"><p className="truncate text-xs font-medium text-slate-500" title={label}>{label}</p><p className={`mt-2 text-2xl font-semibold ${color}`}>{formatNumber(value)}</p></Link>
}

function AttentionRow({ item }: { item: DashboardAttentionItem }) {
  const tone = item.severity === "high" ? "bg-red-50 text-red-700" : item.severity === "medium" ? "bg-amber-50 text-amber-700" : "bg-blue-50 text-blue-700"
  return <Link href={item.adminUrl} className="flex min-w-0 items-center gap-3 rounded-lg border border-slate-100 p-3 hover:border-blue-200 hover:bg-slate-50"><span className={`flex size-9 shrink-0 items-center justify-center rounded-lg ${tone}`}><ShieldCheck className="size-4" /></span><span className="min-w-0 flex-1 truncate text-sm font-medium text-slate-800">{item.title}</span><strong className="text-slate-950">{formatNumber(item.count)}</strong><ArrowRight className="size-4 shrink-0 text-slate-400" /></Link>
}

function ActivityRow({ item }: { item: DashboardRecentActivity }) {
  const content = <><span className="flex size-8 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700"><CircleCheck className="size-4" /></span><span className="min-w-0 flex-1"><span className="block truncate text-sm font-medium text-slate-900">{item.title || activityLabel(item.type)}</span><span className="block text-xs text-slate-500">{activityLabel(item.type)}{item.status ? ` · ${statusLabel(item.status)}` : ""} · {formatDate(item.createdAt)}</span></span>{item.adminUrl ? <ArrowRight className="size-4 shrink-0 text-slate-400" /> : null}</>
  return item.adminUrl ? <Link href={item.adminUrl} className="flex min-w-0 items-center gap-3 py-3 hover:bg-slate-50">{content}</Link> : <div className="flex min-w-0 items-center gap-3 py-3">{content}</div>
}

function TrendCard({ label, value, icon: Icon }: { label: string; value: number; icon: typeof Users }) { return <Card className="border-slate-200"><CardContent className="flex items-center gap-3 p-4"><span className="flex size-10 items-center justify-center rounded-lg bg-blue-50 text-blue-700"><Icon className="size-5" /></span><div><p className="text-xl font-semibold text-slate-950">{formatNumber(value)}</p><p className="text-xs text-slate-500">{label}</p></div></CardContent></Card> }
function DashboardSkeleton() { return <div className="space-y-6"><Skeleton className="h-16 w-full max-w-md" /><div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3 2xl:grid-cols-6">{Array.from({ length: 18 }, (_, i) => <Skeleton key={i} className="h-24 rounded-xl" />)}</div><div className="grid gap-5 xl:grid-cols-2"><Skeleton className="h-80 rounded-xl" /><Skeleton className="h-80 rounded-xl" /></div></div> }
function DashboardError({ retry }: { retry: () => void }) { return <Alert variant="destructive" className="max-w-3xl"><AlertCircle className="size-4" /><AlertTitle>Dashboard yüklənmədi</AlertTitle><AlertDescription className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between"><span>Məlumatları almaq mümkün olmadı. API bağlantısını və admin icazəsini yoxlayın.</span><Button variant="outline" size="sm" onClick={retry}><RefreshCcw className="size-4" />Yenidən yoxla</Button></AlertDescription></Alert> }
function EmptyState({ text }: { text: string }) { return <div className="rounded-lg border border-dashed p-6 text-center text-sm text-slate-500">{text}</div> }
function activityLabel(type: string) { return ({ listing_submitted: "Yeni elan", listing_moderated: "Elan moderasiyası", seller_submitted: "Mağaza müraciəti", seller_moderated: "Mağaza moderasiyası", report_created: "Yeni şikayət", report_reviewed: "Şikayət baxışı", part_request_created: "Hissə sorğusu", promotion_request: "Doping sorğusu", oem_catalog: "OEM kataloq" } as Record<string, string>)[type] ?? "Sistem aktivliyi" }
function statusLabel(status: string) { return ({ PendingApproval: "Gözləyir", Pending: "Gözləyir", Approved: "Təsdiqləndi", Rejected: "Rədd edildi", Active: "Aktiv", Unverified: "Yoxlanmayıb", AdminReviewed: "Admin yoxlayıb", Open: "Açıq", OfferReceived: "Təklif alıb" } as Record<string, string>)[status] ?? status }
function formatNumber(value: number) { return new Intl.NumberFormat("az-AZ").format(value) }
function formatDate(value: string) { return new Intl.DateTimeFormat("az-AZ", { dateStyle: "medium", timeStyle: "short" }).format(new Date(value)) }
