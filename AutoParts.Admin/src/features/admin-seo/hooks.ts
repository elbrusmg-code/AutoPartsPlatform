import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import { getSeoMetadata, saveSeoMetadata } from "./api"
import type { SaveSeoMetadataRequest, SeoMetadataFilters } from "./types"

export const adminSeoQueryKeys = {
  all: ["admin-seo"] as const,
  metadata: (filters?: SeoMetadataFilters | null) =>
    [...adminSeoQueryKeys.all, "metadata", filters] as const,
}

export function useSeoMetadata(filters?: SeoMetadataFilters | null) {
  return useQuery({
    queryKey: adminSeoQueryKeys.metadata(filters),
    queryFn: () => getSeoMetadata(filters as SeoMetadataFilters),
    enabled: Boolean(filters?.pageCode),
    retry: false,
  })
}

export function useSaveSeoMetadata() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (payload: SaveSeoMetadataRequest) => saveSeoMetadata(payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: adminSeoQueryKeys.all,
      })
    },
  })
}
