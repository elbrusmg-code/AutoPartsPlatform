"use client"

import { FormEvent, Suspense, useMemo, useState } from "react"
import { SlidersHorizontal, X } from "lucide-react"
import { useRouter, useSearchParams } from "next/navigation"

import { ListingCard } from "@/components/public/listing-card"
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
import { useBrands, useCities, usePartCategories } from "@/features/public-catalog/hooks"
import { useSearchListings } from "@/features/public-listings/hooks"
import type { PublicListingSearchParams } from "@/features/public-listings/types"

const sortOptions = [
  { value: "Newest", label: "Ən yenilər" },
  { value: "PriceLowToHigh", label: "Qiymət: ucuzdan bahaya" },
  { value: "PriceHighToLow", label: "Qiymət: bahadan ucuza" },
]

type FilterState = {
  query: string
  brandId: string
  categoryId: string
  cityId: string
  minPrice: string
  maxPrice: string
  sortBy: string
}

export default function PublicListingsPage() {
  return (
    <Suspense fallback={<ListingsPageSkeleton />}>
      <PublicListingsContent />
    </Suspense>
  )
}

function PublicListingsContent() {
  const router = useRouter()
  const searchParams = useSearchParams()
  const activeParams = useMemo(
    () => readSearchParams(searchParams),
    [searchParams]
  )
  const listingsQuery = useSearchListings(activeParams)
  const items = listingsQuery.data?.items ?? []

  function clearFilters() {
    router.push("/listings")
  }

  return (
    <div className="bg-slate-50">
      <section className="border-b border-slate-200 bg-white">
        <div className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
          <h1 className="text-3xl font-semibold tracking-normal text-slate-950">
            Elanlar
          </h1>
          <p className="mt-2 max-w-2xl text-slate-600">
            Avtomobil ehtiyat hissələrini axtarın və müqayisə edin.
          </p>
        </div>
      </section>

      <section className="mx-auto grid max-w-7xl gap-6 px-4 py-8 sm:px-6 lg:grid-cols-[280px_1fr] lg:px-8">
        <ListingsFilterForm
          key={searchParams.toString()}
          initialFilters={toFilterState(activeParams)}
          onClear={clearFilters}
        />

        <div className="min-w-0">
          <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
            <div>
              <p className="text-sm font-medium text-slate-500">
                {listingsQuery.isLoading
                  ? "Elanlar yüklənir"
                  : `${listingsQuery.data?.totalCount ?? items.length} elan tapıldı`}
              </p>
            </div>
            {listingsQuery.data?.totalPages ? (
              <p className="text-sm text-slate-500">
                Səhifə {listingsQuery.data.page ?? 1} /{" "}
                {listingsQuery.data.totalPages}
              </p>
            ) : null}
          </div>

          {listingsQuery.isLoading ? (
            <ListingsSkeleton />
          ) : listingsQuery.isError ? (
            <StateCard
              title="Elanları yükləmək mümkün olmadı"
              description="Bir az sonra yenidən cəhd edin."
              action={
                <Button variant="outline" onClick={() => listingsQuery.refetch()}>
                  Yenidən yoxla
                </Button>
              }
            />
          ) : items.length > 0 ? (
            <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
              {items.map((listing) => (
                <ListingCard key={listing.id} listing={listing} />
              ))}
            </div>
          ) : (
            <StateCard
              title="Uyğun elan tapılmadı"
              description="Axtarış sözünü dəyişin və ya filtrləri təmizləyin."
              action={
                <Button variant="outline" onClick={clearFilters}>
                  Filtrləri təmizlə
                </Button>
              }
            />
          )}
        </div>
      </section>
    </div>
  )
}

function ListingsPageSkeleton() {
  return (
    <div className="mx-auto grid max-w-7xl gap-6 px-4 py-8 sm:px-6 lg:grid-cols-[280px_1fr] lg:px-8">
      <Skeleton className="h-96 rounded-xl" />
      <ListingsSkeleton />
    </div>
  )
}

