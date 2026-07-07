import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  AdminBodyCode,
  AdminBrand,
  AdminCarGeneration,
  AdminCarModel,
  AdminCity,
  AdminEngineCode,
  AdminPartCategory,
  AdminPartSubCategory,
  SaveCatalogItemRequest,
} from "./types"

function unwrap<T>(data: unknown, fallback: T): T {
  const value = unwrapApiResponse<T>(data as never)
  return (value ?? fallback) as T
}

// Part categories
export async function getPartCategories() {
  const response = await apiClient.get("/api/admin/catalog/part-categories")
  return unwrap<AdminPartCategory[]>(response.data, [])
}
export async function createPartCategory(payload: SaveCatalogItemRequest) {
  const response = await apiClient.post("/api/admin/catalog/part-categories", payload)
  return unwrapApiResponse<AdminPartCategory>(response.data as never)
}
export async function updatePartCategory(id: number, payload: SaveCatalogItemRequest) {
  const response = await apiClient.put(`/api/admin/catalog/part-categories/${id}`, payload)
  return unwrapApiResponse<AdminPartCategory>(response.data as never)
}
export async function setPartCategoryStatus(id: number, isActive: boolean) {
  const response = await apiClient.patch(`/api/admin/catalog/part-categories/${id}/status`, { isActive })
  return unwrapApiResponse<AdminPartCategory>(response.data as never)
}

// Part subcategories
export async function getPartSubCategories(partCategoryId?: number | null) {
  const response = await apiClient.get("/api/admin/catalog/part-subcategories", {
    params: partCategoryId ? { partCategoryId } : {},
  })
  return unwrap<AdminPartSubCategory[]>(response.data, [])
}
export async function createPartSubCategory(payload: SaveCatalogItemRequest) {
  const response = await apiClient.post("/api/admin/catalog/part-subcategories", payload)
  return unwrapApiResponse<AdminPartSubCategory>(response.data as never)
}
export async function updatePartSubCategory(id: number, payload: SaveCatalogItemRequest) {
  const response = await apiClient.put(`/api/admin/catalog/part-subcategories/${id}`, payload)
  return unwrapApiResponse<AdminPartSubCategory>(response.data as never)
}
export async function setPartSubCategoryStatus(id: number, isActive: boolean) {
  const response = await apiClient.patch(`/api/admin/catalog/part-subcategories/${id}/status`, { isActive })
  return unwrapApiResponse<AdminPartSubCategory>(response.data as never)
}

// Brands
export async function getBrands() {
  const response = await apiClient.get("/api/admin/catalog/brands")
  return unwrap<AdminBrand[]>(response.data, [])
}
export async function createBrand(payload: SaveCatalogItemRequest) {
  const response = await apiClient.post("/api/admin/catalog/brands", payload)
  return unwrapApiResponse<AdminBrand>(response.data as never)
}
export async function updateBrand(id: number, payload: SaveCatalogItemRequest) {
  const response = await apiClient.put(`/api/admin/catalog/brands/${id}`, payload)
  return unwrapApiResponse<AdminBrand>(response.data as never)
}
export async function setBrandStatus(id: number, isActive: boolean) {
  const response = await apiClient.patch(`/api/admin/catalog/brands/${id}/status`, { isActive })
  return unwrapApiResponse<AdminBrand>(response.data as never)
}

// Cities
export async function getCities() {
  const response = await apiClient.get("/api/admin/catalog/cities")
  return unwrap<AdminCity[]>(response.data, [])
}
export async function createCity(payload: SaveCatalogItemRequest) {
  const response = await apiClient.post("/api/admin/catalog/cities", payload)
  return unwrapApiResponse<AdminCity>(response.data as never)
}
export async function updateCity(id: number, payload: SaveCatalogItemRequest) {
  const response = await apiClient.put(`/api/admin/catalog/cities/${id}`, payload)
  return unwrapApiResponse<AdminCity>(response.data as never)
}
export async function setCityStatus(id: number, isActive: boolean) {
  const response = await apiClient.patch(`/api/admin/catalog/cities/${id}/status`, { isActive })
  return unwrapApiResponse<AdminCity>(response.data as never)
}

