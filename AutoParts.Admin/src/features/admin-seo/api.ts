import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  SaveSeoMetadataRequest,
  SeoMetadata,
  SeoMetadataFilters,
} from "./types"

export async function getSeoMetadata(filters: SeoMetadataFilters) {
  const response = await apiClient.get<SeoMetadata | { data: SeoMetadata }>(
    "/api/admin/seo/metadata",
    {
      params: {
        pageCode: filters.pageCode,
        languageId: filters.languageId,
        entityName: filters.entityName || undefined,
        entityId: filters.entityId || undefined,
      },
    }
  )

  return unwrapApiResponse<SeoMetadata>(response.data)
}

export async function saveSeoMetadata(payload: SaveSeoMetadataRequest) {
  const response = await apiClient.post<SeoMetadata | { data: SeoMetadata }>(
    "/api/admin/seo/metadata",
    payload
  )

  return unwrapApiResponse<SeoMetadata>(response.data)
}
