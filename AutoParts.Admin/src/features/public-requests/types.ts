export type PublicPartRequestImage = {
  id?: number
  imageUrl?: string | null
  url?: string | null
  altText?: string | null
  displayOrder?: number | null
}

export type PublicPartRequestCard = {
  id: number
  title?: string | null
  partName?: string | null
  description?: string | null
  status?: string | null
  cityId?: number | null
  cityName?: string | null
  brandId?: number | null
  brandName?: string | null
  carModelId?: number | null
  carModelName?: string | null
  carGenerationId?: number | null
  carGenerationName?: string | null
  partCategoryId?: number | null
  partCategoryName?: string | null
  partSubCategoryId?: number | null
  partSubCategoryName?: string | null
  categoryName?: string | null
  subCategoryName?: string | null
  oemCode?: string | null
  alternativeCode?: string | null
  budgetMin?: number | null
  budgetMax?: number | null
  maxBudget?: number | null
  currencyId?: number | null
  currencyCode?: string | null
  currencySymbol?: string | null
  images?: PublicPartRequestImage[]
  offersCount?: number | null
  offerCount?: number | null
  isGuestRequest?: boolean
  createdAt?: string | null
}

export type PublicPartRequestDetail = PublicPartRequestCard & {
  bodyCodeId?: number | null
  bodyCode?: string | null
  engineCodeId?: number | null
  engineCode?: string | null
  contactPreview?: string | null
}

export type PublicPartRequestParams = {
  query?: string
  brandId?: number
  carModelId?: number
  carGenerationId?: number
  partCategoryId?: number
  partSubCategoryId?: number
  cityId?: number
  oemCode?: string
  alternativeCode?: string
  status?: string
  page?: number
  take?: number
}
