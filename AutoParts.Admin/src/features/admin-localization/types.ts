export type LanguageOption = {
  id: number
  code: string
  name: string
  isDefault?: boolean
}

export type EntityTranslation = {
  id: number
  entityName: string
  entityId: number
  fieldName: string
  languageId: number
  languageCode?: string | null
  value: string
  updatedAt?: string | null
}

export type EntityTranslationsFilters = {
  entityName: string
  entityId: number
  languageId: number
}

export type SaveEntityTranslationRequest = {
  entityName: string
  entityId: number
  fieldName: string
  languageId: number
  value: string
}

export type StaticContent = {
  id: number
  code: string
  defaultTitle?: string | null
  defaultBody?: string | null
  isActive: boolean
  updatedAt?: string | null
}

export type StaticContentTranslation = {
  id: number
  staticContentId: number
  languageId: number
  languageCode?: string | null
  title?: string | null
  body?: string | null
  updatedAt?: string | null
}

export type SaveStaticContentTranslationRequest = {
  staticContentId: number
  languageId: number
  title?: string | null
  body?: string | null
}
