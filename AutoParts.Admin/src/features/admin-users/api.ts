import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  AdminUserDetail,
  AdminUserListItem,
  AdminUserMutationResult,
  ChangeUserBlockStatusPayload,
} from "./types"

export async function getLatestAdminUsers(take = 50) {
  const response = await apiClient.get<
    AdminUserListItem[] | { data: AdminUserListItem[] }
  >("/api/admin/users/latest", {
    params: { take },
  })

  return unwrapApiResponse<AdminUserListItem[]>(response.data) ?? []
}

export async function searchAdminUsers(query: string, take = 50) {
  const response = await apiClient.get<
    AdminUserListItem[] | { data: AdminUserListItem[] }
  >("/api/admin/users/search", {
    params: { query, take },
  })

  return unwrapApiResponse<AdminUserListItem[]>(response.data) ?? []
}

export async function getAdminUserDetail(userId: number) {
  const response = await apiClient.get<
    AdminUserDetail | { data: AdminUserDetail }
  >(`/api/admin/users/${userId}`)

  return unwrapApiResponse<AdminUserDetail>(response.data)
}

export async function updateAdminUserRole(userId: number, role: string) {
  const response = await apiClient.patch<
    AdminUserMutationResult | { data: AdminUserMutationResult }
  >(`/api/admin/users/${userId}/role`, {
    roleCode: role,
  })

  return unwrapApiResponse<AdminUserMutationResult>(response.data)
}

export async function changeAdminUserBlockStatus(
  userId: number,
  payload: ChangeUserBlockStatusPayload
) {
  const response = await apiClient.patch<
    AdminUserMutationResult | { data: AdminUserMutationResult }
  >(`/api/admin/users/${userId}/block-status`, {
    isBlocked: payload.isBanned,
    reason: payload.reason,
  })

  return unwrapApiResponse<AdminUserMutationResult>(response.data)
}
