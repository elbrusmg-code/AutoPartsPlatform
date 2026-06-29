import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import {
  deleteEntityTranslation,
  getEntityTranslations,
  getLanguages,
  getStaticContent,
  getStaticContentTranslation,
  saveEntityTranslation,
  saveStaticContentTranslation,
} from "./api"
import type {
  EntityTranslationsFilters,
  SaveEntityTranslationRequest,
  SaveStaticContentTranslationRequest,
} from "./types"

export const adminLocalizationQueryKeys = {
  all: ["admin-localization"] as const,
  languages: () => [...adminLocalizationQueryKeys.all, "languages"] as const,
  entityTranslations: (filters?: EntityTranslationsFilters | null) =>
    [...adminLocalizationQueryKeys.all, "entity-translations", filters] as const,
  staticContent: (code?: string | null) =>
    [...adminLocalizationQueryKeys.all, "static-content", code] as const,
  staticContentTranslation: (
    staticContentId?: number | null,
    languageId?: number | null
  ) =>
    [
      ...adminLocalizationQueryKeys.all,
      "static-content-translation",
      staticContentId,
      languageId,
    ] as const,
}

export function useLanguages() {
  return useQuery({
    queryKey: adminLocalizationQueryKeys.languages(),
    queryFn: getLanguages,
  })
}

export function useEntityTranslations(
  filters?: EntityTranslationsFilters | null
) {
  return useQuery({
    queryKey: adminLocalizationQueryKeys.entityTranslations(filters),
    queryFn: () => getEntityTranslations(filters as EntityTranslationsFilters),
    enabled: Boolean(
      filters?.entityName && filters.entityId > 0 && filters.languageId > 0
    ),
  })
}

export function useSaveEntityTranslation() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: saveEntityTranslation,
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: adminLocalizationQueryKeys.all,
      })
    },
  })
}

export function useDeleteEntityTranslation() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (payload: SaveEntityTranslationRequest) =>
      deleteEntityTranslation(payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: adminLocalizationQueryKeys.all,
      })
    },
  })
}

export function useStaticContent(code?: string | null) {
  return useQuery({
    queryKey: adminLocalizationQueryKeys.staticContent(code),
    queryFn: () => getStaticContent(code as string),
    enabled: Boolean(code),
    retry: false,
  })
}

export function useStaticContentTranslation(
  staticContentId?: number | null,
  languageId?: number | null
) {
  return useQuery({
    queryKey: adminLocalizationQueryKeys.staticContentTranslation(
      staticContentId,
      languageId
    ),
    queryFn: () =>
      getStaticContentTranslation(staticContentId as number, languageId as number),
    enabled: Boolean(staticContentId && languageId),
    retry: false,
  })
}

export function useSaveStaticContentTranslation() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (payload: SaveStaticContentTranslationRequest) =>
      saveStaticContentTranslation(payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: adminLocalizationQueryKeys.all,
      })
    },
  })
}
