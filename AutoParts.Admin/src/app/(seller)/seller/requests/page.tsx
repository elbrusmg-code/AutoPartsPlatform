"use client"

import Link from "next/link"
import { useMemo, useState } from "react"
import {
  CarFront,
  HandCoins,
  ImageIcon,
  MapPin,
  PackageSearch,
  RefreshCcw,
  Search,
} from "lucide-react"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Input } from "@/components/ui/input"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { Skeleton } from "@/components/ui/skeleton"
import {
  useCities,
  usePartCategories,
} from "@/features/public-catalog/hooks"
import { getLocalizedName } from "@/features/language/helpers"
import { useCurrentLanguage } from "@/features/language/hooks"
import { useOpenPartRequests } from "@/features/seller-requests/hooks"
import type { SellerOpenPartRequest } from "@/features/seller-requests/types"
import { formatDate, formatMoney, truncateText } from "@/lib/format"
import { getApiBaseUrl } from "@/lib/runtime-config"

const allValue = "__all"

export default function SellerRequestsPage() {
  const [query, setQuery] = useState("")
  const [cityName, setCityName] = useState(allValue)
  const [categoryName, setCategoryName] = useState(allValue)
  const language = useCurrentLanguage()
  const requestsQuery = useOpenPartRequests({ take: 50 }, true)
  const citiesQuery = useCities()
  const categoriesQuery = usePartCategories()
  const requests = useMemo(() => requestsQuery.data ?? [], [requestsQuery.data])

  const filteredRequests = useMemo(() => {
    const normalizedQuery = query.trim().toLowerCase()

    return requests.filter((request) => {
      const haystack = [
        request.title,
        request.partName,
        request.description,
        request.brandName,
        request.carModelName,
        request.partCategoryName,
        request.categoryName,
        request.partSubCategoryName,
        request.cityName,
      ]
        .filter(Boolean)
        .join(" ")
        .toLowerCase()

      const matchesQuery = normalizedQuery.length === 0 || haystack.includes(normalizedQuery)
      const matchesCity = cityName === allValue || request.cityName === cityName
      const requestCategory = request.partCategoryName || request.categoryName
      const matchesCategory =
        categoryName === allValue || requestCategory === categoryName

      return matchesQuery && matchesCity && matchesCategory
    })
  }, [categoryName, cityName, query, requests])

  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-col gap-2">
          <p className="text-xs font-bold uppercase text-blue-700">
            Hissə sorğuları
          </p>
          <h1 className="text-2xl font-bold text-slate-950 sm:text-3xl">
            Hissə sorğuları
          </h1>
          <p className="max-w-2xl text-sm leading-6 text-slate-600">
            Müştərilərin axtardığı ehtiyat hissələrinə təklif göndərin.
          </p>
        </div>
      </section>

      <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
        <CardContent className="space-y-4 p-4 sm:p-5">
          <div className="grid gap-3 lg:grid-cols-[1fr_220px_220px]">
            <div className="relative">
              <Search className="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-slate-400" />
              <Input
                value={query}
                onChange={(event) => setQuery(event.target.value)}
                className="h-11 border-slate-200 bg-slate-50 pl-9"
                placeholder="Sorğu, marka, model və ya hissə adı"
              />
            </div>
            <Select value={cityName} onValueChange={setCityName}>
              <SelectTrigger className="h-11 w-full border-slate-200 bg-slate-50">
                <SelectValue placeholder="Şəhər" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value={allValue}>Bütün şəhərlər</SelectItem>
                {(citiesQuery.data ?? []).map((city) => (
                  <SelectItem key={city.id} value={city.name}>
                    {city.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
            <Select value={categoryName} onValueChange={setCategoryName}>
              <SelectTrigger className="h-11 w-full border-slate-200 bg-slate-50">
                <SelectValue placeholder="Kateqoriya" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value={allValue}>Bütün kateqoriyalar</SelectItem>
                {(categoriesQuery.data ?? []).map((category) => (
                  <SelectItem key={category.id} value={category.name}>
                    {getLocalizedName(category, language)}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>

          {requestsQuery.isLoading ? (
            <RequestsSkeleton />
          ) : requestsQuery.isError ? (
            <ErrorState onRetry={() => requestsQuery.refetch()} />
          ) : filteredRequests.length === 0 ? (
            <EmptyState hasFilters={requests.length > 0} />
          ) : (
            <div className="grid gap-3">
              {filteredRequests.map((request) => (
                <RequestCard key={request.id} request={request} />
              ))}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  )
}

function RequestCard({ request }: { request: SellerOpenPartRequest }) {
  const title =
    request.title || request.partName || request.description || `Sorğu #${request.id}`
  const vehicle = [request.brandName, request.carModelName].filter(Boolean).join(" ")
  const category =
    request.partCategoryName || request.categoryName || request.partSubCategoryName
  const budget = request.budgetMax ?? request.maxBudget
  const offerCount = request.offersCount ?? request.offerCount ?? 0
  const imageCount = request.images?.length ?? 0

  return (
    <article className="grid gap-4 rounded-lg border border-slate-200 bg-white p-4 lg:grid-cols-[112px_1fr_auto] lg:items-center">
      <ImagePreview request={request} />
      <div className="min-w-0 space-y-3">
        <div className="flex flex-wrap items-center gap-2">
          <h2 className="min-w-0 text-base font-bold text-slate-950">{title}</h2>
          <StatusBadge value={request.status} />
        </div>
        <p className="text-sm leading-6 text-slate-600">
          {truncateText(request.description, 150)}
        </p>
        <div className="grid gap-2 text-sm sm:grid-cols-2 xl:grid-cols-5">
          <Info icon={CarFront} label="Avtomobil" value={vehicle || "Seçilməyib"} />
          <Info icon={PackageSearch} label="Kateqoriya" value={category || "Seçilməyib"} />
          <Info icon={MapPin} label="Şəhər" value={request.cityName || "Şəhər yoxdur"} />
          <Info icon={HandCoins} label="Büdcə" value={formatMoney(budget, request.currencyCode)} />
          <Info icon={ImageIcon} label="Şəkil / təklif" value={`${imageCount} / ${offerCount}`} />
        </div>
        <p className="text-xs font-medium text-slate-500">
          Yaradılma tarixi: {formatDate(request.createdAt)}
        </p>
      </div>
      <div className="flex flex-col gap-2 sm:flex-row lg:flex-col">
        <Button asChild variant="outline" className="h-10">
          <Link href={`/seller/requests/${request.id}`}>Sorğuya bax</Link>
        </Button>
        <Button asChild className="h-10 bg-blue-700 text-white hover:bg-blue-800">
          <Link href={`/seller/requests/${request.id}`}>Təklif göndər</Link>
        </Button>
      </div>
    </article>
  )
}

function ImagePreview({ request }: { request: SellerOpenPartRequest }) {
  const imageUrl = resolveImageUrl(request.images?.[0]?.imageUrl || request.images?.[0]?.url)

  return (
    <div className="aspect-[4/3] overflow-hidden rounded-lg border border-slate-200 bg-slate-50 lg:aspect-square">
      {imageUrl ? (
        <div
          className="h-full w-full bg-cover bg-center"
          style={{ backgroundImage: `url("${imageUrl}")` }}
          aria-label="Sorğu şəkli"
        />
      ) : (
        <div className="flex h-full items-center justify-center text-slate-400">
          <PackageSearch className="size-8" />
        </div>
      )}
    </div>
  )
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

function StatusBadge({ value }: { value?: string | null }) {
  const normalized = (value ?? "").trim().toLowerCase()
  const badge =
    normalized === "open"
      ? { label: "Açıq", className: "bg-emerald-100 text-emerald-800" }
      : normalized === "offerreceived"
        ? { label: "Təklif var", className: "bg-blue-100 text-blue-800" }
        : { label: value || "Status yoxdur", className: "bg-amber-100 text-amber-800" }

  return <Badge className={badge.className}>{badge.label}</Badge>
}

function EmptyState({ hasFilters }: { hasFilters: boolean }) {
  return (
    <div className="rounded-lg border border-dashed border-slate-300 bg-slate-50 p-8 text-center">
      <span className="mx-auto flex size-12 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
        <PackageSearch className="size-6" />
      </span>
      <h2 className="mt-4 text-lg font-bold text-slate-950">
        {hasFilters ? "Uyğun sorğu tapılmadı" : "Açıq sorğu yoxdur"}
      </h2>
      <p className="mx-auto mt-2 max-w-md text-sm leading-6 text-slate-600">
        {hasFilters
          ? "Axtarış və filtr seçimlərini dəyişərək yenidən yoxlayın."
          : "Müştərilər yeni hissə sorğusu yaratdıqda burada görünəcək."}
      </p>
    </div>
  )
}

function ErrorState({ onRetry }: { onRetry: () => void }) {
  return (
    <div className="rounded-lg border border-rose-200 bg-rose-50 p-5 text-sm text-rose-800">
      <p className="font-semibold">Sorğular yüklənmədi</p>
      <p className="mt-1">Bir az sonra yenidən cəhd edin.</p>
      <Button variant="outline" className="mt-4 bg-white" onClick={onRetry}>
        <RefreshCcw className="size-4" />
        Yenidən yüklə
      </Button>
    </div>
  )
}

function RequestsSkeleton() {
  return (
    <div className="space-y-3">
      <Skeleton className="h-40 rounded-lg" />
      <Skeleton className="h-40 rounded-lg" />
      <Skeleton className="h-40 rounded-lg" />
    </div>
  )
}

function resolveImageUrl(value?: string | null) {
  if (!value) {
    return null
  }

  if (value.startsWith("http://") || value.startsWith("https://")) {
    return value
  }

  const baseUrl = getApiBaseUrl()
  return `${baseUrl.replace(/\/$/, "")}/${value.replace(/^\//, "")}`
}
