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
  >("/api/admin/reports/pending", {
    params: {
      take: params?.take,
    },
  })

  const reports = unwrapApiResponse<AdminReportItem[]>(response.data) ?? []

  if (!params?.status || params.status === "all") {
    return reports
  }

  const wantedStatus = normalizeReportStatus(params.status)

  return reports.filter((report) => {
    const reportStatus = normalizeReportStatus(report.statusCode ?? report.status)

    return reportStatus === wantedStatus
  })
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
