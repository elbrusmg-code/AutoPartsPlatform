import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  CreatePartRequestPayload,
  CustomerPartRequest,
  CustomerPartRequestDetail,
  PartRequestImageUploadResult,
  PartRequestMutationResult,
} from "./types"

export async function getMyPartRequests(take = 50) {
  const response = await apiClient.get<
    CustomerPartRequest[] | { data: CustomerPartRequest[] }
  >("/api/part-requests/my", {
    params: { take },
  })

  return unwrapApiResponse<CustomerPartRequest[]>(response.data) ?? []
}

export async function getPartRequestDetail(id: number) {
  const response = await apiClient.get<
    CustomerPartRequest | { data: CustomerPartRequest }
  >(`/api/part-requests/${id}`)

  return unwrapApiResponse<CustomerPartRequest>(response.data)
}

/**
 * Loads the current user's own request with its seller offers. Backed by the
 * protected owner-scoped endpoint, which returns a 400 "not found" envelope for
 * requests that do not belong to the caller (ownership is enforced server-side).
 */
export async function getMyPartRequestDetail(id: number) {
  const response = await apiClient.get<
    CustomerPartRequestDetail | { data: CustomerPartRequestDetail }
  >(`/api/my/part-requests/${id}`)

  return unwrapApiResponse<CustomerPartRequestDetail>(response.data)
}

export async function acceptPartRequestOffer(requestId: number, offerId: number) {
  const response = await apiClient.post<
    CustomerPartRequestDetail | { data: CustomerPartRequestDetail }
  >(`/api/my/part-requests/${requestId}/offers/${offerId}/accept`)

  return unwrapApiResponse<CustomerPartRequestDetail>(response.data)
}

export async function rejectPartRequestOffer(requestId: number, offerId: number) {
  const response = await apiClient.post<
    CustomerPartRequestDetail | { data: CustomerPartRequestDetail }
  >(`/api/my/part-requests/${requestId}/offers/${offerId}/reject`)

  return unwrapApiResponse<CustomerPartRequestDetail>(response.data)
}

export async function createPartRequest(payload: CreatePartRequestPayload) {
  const response = await apiClient.post<
    PartRequestMutationResult | { data: PartRequestMutationResult }
  >("/api/part-requests", toCreateRequest(payload))

  return unwrapApiResponse<PartRequestMutationResult>(response.data)
}

export async function uploadPartRequestImages(files: File[]) {
  const formData = new FormData()
  files.forEach((file) => formData.append("files", file))

  const response = await apiClient.post<
    PartRequestImageUploadResult[] | { data: PartRequestImageUploadResult[] }
  >("/api/uploads/part-request-images/many", formData, {
    headers: { "Content-Type": "multipart/form-data" },
  })

  return unwrapApiResponse<PartRequestImageUploadResult[]>(response.data) ?? []
}

function toCreateRequest(payload: CreatePartRequestPayload) {
  return {
    title: payload.title.trim(),
    partName: payload.partName.trim(),
    description: payload.description?.trim(),
    brandId: payload.brandId,
    carModelId: payload.carModelId,
    carGenerationId: payload.carGenerationId,
    bodyCodeId: payload.bodyCodeId,
    engineCodeId: payload.engineCodeId,
    oemCode: payload.oemCode?.trim(),
    alternativeCode: payload.alternativeCode?.trim(),
    partCategoryId: payload.partCategoryId,
    partSubCategoryId: payload.partSubCategoryId,
    cityId: payload.cityId,
    maxBudget: payload.maxBudget,
    currencyId: payload.currencyId,
    contactName: payload.contactName?.trim(),
    phoneNumber: payload.phoneNumber?.trim(),
    whatsAppNumber: payload.whatsAppNumber?.trim(),
    email: payload.email?.trim(),
    images: (payload.imageUrls ?? []).map((url, index) => ({
      imageUrl: url,
      altText: payload.partName.trim(),
      displayOrder: index,
    })),
  }
}
