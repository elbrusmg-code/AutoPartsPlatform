import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import * as api from "./api"
import type { SaveBlockedKeywordRequest } from "./types"

export const adminBlockedKeywordKeys = {
  all: ["admin-blocked-keywords"] as const,
  list: () => [...adminBlockedKeywordKeys.all, "list"] as const,
}

export function useBlockedKeywords() {
  return useQuery({
    queryKey: adminBlockedKeywordKeys.list(),
    queryFn: api.getBlockedKeywords,
  })
}

function useInvalidateBlockedKeywords() {
  const queryClient = useQueryClient()
  return () => queryClient.invalidateQueries({ queryKey: adminBlockedKeywordKeys.all })
}

export function useSaveBlockedKeyword() {
  const invalidate = useInvalidateBlockedKeywords()
  return useMutation({
    mutationFn: (input: { id?: number; payload: SaveBlockedKeywordRequest }) =>
      input.id
        ? api.updateBlockedKeyword(input.id, input.payload)
        : api.createBlockedKeyword(input.payload),
    onSuccess: () => invalidate(),
  })
}

export function useDeleteBlockedKeyword() {
  const invalidate = useInvalidateBlockedKeywords()
  return useMutation({
    mutationFn: (id: number) => api.deleteBlockedKeyword(id),
    onSuccess: () => invalidate(),
  })
}
