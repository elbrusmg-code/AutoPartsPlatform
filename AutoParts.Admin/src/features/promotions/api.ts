import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  CreateListingPromotionPayload,
  ListingPromotion,
  PromotionPackage,
  RejectListingPromotionPayload,
  UpsertPromotionPackagePayload,
  PromotionCredits, ManualBumpResult, AdminGrantCreditsPayload, PromotionCreditGrantResult,
  AutoBumpSubscription, AutoBumpWorkerRun, ActivateAutoBumpPayload,
} from "./types"

export async function getPromotionPackages() {
  const response = await apiClient.get<
    PromotionPackage[] | { data: PromotionPackage[] }
  >("/api/promotions/packages/active")

  return unwrapApiResponse<PromotionPackage[]>(response.data) ?? []
}

export async function getMyAutoBumps() { const r=await apiClient.get<AutoBumpSubscription[]|{data:AutoBumpSubscription[]}>("/api/promotions/auto-bump/my-listings"); return unwrapApiResponse<AutoBumpSubscription[]>(r.data)??[] }
export async function getAdminAutoBumps() { const r=await apiClient.get<AutoBumpSubscription[]|{data:AutoBumpSubscription[]}>("/api/admin/promotions/auto-bump/subscriptions"); return unwrapApiResponse<AutoBumpSubscription[]>(r.data)??[] }
export async function getAutoBumpRuns() { const r=await apiClient.get<AutoBumpWorkerRun[]|{data:AutoBumpWorkerRun[]}>("/api/admin/promotions/auto-bump/worker-runs"); return unwrapApiResponse<AutoBumpWorkerRun[]>(r.data)??[] }
export async function activateAutoBump(payload:ActivateAutoBumpPayload) { const r=await apiClient.post<AutoBumpSubscription|{data:AutoBumpSubscription}>("/api/admin/promotions/auto-bump/activate",payload); return unwrapApiResponse<AutoBumpSubscription>(r.data) }
export async function changeAutoBump(id:number,action:"cancel"|"suspend"|"resume",reason:string) { const r=await apiClient.patch<AutoBumpSubscription|{data:AutoBumpSubscription}>(`/api/admin/promotions/auto-bump/${id}/${action}`,{reason}); return unwrapApiResponse<AutoBumpSubscription>(r.data) }

export async function getMyPromotionCredits() {
  const response = await apiClient.get<PromotionCredits | { data: PromotionCredits }>("/api/promotions/credits/me")
  return unwrapApiResponse<PromotionCredits>(response.data)
}

export async function manualBumpListing(listingId: number, idempotencyKey: string) {
  const response = await apiClient.post<ManualBumpResult | { data: ManualBumpResult }>(`/api/my/listings/${listingId}/manual-bump`, null, { headers: { "Idempotency-Key": idempotencyKey } })
  return unwrapApiResponse<ManualBumpResult>(response.data)
}

export async function grantPromotionCredits(payload: AdminGrantCreditsPayload) {
  const response = await apiClient.post<PromotionCreditGrantResult | { data: PromotionCreditGrantResult }>("/api/admin/promotions/credits/grant", payload)
  return unwrapApiResponse<PromotionCreditGrantResult>(response.data)
}

export async function getAdminPromotionPackages() {
  const response = await apiClient.get<PromotionPackage[] | { data: PromotionPackage[] }>("/api/admin/promotions/packages")
  return unwrapApiResponse<PromotionPackage[]>(response.data) ?? []
}

export async function createPromotionPackage(payload: UpsertPromotionPackagePayload) {
  const response = await apiClient.post<PromotionPackage | { data: PromotionPackage }>("/api/admin/promotions/packages", payload)
  return unwrapApiResponse<PromotionPackage>(response.data)
}

export async function updatePromotionPackage(id: number, payload: UpsertPromotionPackagePayload) {
  const response = await apiClient.put<PromotionPackage | { data: PromotionPackage }>(`/api/admin/promotions/packages/${id}`, payload)
  return unwrapApiResponse<PromotionPackage>(response.data)
}

export async function changePromotionPackageStatus(id: number, isActive: boolean) {
  const response = await apiClient.patch<PromotionPackage | { data: PromotionPackage }>(`/api/admin/promotions/packages/${id}/status`, { isActive })
  return unwrapApiResponse<PromotionPackage>(response.data)
}

export async function createListingPromotion(
  listingId: number,
  payload: CreateListingPromotionPayload
) {
  const response = await apiClient.post<
    ListingPromotion | { data: ListingPromotion }
  >(`/api/my/listings/${listingId}/promotions`, {
    promotionPackageId: payload.packageId,
    note: payload.note,
    paymentMethod: payload.paymentMethod ?? "Manual",
  })

  return unwrapApiResponse<ListingPromotion>(response.data)
}

export async function getAdminPromotions() {
  const response = await apiClient.get<
    ListingPromotion[] | { data: ListingPromotion[] }
  >("/api/admin/promotions", {
    params: { take: 100 },
  })

  return unwrapApiResponse<ListingPromotion[]>(response.data) ?? []
}

export async function approveAdminPromotion(id: number) {
  const response = await apiClient.post<
    ListingPromotion | { data: ListingPromotion }
  >(`/api/admin/promotions/${id}/approve`)

  return unwrapApiResponse<ListingPromotion>(response.data)
}

export async function rejectAdminPromotion(
  id: number,
  payload: RejectListingPromotionPayload
) {
  const response = await apiClient.post<
    ListingPromotion | { data: ListingPromotion }
  >(`/api/admin/promotions/${id}/reject`, payload)

  return unwrapApiResponse<ListingPromotion>(response.data)
}

export async function cancelAdminPromotion(id: number) {
  const response = await apiClient.post<
    ListingPromotion | { data: ListingPromotion }
  >(`/api/admin/promotions/${id}/cancel`)

  return unwrapApiResponse<ListingPromotion>(response.data)
}
