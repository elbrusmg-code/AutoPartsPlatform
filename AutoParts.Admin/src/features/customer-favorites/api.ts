import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type { FavoriteListing, FavoriteStatus } from "./types"

export async function getMyFavorites(take = 50) {
  const response = await apiClient.get<
    FavoriteListing[] | { data: FavoriteListing[] }
  >("/api/listings/favorites/my", {
    params: { take },
  })

  return unwrapApiResponse<FavoriteListing[]>(response.data) ?? []
}

export async function addFavorite(listingId: number) {
  const response = await apiClient.post<
    FavoriteStatus | { data: FavoriteStatus }
  >(`/api/listings/${listingId}/favorite`)

  return unwrapApiResponse<FavoriteStatus>(response.data)
}

export async function removeFavorite(listingId: number) {
  const response = await apiClient.delete<boolean | { data: boolean }>(
    `/api/listings/${listingId}/favorite`
  )

  return unwrapApiResponse<boolean>(response.data)
}

export async function getFavoriteStatus(listingId: number) {
  const response = await apiClient.get<FavoriteStatus | { data: FavoriteStatus }>(
    `/api/listings/${listingId}/favorite`
  )

  return unwrapApiResponse<FavoriteStatus>(response.data)
}
