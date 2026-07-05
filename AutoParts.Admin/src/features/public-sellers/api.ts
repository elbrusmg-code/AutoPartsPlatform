import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  PublicIndividualSellerDetail,
  PublicSellerCard,
  PublicSellerDetail,
} from "./types"

export async function getLatestSellers(take = 12) {
  const response = await apiClient.get<
    PublicSellerCard[] | { data: PublicSellerCard[] }
  >("/api/sellers/latest", {
    params: { take },
  })

  return unwrapApiResponse<PublicSellerCard[]>(response.data) ?? []
}

export async function getSellerDetailBySlug(slug: string) {
  const response = await apiClient.get<
    PublicSellerDetail | { data: PublicSellerDetail }
  >(`/api/sellers/by-slug/${encodeURIComponent(slug)}`)

  return unwrapApiResponse<PublicSellerDetail>(response.data)
}

export async function getSellerDetailById(id: number) {
  const response = await apiClient.get<
    PublicSellerDetail | { data: PublicSellerDetail }
  >(`/api/sellers/${id}`)

  return unwrapApiResponse<PublicSellerDetail>(response.data)
}

export async function getIndividualSellerDetail(slug: string) {
  const response = await apiClient.get<
    PublicIndividualSellerDetail | { data: PublicIndividualSellerDetail }
  >(`/api/sellers/individual/${encodeURIComponent(slug)}`)

  return unwrapApiResponse<PublicIndividualSellerDetail>(response.data)
}
