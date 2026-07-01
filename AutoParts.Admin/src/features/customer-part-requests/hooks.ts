"use client"

import { useMutation, useQuery } from "@tanstack/react-query"

import {
  createPartRequest,
  getMyPartRequests,
  getPartRequestDetail,
  uploadPartRequestImages,
} from "./api"
import type { CreatePartRequestPayload } from "./types"

export const customerPartRequestKeys = {
  all: ["customer-part-requests"] as const,
  my: (take = 50) => ["customer-part-requests", "my", take] as const,
  detail: (id: number) => ["customer-part-requests", "detail", id] as const,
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

export function useCreatePartRequest() {
  return useMutation({
    mutationFn: (payload: CreatePartRequestPayload) => createPartRequest(payload),
  })
}

export function useUploadPartRequestImages() {
  return useMutation({
    mutationFn: (files: File[]) => uploadPartRequestImages(files),
  })
}
