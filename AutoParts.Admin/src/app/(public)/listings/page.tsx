"use client"

import { FormEvent, Suspense, useMemo, useState } from "react"
import Link from "next/link"
import { SlidersHorizontal, X } from "lucide-react"
import { useRouter, useSearchParams } from "next/navigation"

import { ListingCard } from "@/components/public/listing-card"
import {
  ListingCardSkeleton,
  ListingCardSkeletonGrid,
} from "@/components/public/listing-card-skeleton"
import { LoadMoreControls } from "@/components/public/load-more"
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
import { useInfiniteSearchListings } from "@/features/public-listings/hooks"
import type { PublicListingSearchParams } from "@/features/public-listings/types"
import { uniqueById } from "@/lib/utils"

const LISTINGS_PAGE_SIZE = 4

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
  // Filters live in the URL; the infinite query key includes them, so any
  // filter change automatically resets pagination back to the first chunk.
  const listingsQuery = useInfiniteSearchListings(activeParams, LISTINGS_PAGE_SIZE)
  const language = useCurrentLanguage()
  // Infinite scroll may append the same listing across pages when the backend
  // order shifts between fetches (VIP-first ordering, expiring promotions).
  // Dedupe by id to keep keys unique and avoid duplicate cards.
  const items = useMemo(
    () =>
      uniqueById(
        (listingsQuery.data?.pages ?? []).flatMap((page) => page.items ?? [])
      ),
    [listingsQuery.data]
  )
  const totalCount = listingsQuery.data?.pages[0]?.totalCount ?? items.length
  const [filtersOpen, setFiltersOpen] = useState(false)
  const activeFilterLabels = getActiveListingFilterLabels(activeParams, language)

  function clearFilters() {
    router.push("/listings")
  }

  return (
    <div className="bg-slate-50">
      <section className="border-b border-slate-200 bg-white">
        <div className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
          <h1 className="text-3xl font-semibold tracking-normal text-slate-950">{t("listings.title", language)}</h1>
          <p className="mt-2 max-w-2xl text-slate-600">
            {t("listings.subtitle", language)}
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
              {t("search.filtersAndSearch", language)}</span>
            <span className="text-xs text-slate-500">
              {activeFilterLabels.length
                ? t("common.countActive", language, { count: activeFilterLabels.length })
                : t("common.open", language)}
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
            <p className="text-sm font-medium text-slate-500">
              {listingsQuery.isLoading
                ? t("listings.loading", language)
                : t("listings.found", language, { count: totalCount })}
            </p>
            {!listingsQuery.isLoading && items.length > 0 ? (
              <p className="text-sm text-slate-400">
                {t("listings.showingResults", language, {
                  shown: items.length,
                  total: totalCount,
                })}
              </p>
            ) : null}
          </div>
          <ActiveFilterChips
            labels={activeFilterLabels}
            language={language}
            onClear={clearFilters}
          />

          {listingsQuery.isLoading ? (
            <ListingsSkeleton />
          ) : listingsQuery.isError ? (
            <StateCard
              title={t("listings.loadError", language)}
              description={t("emptyStates.retryLater", language)}
              action={
                <Button variant="outline" onClick={() => listingsQuery.refetch()}>{t("common.retry", language)}</Button>
              }
            />
          ) : items.length > 0 ? (
            <>
              <div className="grid grid-cols-2 gap-2 sm:grid-cols-3 sm:gap-2.5 lg:grid-cols-4 xl:grid-cols-5">
                {items.map((listing) => (
                  <ListingCard key={`listings-page-${listing.id}`} listing={listing} />
                ))}
                {listingsQuery.isFetchingNextPage
                  ? Array.from({ length: 4 }).map((_, index) => (
                      <ListingCardSkeleton key={`next-${index}`} />
                    ))
                  : null}
              </div>
              <LoadMoreControls
                hasNextPage={Boolean(listingsQuery.hasNextPage)}
                isFetchingNextPage={listingsQuery.isFetchingNextPage}
                onLoadMore={() => listingsQuery.fetchNextPage()}
                showEndState={items.length > LISTINGS_PAGE_SIZE}
                autoLoadOnScroll
              />
            </>
          ) : (
            <StateCard
              title={t("listings.noResults", language)}
              description={t("listings.noResultsCta", language)}
              action={
                <div className="flex flex-col justify-center gap-2 sm:flex-row">
                  <Button asChild className="bg-blue-700 text-white hover:bg-blue-800">
                    <Link href="/requests/create">{t("listings.createRequestFromSearch", language)}</Link>
                  </Button>
                  <Button variant="outline" onClick={clearFilters}>
                    {t("common.clearFilters", language)}
                  </Button>
                </div>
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
          <FilterField label={t("common.search", language)}>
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

          <FilterField label={t("search.oemPartBrandKeyword", language)}>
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

          <FilterField label={t("filters.brand", language)}>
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
                <SelectValue placeholder={t("common.all", language)} />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">{t("common.all", language)}</SelectItem>
                {(brands.data ?? []).map((brand) => (
                  <SelectItem key={brand.id} value={String(brand.id)}>
                    {brand.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <FilterField label={t("filters.model", language)}>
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
                <SelectValue placeholder={t("common.all", language)} />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">{t("common.all", language)}</SelectItem>
                {(models.data ?? []).map((model) => (
                  <SelectItem key={model.id} value={String(model.id)}>
                    {model.displayName || model.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <FilterField label={t("filters.generation", language)}>
            <Select
              value={filters.carGenerationId}
              onValueChange={(value) =>
                setFilters((current) => ({ ...current, carGenerationId: value }))
              }
              disabled={!modelId || generations.isLoading}
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder={t("common.all", language)} />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">{t("common.all", language)}</SelectItem>
                {(generations.data ?? []).map((generation) => (
                  <SelectItem key={generation.id} value={String(generation.id)}>
                    {formatGenerationLabel(generation)}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <div className="grid grid-cols-2 gap-3">
            <FilterField label={t("filters.body", language)}>
              <Select
                value={filters.bodyCodeId}
                onValueChange={(value) =>
                  setFilters((current) => ({ ...current, bodyCodeId: value }))
                }
                disabled={!modelId || bodyCodes.isLoading}
              >
                <SelectTrigger className="w-full">
                  <SelectValue placeholder={t("common.all", language)} />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">{t("common.all", language)}</SelectItem>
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
            <FilterField label={t("filters.engine", language)}>
              <Select
                value={filters.engineCodeId}
                onValueChange={(value) =>
                  setFilters((current) => ({ ...current, engineCodeId: value }))
                }
                disabled={!modelId || engineCodes.isLoading}
              >
                <SelectTrigger className="w-full">
                  <SelectValue placeholder={t("common.all", language)} />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">{t("common.all", language)}</SelectItem>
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

          <FilterField label={t("filters.category", language)}>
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
                <SelectValue placeholder={t("common.all", language)} />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">{t("common.all", language)}</SelectItem>
                {(categories.data ?? []).map((category) => (
                  <SelectItem key={category.id} value={String(category.id)}>
                    {getLocalizedName(category, language)}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <FilterField label={t("filters.city", language)}>
            <Select
              value={filters.cityId}
              onValueChange={(value) =>
                setFilters((current) => ({ ...current, cityId: value }))
              }
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder={t("common.all", language)} />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">{t("common.all", language)}</SelectItem>
                {(cities.data ?? []).map((city) => (
                  <SelectItem key={city.id} value={String(city.id)}>
                    {city.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <FilterField label={t("filters.subcategory", language)}>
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
                <SelectValue placeholder={t("common.all", language)} />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">{t("common.all", language)}</SelectItem>
                {(subCategories.data ?? []).map((subCategory) => (
                  <SelectItem key={subCategory.id} value={String(subCategory.id)}>
                    {getLocalizedName(subCategory, language)}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <FilterField label={t("filters.compatibility", language)}>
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
            <FilterField label={t("filters.minPrice", language)}>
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
            <FilterField label={t("filters.maxPrice", language)}>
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

          <FilterField label={t("filters.sort", language)}>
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

function ListingsSkeleton() {
  return <ListingCardSkeletonGrid count={LISTINGS_PAGE_SIZE} />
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
  language,
  onClear,
}: {
  labels: string[]
  language: ReturnType<typeof useCurrentLanguage>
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
        {t("filters.clear", language)}</button>
    </div>
  )
}

function readSearchParams(
  params: ReturnType<typeof useSearchParams>
): Omit<PublicListingSearchParams, "page"> {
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
  }
}

function toFilterState(params: Omit<PublicListingSearchParams, "page">): FilterState {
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

function getActiveListingFilterLabels(params: PublicListingSearchParams, language: ReturnType<typeof useCurrentLanguage>) {
  const labels: string[] = []
  if (params.query) labels.push(`${t("common.search", language)}: ${params.query}`)
  if (params.partNumber) labels.push(`Kod: ${params.partNumber}`)
  if (params.brandId) labels.push(t("filters.selectedBrand", language))
  if (params.modelId) labels.push(t("filters.selectedModel", language))
  if (params.categoryId) labels.push(t("filters.selectedCategory", language))
  if (params.partSubCategoryId) labels.push(t("filters.selectedSubcategory", language))
  if (params.cityId) labels.push(t("filters.selectedCity", language))
  if (params.minPrice) labels.push(`Min: ${params.minPrice}`)
  if (params.maxPrice) labels.push(`Max: ${params.maxPrice}`)
  if (params.compatibilityKeyword) {
    labels.push(`${t("filters.compatibility", language)}: ${params.compatibilityKeyword}`)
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
