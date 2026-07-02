import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  PublicPartRequestCard,
  PublicPartRequestDetail,
  PublicPartRequestParams,
} from "./types"

export async function getPublicPartRequests(
  params: PublicPartRequestParams = {}
) {
  const response = await apiClient.get<
    PublicPartRequestCard[] | { data: PublicPartRequestCard[] }
  >("/api/part-requests/open", {
    params: toBackendParams(params),
  })

  return unwrapApiResponse<PublicPartRequestCard[]>(response.data) ?? []
}

export async function getPublicPartRequestDetail(id: number) {
  const response = await apiClient.get<
    PublicPartRequestDetail | { data: PublicPartRequestDetail }
  >(`/api/part-requests/${id}`)

  return unwrapApiResponse<PublicPartRequestDetail>(response.data)
}

function toBackendParams(params: PublicPartRequestParams) {
  return {
    query: params.query || undefined,
    brandId: params.brandId,
    carModelId: params.carModelId,
    carGenerationId: params.carGenerationId,
    partCategoryId: params.partCategoryId,
    partSubCategoryId: params.partSubCategoryId,
    cityId: params.cityId,
    oemCode: params.oemCode || undefined,
    alternativeCode: params.alternativeCode || undefined,
    status: params.status || undefined,
    page: params.page ?? 1,
    take: params.take ?? 20,
  }
}
