import { useInfiniteQuery, useQuery } from "@tanstack/react-query"

import {
  getFeaturedListings,
  getLatestListings,
  getListingDetailById,
  getListingDetailBySlug,
  getRelatedListings,
  getSameSellerListings,
  getVipListings,
  searchListings,
  getPromotedListingBlocks,
} from "./api"
import type { ListingSearchResponse, PublicListingSearchParams } from "./types"

export function useLatestListings(take = 8) {
  return useQuery({
    queryKey: ["public-listings", "latest", take],
    queryFn: () => getLatestListings(take),
    staleTime: 2 * 60_000,
    gcTime: 10 * 60_000,
  })
}
export function usePromotedListingBlocks(take=8){return useQuery({queryKey:["public-listings","promoted-blocks",take],queryFn:()=>getPromotedListingBlocks(take),staleTime:10*60_000,gcTime:30*60_000})}

export function useFeaturedListings(take = 4) {
  return useQuery({
    queryKey: ["public-listings", "featured", take],
    queryFn: () => getFeaturedListings(take),
    staleTime: 2 * 60_000,
    gcTime: 10 * 60_000,
  })
}

export function useVipListings(take = 4) {
  return useQuery({
    queryKey: ["public-listings", "vip", take],
    queryFn: () => getVipListings(take),
    staleTime: 2 * 60_000,
    gcTime: 10 * 60_000,
  })
}

export function useSearchListings(params: PublicListingSearchParams) {
  return useQuery({
    queryKey: ["public-listings", "search", params],
    queryFn: () => searchListings(params),
    staleTime: 60_000,
    gcTime: 5 * 60_000,
  })
}

/**
 * Chunked "load more" search. Filters live in the query key (minus page), so
 * changing any filter resets pagination back to page 1 automatically. Each
 * page reuses the existing /api/listings/search page/pageSize contract.
 */
export function useInfiniteSearchListings(
  params: Omit<PublicListingSearchParams, "page">,
  pageSize = 4,
  initialPageSize = pageSize
) {
  return useInfiniteQuery({
    queryKey: ["public-listings", "search-infinite", params, pageSize, initialPageSize],
    queryFn: ({ pageParam }) =>
      searchListings({ ...params, page: pageParam.page, pageSize: pageParam.pageSize }),
    initialPageParam: { page: 1, pageSize: initialPageSize },
    getNextPageParam: (lastPage: ListingSearchResponse, pages) => {
      const loaded = pages.reduce((count, page) => count + (page.items?.length ?? 0), 0)
      const total = lastPage.totalCount
      const hasNext = typeof total === "number"
        ? loaded < total
        : Boolean(lastPage.hasNextPage)

      return hasNext
        ? { page: Math.floor(loaded / pageSize) + 1, pageSize }
        : undefined
    },
    staleTime: 60_000,
    gcTime: 5 * 60_000,
  })
}

export function useListingDetailBySlug(slug: string) {
  return useQuery({
    queryKey: ["public-listings", "detail", "slug", slug],
    queryFn: () => getListingDetailBySlug(slug),
    enabled: Boolean(slug),
    staleTime: 60_000,
    gcTime: 5 * 60_000,
  })
}

export function useListingDetailById(id?: number) {
  return useQuery({
    queryKey: ["public-listings", "detail", "id", id],
    queryFn: () => getListingDetailById(id as number),
    enabled: typeof id === "number" && !Number.isNaN(id),
    staleTime: 60_000,
    gcTime: 5 * 60_000,
  })
}

export function useRelatedListings(id?: number, take = 6) {
  return useQuery({
    queryKey: ["public-listings", "related", id, take],
    queryFn: () => getRelatedListings(id as number, take),
    enabled: typeof id === "number" && !Number.isNaN(id),
    staleTime: 60_000,
    gcTime: 5 * 60_000,
  })
}

export function useSameSellerListings(id?: number, take = 6) {
  return useQuery({
    queryKey: ["public-listings", "same-seller", id, take],
    queryFn: () => getSameSellerListings(id as number, take),
    enabled: typeof id === "number" && !Number.isNaN(id),
    staleTime: 60_000,
    gcTime: 5 * 60_000,
  })
}
