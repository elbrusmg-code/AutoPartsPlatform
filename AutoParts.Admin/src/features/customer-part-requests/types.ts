export type CustomerPartRequestImage = {
  id?: number
  imageUrl?: string | null
  url?: string | null
  altText?: string | null
  displayOrder?: number | null
}

export type CustomerPartRequest = {
  id: number
  title?: string | null
  partName?: string | null
  description?: string | null
  status?: string | null
  brandId?: number | null
  brandName?: string | null
  carModelId?: number | null
  carModelName?: string | null
  carGenerationId?: number | null
  carGenerationName?: string | null
  bodyCodeId?: number | null
  bodyCode?: string | null
  engineCodeId?: number | null
  engineCode?: string | null
  partCategoryId?: number | null
  partCategoryName?: string | null
  categoryName?: string | null
  partSubCategoryId?: number | null
  partSubCategoryName?: string | null
  cityId?: number | null
  cityName?: string | null
  maxBudget?: number | null
  budgetMax?: number | null
  currencyId?: number | null
  currencyCode?: string | null
  currencySymbol?: string | null
  offerCount?: number | null
  offersCount?: number | null
  images?: CustomerPartRequestImage[] | null
  createdAt?: string | null
  updatedAt?: string | null
}

export type CreatePartRequestPayload = {
  title: string
  partName: string
  description?: string
  brandId?: number
  carModelId?: number
  carGenerationId?: number
  bodyCodeId?: number
  engineCodeId?: number
  partCategoryId?: number
  partSubCategoryId?: number
  cityId: number
  maxBudget?: number
  currencyId?: number
  contactName?: string
  phoneNumber?: string
  whatsAppNumber?: string
  email?: string
  imageUrls?: string[]
}

export type PartRequestMutationResult = {
  id?: number
}

export type PartRequestImageUploadResult = {
  url: string
  fileName?: string | null
  originalFileName?: string | null
  contentType?: string | null
  sizeBytes?: number | null
  scope?: string | null
}
