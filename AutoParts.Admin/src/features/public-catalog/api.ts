import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  BrandOption,
  CarModelOption,
  CityOption,
  PartCategoryOption,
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

export async function getModelsByBrand(brandId: number) {
  const response = await apiClient.get<
    CarModelOption[] | { data: CarModelOption[] }
  >(`/api/catalog/brands/${brandId}/models`)

  return unwrapApiResponse<CarModelOption[]>(response.data) ?? []
}
