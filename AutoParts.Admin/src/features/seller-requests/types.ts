export type SellerRequestImage = {
  id?: number
  imageUrl?: string | null
  url?: string | null
  altText?: string | null
  displayOrder?: number | null
}

export type SellerOpenPartRequest = {
  id: number
  userId?: number | null
  title?: string | null
  partName?: string | null
  description?: string | null
  status?: string | null
  brandName?: string | null
  carModelName?: string | null
  carGenerationName?: string | null
  bodyCode?: string | null
  engineCode?: string | null
  partCategoryName?: string | null
  categoryName?: string | null
  partSubCategoryName?: string | null
  cityName?: string | null
  budgetMin?: number | null
  budgetMax?: number | null
  maxBudget?: number | null
  currencyId?: number | null
  currencyCode?: string | null
  currencySymbol?: string | null
  images?: SellerRequestImage[]
  offersCount?: number | null
  offerCount?: number | null
  createdAt?: string | null
}

export type SellerOffer = {
  id: number
  partRequestId?: number
  sellerProfileId?: number
  sellerName?: string | null
  sellerSlug?: string | null
  sellerLogoUrl?: string | null
  sellerIsVerified?: boolean | null
  price?: number | null
  currencyId?: number | null
  currencyCode?: string | null
  currencySymbol?: string | null
  note?: string | null
  message?: string | null
  deliveryNote?: string | null
  status?: string | null
  images?: SellerRequestImage[]
  createdAt?: string | null
}

export type CreateSellerOfferPayload = {
  sellerProfileId: number
  price: number
  currencyId: number
  message?: string
  deliveryNote?: string
  imageUrls?: string[]
}

export type SellerOfferMutationResult = {
  id?: number
  partRequestId?: number
}

export type SellerOfferImageUploadResult = {
  url: string
  fileName?: string | null
  originalFileName?: string | null
  contentType?: string | null
  sizeBytes?: number | null
  scope?: string | null
}