function ListingsFilterForm({
  initialFilters,
  onClear,
}: {
  initialFilters: FilterState
  onClear: () => void
}) {
  const router = useRouter()
  const [filters, setFilters] = useState<FilterState>(initialFilters)
  const brands = useBrands()
  const categories = usePartCategories()
  const cities = useCities()

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    router.push(buildListingsUrl(filters))
  }

  return (
    <form onSubmit={handleSubmit} className="space-y-4">
      <Card className="border-slate-200 bg-white lg:sticky lg:top-20">
        <CardHeader className="pb-3">
          <CardTitle className="flex items-center gap-2 text-base">
            <SlidersHorizontal className="size-4" />
            Filtrlər
          </CardTitle>
        </CardHeader>
        <CardContent className="grid gap-4">
          <FilterField label="Axtarış">
            <Input
              value={filters.query}
              onChange={(event) =>
                setFilters((current) => ({
                  ...current,
                  query: event.target.value,
                }))
              }
              placeholder="BMW F30 fara"
            />
          </FilterField>

          <FilterField label="Marka">
            <Select
              value={filters.brandId}
              onValueChange={(value) =>
                setFilters((current) => ({ ...current, brandId: value }))
              }
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder="Hamısı" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">Hamısı</SelectItem>
                {(brands.data ?? []).map((brand) => (
                  <SelectItem key={brand.id} value={String(brand.id)}>
                    {brand.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <FilterField label="Kateqoriya">
            <Select
              value={filters.categoryId}
              onValueChange={(value) =>
                setFilters((current) => ({
                  ...current,
                  categoryId: value,
                }))
              }
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder="Hamısı" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">Hamısı</SelectItem>
                {(categories.data ?? []).map((category) => (
                  <SelectItem key={category.id} value={String(category.id)}>
                    {category.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <FilterField label="Şəhər">
            <Select
              value={filters.cityId}
              onValueChange={(value) =>
                setFilters((current) => ({ ...current, cityId: value }))
              }
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder="Hamısı" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">Hamısı</SelectItem>
                {(cities.data ?? []).map((city) => (
                  <SelectItem key={city.id} value={String(city.id)}>
                    {city.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <div className="grid grid-cols-2 gap-3">
            <FilterField label="Min qiymət">
              <Input
                value={filters.minPrice}
                onChange={(event) =>
                  setFilters((current) => ({
                    ...current,
                    minPrice: event.target.value,
                  }))
                }
                inputMode="decimal"
                placeholder="0"
              />
            </FilterField>
            <FilterField label="Max qiymət">
              <Input
                value={filters.maxPrice}
                onChange={(event) =>
                  setFilters((current) => ({
                    ...current,
                    maxPrice: event.target.value,
                  }))
                }
                inputMode="decimal"
                placeholder="500"
              />
            </FilterField>
          </div>

          <FilterField label="Sıralama">
            <Select
              value={filters.sortBy}
              onValueChange={(value) =>
                setFilters((current) => ({ ...current, sortBy: value }))
              }
            >
              <SelectTrigger className="w-full">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {sortOptions.map((option) => (
                  <SelectItem key={option.value} value={option.value}>
                    {option.label}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <div className="grid gap-2">
            <Button className="h-10 bg-blue-700 text-white hover:bg-blue-800">
              Axtar
            </Button>
            <Button type="button" variant="outline" onClick={onClear}>
              <X className="size-4" />
              Filtrləri təmizlə
            </Button>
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

function ListingsSkeleton() {
  return (
    <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
      {Array.from({ length: 6 }).map((_, index) => (
        <Card key={index} className="overflow-hidden border-slate-200">
          <Skeleton className="h-40 rounded-none" />
          <CardContent className="space-y-3 p-4">
            <Skeleton className="h-5 w-4/5" />
            <Skeleton className="h-4 w-2/3" />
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

function readSearchParams(
  params: ReturnType<typeof useSearchParams>
): PublicListingSearchParams {
  return {
    query: params.get("query") ?? undefined,
    brandId: readNumber(params.get("brandId")),
    categoryId: readNumber(params.get("categoryId")),
    cityId: readNumber(params.get("cityId")),
    sellerProfileId: readNumber(params.get("sellerProfileId")),
    minPrice: readNumber(params.get("minPrice")),
    maxPrice: readNumber(params.get("maxPrice")),
    sortBy: params.get("sortBy") ?? "Newest",
    page: readNumber(params.get("page")) ?? 1,
    pageSize: 12,
  }
}

function toFilterState(params: PublicListingSearchParams): FilterState {
  return {
    query: params.query ?? "",
    brandId: params.brandId ? String(params.brandId) : "all",
    categoryId: params.categoryId ? String(params.categoryId) : "all",
    cityId: params.cityId ? String(params.cityId) : "all",
    minPrice: params.minPrice ? String(params.minPrice) : "",
    maxPrice: params.maxPrice ? String(params.maxPrice) : "",
    sortBy: params.sortBy ?? "Newest",
  }
}

function buildListingsUrl(filters: FilterState) {
  const params = new URLSearchParams()
  addParam(params, "query", filters.query)
  addParam(params, "brandId", filters.brandId === "all" ? "" : filters.brandId)
  addParam(
    params,
    "categoryId",
    filters.categoryId === "all" ? "" : filters.categoryId
  )
  addParam(params, "cityId", filters.cityId === "all" ? "" : filters.cityId)
  addParam(params, "minPrice", filters.minPrice)
  addParam(params, "maxPrice", filters.maxPrice)
  addParam(params, "sortBy", filters.sortBy === "Newest" ? "" : filters.sortBy)

  const query = params.toString()
  return query ? `/listings?${query}` : "/listings"
}

function addParam(params: URLSearchParams, key: string, value?: string) {
  const trimmed = value?.trim()

  if (trimmed) {
    params.set(key, trimmed)
  }
}

function readNumber(value: string | null) {
  if (!value) {
    return undefined
  }

  const parsed = Number(value)
  return Number.isFinite(parsed) ? parsed : undefined
}
