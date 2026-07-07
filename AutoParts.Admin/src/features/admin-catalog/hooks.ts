import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import * as api from "./api"
import type { SaveCatalogItemRequest } from "./types"

export const adminCatalogKeys = {
  all: ["admin-catalog"] as const,
  partCategories: () => [...adminCatalogKeys.all, "part-categories"] as const,
  partSubCategories: (parentId?: number | null) =>
    [...adminCatalogKeys.all, "part-subcategories", parentId ?? null] as const,
  brands: () => [...adminCatalogKeys.all, "brands"] as const,
  cities: () => [...adminCatalogKeys.all, "cities"] as const,
}

export function usePartCategories() {
  return useQuery({ queryKey: adminCatalogKeys.partCategories(), queryFn: api.getPartCategories })
}
export function usePartSubCategories(partCategoryId?: number | null) {
  return useQuery({
    queryKey: adminCatalogKeys.partSubCategories(partCategoryId),
    queryFn: () => api.getPartSubCategories(partCategoryId),
  })
}
export function useBrands() {
  return useQuery({ queryKey: adminCatalogKeys.brands(), queryFn: api.getBrands })
}
export function useCities() {
  return useQuery({ queryKey: adminCatalogKeys.cities(), queryFn: api.getCities })
}

function useInvalidate() {
  const qc = useQueryClient()
  return () => qc.invalidateQueries({ queryKey: adminCatalogKeys.all })
}

export function useSavePartCategory() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: async (input: { id?: number; payload: SaveCatalogItemRequest }) =>
      input.id ? api.updatePartCategory(input.id, input.payload) : api.createPartCategory(input.payload),
    onSuccess: () => invalidate(),
  })
}
export function useSetPartCategoryStatus() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: (input: { id: number; isActive: boolean }) => api.setPartCategoryStatus(input.id, input.isActive),
    onSuccess: () => invalidate(),
  })
}

export function useSavePartSubCategory() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: async (input: { id?: number; payload: SaveCatalogItemRequest }) =>
      input.id ? api.updatePartSubCategory(input.id, input.payload) : api.createPartSubCategory(input.payload),
    onSuccess: () => invalidate(),
  })
}
export function useSetPartSubCategoryStatus() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: (input: { id: number; isActive: boolean }) => api.setPartSubCategoryStatus(input.id, input.isActive),
    onSuccess: () => invalidate(),
  })
}

export function useSaveBrand() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: async (input: { id?: number; payload: SaveCatalogItemRequest }) =>
      input.id ? api.updateBrand(input.id, input.payload) : api.createBrand(input.payload),
    onSuccess: () => invalidate(),
  })
}
export function useSetBrandStatus() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: (input: { id: number; isActive: boolean }) => api.setBrandStatus(input.id, input.isActive),
    onSuccess: () => invalidate(),
  })
}

export function useSaveCity() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: async (input: { id?: number; payload: SaveCatalogItemRequest }) =>
      input.id ? api.updateCity(input.id, input.payload) : api.createCity(input.payload),
    onSuccess: () => invalidate(),
  })
}
export function useSetCityStatus() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: (input: { id: number; isActive: boolean }) => api.setCityStatus(input.id, input.isActive),
    onSuccess: () => invalidate(),
  })
}

export function useCarModels(brandId?: number | null) {
  return useQuery({
    queryKey: [...adminCatalogKeys.all, "car-models", brandId ?? null] as const,
    queryFn: () => api.getCarModels(brandId),
  })
}
export function useCarGenerations(carModelId?: number | null) {
  return useQuery({
    queryKey: [...adminCatalogKeys.all, "car-generations", carModelId ?? null] as const,
    queryFn: () => api.getCarGenerations(carModelId),
  })
}
export function useEngineCodes(carModelId?: number | null, carGenerationId?: number | null) {
  return useQuery({
    queryKey: [...adminCatalogKeys.all, "engine-codes", carModelId ?? null, carGenerationId ?? null] as const,
    queryFn: () => api.getEngineCodes(carModelId, carGenerationId),
  })
}
export function useBodyCodes(carModelId?: number | null, carGenerationId?: number | null) {
  return useQuery({
    queryKey: [...adminCatalogKeys.all, "body-codes", carModelId ?? null, carGenerationId ?? null] as const,
    queryFn: () => api.getBodyCodes(carModelId, carGenerationId),
  })
}

export function useSaveCarModel() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: async (input: { id?: number; payload: SaveCatalogItemRequest }) =>
      input.id ? api.updateCarModel(input.id, input.payload) : api.createCarModel(input.payload),
    onSuccess: () => invalidate(),
  })
}
export function useSetCarModelStatus() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: (input: { id: number; isActive: boolean }) => api.setCarModelStatus(input.id, input.isActive),
    onSuccess: () => invalidate(),
  })
}
export function useSaveCarGeneration() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: async (input: { id?: number; payload: SaveCatalogItemRequest }) =>
      input.id ? api.updateCarGeneration(input.id, input.payload) : api.createCarGeneration(input.payload),
    onSuccess: () => invalidate(),
  })
}
export function useSetCarGenerationStatus() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: (input: { id: number; isActive: boolean }) => api.setCarGenerationStatus(input.id, input.isActive),
    onSuccess: () => invalidate(),
  })
}
export function useSaveEngineCode() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: async (input: { id?: number; payload: SaveCatalogItemRequest }) =>
      input.id ? api.updateEngineCode(input.id, input.payload) : api.createEngineCode(input.payload),
    onSuccess: () => invalidate(),
  })
}
export function useSetEngineCodeStatus() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: (input: { id: number; isActive: boolean }) => api.setEngineCodeStatus(input.id, input.isActive),
    onSuccess: () => invalidate(),
  })
}
export function useSaveBodyCode() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: async (input: { id?: number; payload: SaveCatalogItemRequest }) =>
      input.id ? api.updateBodyCode(input.id, input.payload) : api.createBodyCode(input.payload),
    onSuccess: () => invalidate(),
  })
}
export function useSetBodyCodeStatus() {
  const invalidate = useInvalidate()
  return useMutation({
    mutationFn: (input: { id: number; isActive: boolean }) => api.setBodyCodeStatus(input.id, input.isActive),
    onSuccess: () => invalidate(),
  })
}
