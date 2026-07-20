import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"
import { getAdminSettings, updateAdminSettings } from "./api"

export const adminSettingsQueryKey = ["admin-settings"] as const
export function useAdminSettings() { return useQuery({ queryKey: adminSettingsQueryKey, queryFn: getAdminSettings }) }
export function useUpdateAdminSettings() {
  const client = useQueryClient()
  return useMutation({ mutationFn: updateAdminSettings, onSuccess: (data) => client.setQueryData(adminSettingsQueryKey, data) })
}
