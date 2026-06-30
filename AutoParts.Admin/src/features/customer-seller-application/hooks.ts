"use client"

import { useMutation, useQuery } from "@tanstack/react-query"

import {
  createSellerApplication,
  getMySellerProfile,
  getSellerProfileTypes,
  updateSellerApplication,
  uploadSellerImage,
} from "./api"
import type { SellerApplicationPayload } from "./types"

export const sellerApplicationKeys = {
  myProfile: ["customer-seller-application", "my-profile"] as const,
  profileTypes: ["customer-seller-application", "profile-types"] as const,
}

export function useMySellerProfile(enabled = true) {
  return useQuery({
    queryKey: sellerApplicationKeys.myProfile,
    queryFn: getMySellerProfile,
    enabled,
    retry: false,
    staleTime: 30_000,
  })
}

export function useSellerProfileTypes(enabled = true) {
  return useQuery({
    queryKey: sellerApplicationKeys.profileTypes,
    queryFn: getSellerProfileTypes,
    enabled,
    staleTime: 5 * 60_000,
  })
}

export function useCreateSellerApplication() {
  return useMutation({
    mutationFn: (payload: SellerApplicationPayload) =>
      createSellerApplication(payload),
  })
}

export function useUpdateSellerApplication() {
  return useMutation({
    mutationFn: ({
      id,
      payload,
    }: {
      id: number
      payload: SellerApplicationPayload
    }) => updateSellerApplication(id, payload),
  })
}

export function useUploadSellerImage() {
  return useMutation({
    mutationFn: ({
      scope,
      file,
    }: {
      scope: "seller-logos" | "seller-covers"
      file: File
    }) => uploadSellerImage(scope, file),
  })
}
