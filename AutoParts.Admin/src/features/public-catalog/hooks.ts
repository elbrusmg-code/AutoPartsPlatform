import { useQuery } from "@tanstack/react-query"

import { getBrands, getCities, getModelsByBrand, getPartCategories } from "./api"

export function useBrands() {
  return useQuery({
    queryKey: ["public-catalog", "brands"],
    queryFn: getBrands,
  })
}

export function usePartCategories() {
  return useQuery({
    queryKey: ["public-catalog", "part-categories"],
    queryFn: getPartCategories,
  })
}

export function useCities() {
  return useQuery({
    queryKey: ["public-catalog", "cities"],
    queryFn: getCities,
  })
}

export function useModelsByBrand(brandId?: number) {
  return useQuery({
    queryKey: ["public-catalog", "models", brandId],
    queryFn: () => getModelsByBrand(brandId as number),
    enabled: typeof brandId === "number" && !Number.isNaN(brandId),
  })
}
