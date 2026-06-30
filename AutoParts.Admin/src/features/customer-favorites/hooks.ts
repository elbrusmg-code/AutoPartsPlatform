import { useMutation, useQuery } from "@tanstack/react-query"

import {
  addFavorite,
  getFavoriteStatus,
  getMyFavorites,
  removeFavorite,
} from "./api"

export function useMyFavorites(enabled = true, take = 50) {
  return useQuery({
    queryKey: ["customer-favorites", "my", take],
    queryFn: () => getMyFavorites(take),
    enabled,
  })
}

export function useFavoriteStatus(listingId?: number, enabled = true) {
  return useQuery({
    queryKey: ["customer-favorites", "status", listingId],
    queryFn: () => getFavoriteStatus(listingId as number),
    enabled: enabled && typeof listingId === "number" && listingId > 0,
  })
}

export function useAddFavorite() {
  return useMutation({
    mutationFn: addFavorite,
  })
}

export function useRemoveFavorite() {
  return useMutation({
    mutationFn: removeFavorite,
  })
}
