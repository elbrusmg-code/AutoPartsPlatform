"use client"

import { FormEvent, Suspense, useMemo, useState, useSyncExternalStore } from "react"
import Link from "next/link"
import { PackageSearch, RefreshCcw, SlidersHorizontal, X } from "lucide-react"
import { useRouter, useSearchParams } from "next/navigation"

import { RequestCard } from "@/components/public/request-card"
import { AuthRequiredState } from "@/components/public/public-error-state"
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
import { resolveApplicationStatus } from "@/features/customer-seller-application/api"
import { useMySellerProfile } from "@/features/customer-seller-application/hooks"
import {
  useBrands,
  useCities,
  useModelsByBrand,
  usePartCategories,
  useSubCategoriesByCategory,
} from "@/features/public-catalog/hooks"
import { t } from "@/features/language/dictionary"
import { getLocalizedName } from "@/features/language/helpers"
import { useCurrentLanguage } from "@/features/language/hooks"
import { useCurrentUser } from "@/features/public-auth/hooks"
import { usePublicPartRequests } from "@/features/public-requests/hooks"
import type { PublicPartRequestParams } from "@/features/public-requests/types"

const allValue = "all"

type FilterState = {
  query: string
  brandId: string
  carModelId: string
  partCategoryId: string
  partSubCategoryId: string
  cityId: string
  oemCode: string
  alternativeCode: string
  status: string
}

export default function PublicRequestsPage() {
  return (
    <Suspense fallback={<RequestsPageSkeleton />}>
      <PublicRequestsContent />
    </Suspense>
  )
}

function PublicRequestsContent() {
  const router = useRouter()
  const searchParams = useSearchParams()
  const activeParams = useMemo(
    () => readSearchParams(searchParams),
    [searchParams]
  )
  const language = useCurrentLanguage()
  const currentUserQuery = useCurrentUser(true)
  const isAuthenticated = Boolean(currentUserQuery.data)
  const requestsQuery = usePublicPartRequests(activeParams, isAuthenticated)
  const sellerProfileQuery = useMySellerProfile(Boolean(currentUserQuery.data))
  const sellerStatus = resolveApplicationStatus(sellerProfileQuery.data)
  const requests = requestsQuery.data ?? []
  const [filtersOpen, setFiltersOpen] = useState(false)
  const hasMounted = useHasHydrated()
  const activeFilterLabels = getActiveRequestFilterLabels(activeParams, language)

  if (!hasMounted || currentUserQuery.isLoading) {
    return <RequestsPageSkeleton />
  }

  if (!isAuthenticated) {
    return <AuthRequiredState />
  }

  function clearFilters() {
    router.push("/requests")
  }

  return (
    <div className="bg-slate-50">
      <section className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-7xl flex-col gap-5 px-4 py-8 sm:px-6 lg:flex-row lg:items-end lg:justify-between lg:px-8">
          <div>
            <h1 className="text-3xl font-semibold tracking-normal text-slate-950">{t("requests.title", language)}</h1>
            <p className="mt-2 max-w-3xl text-slate-600">
              {t("requests.subtitle", language)}
            </p>
          </div>
          <Button asChild className="w-full bg-blue-700 text-white hover:bg-blue-800 sm:w-auto">
            <Link href="/requests/create">{t("requests.create", language)}</Link>
          </Button>
        </div>
      </section>

      <section className="mx-auto grid max-w-7xl gap-6 px-4 py-8 sm:px-6 lg:grid-cols-[300px_1fr] lg:px-8">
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
          <RequestsFilterForm
            key={searchParams.toString()}
            initialFilters={toFilterState(activeParams)}
            onClear={clearFilters}
          />
        </div>

        <div className="min-w-0">
          <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
            <p className="text-sm font-medium text-slate-500">
              {requestsQuery.isLoading
                ? t("requests.loading", language)
                : t("requests.shown", language, { count: requests.length })}
            </p>
          </div>
          <ActiveFilterChips labels={activeFilterLabels} language={language} onClear={clearFilters} />

          {requestsQuery.isLoading ? (
            <RequestsSkeleton />
          ) : requestsQuery.isError ? (
            <StateCard
              title={t("requests.loadError", language)}
              description={t("emptyStates.retryLater", language)}
              action={
                <Button variant="outline" onClick={() => requestsQuery.refetch()}>
                  <RefreshCcw className="size-4" />
                  {t("common.retry", language)}</Button>
              }
            />
          ) : requests.length > 0 ? (
            <div className="grid gap-3 md:grid-cols-2 xl:grid-cols-4">
              {requests.map((request) => (
                <RequestCard
                  key={request.id}
                  request={request}
                  offerHref={getOfferHref(
                    currentUserQuery.data,
                    sellerStatus,
                    `/requests/${request.id}`,
                    request.id
                  )}
                />
              ))}
            </div>
          ) : (
            <StateCard
              title={t("requests.noResults", language)}
              description={t("requests.noResultsCta", language)}
              action={
                <Button variant="outline" onClick={clearFilters}>
                  {t("common.clearFilters", language)}</Button>
              }
            />
          )}

          <div className="mt-6 rounded-lg border border-blue-100 bg-white px-5 py-5">
            <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
              <div>
                <h2 className="font-semibold text-slate-950">
                  {t("requests.noResults", language)}
                </h2>
                <p className="mt-1 text-sm text-slate-600">
                  {t("requests.noResultsCta", language)}
                </p>
              </div>
              <Button asChild className="bg-blue-700 text-white hover:bg-blue-800">
                <Link href="/requests/create">{t("requests.create", language)}</Link>
              </Button>
            </div>
          </div>
        </div>
      </section>
    </div>
  )
}

