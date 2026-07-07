export type CatalogKind =
  | "part-categories"
  | "part-subcategories"
  | "brands"
  | "cities"
  | "car-models"
  | "car-generations"
  | "engine-codes"
  | "body-codes"

export type CatalogTranslations = Record<string, string>

export type AdminPartCategory = {
  id: number
  name: string
  slug?: string | null
  description?: string | null
  iconUrl?: string | null
  displayOrder: number
  isActive: boolean
  subCategoryCount: number
  createdAt: string
  updatedAt?: string | null
  nameTranslations: CatalogTranslations
}

export type AdminPartSubCategory = {
  id: number
  partCategoryId: number
  partCategoryName?: string | null
  name: string
  slug?: string | null
  description?: string | null
  iconUrl?: string | null
  displayOrder: number
  isActive: boolean
  createdAt: string
  updatedAt?: string | null
  nameTranslations: CatalogTranslations
}

export type AdminBrand = {
  id: number
  name: string
  slug?: string | null
  logoUrl?: string | null
  countryName?: string | null
  displayOrder: number
  isActive: boolean
  modelCount: number
  createdAt: string
  updatedAt?: string | null
  nameTranslations: CatalogTranslations
}

export type AdminCity = {
  id: number
  name: string
  slug?: string | null
  displayOrder: number
  isActive: boolean
  createdAt: string
  updatedAt?: string | null
  nameTranslations: CatalogTranslations
}

export type SaveCatalogItemRequest = {
  name: string
  slug?: string | null
  description?: string | null
  iconUrl?: string | null
  logoUrl?: string | null
  countryName?: string | null
  displayOrder: number
  isActive: boolean
  partCategoryId?: number | null
  nameTranslations?: CatalogTranslations
  brandId?: number | null
  carModelId?: number | null
  carGenerationId?: number | null
  code?: string | null
  mainCode?: string | null
  displayName?: string | null
  bodyTypeName?: string | null
  fuelTypeName?: string | null
  displacement?: number | null
  yearFrom?: number | null
  yearTo?: number | null
}

export type AdminCarModel = {
  id: number
  brandId: number
  brandName?: string | null
  name: string
  slug?: string | null
  displayName?: string | null
  displayOrder: number
  isActive: boolean
  generationCount: number
  createdAt: string
  updatedAt?: string | null
  nameTranslations: CatalogTranslations
}

export type AdminCarGeneration = {
  id: number
  carModelId: number
  carModelName?: string | null
  name: string
  mainCode?: string | null
  yearFrom?: number | null
  yearTo?: number | null
  displayOrder: number
  isActive: boolean
  createdAt: string
  updatedAt?: string | null
  nameTranslations: CatalogTranslations
}

export type AdminEngineCode = {
  id: number
  carModelId: number
  carModelName?: string | null
  carGenerationId?: number | null
  carGenerationName?: string | null
  code: string
  name?: string | null
  fuelTypeName?: string | null
  displacement?: number | null
  yearFrom?: number | null
  yearTo?: number | null
  isActive: boolean
  createdAt: string
  updatedAt?: string | null
  nameTranslations: CatalogTranslations
}

export type AdminBodyCode = {
  id: number
  carModelId: number
  carModelName?: string | null
  carGenerationId?: number | null
  carGenerationName?: string | null
  code: string
  bodyTypeName?: string | null
  yearFrom?: number | null
  yearTo?: number | null
  displayOrder: number
  isActive: boolean
  createdAt: string
  updatedAt?: string | null
  nameTranslations: CatalogTranslations
}
