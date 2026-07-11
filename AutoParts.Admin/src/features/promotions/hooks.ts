"use client"

import { useMutation, useQuery } from "@tanstack/react-query"

import {
  approveAdminPromotion,
  cancelAdminPromotion,
  createListingPromotion,
  getAdminPromotions,
  getPromotionPackages,
  rejectAdminPromotion,
} from "./api"
import type {
  CreateListingPromotionPayload,
  RejectListingPromotionPayload,
} from "./types"

export const promotionKeys = {
  packages: ["promotions", "packages"] as const,
  admin: ["admin", "promotions"] as const,
}

export function usePromotionPackages() {
  return useQuery({
    queryKey: promotionKeys.packages,
    queryFn: getPromotionPackages,
    staleTime: 60_000,
  })
}

export function useCreateListingPromotion() {
  return useMutation({
    mutationFn: ({
      listingId,
      payload,
    }: {
      listingId: number
      payload: CreateListingPromotionPayload
    }) => createListingPromotion(listingId, payload),
  })
}

export function useAdminPromotions() {
  return useQuery({
    queryKey: promotionKeys.admin,
    queryFn: getAdminPromotions,
    staleTime: 30_000,
  })
}

export function useApproveAdminPromotion() {
  return useMutation({
    mutationFn: (id: number) => approveAdminPromotion(id),
  })
}

export function useRejectAdminPromotion() {
  return useMutation({
    mutationFn: ({
      id,
      payload,
    }: {
      id: number
      payload: RejectListingPromotionPayload
    }) => rejectAdminPromotion(id, payload),
  })
}

export function useCancelAdminPromotion() {
  return useMutation({
    mutationFn: (id: number) => cancelAdminPromotion(id),
  })
}
