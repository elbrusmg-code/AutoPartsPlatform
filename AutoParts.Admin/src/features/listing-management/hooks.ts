"use client"

import { useMutation, useQuery } from "@tanstack/react-query"

import {
  createMyListing,
  getMyListingDetail,
  resubmitMyListing,
  updateMyListing,
  uploadListingImage,
  uploadListingImages,
} from "./api"
import type { ListingMutationPayload } from "./types"

export const listingManagementKeys = {
  all: ["listing-management"] as const,
  detail: (id: number) => ["listing-management", "detail", id] as const,
}

export function useMyListingDetail(id: number, enabled = true) {
  return useQuery({
    queryKey: listingManagementKeys.detail(id),
    queryFn: () => getMyListingDetail(id),
    enabled: enabled && Number.isFinite(id) && id > 0,
    retry: false,
    staleTime: 30_000,
  })
}

export function useCreateMyListing() {
  return useMutation({
    mutationFn: (payload: ListingMutationPayload) => createMyListing(payload),
  })
}

export function useUpdateMyListing() {
  return useMutation({
    mutationFn: ({
      id,
      payload,
    }: {
      id: number
      payload: ListingMutationPayload
    }) => updateMyListing(id, payload),
  })
}

export function useResubmitMyListing() {
  return useMutation({
    mutationFn: (id: number) => resubmitMyListing(id),
  })
}

export function useUploadListingImage() {
  return useMutation({
    mutationFn: (file: File) => uploadListingImage(file),
  })
}

export function useUploadListingImages() {
  return useMutation({
    mutationFn: (files: File[]) => uploadListingImages(files),
  })
}
