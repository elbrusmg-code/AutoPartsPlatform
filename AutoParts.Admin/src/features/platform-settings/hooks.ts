import { useQuery } from "@tanstack/react-query"
import { apiClient, unwrapApiResponse } from "@/lib/api-client"
import type { PublicPlatformSettings } from "./types"

async function getPublicPlatformSettings() {
  const response = await apiClient.get<PublicPlatformSettings | { data: PublicPlatformSettings }>("/api/platform/settings/public")
  return unwrapApiResponse<PublicPlatformSettings>(response.data)
}
export function usePublicPlatformSettings() { return useQuery({ queryKey: ["platform-settings", "public"], queryFn: getPublicPlatformSettings, staleTime: 60_000 }) }
