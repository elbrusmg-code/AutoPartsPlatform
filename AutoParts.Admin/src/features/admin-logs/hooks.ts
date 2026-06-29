import { useQuery } from "@tanstack/react-query"

import { getAdminActionLogs, getAuditLogs } from "./api"

export const adminLogsQueryKeys = {
  all: ["admin-logs"] as const,
  adminActions: (take: number) =>
    [...adminLogsQueryKeys.all, "admin-actions", take] as const,
  audit: (take: number) => [...adminLogsQueryKeys.all, "audit", take] as const,
}

export function useAdminActionLogs(take: number) {
  return useQuery({
    queryKey: adminLogsQueryKeys.adminActions(take),
    queryFn: () => getAdminActionLogs(take),
  })
}

export function useAuditLogs(take: number) {
  return useQuery({
    queryKey: adminLogsQueryKeys.audit(take),
    queryFn: () => getAuditLogs(take),
  })
}
