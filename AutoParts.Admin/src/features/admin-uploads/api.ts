import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type { AdminUploadItem } from "./types"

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
