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
  oemCode?: string | null
  alternativeCode?: string | null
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

export type CustomerPartRequestOffer = {
  id: number
  partRequestId?: number | null
  sellerProfileId?: number | null
  sellerId?: number | null
  sellerName?: string | null
  storeName?: string | null
  companyName?: string | null
  sellerSlug?: string | null
  sellerLogoUrl?: string | null
  sellerCityName?: string | null
  sellerIsVerified?: boolean | null
  price?: number | null
  currencyCode?: string | null
  currencySymbol?: string | null
  message?: string | null
  note?: string | null
  deliveryNote?: string | null
  deliveryTime?: string | null
  estimatedDays?: number | null
  status?: string | null
  images?: Array<{
    id?: number
    imageUrl?: string | null
    url?: string | null
    altText?: string | null
  }> | null
  createdAt?: string | null
}

export type CustomerPartRequestDetail = CustomerPartRequest & {
  contactName?: string | null
  phoneNumber?: string | null
  whatsAppNumber?: string | null
  email?: string | null
  images?: CustomerPartRequestImage[] | null
  offers?: CustomerPartRequestOffer[] | null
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
  oemCode?: string
  alternativeCode?: string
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
