"use client"

import { useMutation, useQuery } from "@tanstack/react-query"

import {
  approveAdminPromotion,
  cancelAdminPromotion,
  createListingPromotion,
  getAdminPromotions,
  getPromotionPackages,
  rejectAdminPromotion,
  getAdminPromotionPackages,
  createPromotionPackage,
  updatePromotionPackage,
  changePromotionPackageStatus,
  getMyPromotionCredits, manualBumpListing, grantPromotionCredits,
  getMyAutoBumps, getAdminAutoBumps, getAutoBumpRuns, activateAutoBump, changeAutoBump,
} from "./api"
import type {
  CreateListingPromotionPayload,
  RejectListingPromotionPayload,
  UpsertPromotionPackagePayload,
  AdminGrantCreditsPayload,
  ActivateAutoBumpPayload,
} from "./types"

export const promotionKeys = {
  packages: ["promotions", "packages"] as const,
  admin: ["admin", "promotions"] as const,
  adminPackages: ["admin", "promotions", "packages"] as const,
  credits: ["promotions", "credits", "me"] as const,
  myAutoBumps: ["promotions", "auto-bump", "mine"] as const,
  adminAutoBumps: ["admin", "promotions", "auto-bump"] as const,
  autoBumpRuns: ["admin", "promotions", "auto-bump", "runs"] as const,
}
export function useMyAutoBumps(){return useQuery({queryKey:promotionKeys.myAutoBumps,queryFn:getMyAutoBumps})}
export function useAdminAutoBumps(){return useQuery({queryKey:promotionKeys.adminAutoBumps,queryFn:getAdminAutoBumps})}
export function useAutoBumpRuns(){return useQuery({queryKey:promotionKeys.autoBumpRuns,queryFn:getAutoBumpRuns})}
export function useActivateAutoBump(){return useMutation({mutationFn:(p:ActivateAutoBumpPayload)=>activateAutoBump(p)})}
export function useChangeAutoBump(){return useMutation({mutationFn:({id,action,reason}:{id:number;action:"cancel"|"suspend"|"resume";reason:string})=>changeAutoBump(id,action,reason)})}

export function useAdminPromotionPackages() { return useQuery({ queryKey: promotionKeys.adminPackages, queryFn: getAdminPromotionPackages }) }
export function useCreatePromotionPackage() { return useMutation({ mutationFn: (payload: UpsertPromotionPackagePayload) => createPromotionPackage(payload) }) }
export function useUpdatePromotionPackage() { return useMutation({ mutationFn: ({ id, payload }: { id: number; payload: UpsertPromotionPackagePayload }) => updatePromotionPackage(id, payload) }) }
export function useChangePromotionPackageStatus() { return useMutation({ mutationFn: ({ id, isActive }: { id: number; isActive: boolean }) => changePromotionPackageStatus(id, isActive) }) }
export function useMyPromotionCredits() { return useQuery({ queryKey: promotionKeys.credits, queryFn: getMyPromotionCredits }) }
export function useManualBumpListing() { return useMutation({ mutationFn: ({ listingId, idempotencyKey }: { listingId: number; idempotencyKey: string }) => manualBumpListing(listingId, idempotencyKey) }) }
export function useGrantPromotionCredits() { return useMutation({ mutationFn: (payload: AdminGrantCreditsPayload) => grantPromotionCredits(payload) }) }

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