// Car Models
export async function getCarModels(brandId?: number | null) {
  const response = await apiClient.get("/api/admin/catalog/car-models", {
    params: brandId ? { brandId } : {},
  })
  return unwrap<AdminCarModel[]>(response.data, [])
}
export async function createCarModel(payload: SaveCatalogItemRequest) {
  const response = await apiClient.post("/api/admin/catalog/car-models", payload)
  return unwrapApiResponse<AdminCarModel>(response.data as never)
}
export async function updateCarModel(id: number, payload: SaveCatalogItemRequest) {
  const response = await apiClient.put(`/api/admin/catalog/car-models/${id}`, payload)
  return unwrapApiResponse<AdminCarModel>(response.data as never)
}
export async function setCarModelStatus(id: number, isActive: boolean) {
  const response = await apiClient.patch(`/api/admin/catalog/car-models/${id}/status`, { isActive })
  return unwrapApiResponse<AdminCarModel>(response.data as never)
}

// Car Generations
export async function getCarGenerations(carModelId?: number | null) {
  const response = await apiClient.get("/api/admin/catalog/car-generations", {
    params: carModelId ? { carModelId } : {},
  })
  return unwrap<AdminCarGeneration[]>(response.data, [])
}
export async function createCarGeneration(payload: SaveCatalogItemRequest) {
  const response = await apiClient.post("/api/admin/catalog/car-generations", payload)
  return unwrapApiResponse<AdminCarGeneration>(response.data as never)
}
export async function updateCarGeneration(id: number, payload: SaveCatalogItemRequest) {
  const response = await apiClient.put(`/api/admin/catalog/car-generations/${id}`, payload)
  return unwrapApiResponse<AdminCarGeneration>(response.data as never)
}
export async function setCarGenerationStatus(id: number, isActive: boolean) {
  const response = await apiClient.patch(`/api/admin/catalog/car-generations/${id}/status`, { isActive })
  return unwrapApiResponse<AdminCarGeneration>(response.data as never)
}

// Engine Codes
export async function getEngineCodes(carModelId?: number | null, carGenerationId?: number | null) {
  const params: Record<string, number> = {}
  if (carModelId) params.carModelId = carModelId
  if (carGenerationId) params.carGenerationId = carGenerationId
  const response = await apiClient.get("/api/admin/catalog/engine-codes", { params })
  return unwrap<AdminEngineCode[]>(response.data, [])
}
export async function createEngineCode(payload: SaveCatalogItemRequest) {
  const response = await apiClient.post("/api/admin/catalog/engine-codes", payload)
  return unwrapApiResponse<AdminEngineCode>(response.data as never)
}
export async function updateEngineCode(id: number, payload: SaveCatalogItemRequest) {
  const response = await apiClient.put(`/api/admin/catalog/engine-codes/${id}`, payload)
  return unwrapApiResponse<AdminEngineCode>(response.data as never)
}
export async function setEngineCodeStatus(id: number, isActive: boolean) {
  const response = await apiClient.patch(`/api/admin/catalog/engine-codes/${id}/status`, { isActive })
  return unwrapApiResponse<AdminEngineCode>(response.data as never)
}

// Body Codes
export async function getBodyCodes(carModelId?: number | null, carGenerationId?: number | null) {
  const params: Record<string, number> = {}
  if (carModelId) params.carModelId = carModelId
  if (carGenerationId) params.carGenerationId = carGenerationId
  const response = await apiClient.get("/api/admin/catalog/body-codes", { params })
  return unwrap<AdminBodyCode[]>(response.data, [])
}
export async function createBodyCode(payload: SaveCatalogItemRequest) {
  const response = await apiClient.post("/api/admin/catalog/body-codes", payload)
  return unwrapApiResponse<AdminBodyCode>(response.data as never)
}
export async function updateBodyCode(id: number, payload: SaveCatalogItemRequest) {
  const response = await apiClient.put(`/api/admin/catalog/body-codes/${id}`, payload)
  return unwrapApiResponse<AdminBodyCode>(response.data as never)
}
export async function setBodyCodeStatus(id: number, isActive: boolean) {
  const response = await apiClient.patch(`/api/admin/catalog/body-codes/${id}/status`, { isActive })
  return unwrapApiResponse<AdminBodyCode>(response.data as never)
}
