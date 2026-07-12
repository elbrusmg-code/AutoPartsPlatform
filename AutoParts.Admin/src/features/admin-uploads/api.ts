import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type { AdminUploadItem } from "./types"
import type {
  AdminUploadInventoryParams,
  AdminUploadInventoryResponse,
  AdminUploadOrphanParams,
  AdminUploadOrphanResponse,
} from "./types"

export async function getAdminUploadInventory(
  params: AdminUploadInventoryParams = {}
) {
  const response = await apiClient.get<
    AdminUploadInventoryResponse | { data: AdminUploadInventoryResponse }
  >("/api/admin/uploads", {
    params: {
      page: params.page ?? 1,
      pageSize: params.pageSize ?? 25,
      sourceType: params.sourceType || undefined,
      search: params.search || undefined,
    },
  })

  return unwrapApiResponse<AdminUploadInventoryResponse>(response.data) ?? {
    items: [],
    page: params.page ?? 1,
    pageSize: params.pageSize ?? 25,
    totalCount: 0,
    totalPages: 0,
  }
}

export async function getAdminUploadOrphans(
  params: AdminUploadOrphanParams = {}
) {
  const response = await apiClient.get<
    AdminUploadOrphanResponse | { data: AdminUploadOrphanResponse }
  >("/api/admin/uploads/orphans", {
    params: {
      page: params.page ?? 1,
      pageSize: params.pageSize ?? 25,
      scope: params.scope || undefined,
    },
  })

  return unwrapApiResponse<AdminUploadOrphanResponse>(response.data) ?? {
    items: [],
    page: params.page ?? 1,
    pageSize: params.pageSize ?? 25,
    totalCount: 0,
    totalPages: 0,
    isAvailable: false,
    provider: "",
    message: null,
  }
}

export async function uploadAdminFiles(files: File[]) {
  const formData = new FormData()
  files.forEach((file) => formData.append("files", file))

  const response = await apiClient.post<
    AdminUploadItem[] | { data: AdminUploadItem[] }
  >("/api/admin/uploads/admin-content/many", formData, {
    headers: { "Content-Type": "multipart/form-data" },
  })

  return unwrapApiResponse<AdminUploadItem[]>(response.data) ?? []
}
