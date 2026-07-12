import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  AdminListingModerationItem,
  AdminListingModerationResult,
  AdminListingDetail,
  ChangeListingModerationStatusRequest,
  GetAdminListingsModerationParams,
} from "./types"

export async function getAdminListingDetail(id: number) {
  const response = await apiClient.get<
    AdminListingDetail | { data: AdminListingDetail }
  >(`/api/admin/listings/${id}`)

  return unwrapApiResponse<AdminListingDetail>(response.data)
}

export async function getAdminListingsModeration(
  params?: GetAdminListingsModerationParams
) {
  const response = await apiClient.get<
    AdminListingModerationItem[] | { data: AdminListingModerationItem[] }
  >("/api/admin/listings/moderation", {
    params: {
      take: params?.take,
    },
  })

  const listings = unwrapApiResponse<AdminListingModerationItem[]>(
    response.data
  ) ?? []

  if (!params?.status || params.status === "all") {
    return listings
  }

  const wantedStatus = normalizeStatus(params.status)

  return listings.filter((listing) => {
    const listingStatus = normalizeStatus(
      listing.moderationStatus ?? listing.status
    )

    return listingStatus === wantedStatus
  })
}

export async function changeAdminListingModerationStatus(
  listingId: number,
  payload: ChangeListingModerationStatusRequest
) {
  const response = await apiClient.patch<
    AdminListingModerationResult | { data: AdminListingModerationResult }
  >(`/api/admin/listings/moderation/${listingId}/status`, {
    newStatusCode: payload.status,
    reason: payload.reason,
    note: payload.note,
  })

  return unwrapApiResponse<AdminListingModerationResult>(response.data)
}

function normalizeStatus(value?: string | null) {
  return (value ?? "").trim().replace(/[\s_-]/g, "").toLowerCase()
}
