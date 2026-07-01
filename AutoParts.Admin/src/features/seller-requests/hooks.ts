"use client"

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import {
  createSellerOffer,
  getOpenPartRequests,
  getRequestOffers,
  getSellerPartRequestDetail,
  uploadSellerOfferImages,
} from "./api"
import type { CreateSellerOfferPayload } from "./types"

export const sellerRequestKeys = {
  openRoot: ["seller-requests", "open"] as const,
  open: (params: { take?: number } = {}) => ["seller-requests", "open", params] as const,
  detail: (id?: number) => ["seller-requests", "detail", id] as const,
  offers: (id?: number) => ["seller-requests", "offers", id] as const,
}

export function useOpenPartRequests(params: { take?: number } = {}, enabled = true) {
  return useQuery({
    queryKey: sellerRequestKeys.open(params),
    queryFn: () => getOpenPartRequests(params),
    enabled,
    staleTime: 30_000,
  })
}

export function useSellerPartRequestDetail(id?: number) {
  return useQuery({
    queryKey: sellerRequestKeys.detail(id),
    queryFn: () => getSellerPartRequestDetail(id as number),
    enabled: typeof id === "number" && id > 0,
    staleTime: 30_000,
  })
}

export function useRequestOffers(partRequestId?: number, enabled = true) {
  return useQuery({
    queryKey: sellerRequestKeys.offers(partRequestId),
    queryFn: () => getRequestOffers(partRequestId as number),
    enabled: enabled && typeof partRequestId === "number" && partRequestId > 0,
    staleTime: 30_000,
  })
}

export function useCreateSellerOffer(partRequestId?: number) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (payload: CreateSellerOfferPayload) =>
      createSellerOffer(partRequestId as number, payload),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: sellerRequestKeys.openRoot })
      void queryClient.invalidateQueries({ queryKey: sellerRequestKeys.detail(partRequestId) })
      void queryClient.invalidateQueries({ queryKey: sellerRequestKeys.offers(partRequestId) })
    },
  })
}

export function useUploadSellerOfferImages() {
  return useMutation({
    mutationFn: (files: File[]) => uploadSellerOfferImages(files),
  })
}
