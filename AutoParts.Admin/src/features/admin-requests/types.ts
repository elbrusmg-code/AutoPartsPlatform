export type AdminPartRequestQuery = {
  page?: number
  pageSize?: number
  status?: string
  search?: string
}

export type AdminPartRequestListResponse = {
  items: AdminPartRequestListItem[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export type AdminPartRequestListItem = {
  id: number
  title?: string | null
  partName?: string | null
  description?: string | null
  status?: string | null
  customerUserId?: number | null
  customerName?: string | null
  cityName?: string | null
  brandName?: string | null
  carModelName?: string | null
  partCategoryName?: string | null
  maxBudget?: number | null
  currencyCode?: string | null
  imageCount?: number
  offerCount?: number
  reportCount?: number
  createdAt?: string
  updatedAt?: string | null
}

export type AdminPartRequestImage = {
  id: number
  url: string
  publicId?: string | null
  altText?: string | null
  isMain?: boolean
  displayOrder?: number
  createdAt?: string
}

export type AdminSellerOfferImage = AdminPartRequestImage

export type AdminSellerOffer = {
  id: number
  partRequestId: number
  sellerProfileId: number
  sellerName?: string | null
  sellerSlug?: string | null
  sellerLogoUrl?: string | null
  title?: string | null
  description?: string | null
  price?: number
  currencyCode?: string | null
  conditionName?: string | null
  oemCode?: string | null
  alternativeCode?: string | null
  isAvailableNow?: boolean
  hasWarranty?: boolean
  warrantyNote?: string | null
  canDeliver?: boolean
  deliveryNote?: string | null
  status?: string | null
  createdAt?: string
  updatedAt?: string | null
  expiresAt?: string | null
  images?: AdminSellerOfferImage[]
}

export type AdminPartRequestDetail = AdminPartRequestListItem & {
  phoneNumber?: string | null
  whatsAppNumber?: string | null
  email?: string | null
  brandId?: number | null
  carModelId?: number | null
  carGenerationId?: number | null
  carGenerationName?: string | null
  bodyCodeId?: number | null
  bodyCode?: string | null
  engineCodeId?: number | null
  engineCode?: string | null
  vehicleYear?: number | null
  partCategoryId?: number | null
  partSubCategoryId?: number | null
  partSubCategoryName?: string | null
  cityId?: number | null
  oemCode?: string | null
  alternativeCode?: string | null
  preferredConditionName?: string | null
  isGuestRequest?: boolean
  allowWhatsAppContact?: boolean
  allowPhoneContact?: boolean
  expiresAt?: string | null
  images?: AdminPartRequestImage[]
  offers?: AdminSellerOffer[]
}
