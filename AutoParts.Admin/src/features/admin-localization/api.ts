import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  EntityTranslation,
  EntityTranslationsFilters,
  LanguageOption,
  SaveEntityTranslationRequest,
  SaveStaticContentTranslationRequest,
  StaticContent,
  StaticContentTranslation,
} from "./types"

export async function getLanguages() {
  const response = await apiClient.get<
    LanguageOption[] | { data: LanguageOption[] }
  >("/api/catalog/languages")

  return unwrapApiResponse<LanguageOption[]>(response.data) ?? []
}

export async function getEntityTranslations(
  filters: EntityTranslationsFilters
) {
  const response = await apiClient.get<
    EntityTranslation[] | { data: EntityTranslation[] }
  >("/api/admin/localization/entity-translations", {
    params: filters,
  })

  return unwrapApiResponse<EntityTranslation[]>(response.data) ?? []
}

export async function saveEntityTranslation(
  payload: SaveEntityTranslationRequest
) {
  const response = await apiClient.post<
    EntityTranslation | { data: EntityTranslation }
  >("/api/admin/localization/entity-translations", payload)

  return unwrapApiResponse<EntityTranslation>(response.data)
}

export async function deleteEntityTranslation(
  filters: SaveEntityTranslationRequest
) {
  const response = await apiClient.delete<boolean | { data: boolean }>(
    "/api/admin/localization/entity-translations",
    {
      params: {
        entityName: filters.entityName,
        entityId: filters.entityId,
        fieldName: filters.fieldName,
        languageId: filters.languageId,
      },
    }
  )

  return unwrapApiResponse<boolean>(response.data)
}

export async function getStaticContent(code: string) {
  const response = await apiClient.get<StaticContent | { data: StaticContent }>(
    `/api/admin/localization/static-content/${encodeURIComponent(code)}`
  )

  return unwrapApiResponse<StaticContent>(response.data)
}

export async function getStaticContentTranslation(
  staticContentId: number,
  languageId: number
) {
  const response = await apiClient.get<
    StaticContentTranslation | { data: StaticContentTranslation }
  >(
    `/api/admin/localization/static-content/${staticContentId}/translation`,
    {
      params: { languageId },
    }
  )

  return unwrapApiResponse<StaticContentTranslation>(response.data)
}

export async function saveStaticContentTranslation(
  payload: SaveStaticContentTranslationRequest
) {
  const response = await apiClient.post<
    StaticContentTranslation | { data: StaticContentTranslation }
  >("/api/admin/localization/static-content/translations", payload)

  return unwrapApiResponse<StaticContentTranslation>(response.data)
}
