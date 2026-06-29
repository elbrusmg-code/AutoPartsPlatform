import { useQuery } from "@tanstack/react-query"

import {
  getFeaturedListings,
  getLatestListings,
  getListingDetailById,
  getListingDetailBySlug,
  getVipListings,
  searchListings,
} from "./api"
import type { PublicListingSearchParams } from "./types"

export function useLatestListings(take = 8) {
  return useQuery({
    queryKey: ["public-listings", "latest", take],
    queryFn: () => getLatestListings(take),
  })
}

export function useFeaturedListings(take = 4) {
  return useQuery({
    queryKey: ["public-listings", "featured", take],
    queryFn: () => getFeaturedListings(take),
  })
}

export function useVipListings(take = 4) {
  return useQuery({
    queryKey: ["public-listings", "vip", take],
    queryFn: () => getVipListings(take),
  })
}

export function useSearchListings(params: PublicListingSearchParams) {
  return useQuery({
    queryKey: ["public-listings", "search", params],
    queryFn: () => searchListings(params),
  })
}

export function useListingDetailBySlug(slug: string) {
  return useQuery({
    queryKey: ["public-listings", "detail", "slug", slug],
    queryFn: () => getListingDetailBySlug(slug),
    enabled: Boolean(slug),
  })
}

export function useListingDetailById(id?: number) {
  return useQuery({
    queryKey: ["public-listings", "detail", "id", id],
    queryFn: () => getListingDetailById(id as number),
    enabled: typeof id === "number" && !Number.isNaN(id),
  })
}
