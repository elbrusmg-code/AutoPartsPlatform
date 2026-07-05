"use client"

import { FormEvent, Suspense, useMemo, useState } from "react"
import { Search, SlidersHorizontal, X } from "lucide-react"
import { useRouter, useSearchParams } from "next/navigation"

import { SellerCard } from "@/components/public/seller-card"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Input } from "@/components/ui/input"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { Skeleton } from "@/components/ui/skeleton"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import { useCities } from "@/features/public-catalog/hooks"
import { useLatestSellers } from "@/features/public-sellers/hooks"
import type { PublicSellerCard } from "@/features/public-sellers/types"

const takeOptions = ["20", "50", "100"]

type SellerFilterState = {
  query: string
  type: string
  city: string
  take: string
}

export default function PublicSellersPage() {
  return (
    <Suspense fallback={<SellersPageSkeleton />}>
      <PublicSellersContent />
    </Suspense>
  )
}

function PublicSellersContent() {
  const router = useRouter()
  const language = useCurrentLanguage()
  const searchParams = useSearchParams()
  const activeFilters = useMemo(
    () => readSellerSearchParams(searchParams),
    [searchParams]
  )
  const take = Number(activeFilters.take) || 20
  const sellersQuery = useLatestSellers(take)
  const citiesQuery = useCities()
  const sellers = useMemo(() => sellersQuery.data ?? [], [sellersQuery.data])
  const typeOptions = useMemo(() => getSellerTypeOptions(sellers), [sellers])
  const filteredSellers = useMemo(
    () => filterSellers(sellers, activeFilters),
    [sellers, activeFilters]
  )

  function clearFilters() {
    router.push("/sellers")
  }

  return (
    <div className="bg-slate-50">
      <section className="border-b border-slate-200 bg-white">
        <div className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
          <h1 className="text-3xl font-semibold tracking-normal text-slate-950">{t("sellers.title", language)}</h1>
          <p className="mt-2 max-w-2xl text-slate-600">
            {t("sellers.subtitle", language)}
          </p>
        </div>
      </section>

      <section className="mx-auto grid max-w-7xl gap-6 px-4 py-8 sm:px-6 lg:grid-cols-[280px_1fr] lg:px-8">
        <SellersFilterForm
          key={searchParams.toString()}
          initialFilters={activeFilters}
          language={language}
          typeOptions={typeOptions}
          cityOptions={citiesQuery.data ?? []}
          onClear={clearFilters}
        />

        <div className="min-w-0">
          <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
            <p className="text-sm font-medium text-slate-500">
              {sellersQuery.isLoading
                ? t("sellers.loading", language)
                : t("sellers.found", language, { count: filteredSellers.length })}
            </p>
          </div>

          {sellersQuery.isLoading ? (
            <SellerSkeletonGrid />
          ) : sellersQuery.isError ? (
            <StateCard
              title={t("sellers.loadError", language)}
              description={t("emptyStates.retryLater", language)}
              action={
                <Button variant="outline" onClick={() => sellersQuery.refetch()}>{t("common.retry", language)}</Button>
              }
            />
          ) : filteredSellers.length > 0 ? (
            <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
              {filteredSellers.map((seller) => (
                <SellerCard key={seller.id} seller={seller} />
              ))}
            </div>
          ) : (
            <StateCard
              title={t("sellers.noResults", language)}
              description={t("sellers.noResultsCta", language)}
              action={
                <Button variant="outline" onClick={clearFilters}>{t("common.clearFilters", language)}</Button>
              }
            />
          )}
        </div>
      </section>
    </div>
  )
}

