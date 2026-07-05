import { useQuery } from "@tanstack/react-query"

import {
  getIndividualSellerDetail,
  getLatestSellers,
  getSellerDetailById,
  getSellerDetailBySlug,
} from "./api"

export function useLatestSellers(take = 4) {
  return useQuery({
    queryKey: ["public-sellers", "latest", take],
    queryFn: () => getLatestSellers(take),
    staleTime: 2 * 60_000,
    gcTime: 10 * 60_000,
  })
}

export function useSellerDetailBySlug(slug: string) {
  return useQuery({
    queryKey: ["public-sellers", "detail", "slug", slug],
    queryFn: () => getSellerDetailBySlug(slug),
    enabled: Boolean(slug),
    staleTime: 60_000,
    gcTime: 5 * 60_000,
  })
}

export function useSellerDetailById(id?: number) {
  return useQuery({
    queryKey: ["public-sellers", "detail", "id", id],
    queryFn: () => getSellerDetailById(id as number),
    enabled: typeof id === "number" && !Number.isNaN(id),
    staleTime: 60_000,
    gcTime: 5 * 60_000,
  })
}

export function useIndividualSellerDetail(slug: string) {
  return useQuery({
    queryKey: ["public-sellers", "individual", slug],
    queryFn: () => getIndividualSellerDetail(slug),
    enabled: Boolean(slug),
    staleTime: 60_000,
    gcTime: 5 * 60_000,
  })
}
