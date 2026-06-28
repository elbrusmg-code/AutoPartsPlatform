import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import {
  changeAdminUserBlockStatus,
  getAdminUserDetail,
  getLatestAdminUsers,
  searchAdminUsers,
  updateAdminUserRole,
} from "./api"
import type { ChangeUserBlockStatusPayload } from "./types"

export const adminUsersQueryKeys = {
  all: ["admin-users"] as const,
  latest: (take: number) => [...adminUsersQueryKeys.all, "latest", take] as const,
  search: (query: string, take: number) =>
    [...adminUsersQueryKeys.all, "search", query, take] as const,
  detail: (userId?: number | null) =>
    [...adminUsersQueryKeys.all, "detail", userId] as const,
}

export function useLatestAdminUsers(take: number, enabled = true) {
  return useQuery({
    queryKey: adminUsersQueryKeys.latest(take),
    queryFn: () => getLatestAdminUsers(take),
    enabled,
  })
}

export function useSearchAdminUsers(query: string, take: number) {
  return useQuery({
    queryKey: adminUsersQueryKeys.search(query, take),
    queryFn: () => searchAdminUsers(query, take),
    enabled: query.trim().length > 0,
  })
}

export function useAdminUserDetail(userId?: number | null) {
  return useQuery({
    queryKey: adminUsersQueryKeys.detail(userId),
    queryFn: () => getAdminUserDetail(userId as number),
    enabled: Boolean(userId),
  })
}

export function useUpdateAdminUserRole() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({ userId, role }: { userId: number; role: string }) =>
      updateAdminUserRole(userId, role),
    onSuccess: async (_, variables) => {
      await Promise.all([
        queryClient.invalidateQueries({ queryKey: adminUsersQueryKeys.all }),
        queryClient.invalidateQueries({
          queryKey: adminUsersQueryKeys.detail(variables.userId),
        }),
      ])
    },
  })
}

export function useChangeAdminUserBlockStatus() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({
      userId,
      payload,
    }: {
      userId: number
      payload: ChangeUserBlockStatusPayload
    }) => changeAdminUserBlockStatus(userId, payload),
    onSuccess: async (_, variables) => {
      await Promise.all([
        queryClient.invalidateQueries({ queryKey: adminUsersQueryKeys.all }),
        queryClient.invalidateQueries({
          queryKey: adminUsersQueryKeys.detail(variables.userId),
        }),
      ])
    },
  })
}
