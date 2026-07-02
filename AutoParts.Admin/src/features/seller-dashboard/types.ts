export type SellerDashboardProfile = {
  id?: number
  sellerProfileId?: number
  slug?: string | null
  displayName?: string | null
  storeName?: string | null
  companyName?: string | null
  name?: string | null
  status?: string | null
  cityName?: string | null
  phoneNumber?: string | null
  whatsAppNumber?: string | null
  whatsappNumber?: string | null
  email?: string | null
  logoUrl?: string | null
  coverUrl?: string | null
  bannerUrl?: string | null
  createdAt?: string | null
}

export type SellerListingItem = {
  id: number
  slug?: string | null
  title?: string | null
  partName?: string | null
  price?: number | null
  currencyCode?: string | null
  cityName?: string | null
  status?: string | null
  statusLabel?: string | null
  rejectionReason?: string | null
  lastModeratedAt?: string | null
  isPublic?: boolean | null
  canEdit?: boolean | null
  canResubmit?: boolean | null
  moderationStatus?: string | null
  mainImageUrl?: string | null
  viewCount?: number | null
  favoriteCount?: number | null
  createdAt?: string | null
  updatedAt?: string | null
}

export type SellerListingsResponse = {
  items?: SellerListingItem[]
  totalCount?: number
  page?: number
  pageSize?: number
}

export type SellerListingsParams = {
  take?: number
  page?: number
  pageSize?: number
  status?: string
}

export type CreateSellerListingPayload = {
  sellerProfileId?: number
  title: string
  partName: string
  description?: string
  price: number
  currencyId: number
  cityId: number
  partCategoryId: number
  partSubCategoryId?: number
  brandId?: number
  carModelId?: number
  carGenerationId?: number
  bodyCodeId?: number
  engineCodeId?: number
  yearFrom?: number
  yearTo?: number
  oemCode?: string
  alternativeCode?: string
  contactName?: string
  contactPhone: string
  contactWhatsApp?: string
  contactEmail?: string
  imageUrls?: string[]
  mainImageUrl?: string
}

export type SellerListingMutationResult = {
  id?: number
  slug?: string | null
}

export type ListingImageUploadResult = {
  url: string
  fileName?: string | null
  originalFileName?: string | null
  contentType?: string | null
  sizeBytes?: number | null
  scope?: string | null
}
