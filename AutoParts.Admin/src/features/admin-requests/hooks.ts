import { useQuery } from "@tanstack/react-query"

import { getAdminPartRequestDetail, getAdminPartRequests } from "./api"
import type { AdminPartRequestQuery } from "./types"

export const adminPartRequestKeys = {
  all: ["admin-part-requests"] as const,
  list: (params: AdminPartRequestQuery) =>
    [...adminPartRequestKeys.all, "list", params] as const,
  detail: (id?: number | null) =>
    [...adminPartRequestKeys.all, "detail", id ?? "none"] as const,
}

export function useAdminPartRequests(params: AdminPartRequestQuery) {
  return useQuery({
    queryKey: adminPartRequestKeys.list(params),
    queryFn: () => getAdminPartRequests(params),
  })
}

export function useAdminPartRequestDetail(id?: number | null) {
  return useQuery({
    queryKey: adminPartRequestKeys.detail(id),
    queryFn: () => getAdminPartRequestDetail(id as number),
    enabled: typeof id === "number" && id > 0,
  })
}
