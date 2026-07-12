import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import {
  changeAdminSellerModerationStatus,
  getAdminSellerDetail,
  getAdminSellersModeration,
} from "./api"
import type {
  ChangeSellerModerationStatusRequest,
  GetAdminSellersModerationParams,
} from "./types"

export const adminSellersQueryKeys = {
  all: ["admin-sellers"] as const,
  moderation: (params?: GetAdminSellersModerationParams) =>
    [
      ...adminSellersQueryKeys.all,
      "moderation",
      params?.status ?? "all",
      params?.take ?? 50,
    ] as const,
  detail: (id?: number | null) =>
    [...adminSellersQueryKeys.all, "detail", id ?? "none"] as const,
}

export function useAdminSellersModeration(
  params?: GetAdminSellersModerationParams
) {
  return useQuery({
    queryKey: adminSellersQueryKeys.moderation(params),
    queryFn: () => getAdminSellersModeration(params),
  })
}

export function useAdminSellerDetail(id?: number | null) {
  return useQuery({
    queryKey: adminSellersQueryKeys.detail(id),
    queryFn: () => getAdminSellerDetail(id as number),
    enabled: typeof id === "number" && id > 0,
  })
}

export function useChangeAdminSellerModerationStatus() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({
      sellerProfileId,
      payload,
    }: {
      sellerProfileId: number
      payload: ChangeSellerModerationStatusRequest
    }) => changeAdminSellerModerationStatus(sellerProfileId, payload),
    onSuccess: async () => {
      await Promise.all([
        queryClient.invalidateQueries({
          queryKey: adminSellersQueryKeys.all,
        }),
        queryClient.invalidateQueries({
          queryKey: ["admin", "dashboard", "summary"],
        }),
      ])
    },
  })
}
