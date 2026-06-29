import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import {
  changeAdminReportStatus,
  getAdminReportDetail,
  getPendingAdminReports,
} from "./api"
import type {
  ChangeReportStatusRequest,
  GetPendingAdminReportsParams,
} from "./types"

export const adminReportsQueryKeys = {
  all: ["admin-reports"] as const,
  pending: (params?: GetPendingAdminReportsParams) =>
    [
      ...adminReportsQueryKeys.all,
      "pending",
      params?.status ?? "all",
      params?.take ?? 50,
    ] as const,
  detail: (reportId?: number | null) =>
    [...adminReportsQueryKeys.all, "detail", reportId] as const,
}

export function usePendingAdminReports(
  params?: GetPendingAdminReportsParams
) {
  return useQuery({
    queryKey: adminReportsQueryKeys.pending(params),
    queryFn: () => getPendingAdminReports(params),
  })
}

export function useAdminReportDetail(reportId?: number | null) {
  return useQuery({
    queryKey: adminReportsQueryKeys.detail(reportId),
    queryFn: () => getAdminReportDetail(reportId as number),
    enabled: Boolean(reportId),
  })
}

export function useChangeAdminReportStatus() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({
      reportId,
      payload,
    }: {
      reportId: number
      payload: ChangeReportStatusRequest
    }) => changeAdminReportStatus(reportId, payload),
    onSuccess: async (_, variables) => {
      await Promise.all([
        queryClient.invalidateQueries({
          queryKey: adminReportsQueryKeys.all,
        }),
        queryClient.invalidateQueries({
          queryKey: adminReportsQueryKeys.detail(variables.reportId),
        }),
        queryClient.invalidateQueries({
          queryKey: ["admin", "dashboard", "summary"],
        }),
      ])
    },
  })
}
