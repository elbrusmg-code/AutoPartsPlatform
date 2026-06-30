import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  BrandOption,
  BodyCodeOption,
  CarModelOption,
  CarGenerationOption,
  CityOption,
  CurrencyOption,
  EngineCodeOption,
  PartCategoryOption,
  PartSubCategoryOption,
} from "./types"

export async function getBrands() {
  const response = await apiClient.get<BrandOption[] | { data: BrandOption[] }>(
    "/api/catalog/brands"
  )

  return unwrapApiResponse<BrandOption[]>(response.data) ?? []
}

export async function getPartCategories() {
  const response = await apiClient.get<
    PartCategoryOption[] | { data: PartCategoryOption[] }
  >("/api/catalog/part-categories")

  return unwrapApiResponse<PartCategoryOption[]>(response.data) ?? []
}

export async function getCities() {
  const response = await apiClient.get<CityOption[] | { data: CityOption[] }>(
    "/api/catalog/cities"
  )

  return unwrapApiResponse<CityOption[]>(response.data) ?? []
}

export async function getCurrencies() {
  const response = await apiClient.get<
    CurrencyOption[] | { data: CurrencyOption[] }
  >("/api/catalog/currencies")

  return unwrapApiResponse<CurrencyOption[]>(response.data) ?? []
}

export async function getModelsByBrand(brandId: number) {
  const response = await apiClient.get<
    CarModelOption[] | { data: CarModelOption[] }
  >(`/api/catalog/brands/${brandId}/models`)

  return unwrapApiResponse<CarModelOption[]>(response.data) ?? []
}

export async function getGenerationsByModel(modelId: number) {
  const response = await apiClient.get<
    CarGenerationOption[] | { data: CarGenerationOption[] }
  >(`/api/catalog/models/${modelId}/generations`)

  return unwrapApiResponse<CarGenerationOption[]>(response.data) ?? []
}

export async function getBodyCodesByModel(modelId: number) {
  const response = await apiClient.get<
    BodyCodeOption[] | { data: BodyCodeOption[] }
  >(`/api/catalog/models/${modelId}/body-codes`)

  return unwrapApiResponse<BodyCodeOption[]>(response.data) ?? []
}

export async function getEngineCodesByModel(modelId: number) {
  const response = await apiClient.get<
    EngineCodeOption[] | { data: EngineCodeOption[] }
  >(`/api/catalog/models/${modelId}/engine-codes`)

  return unwrapApiResponse<EngineCodeOption[]>(response.data) ?? []
}

export async function getSubCategoriesByCategory(categoryId: number) {
  const response = await apiClient.get<
    PartSubCategoryOption[] | { data: PartSubCategoryOption[] }
  >(`/api/catalog/part-categories/${categoryId}/sub-categories`)

  return unwrapApiResponse<PartSubCategoryOption[]>(response.data) ?? []
}
