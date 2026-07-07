"use client"

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import {
  createSellerListing,
  getMySellerListings,
  getSellerDashboardProfile,
  getSellerWorkingHours,
  updateSellerStoreProfile,
  updateSellerWorkingHours,
  uploadListingImage,
  uploadListingImages,
  uploadSellerStoreImage,
} from "./api"
import type {
  CreateSellerListingPayload,
  SellerDashboardProfile,
  SellerListingsParams,
  UpdateSellerStoreProfilePayload,
  UpdateSellerWorkingHoursPayload,
} from "./types"

export const sellerDashboardKeys = {
  profile: ["seller-dashboard", "profile"] as const,
  listings: (params: SellerListingsParams = {}) =>
    ["seller-dashboard", "listings", params] as const,
  workingHours: (sellerProfileId: number) =>
    ["seller-dashboard", "working-hours", sellerProfileId] as const,
}

export function useSellerDashboardProfile(enabled = true) {
  return useQuery({
    queryKey: sellerDashboardKeys.profile,
    queryFn: getSellerDashboardProfile,
    enabled,
    retry: false,
    staleTime: 30_000,
  })
}

export function useMySellerListings(
  params: SellerListingsParams = {},
  enabled = true
) {
  return useQuery({
    queryKey: sellerDashboardKeys.listings(params),
    queryFn: () => getMySellerListings(params),
    enabled,
    staleTime: 30_000,
  })
}

export function useCreateSellerListing() {
  return useMutation({
    mutationFn: (payload: CreateSellerListingPayload) =>
      createSellerListing(payload),
  })
}

export function useUpdateSellerStoreProfile() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({
      id,
      payload,
    }: {
      id: number
      payload: UpdateSellerStoreProfilePayload
    }) => updateSellerStoreProfile(id, payload),
    // Immediately push the fresh profile into the cache so the form/UI show
    // the just-saved values before any refetch. Prevents the Stage 21A
    // "boş görünür" race where the Select showed blank until refetch.
    onSuccess: (fresh: SellerDashboardProfile) => {
      queryClient.setQueryData(sellerDashboardKeys.profile, fresh)
    },
  })
}

export function useSellerWorkingHours(sellerProfileId?: number) {
  return useQuery({
    queryKey: sellerDashboardKeys.workingHours(sellerProfileId ?? 0),
    queryFn: () => getSellerWorkingHours(sellerProfileId as number),
    enabled: typeof sellerProfileId === "number" && sellerProfileId > 0,
    staleTime: 30_000,
  })
}

export function useUpdateSellerWorkingHours(sellerProfileId?: number) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (payload: UpdateSellerWorkingHoursPayload) => {
      if (!sellerProfileId) {
        throw new Error("Seller profile is not available")
      }
      return updateSellerWorkingHours(sellerProfileId, payload)
    },
    onSuccess: (fresh) => {
      if (!sellerProfileId) {
        return
      }
      queryClient.setQueryData(
        sellerDashboardKeys.workingHours(sellerProfileId),
        fresh
      )
      // Public store detail may read workingHours from a separate cache; keep
      // it fresh without hard-invalidating the profile query.
      queryClient.invalidateQueries({ queryKey: ["public-sellers"] })
      queryClient.setQueryData<SellerDashboardProfile | null | undefined>(
        sellerDashboardKeys.profile,
        (current) =>
          current ? { ...current, workingHours: fresh } : current
      )
    },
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

export function useUploadSellerStoreImage() {
  return useMutation({
    mutationFn: ({
      scope,
      file,
    }: {
      scope: "seller-logos" | "seller-covers"
      file: File
    }) => uploadSellerStoreImage(scope, file),
  })
}
