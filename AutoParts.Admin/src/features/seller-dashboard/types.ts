export type SellerDashboardProfile = {
  id?: number
  sellerProfileId?: number
  slug?: string | null
  displayName?: string | null
  storeName?: string | null
  companyName?: string | null
  name?: string | null
  status?: string | null
  sellerProfileTypeId?: number | null
  sellerTypeName?: string | null
  cityId?: number | null
  cityName?: string | null
  phoneNumber?: string | null
  whatsAppNumber?: string | null
  whatsappNumber?: string | null
  email?: string | null
  address?: string | null
  description?: string | null
  websiteUrl?: string | null
  instagramUrl?: string | null
  facebookUrl?: string | null
  tikTokUrl?: string | null
  latitude?: number | null
  longitude?: number | null
  logoUrl?: string | null
  coverUrl?: string | null
  bannerUrl?: string | null
  isVerified?: boolean | null
  isPremium?: boolean | null
  isActive?: boolean | null
  viewCount?: number | null
  phoneClickCount?: number | null
  whatsAppClickCount?: number | null
  createdAt?: string | null
  brands?: SellerDashboardBrand[]
  workingHours?: SellerDashboardWorkingHour[]
}

export type SellerDashboardBrand = {
  id?: number
  sellerProfileId?: number
  brandId?: number
  brandName?: string | null
}

export type SellerDashboardWorkingHour = {
  id?: number
  sellerProfileId?: number
  dayOfWeek?: number | string | null
  openTime?: string | null
  closeTime?: string | null
  opensAt?: string | null
  closesAt?: string | null
  isClosed?: boolean | null
}

export type UpdateSellerStoreProfilePayload = {
  storeName: string
  sellerProfileTypeId?: number
  cityId?: number
  phoneNumber?: string
  whatsappNumber?: string
  email?: string
  address?: string
  description?: string
  websiteUrl?: string
  instagramUrl?: string
  facebookUrl?: string
  tikTokUrl?: string
  latitude?: number | null
  longitude?: number | null
  logoUrl?: string
  coverUrl?: string
  brandIds?: number[]
}

export type SellerWorkingHourFormRow = {
  dayOfWeek: number
  isClosed: boolean
  opensAt: string
  closesAt: string
}

export type UpdateSellerWorkingHoursPayload = {
  workingHours: SellerWorkingHourFormRow[]
}

export type SellerImageUploadResult = {
  url: string
  fileName?: string | null
  originalFileName?: string | null
  contentType?: string | null
  sizeBytes?: number | null
  scope?: string | null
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
  activePromotionTypes?: string[] | null
  activePromotions?: SellerListingPromotionSummary[] | null
  canPromote?: boolean | null
  moderationStatus?: string | null
  mainImageUrl?: string | null
  viewCount?: number | null
  favoriteCount?: number | null
  createdAt?: string | null
  updatedAt?: string | null
}

export type SellerListingPromotionSummary = {
  id: number
  type?: string | null
  packageName?: string | null
  status?: string | null
  startsAt?: string | null
  endsAt?: string | null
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
  fitments?: Array<{
    brandId?: number
    carModelId?: number
    carGenerationId?: number
    bodyCodeId?: number
    engineCodeId?: number
    yearFrom?: number
    yearTo?: number
  }>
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
