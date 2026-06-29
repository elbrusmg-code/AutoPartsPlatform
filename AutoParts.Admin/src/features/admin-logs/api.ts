import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type { AdminLogItem } from "./types"

export async function getAdminActionLogs(take = 50) {
  const response = await apiClient.get<AdminLogItem[] | { data: AdminLogItem[] }>(
    "/api/admin/logs/admin-actions",
    {
      params: { take },
    }
  )

  return (unwrapApiResponse<AdminLogItem[]>(response.data) ?? []).map((log) => ({
    ...log,
    type: "admin-actions" as const,
  }))
}

export async function getAuditLogs(take = 50) {
  const response = await apiClient.get<AdminLogItem[] | { data: AdminLogItem[] }>(
    "/api/admin/logs/audit",
    {
      params: { take },
    }
  )

  return (unwrapApiResponse<AdminLogItem[]>(response.data) ?? []).map((log) => ({
    ...log,
    type: "audit" as const,
  }))
}
