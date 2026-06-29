import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import {
  changeAdminListingModerationStatus,
  getAdminListingsModeration,
} from "./api"
import type {
  ChangeListingModerationStatusRequest,
  GetAdminListingsModerationParams,
} from "./types"

export const adminListingsQueryKeys = {
  all: ["admin-listings"] as const,
  moderation: (params?: GetAdminListingsModerationParams) =>
    [
      ...adminListingsQueryKeys.all,
      "moderation",
      params?.status ?? "all",
      params?.take ?? 50,
    ] as const,
}

export function useAdminListingsModeration(
  params?: GetAdminListingsModerationParams
) {
  return useQuery({
    queryKey: adminListingsQueryKeys.moderation(params),
    queryFn: () => getAdminListingsModeration(params),
  })
}

export function useChangeAdminListingModerationStatus() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({
      listingId,
      payload,
    }: {
      listingId: number
      payload: ChangeListingModerationStatusRequest
    }) => changeAdminListingModerationStatus(listingId, payload),
    onSuccess: async () => {
      await Promise.all([
        queryClient.invalidateQueries({
          queryKey: adminListingsQueryKeys.all,
        }),
        queryClient.invalidateQueries({
          queryKey: ["admin", "dashboard", "summary"],
        }),
      ])
    },
  })
}
