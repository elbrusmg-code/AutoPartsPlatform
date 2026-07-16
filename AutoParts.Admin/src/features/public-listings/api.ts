import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  ListingSearchResponse,
  PublicListingDetail,
  PublicListingSearchParams,
  PublicListingCard,
  PromotedListingBlocks,
} from "./types"

export async function getLatestListings(take = 8) {
  const response = await apiClient.get<
    PublicListingCard[] | { data: PublicListingCard[] }
  >("/api/listings/latest", {
    params: { take },
  })

  return unwrapApiResponse<PublicListingCard[]>(response.data) ?? []
}

export async function getPromotedListingBlocks(take=8){const response=await apiClient.get<PromotedListingBlocks|{data:PromotedListingBlocks}>("/api/listings/promoted-blocks",{params:{take}});return unwrapApiResponse<PromotedListingBlocks>(response.data)}

export async function getFeaturedListings(take = 4) {
  const response = await apiClient.get<
    PublicListingCard[] | { data: PublicListingCard[] }
  >("/api/listings/featured", {
    params: { take },
  })

  return unwrapApiResponse<PublicListingCard[]>(response.data) ?? []
}

export async function getVipListings(take = 4) {
  const response = await apiClient.get<
    PublicListingCard[] | { data: PublicListingCard[] }
  >("/api/listings/vip", {
    params: { take },
  })

  return unwrapApiResponse<PublicListingCard[]>(response.data) ?? []
}

export async function searchListings(params: PublicListingSearchParams) {
  const response = await apiClient.get<
    ListingSearchResponse | PublicListingCard[] | { data: ListingSearchResponse | PublicListingCard[] }
  >("/api/listings/search", {
    params: toBackendSearchParams(params),
  })

  const data = unwrapApiResponse<ListingSearchResponse | PublicListingCard[]>(
    response.data
  )

  if (Array.isArray(data)) {
    return { items: data }
  }

  return data
}

export async function getListingDetailBySlug(slug: string) {
  const response = await apiClient.get<
    PublicListingDetail | { data: PublicListingDetail }
  >(`/api/listings/by-slug/${encodeURIComponent(slug)}`)

  return unwrapApiResponse<PublicListingDetail>(response.data)
}

export async function getListingDetailById(id: number) {
  const response = await apiClient.get<
    PublicListingDetail | { data: PublicListingDetail }
  >(`/api/listings/${id}`)

  return unwrapApiResponse<PublicListingDetail>(response.data)
}

export async function getRelatedListings(id: number, take = 6) {
  const response = await apiClient.get<
    PublicListingCard[] | { data: PublicListingCard[] }
  >(`/api/listings/${id}/related`, {
    params: { take },
  })

  return unwrapApiResponse<PublicListingCard[]>(response.data) ?? []
}

export async function getSameSellerListings(id: number, take = 6) {
  const response = await apiClient.get<
    PublicListingCard[] | { data: PublicListingCard[] }
  >(`/api/listings/${id}/same-seller`, {
    params: { take },
  })

  return unwrapApiResponse<PublicListingCard[]>(response.data) ?? []
}

function toBackendSearchParams(params: PublicListingSearchParams) {
  return {
    keyword: params.query || undefined,
    brandId: params.brandId,
    carModelId: params.modelId,
    carGenerationId: params.carGenerationId,
    bodyCodeId: params.bodyCodeId,
    engineCodeId: params.engineCodeId,
    partCategoryId: params.categoryId,
    partSubCategoryId: params.partSubCategoryId,
    cityId: params.cityId,
    sellerProfileId: params.sellerProfileId,
    minPrice: params.minPrice,
    maxPrice: params.maxPrice,
    oemNumber: params.oemNumber,
    partNumber: params.partNumber,
    alternativePartNumber: params.alternativePartNumber,
    partAliasKeyword: params.partAliasKeyword || undefined,
    compatibilityKeyword: params.compatibilityKeyword,
    sortBy: params.sortBy || "Newest",
    page: params.page ?? 1,
    pageSize: params.pageSize ?? 12,
  }
}
