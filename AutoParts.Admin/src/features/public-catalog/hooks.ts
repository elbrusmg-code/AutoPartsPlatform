import { useQuery } from "@tanstack/react-query"

import {
  getBodyCodesByModel,
  getBrands,
  getCities,
  getCurrencies,
  getEngineCodesByModel,
  getGenerationsByModel,
  getModelsByBrand,
  getPartCategories,
  getSubCategoriesByCategory,
} from "./api"

// Catalog lookups change rarely (DB-seeded), so cache them aggressively to
// avoid refetching brands/categories/cities on every page navigation.
const catalogCacheOptions = {
  staleTime: 15 * 60_000,
  gcTime: 30 * 60_000,
} as const

export function useBrands() {
  return useQuery({
    queryKey: ["public-catalog", "brands"],
    queryFn: getBrands,
    ...catalogCacheOptions,
  })
}

export function usePartCategories() {
  return useQuery({
    queryKey: ["public-catalog", "part-categories"],
    queryFn: getPartCategories,
    ...catalogCacheOptions,
  })
}

export function useCities() {
  return useQuery({
    queryKey: ["public-catalog", "cities"],
    queryFn: getCities,
    ...catalogCacheOptions,
  })
}

export function useCurrencies() {
  return useQuery({
    queryKey: ["public-catalog", "currencies"],
    queryFn: getCurrencies,
    ...catalogCacheOptions,
  })
}

export function useModelsByBrand(brandId?: number) {
  return useQuery({
    queryKey: ["public-catalog", "models", brandId],
    queryFn: () => getModelsByBrand(brandId as number),
    enabled: typeof brandId === "number" && !Number.isNaN(brandId),
    ...catalogCacheOptions,
  })
}

export function useGenerationsByModel(modelId?: number) {
  return useQuery({
    queryKey: ["public-catalog", "generations", modelId],
    queryFn: () => getGenerationsByModel(modelId as number),
    enabled: typeof modelId === "number" && !Number.isNaN(modelId),
    ...catalogCacheOptions,
  })
}

export function useBodyCodesByModel(modelId?: number) {
  return useQuery({
    queryKey: ["public-catalog", "body-codes", modelId],
    queryFn: () => getBodyCodesByModel(modelId as number),
    enabled: typeof modelId === "number" && !Number.isNaN(modelId),
    ...catalogCacheOptions,
  })
}

export function useEngineCodesByModel(modelId?: number) {
  return useQuery({
    queryKey: ["public-catalog", "engine-codes", modelId],
    queryFn: () => getEngineCodesByModel(modelId as number),
    enabled: typeof modelId === "number" && !Number.isNaN(modelId),
    ...catalogCacheOptions,
  })
}

export function useSubCategoriesByCategory(categoryId?: number) {
  return useQuery({
    queryKey: ["public-catalog", "part-sub-categories", categoryId],
    queryFn: () => getSubCategoriesByCategory(categoryId as number),
    enabled: typeof categoryId === "number" && !Number.isNaN(categoryId),
    ...catalogCacheOptions,
  })
}
