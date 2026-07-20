import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  AdminReportDetail,
  AdminReportItem,
  ChangeReportStatusRequest,
  GetPendingAdminReportsParams,
} from "./types"

export async function getPendingAdminReports(
  params?: GetPendingAdminReportsParams
) {
  const response = await apiClient.get<
    AdminReportItem[] | { data: AdminReportItem[] }
  >("/api/admin/reports", {
    params: {
      status: params?.status,
      take: params?.take,
    },
  })

  const reports = unwrapApiResponse<AdminReportItem[]>(response.data) ?? []

  return reports
}

export async function getAdminReportDetail(reportId: number) {
  const response = await apiClient.get<AdminReportDetail | { data: AdminReportDetail }>(
    `/api/admin/reports/${reportId}`
  )

  return unwrapApiResponse<AdminReportDetail>(response.data)
}

export async function changeAdminReportStatus(
  reportId: number,
  payload: ChangeReportStatusRequest
) {
  const response = await apiClient.patch<
    AdminReportDetail | { data: AdminReportDetail }
  >(`/api/admin/reports/${reportId}/status`, {
    newStatusCode: payload.status,
    note: payload.note,
  })

  return unwrapApiResponse<AdminReportDetail>(response.data)
}

export function normalizeReportStatus(value?: string | null) {
  const normalized = (value ?? "").trim().replace(/[\s_-]/g, "").toLowerCase()

  if (normalized === "approved") {
    return "resolved"
  }

  if (normalized === "blocked") {
    return "closed"
  }

  if (normalized === "inreview") {
    return "reviewing"
  }

  return normalized
}
