import axios from "axios"

import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type { AdminSetting, UpdateSettingRequest } from "./types"

export async function getAdminPublicSettings() {
  const response = await apiClient.get<
    AdminSetting[] | { data: AdminSetting[] }
  >("/api/admin/settings/public")

  return unwrapApiResponse<AdminSetting[]>(response.data) ?? []
}

export async function getAdminSettingByKey(key: string) {
  const response = await apiClient.get<AdminSetting | { data: AdminSetting }>(
    `/api/admin/settings/${encodeURIComponent(key)}`
  )

  return unwrapApiResponse<AdminSetting>(response.data)
}

export async function getOptionalAdminSettingByKey(key: string) {
  try {
    return await getAdminSettingByKey(key)
  } catch (error) {
    if (
      axios.isAxiosError(error) &&
      (error.response?.status === 400 || error.response?.status === 404)
    ) {
      return null
    }

    throw error
  }
}

export async function updateAdminSetting(
  key: string,
  payload: UpdateSettingRequest
) {
  const response = await apiClient.put<AdminSetting | { data: AdminSetting }>(
    `/api/admin/settings/${encodeURIComponent(key)}`,
    {
      value: payload.value,
    }
  )

  return unwrapApiResponse<AdminSetting>(response.data)
}
