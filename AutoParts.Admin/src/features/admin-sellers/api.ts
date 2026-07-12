import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  AdminSellerModerationItem,
  AdminSellerModerationResult,
  AdminSellerDetail,
  ChangeSellerModerationStatusRequest,
  GetAdminSellersModerationParams,
} from "./types"

export async function getAdminSellerDetail(id: number) {
  const response = await apiClient.get<
    AdminSellerDetail | { data: AdminSellerDetail }
  >(`/api/admin/sellers/${id}`)

  return unwrapApiResponse<AdminSellerDetail>(response.data)
}

export async function getAdminSellersModeration(
  params?: GetAdminSellersModerationParams
) {
  const response = await apiClient.get<
    AdminSellerModerationItem[] | { data: AdminSellerModerationItem[] }
  >("/api/admin/sellers/moderation", {
    params: {
      status: params?.status && params.status !== "all" ? params.status : undefined,
      take: params?.take,
    },
  })

  const sellers = unwrapApiResponse<AdminSellerModerationItem[]>(
    response.data
  ) ?? []

  if (!params?.status || params.status === "all") {
    return sellers
  }

  const wantedStatus = normalizeStatus(params.status)

  return sellers.filter((seller) => {
    const sellerStatus = normalizeStatus(
      seller.moderationStatus ?? seller.status
    )

    return sellerStatus === wantedStatus
  })
}

export async function changeAdminSellerModerationStatus(
  sellerProfileId: number,
  payload: ChangeSellerModerationStatusRequest
) {
  const response = await apiClient.patch<
    AdminSellerModerationResult | { data: AdminSellerModerationResult }
  >(`/api/admin/sellers/moderation/${sellerProfileId}/status`, {
    newStatusCode: payload.status,
    reason: payload.reason,
    note: payload.note,
  })

  return unwrapApiResponse<AdminSellerModerationResult>(response.data)
}

function normalizeStatus(value?: string | null) {
  return (value ?? "").trim().replace(/[\s_-]/g, "").toLowerCase()
}
