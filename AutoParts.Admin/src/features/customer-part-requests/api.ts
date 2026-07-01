import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  CreatePartRequestPayload,
  CustomerPartRequest,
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
