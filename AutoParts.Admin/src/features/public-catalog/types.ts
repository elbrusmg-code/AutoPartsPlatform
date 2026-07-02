export type CatalogOption = {
  id: number
  name: string
  slug?: string | null
  displayOrder?: number | null
}

export type BrandOption = CatalogOption & {
  logoUrl?: string | null
  countryName?: string | null
}

export type PartCategoryOption = CatalogOption & {
  description?: string | null
  iconUrl?: string | null
  nameTranslations?: Record<string, string> | null
}

export type CityOption = CatalogOption

export type CarModelOption = CatalogOption & {
  brandId?: number | null
  displayName?: string | null
}

export type CurrencyOption = {
  id: number
  code: string
  name: string
  symbol?: string | null
  isDefault?: boolean | null
}

export type CarGenerationOption = {
  id: number
  carModelId?: number | null
  name: string
  mainCode?: string | null
  yearFrom?: number | null
  yearTo?: number | null
}

export type BodyCodeOption = {
  id: number
  carModelId?: number | null
  carGenerationId?: number | null
  code: string
  bodyTypeName?: string | null
}

export type EngineCodeOption = {
  id: number
  carModelId?: number | null
  carGenerationId?: number | null
  code: string
  name?: string | null
  fuelTypeName?: string | null
  displacement?: number | null
}

export type PartSubCategoryOption = PartCategoryOption & {
  partCategoryId?: number | null
}
