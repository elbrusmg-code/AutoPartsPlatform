import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type { DashboardSummary } from "./types"

export async function getDashboardSummary() {
  const response = await apiClient.get<
    DashboardSummary | { data: DashboardSummary }
  >("/api/admin/dashboard/summary")

  return unwrapApiResponse<DashboardSummary>(response.data)
}
