export type SeoMetadata = {
  id: number
  pageCode: string
  languageId?: number | null
  languageCode?: string | null
  entityName?: string | null
  entityId?: number | null
  metaTitle?: string | null
  metaDescription?: string | null
  metaKeywords?: string | null
  ogTitle?: string | null
  ogDescription?: string | null
  ogImageUrl?: string | null
  canonicalUrl?: string | null
  updatedAt?: string | null
}

export type SeoMetadataFilters = {
  pageCode: string
  languageId?: number | null
  entityName?: string | null
  entityId?: number | null
}

export type SaveSeoMetadataRequest = SeoMetadataFilters & {
  metaTitle?: string | null
  metaDescription?: string | null
  metaKeywords?: string | null
  ogTitle?: string | null
  ogDescription?: string | null
  ogImageUrl?: string | null
  canonicalUrl?: string | null
}
