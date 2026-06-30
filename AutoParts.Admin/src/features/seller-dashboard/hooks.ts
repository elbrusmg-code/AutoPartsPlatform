"use client"

import { useMutation, useQuery } from "@tanstack/react-query"

import {
  createSellerListing,
  getMySellerListings,
  getSellerDashboardProfile,
  uploadListingImage,
  uploadListingImages,
} from "./api"
import type { CreateSellerListingPayload, SellerListingsParams } from "./types"

export const sellerDashboardKeys = {
  profile: ["seller-dashboard", "profile"] as const,
  listings: (params: SellerListingsParams = {}) =>
    ["seller-dashboard", "listings", params] as const,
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
