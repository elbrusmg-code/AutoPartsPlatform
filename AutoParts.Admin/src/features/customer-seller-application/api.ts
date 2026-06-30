import axios from "axios"

import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  MySellerProfile,
  SellerApplicationPayload,
  SellerApplicationStatus,
  SellerImageUploadResult,
  SellerMutationResult,
  SellerProfileTypeOption,
} from "./types"

/**
 * Loads the current user's seller profile.
 *
 * The backend returns a 400/404 envelope when the authenticated user has no
 * seller profile yet. That is an expected "no application" state for the
 * application flow, so it is normalized to `null` instead of throwing.
 */
export async function getMySellerProfile(): Promise<MySellerProfile | null> {
  try {
    const response = await apiClient.get<
      MySellerProfile | { data: MySellerProfile }
    >("/api/my/seller-profile")

    return unwrapApiResponse<MySellerProfile>(response.data) ?? null
  } catch (error) {
    if (axios.isAxiosError(error)) {
      const status = error.response?.status
      if (status === 400 || status === 404) {
        return null
      }
    }

    throw error
  }
}

export async function createSellerApplication(payload: SellerApplicationPayload) {
  const response = await apiClient.post<
    SellerMutationResult | { data: SellerMutationResult }
  >("/api/my/seller-profile", toBackendPayload(payload))

  return unwrapApiResponse<SellerMutationResult>(response.data)
}

export async function updateSellerApplication(
  id: number,
  payload: SellerApplicationPayload
) {
  const response = await apiClient.put<
    SellerMutationResult | { data: SellerMutationResult }
  >(`/api/my/seller-profile/${id}`, toBackendPayload(payload))

  return unwrapApiResponse<SellerMutationResult>(response.data)
}

export async function getSellerProfileTypes() {
  const response = await apiClient.get<
    SellerProfileTypeOption[] | { data: SellerProfileTypeOption[] }
  >("/api/catalog/seller-profile-types")

  return unwrapApiResponse<SellerProfileTypeOption[]>(response.data) ?? []
}

/**
 * Uploads a single seller image (logo/cover) and returns the stored URL.
 *
 * Multipart must bypass the shared client's JSON default; setting the content
 * type to `multipart/form-data` keeps the FormData body intact and lets the
 * adapter compute the boundary. Cookie auth + XSRF are handled by the client.
 */
export async function uploadSellerImage(
  scope: "seller-logos" | "seller-covers",
  file: File
) {
  const formData = new FormData()
  formData.append("file", file)

  const response = await apiClient.post<
    SellerImageUploadResult | { data: SellerImageUploadResult }
  >(`/api/uploads/${scope}/single`, formData, {
    headers: { "Content-Type": "multipart/form-data" },
  })

  return unwrapApiResponse<SellerImageUploadResult>(response.data)
}

export function resolveApplicationStatus(
  profile: MySellerProfile | null | undefined
): SellerApplicationStatus {
  if (!profile) {
    return "none"
  }

  const status = (profile.status ?? "").trim().toLowerCase()

  switch (status) {
    case "pending":
      return "pending"
    case "approved":
      return "approved"
    case "rejected":
      return "rejected"
    case "blocked":
      return "blocked"
    default:
      return "unknown"
  }
}

export function getProfileDisplayName(profile: MySellerProfile) {
  return (
    profile.storeName ??
    profile.displayName ??
    profile.companyName ??
    profile.name ??
    null
  )
}

function toBackendPayload(payload: SellerApplicationPayload) {
  const name =
    payload.storeName ??
    payload.displayName ??
    payload.companyName ??
    ""

  return {
    name: name.trim(),
    sellerProfileTypeId: payload.sellerProfileTypeId,
    cityId: payload.cityId,
    phoneNumber: emptyToUndefined(payload.phoneNumber),
    whatsAppNumber: emptyToUndefined(payload.whatsappNumber),
    email: emptyToUndefined(payload.email),
    address: emptyToUndefined(payload.address),
    description: emptyToUndefined(payload.description),
    logoUrl: emptyToUndefined(payload.logoUrl),
    bannerUrl: emptyToUndefined(payload.coverUrl),
  }
}

function emptyToUndefined(value?: string | null) {
  if (value === undefined || value === null) {
    return undefined
  }

  const trimmed = value.trim()
  return trimmed.length > 0 ? trimmed : undefined
}