function SellersFilterForm({
  initialFilters,
  language,
  typeOptions,
  cityOptions,
  onClear,
}: {
  initialFilters: SellerFilterState
  language: ReturnType<typeof useCurrentLanguage>
  typeOptions: string[]
  cityOptions: { id: number; name: string }[]
  onClear: () => void
}) {
  const router = useRouter()
  const [filters, setFilters] = useState<SellerFilterState>(initialFilters)

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    router.push(buildSellersUrl(filters))
  }

  return (
    <form onSubmit={handleSubmit} className="space-y-4">
      <Card className="border-slate-200 bg-white lg:sticky lg:top-20">
        <CardHeader className="pb-3">
          <CardTitle className="flex items-center gap-2 text-base">
            <SlidersHorizontal className="size-4" />{t("search.filters", language)}</CardTitle>
        </CardHeader>
        <CardContent className="grid gap-4">
          <FilterField label={t("common.search", language)}>
            <div className="relative">
              <Search className="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-slate-400" />
              <Input
                value={filters.query}
                onChange={(event) =>
                  setFilters((current) => ({
                    ...current,
                    query: event.target.value,
                  }))
                }
                className="pl-9"
                placeholder={t("sellers.searchPlaceholder", language)}
              />
            </div>
          </FilterField>

          <FilterField label={t("sellers.cityFilter", language)}>
            <Select
              value={filters.city}
              onValueChange={(value) =>
                setFilters((current) => ({ ...current, city: value }))
              }
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder={t("sellers.allCities", language)} />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">{t("sellers.allCities", language)}</SelectItem>
                {cityOptions.map((city) => (
                  <SelectItem key={city.id} value={String(city.id)}>
                    {city.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <FilterField label={t("common.type", language)}>
            <Select
              value={filters.type}
              onValueChange={(value) =>
                setFilters((current) => ({ ...current, type: value }))
              }
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder={t("common.all", language)} />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">{t("common.all", language)}</SelectItem>
                {typeOptions.map((type) => (
                  <SelectItem key={type} value={type}>
                    {type}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <FilterField label={t("common.show", language)}>
            <Select
              value={filters.take}
              onValueChange={(value) =>
                setFilters((current) => ({ ...current, take: value }))
              }
            >
              <SelectTrigger className="w-full">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {takeOptions.map((value) => (
                  <SelectItem key={value} value={value}>
                    {value}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <div className="grid gap-2">
            <Button className="h-10 bg-blue-700 text-white hover:bg-blue-800">{t("filters.apply", language)}</Button>
            <Button type="button" variant="outline" onClick={onClear}>
              <X className="size-4" />{t("common.clearFilters", language)}</Button>
          </div>
        </CardContent>
      </Card>
    </form>
  )
}

function FilterField({
  label,
  children,
}: {
  label: string
  children: React.ReactNode
}) {
  return (
    <label className="grid gap-2 text-sm font-medium text-slate-700">
      {label}
      {children}
    </label>
  )
}

function SellersPageSkeleton() {
  return (
    <div className="mx-auto grid max-w-7xl gap-6 px-4 py-8 sm:px-6 lg:grid-cols-[280px_1fr] lg:px-8">
      <Skeleton className="h-80 rounded-xl" />
      <SellerSkeletonGrid />
    </div>
  )
}

function SellerSkeletonGrid() {
  return (
    <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
      {Array.from({ length: 6 }).map((_, index) => (
        <Card key={index} className="border-slate-200 bg-white">
          <CardContent className="space-y-4 p-4">
            <div className="flex items-start gap-3">
              <Skeleton className="size-12 rounded-xl" />
              <div className="flex-1 space-y-2">
                <Skeleton className="h-5 w-4/5" />
                <Skeleton className="h-4 w-2/3" />
              </div>
            </div>
            <Skeleton className="h-4 w-3/4" />
            <Skeleton className="h-10 w-full" />
          </CardContent>
        </Card>
      ))}
    </div>
  )
}

function StateCard({
  title,
  description,
  action,
}: {
  title: string
  description: string
  action?: React.ReactNode
}) {
  return (
    <div className="rounded-xl border border-dashed border-slate-200 bg-white px-5 py-12 text-center">
      <h2 className="text-lg font-semibold text-slate-950">{title}</h2>
      <p className="mt-2 text-sm text-slate-500">{description}</p>
      {action ? <div className="mt-5">{action}</div> : null}
    </div>
  )
}

function readSellerSearchParams(
  params: ReturnType<typeof useSearchParams>
): SellerFilterState {
  const take = params.get("take")

  return {
    query: params.get("query") ?? "",
    type: params.get("type") ?? "all",
    city: params.get("city") ?? "all",
    take: takeOptions.includes(take ?? "") ? take ?? "20" : "20",
  }
}

function buildSellersUrl(filters: SellerFilterState) {
  const params = new URLSearchParams()
  addParam(params, "query", filters.query)
  addParam(params, "type", filters.type === "all" ? "" : filters.type)
  addParam(params, "city", filters.city === "all" ? "" : filters.city)
  addParam(params, "take", filters.take === "20" ? "" : filters.take)

  const query = params.toString()
  return query ? `/sellers?${query}` : "/sellers"
}

function filterSellers(
  sellers: PublicSellerCard[],
  filters: SellerFilterState
) {
  const query = filters.query.trim().toLocaleLowerCase("az-AZ")
  const selectedType = filters.type === "all" ? "" : filters.type
  const selectedCityId =
    filters.city === "all" ? undefined : Number(filters.city)

  return sellers.filter((seller) => {
    const name = getSellerName(seller)
    const type = seller.profileType || seller.sellerTypeName || ""
    const haystack = [
      name,
      type,
      seller.cityName,
      seller.description,
      seller.phoneNumber,
      seller.whatsappNumber,
    ]
      .filter(Boolean)
      .join(" ")
      .toLocaleLowerCase("az-AZ")

    return (
      (!query || haystack.includes(query)) &&
      (!selectedType || type === selectedType) &&
      (!selectedCityId || seller.cityId === selectedCityId)
    )
  })
}

function getSellerTypeOptions(sellers: PublicSellerCard[]) {
  return Array.from(
    new Set(
      sellers
        .map((seller) => seller.profileType || seller.sellerTypeName)
        .filter(Boolean) as string[]
    )
  ).sort((a, b) => a.localeCompare(b, "az-AZ"))
}

function getSellerName(seller: PublicSellerCard) {
  return (
    seller.displayName ||
    seller.storeName ||
    seller.companyName ||
    seller.name ||
    t("sellers.noName", "az")
  )
}

function addParam(params: URLSearchParams, key: string, value?: string) {
  const trimmed = value?.trim()

  if (trimmed) {
    params.set(key, trimmed)
  }
}
