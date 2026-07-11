import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  CreateListingPromotionPayload,
  ListingPromotion,
  PromotionPackage,
  RejectListingPromotionPayload,
} from "./types"

export async function getPromotionPackages() {
  const response = await apiClient.get<
    PromotionPackage[] | { data: PromotionPackage[] }
  >("/api/promotions/packages/active")

  return unwrapApiResponse<PromotionPackage[]>(response.data) ?? []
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
