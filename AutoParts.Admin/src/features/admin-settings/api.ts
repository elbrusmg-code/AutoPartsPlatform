import { apiClient, unwrapApiResponse } from "@/lib/api-client"
import type { AdminPlatformSettings, UpdatePlatformSettingsRequest } from "./types"

export async function getAdminSettings() {
  const response = await apiClient.get<AdminPlatformSettings | { data: AdminPlatformSettings }>("/api/admin/settings")
  return unwrapApiResponse<AdminPlatformSettings>(response.data)
}

export async function updateAdminSettings(payload: UpdatePlatformSettingsRequest) {
  const response = await apiClient.put<AdminPlatformSettings | { data: AdminPlatformSettings }>("/api/admin/settings", payload)
  return unwrapApiResponse<AdminPlatformSettings>(response.data)
}
