"use client"

import Link from "next/link"
import {
  CarFront,
  Eye,
  HandCoins,
  MapPin,
  PackageSearch,
  PlusCircle,
  RefreshCcw,
} from "lucide-react"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { useMyPartRequests } from "@/features/customer-part-requests/hooks"
import type { CustomerPartRequest } from "@/features/customer-part-requests/types"
import { formatDate, formatMoney } from "@/lib/format"

export default function AccountRequestsPage() {
  const requestsQuery = useMyPartRequests(50, true)
  const requests = requestsQuery.data ?? []

  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
          <div className="min-w-0">
            <p className="text-xs font-bold uppercase text-blue-700">
              Hissə sorğuları
            </p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950 sm:text-3xl">
              Sorğularım
            </h1>
            <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-600">
              Axtardığınız hissələr üçün yaratdığınız sorğuları izləyin və gələn
              təklifləri müqayisə edin.
            </p>
          </div>
          <Button asChild className="h-11 bg-blue-700 text-white hover:bg-blue-800">
            <Link href="/account/requests/create">
              <PlusCircle className="size-4" />
              Yeni sorğu yarat
            </Link>
          </Button>
        </div>
      </section>

      <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
        <CardContent className="space-y-4 p-4 sm:p-5">
          {requestsQuery.isLoading ? (
            <RequestsSkeleton />
          ) : requestsQuery.isError ? (
            <div className="rounded-lg border border-rose-200 bg-rose-50 p-5 text-sm text-rose-800">
              <p className="font-semibold">Sorğular yüklənmədi</p>
              <p className="mt-1">Bir az sonra yenidən cəhd edin.</p>
              <Button
                variant="outline"
                className="mt-4 bg-white"
                onClick={() => requestsQuery.refetch()}
              >
                <RefreshCcw className="size-4" />
                Yenidən yüklə
              </Button>
            </div>
          ) : requests.length === 0 ? (
            <EmptyState />
          ) : (
            <div className="grid gap-3">
              {requests.map((request) => (
                <RequestCard key={request.id} request={request} />
              ))}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  )
}

function RequestCard({ request }: { request: CustomerPartRequest }) {
  const title =
    request.title || request.partName || request.description || `Sorğu #${request.id}`
  const vehicle = [request.brandName, request.carModelName].filter(Boolean).join(" ")
  const category =
    request.partCategoryName || request.categoryName || request.partSubCategoryName
  const offerCount = request.offersCount ?? request.offerCount ?? 0
  const budget = request.budgetMax ?? request.maxBudget

  return (
    <article className="grid gap-3 rounded-lg border border-slate-200 bg-white p-4 lg:grid-cols-[1fr_auto] lg:items-center">
      <div className="min-w-0 space-y-3">
        <div className="flex flex-wrap items-center gap-2">
          <h2 className="min-w-0 text-base font-bold text-slate-950">{title}</h2>
          <StatusBadge value={request.status} />
        </div>
        <div className="grid gap-2 text-sm sm:grid-cols-2 xl:grid-cols-4">
          <Info icon={CarFront} label="Avtomobil" value={vehicle || "Seçilməyib"} />
          <Info icon={PackageSearch} label="Kateqoriya" value={category || "Seçilməyib"} />
          <Info icon={MapPin} label="Şəhər" value={request.cityName || "Şəhər seçilməyib"} />
          <Info
            icon={HandCoins}
            label="Büdcə / təklif"
            value={`${formatMoney(budget, request.currencyCode)} / ${offerCount}`}
          />
        </div>
        <p className="text-xs font-medium text-slate-500">
          Yaradılma tarixi: {formatDate(request.createdAt)}
        </p>
      </div>
      <div className="flex flex-col gap-2 sm:flex-row lg:flex-col">
        <Button asChild variant="outline" className="h-10">
          <Link href={`/account/requests/${request.id}`}>
            <Eye className="size-4" />
            Ətraflı bax
          </Link>
        </Button>
        <Button
          asChild
          className="h-10 bg-blue-700 text-white hover:bg-blue-800"
        >
          <Link href={`/account/requests/${request.id}`}>
            <HandCoins className="size-4" />
            Təkliflərə bax ({offerCount})
          </Link>
        </Button>
      </div>
    </article>
  )
}

function StatusBadge({ value }: { value?: string | null }) {
  const normalized = (value ?? "").trim().toLowerCase()
  const badge =
    normalized === "open"
      ? { label: "Açıq", className: "bg-emerald-100 text-emerald-800" }
      : normalized === "offerreceived"
        ? { label: "Təklif var", className: "bg-blue-100 text-blue-800" }
        : normalized === "closed"
          ? { label: "Bağlanıb", className: "bg-slate-100 text-slate-700" }
          : normalized === "cancelled" || normalized === "canceled"
            ? { label: "Ləğv edilib", className: "bg-rose-100 text-rose-800" }
            : { label: value || "Status yoxdur", className: "bg-amber-100 text-amber-800" }

  return <Badge className={badge.className}>{badge.label}</Badge>
}

function Info({
  icon: Icon,
  label,
  value,
}: {
  icon: typeof CarFront
  label: string
  value: string
}) {
  return (
    <div className="flex min-w-0 items-start gap-2 rounded-md bg-slate-50 px-3 py-2">
      <Icon className="mt-0.5 size-4 shrink-0 text-blue-700" />
      <div className="min-w-0">
        <p className="text-xs text-slate-500">{label}</p>
        <p className="mt-0.5 truncate font-semibold text-slate-900">{value}</p>
      </div>
    </div>
  )
}

function EmptyState() {
  return (
    <div className="rounded-lg border border-dashed border-slate-300 bg-slate-50 p-8 text-center">
      <span className="mx-auto flex size-12 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
        <PackageSearch className="size-6" />
      </span>
      <h2 className="mt-4 text-lg font-bold text-slate-950">Hələ sorğu yoxdur</h2>
      <p className="mx-auto mt-2 max-w-md text-sm leading-6 text-slate-600">
        Axtardığınız hissəni elanlarda tapmadınızsa, sorğu yaradın və satıcıların
        uyğun təklif göndərməsini gözləyin.
      </p>
      <Button asChild className="mt-5 bg-blue-700 text-white hover:bg-blue-800">
        <Link href="/account/requests/create">
          <PlusCircle className="size-4" />
          Hissə sorğusu yarat
        </Link>
      </Button>
    </div>
  )
}

function RequestsSkeleton() {
  return (
    <div className="space-y-3">
      <Skeleton className="h-36 rounded-lg" />
      <Skeleton className="h-36 rounded-lg" />
      <Skeleton className="h-36 rounded-lg" />
    </div>
  )
}
