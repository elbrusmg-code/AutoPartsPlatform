"use client"

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import {
  acceptPartRequestOffer,
  createPartRequest,
  getMyPartRequestDetail,
  getMyPartRequests,
  getPartRequestDetail,
  rejectPartRequestOffer,
  uploadPartRequestImages,
} from "./api"
import type { CreatePartRequestPayload } from "./types"

export const customerPartRequestKeys = {
  all: ["customer-part-requests"] as const,
  my: (take = 50) => ["customer-part-requests", "my", take] as const,
  detail: (id: number) => ["customer-part-requests", "detail", id] as const,
  ownedDetail: (id: number) =>
    ["customer-part-requests", "owned-detail", id] as const,
}

export function useMyPartRequests(take = 50, enabled = true) {
  return useQuery({
    queryKey: customerPartRequestKeys.my(take),
    queryFn: () => getMyPartRequests(take),
    enabled,
    staleTime: 30_000,
  })
}

export function usePartRequestDetail(id: number, enabled = true) {
  return useQuery({
    queryKey: customerPartRequestKeys.detail(id),
    queryFn: () => getPartRequestDetail(id),
    enabled: enabled && Number.isFinite(id) && id > 0,
    retry: false,
  })
}

export function useMyPartRequestDetail(id: number, enabled = true) {
  return useQuery({
    queryKey: customerPartRequestKeys.ownedDetail(id),
    queryFn: () => getMyPartRequestDetail(id),
    enabled: enabled && Number.isFinite(id) && id > 0,
    retry: false,
  })
}

export function useCreatePartRequest() {
  return useMutation({
    mutationFn: (payload: CreatePartRequestPayload) => createPartRequest(payload),
  })
}

export function useAcceptPartRequestOffer(requestId?: number) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (offerId: number) =>
      acceptPartRequestOffer(requestId as number, offerId),
    onSuccess: (data) => {
      void queryClient.invalidateQueries({ queryKey: customerPartRequestKeys.all })
      if (typeof requestId === "number" && requestId > 0) {
        queryClient.setQueryData(customerPartRequestKeys.ownedDetail(requestId), data)
        void queryClient.invalidateQueries({
          queryKey: customerPartRequestKeys.ownedDetail(requestId),
        })
        void queryClient.invalidateQueries({
          queryKey: customerPartRequestKeys.detail(requestId),
        })
      }
    },
  })
}

export function useRejectPartRequestOffer(requestId?: number) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (offerId: number) =>
      rejectPartRequestOffer(requestId as number, offerId),
    onSuccess: (data) => {
      void queryClient.invalidateQueries({ queryKey: customerPartRequestKeys.all })
      if (typeof requestId === "number" && requestId > 0) {
        queryClient.setQueryData(customerPartRequestKeys.ownedDetail(requestId), data)
        void queryClient.invalidateQueries({
          queryKey: customerPartRequestKeys.ownedDetail(requestId),
        })
        void queryClient.invalidateQueries({
          queryKey: customerPartRequestKeys.detail(requestId),
        })
      }
    },
  })
}

export function useUploadPartRequestImages() {
  return useMutation({
    mutationFn: (files: File[]) => uploadPartRequestImages(files),
  })
}
