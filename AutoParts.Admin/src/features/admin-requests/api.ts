import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  AdminPartRequestDetail,
  AdminPartRequestListResponse,
  AdminPartRequestQuery,
} from "./types"

export async function getAdminPartRequests(params: AdminPartRequestQuery = {}) {
  const response = await apiClient.get<
    AdminPartRequestListResponse | { data: AdminPartRequestListResponse }
  >("/api/admin/part-requests", {
    params,
  })

  return unwrapApiResponse<AdminPartRequestListResponse>(response.data)
}

export async function getAdminPartRequestDetail(id: number) {
  const response = await apiClient.get<
    AdminPartRequestDetail | { data: AdminPartRequestDetail }
  >(`/api/admin/part-requests/${id}`)

  return unwrapApiResponse<AdminPartRequestDetail>(response.data)
}
