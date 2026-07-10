import {
  useMutation,
  useQueries,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query"

import {
  getAdminPublicSettings,
  getAdminSettingByKey,
  getOptionalAdminSettingByKey,
  updateAdminSetting,
} from "./api"
import type { UpdateSettingRequest } from "./types"

export const adminSettingsQueryKeys = {
  all: ["admin-settings"] as const,
  list: () => [...adminSettingsQueryKeys.all, "list"] as const,
  detail: (key?: string | null) =>
    [...adminSettingsQueryKeys.all, "detail", key] as const,
}

export function useAdminSettings() {
  return useQuery({
    queryKey: adminSettingsQueryKeys.list(),
    queryFn: getAdminPublicSettings,
  })
}

export function useAdminSettingDetail(key?: string | null) {
  return useQuery({
    queryKey: adminSettingsQueryKeys.detail(key),
    queryFn: () => getAdminSettingByKey(key as string),
    enabled: Boolean(key),
  })
}

export function useAdminSettingsByKeys(keys: string[]) {
  return useQueries({
    queries: keys.map((key) => ({
      queryKey: adminSettingsQueryKeys.detail(key),
      queryFn: () => getOptionalAdminSettingByKey(key),
      staleTime: 30_000,
    })),
  })
}

export function useUpdateAdminSetting() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({
      key,
      payload,
    }: {
      key: string
      payload: UpdateSettingRequest
    }) => updateAdminSetting(key, payload),
    onSuccess: async (_, variables) => {
      await Promise.all([
        queryClient.invalidateQueries({
          queryKey: adminSettingsQueryKeys.all,
        }),
        queryClient.invalidateQueries({
          queryKey: adminSettingsQueryKeys.detail(variables.key),
        }),
      ])
    },
  })
}