function useHasHydrated() {
  return useSyncExternalStore(
    () => () => undefined,
    () => true,
    () => false
  )
}

function RequestsFilterForm({
  initialFilters,
  onClear,
}: {
  initialFilters: FilterState
  onClear: () => void
}) {
  const router = useRouter()
  const language = useCurrentLanguage()
  const [filters, setFilters] = useState<FilterState>(initialFilters)
  const brandId = readSelectNumber(filters.brandId)
  const categoryId = readSelectNumber(filters.partCategoryId)
  const brands = useBrands()
  const models = useModelsByBrand(brandId)
  const categories = usePartCategories()
  const subCategories = useSubCategoriesByCategory(categoryId)
  const cities = useCities()

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    router.push(buildRequestsUrl(filters))
  }

  return (
    <form onSubmit={handleSubmit} className="min-w-0 space-y-4">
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

          <FilterField label={t("filters.brand", language)}>
            <Select
              value={filters.brandId}
              onValueChange={(value) =>
                setFilters((current) => ({
                  ...current,
                  brandId: value,
                  carModelId: allValue,
                }))
              }
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder={t("common.all", language)} />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value={allValue}>{t("common.all", language)}</SelectItem>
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
              value={filters.carModelId}
              onValueChange={(value) =>
                setFilters((current) => ({ ...current, carModelId: value }))
              }
              disabled={!brandId || models.isLoading}
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder={t("common.all", language)} />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value={allValue}>{t("common.all", language)}</SelectItem>
                {(models.data ?? []).map((model) => (
                  <SelectItem key={model.id} value={String(model.id)}>
                    {model.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <FilterField label={t("filters.category", language)}>
            <Select
              value={filters.partCategoryId}
              onValueChange={(value) =>
                setFilters((current) => ({
                  ...current,
                  partCategoryId: value,
                  partSubCategoryId: allValue,
                }))
              }
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder={t("common.all", language)} />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value={allValue}>{t("common.all", language)}</SelectItem>
                {(categories.data ?? []).map((category) => (
                  <SelectItem key={category.id} value={String(category.id)}>
                    {getLocalizedName(category, language)}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <FilterField label={t("filters.subcategory", language)}>
            <Select
              value={filters.partSubCategoryId}
              onValueChange={(value) =>
                setFilters((current) => ({ ...current, partSubCategoryId: value }))
              }
              disabled={!categoryId || subCategories.isLoading}
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder={t("common.all", language)} />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value={allValue}>{t("common.all", language)}</SelectItem>
                {(subCategories.data ?? []).map((category) => (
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
                <SelectItem value={allValue}>{t("common.all", language)}</SelectItem>
                {(cities.data ?? []).map((city) => (
                  <SelectItem key={city.id} value={String(city.id)}>
                    {city.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FilterField>

          <FilterField label={t("filters.oemCode", language)}>
            <Input
              value={filters.oemCode}
              onChange={(event) =>
                setFilters((current) => ({ ...current, oemCode: event.target.value }))
              }
              placeholder="8K0941003"
            />
          </FilterField>

          <FilterField label={t("filters.alternativeCode", language)}>
            <Input
              value={filters.alternativeCode}
              onChange={(event) =>
                setFilters((current) => ({
                  ...current,
                  alternativeCode: event.target.value,
                }))
              }
              placeholder="İstehsalçı kodu"
            />
          </FilterField>

          <FilterField label={t("filters.status", language)}>
            <Select
              value={filters.status}
              onValueChange={(value) =>
                setFilters((current) => ({ ...current, status: value }))
              }
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder={t("common.all", language)} />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value={allValue}>{t("common.all", language)}</SelectItem>
                <SelectItem value="Open">{t("status.open", language)}</SelectItem>
                <SelectItem value="OfferReceived">{t("status.offerReceived", language)}</SelectItem>
              </SelectContent>
            </Select>
          </FilterField>

          <div className="grid gap-2 pt-1">
            <Button type="submit" className="bg-blue-700 text-white hover:bg-blue-800">{t("filters.apply", language)}</Button>
            <Button type="button" variant="outline" onClick={onClear}>
              <X className="size-4" />{t("filters.clear", language)}</Button>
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
      <span>{label}</span>
      {children}
    </label>
  )
}

function RequestsPageSkeleton() {
  return (
    <div className="mx-auto grid max-w-7xl gap-6 px-4 py-8 sm:px-6 lg:grid-cols-[300px_1fr] lg:px-8">
      <Skeleton className="h-96 rounded-lg" />
      <RequestsSkeleton />
    </div>
  )
}

function RequestsSkeleton() {
  return (
    <div className="grid gap-3 md:grid-cols-2 xl:grid-cols-4">
      {Array.from({ length: 4 }).map((_, index) => (
        <div
          key={index}
          className="overflow-hidden rounded-lg border border-slate-200 bg-white"
        >
          <Skeleton className="aspect-[16/10] rounded-none" />
          <div className="space-y-3 p-3">
            <Skeleton className="h-5 w-2/3" />
            <Skeleton className="h-4 w-full" />
            <Skeleton className="h-4 w-4/5" />
            <Skeleton className="h-9 w-full" />
          </div>
        </div>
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
    <div className="rounded-lg border border-dashed border-slate-300 bg-white px-5 py-12 text-center">
      <span className="mx-auto flex size-12 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
        <PackageSearch className="size-6" />
      </span>
      <h2 className="mt-4 text-lg font-semibold text-slate-950">{title}</h2>
      <p className="mx-auto mt-2 max-w-md text-sm leading-6 text-slate-600">
        {description}
      </p>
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
        {t("filters.clear", language)}
      </button>
    </div>
  )
}

function readSearchParams(
  params: ReturnType<typeof useSearchParams>
): PublicPartRequestParams {
  return {
    query: params.get("query") || undefined,
    brandId: readNumber(params.get("brandId")),
    carModelId: readNumber(params.get("carModelId")),
    partCategoryId: readNumber(params.get("partCategoryId")),
    partSubCategoryId: readNumber(params.get("partSubCategoryId")),
    cityId: readNumber(params.get("cityId")),
    oemCode: params.get("oemCode") || undefined,
    alternativeCode: params.get("alternativeCode") || undefined,
    status: params.get("status") || undefined,
    page: readNumber(params.get("page")) ?? 1,
    take: readNumber(params.get("take")) ?? 20,
  }
}

function toFilterState(params: PublicPartRequestParams): FilterState {
  return {
    query: params.query ?? "",
    brandId: params.brandId ? String(params.brandId) : allValue,
    carModelId: params.carModelId ? String(params.carModelId) : allValue,
    partCategoryId: params.partCategoryId ? String(params.partCategoryId) : allValue,
    partSubCategoryId: params.partSubCategoryId
      ? String(params.partSubCategoryId)
      : allValue,
    cityId: params.cityId ? String(params.cityId) : allValue,
    oemCode: params.oemCode ?? "",
    alternativeCode: params.alternativeCode ?? "",
    status: params.status ?? allValue,
  }
}

function buildRequestsUrl(filters: FilterState) {
  const params = new URLSearchParams()
  appendParam(params, "query", filters.query)
  appendParam(params, "brandId", filters.brandId)
  appendParam(params, "carModelId", filters.carModelId)
  appendParam(params, "partCategoryId", filters.partCategoryId)
  appendParam(params, "partSubCategoryId", filters.partSubCategoryId)
  appendParam(params, "cityId", filters.cityId)
  appendParam(params, "oemCode", filters.oemCode)
  appendParam(params, "alternativeCode", filters.alternativeCode)
  appendParam(params, "status", filters.status)

  const query = params.toString()
  return query ? `/requests?${query}` : "/requests"
}

function appendParam(params: URLSearchParams, key: string, value: string) {
  const trimmed = value.trim()
  if (trimmed && trimmed !== allValue) {
    params.set(key, trimmed)
  }
}

function readNumber(value: string | null) {
  if (!value) {
    return undefined
  }

  const parsed = Number(value)
  return Number.isFinite(parsed) && parsed > 0 ? parsed : undefined
}

function readSelectNumber(value: string) {
  return value !== allValue ? readNumber(value) : undefined
}

function getActiveRequestFilterLabels(params: PublicPartRequestParams, language: ReturnType<typeof useCurrentLanguage>) {
  const labels: string[] = []
  if (params.query) labels.push(`${t("common.search", language)}: ${params.query}`)
  if (params.oemCode) labels.push(`OEM: ${params.oemCode}`)
  if (params.alternativeCode) labels.push(`Alt: ${params.alternativeCode}`)
  if (params.brandId) labels.push(t("filters.selectedBrand", language))
  if (params.carModelId) labels.push(t("filters.selectedModel", language))
  if (params.partCategoryId) labels.push(t("filters.selectedCategory", language))
  if (params.partSubCategoryId) labels.push(t("filters.selectedSubcategory", language))
  if (params.cityId) labels.push(t("filters.selectedCity", language))
  if (params.status) labels.push(`Status: ${params.status}`)
  return labels
}

function getOfferHref(
  currentUser: unknown,
  sellerStatus: ReturnType<typeof resolveApplicationStatus>,
  returnUrl: string,
  requestId?: number
) {
  if (!currentUser) {
    return `/login?returnUrl=${encodeURIComponent(returnUrl)}`
  }

  if (sellerStatus === "approved" && requestId) {
    return `/seller/requests/${requestId}`
  }

  if (sellerStatus === "none") {
    return "/account/seller/apply"
  }

  return "/account/seller/status"
}
