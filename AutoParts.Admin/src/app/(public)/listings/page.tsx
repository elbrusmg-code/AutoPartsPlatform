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
import {
  useBodyCodesByModel,
  useBrands,
  useCities,
  useEngineCodesByModel,
  useGenerationsByModel,
  useModelsByBrand,
  usePartCategories,
  useSubCategoriesByCategory,
} from "@/features/public-catalog/hooks"
import { t } from "@/features/language/dictionary"
import { getLocalizedName } from "@/features/language/helpers"
import { useCurrentLanguage } from "@/features/language/hooks"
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
  modelId: string
  carGenerationId: string
  bodyCodeId: string
  engineCodeId: string
  categoryId: string
  partSubCategoryId: string
  cityId: string
  minPrice: string
  maxPrice: string
  partNumber: string
  compatibilityKeyword: string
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
  const [filtersOpen, setFiltersOpen] = useState(false)
  const activeFilterLabels = getActiveListingFilterLabels(activeParams)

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
        <div className="lg:hidden">
          <Button
            type="button"
            variant="outline"
            className="w-full justify-between border-blue-100 bg-white text-blue-700"
            onClick={() => setFiltersOpen((value) => !value)}
          >
            <span className="inline-flex items-center gap-2">
              <SlidersHorizontal className="size-4" />
              Filtrlər və axtarış
            </span>
            <span className="text-xs text-slate-500">
              {activeFilterLabels.length ? `${activeFilterLabels.length} aktiv` : "Aç"}
            </span>
          </Button>
        </div>

        <div className={filtersOpen ? "block" : "hidden lg:block"}>
          <ListingsFilterForm
            key={searchParams.toString()}
            initialFilters={toFilterState(activeParams)}
            onClear={clearFilters}
          />
        </div>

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
          <ActiveFilterChips labels={activeFilterLabels} onClear={clearFilters} />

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
  const language = useCurrentLanguage()
  const [filters, setFilters] = useState<FilterState>(initialFilters)
  const brands = useBrands()
  const categories = usePartCategories()
  const cities = useCities()
  const brandId = readSelectNumber(filters.brandId)
  const modelId = readSelectNumber(filters.modelId)
  const categoryId = readSelectNumber(filters.categoryId)
  const models = useModelsByBrand(brandId)
  const generations = useGenerationsByModel(modelId)
  const bodyCodes = useBodyCodesByModel(modelId)
  const engineCodes = useEngineCodesByModel(modelId)
  const subCategories = useSubCategoriesByCategory(categoryId)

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
            {t("search.filters", language)}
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
              placeholder={t("search.placeholder", language)}
            />
          </FilterField>

          <FilterField label="OEM / hissə kodu">
            <Input
              value={filters.partNumber}
              onChange={(event) =>
                setFilters((current) => ({
                  ...current,
                  partNumber: event.target.value,
                }))
              }
              placeholder="8K0941003, 1K0..."
            />
          </FilterField>

          <FilterField label="Marka">
            <Select
              value={filters.brandId}
              onValueChange={(value) =>
                setFilters((current) => ({
                  ...current,
                  brandId: value,
                  modelId: "all",
                  carGenerationId: "all",
                  bodyCodeId: "all",
                  engineCodeId: "all",
                }))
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

          <FilterField label="Model">
            <Select
              value={filters.modelId}
              onValueChange={(value) =>
                setFilters((current) => ({
                  ...current,
                  modelId: value,
                  carGenerationId: "all",
                  bodyCodeId: "all",
                  engineCodeId: "all",
                }))
              }
              disabled={!brandId || models.isLoading}
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder="Hamısı" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">Hamısı</SelectItem>
                {(models.data ?? []).map((model) => (
                  <SelectItem key={model.id} value={String(model.id)}>
                    {model.displayName || model.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <FilterField label="Nəsil">
            <Select
              value={filters.carGenerationId}
              onValueChange={(value) =>
                setFilters((current) => ({ ...current, carGenerationId: value }))
              }
              disabled={!modelId || generations.isLoading}
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder="Hamısı" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">Hamısı</SelectItem>
                {(generations.data ?? []).map((generation) => (
                  <SelectItem key={generation.id} value={String(generation.id)}>
                    {formatGenerationLabel(generation)}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <div className="grid grid-cols-2 gap-3">
            <FilterField label="Kuzov">
              <Select
                value={filters.bodyCodeId}
                onValueChange={(value) =>
                  setFilters((current) => ({ ...current, bodyCodeId: value }))
                }
                disabled={!modelId || bodyCodes.isLoading}
              >
                <SelectTrigger className="w-full">
                  <SelectValue placeholder="Hamısı" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">Hamısı</SelectItem>
                  {(bodyCodes.data ?? []).map((bodyCode) => (
                    <SelectItem key={bodyCode.id} value={String(bodyCode.id)}>
                      {bodyCode.bodyTypeName
                        ? `${bodyCode.code} - ${bodyCode.bodyTypeName}`
                        : bodyCode.code}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </FilterField>
            <FilterField label="Mühərrik">
              <Select
                value={filters.engineCodeId}
                onValueChange={(value) =>
                  setFilters((current) => ({ ...current, engineCodeId: value }))
                }
                disabled={!modelId || engineCodes.isLoading}
              >
                <SelectTrigger className="w-full">
                  <SelectValue placeholder="Hamısı" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">Hamısı</SelectItem>
                  {(engineCodes.data ?? []).map((engineCode) => (
                    <SelectItem key={engineCode.id} value={String(engineCode.id)}>
                      {engineCode.name
                        ? `${engineCode.code} - ${engineCode.name}`
                        : engineCode.code}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </FilterField>
          </div>

          <FilterField label="Kateqoriya">
            <Select
              value={filters.categoryId}
              onValueChange={(value) =>
                setFilters((current) => ({
                  ...current,
                  categoryId: value,
                  partSubCategoryId: "all",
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
                    {getLocalizedName(category, language)}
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

          <FilterField label="Alt kateqoriya">
            <Select
              value={filters.partSubCategoryId}
              onValueChange={(value) =>
                setFilters((current) => ({
                  ...current,
                  partSubCategoryId: value,
                }))
              }
              disabled={!categoryId || subCategories.isLoading}
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder="Hamısı" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">Hamısı</SelectItem>
                {(subCategories.data ?? []).map((subCategory) => (
                  <SelectItem key={subCategory.id} value={String(subCategory.id)}>
                    {getLocalizedName(subCategory, language)}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <FilterField label="Uyğunluq sözü">
            <Input
              value={filters.compatibilityKeyword}
              onChange={(event) =>
                setFilters((current) => ({
                  ...current,
                  compatibilityKeyword: event.target.value,
                }))
              }
              placeholder="F30, B48, sedan"
            />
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

function ActiveFilterChips({
  labels,
  onClear,
}: {
  labels: string[]
  onClear: () => void
}) {
  if (labels.length === 0) {
    return null
  }

  return (
    <div className="mb-4 flex flex-wrap items-center gap-2">
      {labels.map((label) => (
        <span
          key={label}
          className="inline-flex max-w-full items-center rounded-full border border-blue-100 bg-blue-50 px-3 py-1 text-xs font-semibold text-blue-700"
        >
          <span className="truncate">{label}</span>
        </span>
      ))}
      <button
        type="button"
        className="inline-flex items-center gap-1 rounded-full border border-slate-200 bg-white px-3 py-1 text-xs font-semibold text-slate-600 hover:border-blue-200 hover:text-blue-700"
        onClick={onClear}
      >
        <X className="size-3" />
        Təmizlə
      </button>
    </div>
  )
}

function readSearchParams(
  params: ReturnType<typeof useSearchParams>
): PublicListingSearchParams {
  return {
    query: params.get("query") ?? undefined,
    brandId: readNumber(params.get("brandId")),
    modelId: readNumber(params.get("modelId")),
    carGenerationId: readNumber(params.get("carGenerationId")),
    bodyCodeId: readNumber(params.get("bodyCodeId")),
    engineCodeId: readNumber(params.get("engineCodeId")),
    categoryId: readNumber(params.get("categoryId")),
    partSubCategoryId: readNumber(params.get("partSubCategoryId")),
    cityId: readNumber(params.get("cityId")),
    sellerProfileId: readNumber(params.get("sellerProfileId")),
    minPrice: readNumber(params.get("minPrice")),
    maxPrice: readNumber(params.get("maxPrice")),
    partNumber: params.get("partNumber") ?? undefined,
    compatibilityKeyword: params.get("compatibilityKeyword") ?? undefined,
    sortBy: params.get("sortBy") ?? "Newest",
    page: readNumber(params.get("page")) ?? 1,
    pageSize: 12,
  }
}

function toFilterState(params: PublicListingSearchParams): FilterState {
  return {
    query: params.query ?? "",
    brandId: params.brandId ? String(params.brandId) : "all",
    modelId: params.modelId ? String(params.modelId) : "all",
    carGenerationId: params.carGenerationId
      ? String(params.carGenerationId)
      : "all",
    bodyCodeId: params.bodyCodeId ? String(params.bodyCodeId) : "all",
    engineCodeId: params.engineCodeId ? String(params.engineCodeId) : "all",
    categoryId: params.categoryId ? String(params.categoryId) : "all",
    partSubCategoryId: params.partSubCategoryId
      ? String(params.partSubCategoryId)
      : "all",
    cityId: params.cityId ? String(params.cityId) : "all",
    minPrice: params.minPrice ? String(params.minPrice) : "",
    maxPrice: params.maxPrice ? String(params.maxPrice) : "",
    partNumber: params.partNumber ?? "",
    compatibilityKeyword: params.compatibilityKeyword ?? "",
    sortBy: params.sortBy ?? "Newest",
  }
}

function buildListingsUrl(filters: FilterState) {
  const params = new URLSearchParams()
  addParam(params, "query", filters.query)
  addParam(params, "partNumber", filters.partNumber)
  addParam(params, "compatibilityKeyword", filters.compatibilityKeyword)
  addParam(params, "brandId", filters.brandId === "all" ? "" : filters.brandId)
  addParam(params, "modelId", filters.modelId === "all" ? "" : filters.modelId)
  addParam(
    params,
    "carGenerationId",
    filters.carGenerationId === "all" ? "" : filters.carGenerationId
  )
  addParam(
    params,
    "bodyCodeId",
    filters.bodyCodeId === "all" ? "" : filters.bodyCodeId
  )
  addParam(
    params,
    "engineCodeId",
    filters.engineCodeId === "all" ? "" : filters.engineCodeId
  )
  addParam(
    params,
    "categoryId",
    filters.categoryId === "all" ? "" : filters.categoryId
  )
  addParam(
    params,
    "partSubCategoryId",
    filters.partSubCategoryId === "all" ? "" : filters.partSubCategoryId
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

function readSelectNumber(value: string) {
  if (!value || value === "all") {
    return undefined
  }

  const parsed = Number(value)
  return Number.isFinite(parsed) ? parsed : undefined
}

function getActiveListingFilterLabels(params: PublicListingSearchParams) {
  const labels: string[] = []
  if (params.query) labels.push(`Axtarış: ${params.query}`)
  if (params.partNumber) labels.push(`Kod: ${params.partNumber}`)
  if (params.brandId) labels.push("Marka seçilib")
  if (params.modelId) labels.push("Model seçilib")
  if (params.categoryId) labels.push("Kateqoriya seçilib")
  if (params.partSubCategoryId) labels.push("Alt kateqoriya seçilib")
  if (params.cityId) labels.push("Şəhər seçilib")
  if (params.minPrice) labels.push(`Min: ${params.minPrice}`)
  if (params.maxPrice) labels.push(`Max: ${params.maxPrice}`)
  if (params.compatibilityKeyword) {
    labels.push(`Uyğunluq: ${params.compatibilityKeyword}`)
  }
  return labels
}

function formatGenerationLabel(generation: {
  name: string
  mainCode?: string | null
  yearFrom?: number | null
  yearTo?: number | null
}) {
  const years =
    generation.yearFrom || generation.yearTo
      ? ` (${generation.yearFrom ?? ""}-${generation.yearTo ?? ""})`
      : ""
  return `${generation.name}${generation.mainCode ? ` / ${generation.mainCode}` : ""}${years}`
}
