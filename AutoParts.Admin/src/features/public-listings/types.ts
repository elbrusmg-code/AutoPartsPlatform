export type ListingSellerSummary = {
  sellerProfileId?: number | null
  sellerName?: string | null
  sellerSlug?: string | null
  sellerLogoUrl?: string | null
  sellerTypeName?: string | null
  isVerified?: boolean | null
  isStorePremium?: boolean | null
  storeBadgeLabel?: string | null
}

export type PublicListingCard = {
  id: number
  title?: string | null
  partName?: string | null
  slug?: string | null
  price?: number | null
  currencyCode?: string | null
  cityName?: string | null
  sellerName?: string | null
  seller?: ListingSellerSummary | null
  sellerType?: "Store" | "Individual" | "Guest" | string | null
  sellerDisplayName?: string | null
  sellerCityName?: string | null
  individualSellerSlug?: string | null
  mainImageUrl?: string | null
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
  yearFrom?: number | null
  yearTo?: number | null
  partCategoryId?: number | null
  partCategoryName?: string | null
  partSubCategoryId?: number | null
  partSubCategoryName?: string | null
  oemCode?: string | null
  alternativeCode?: string | null
  oemNumbers?: string[] | null
  alternativePartNumbers?: string[] | null
  createdAt?: string | null
  lastBumpedAt?: string | null
  isVip?: boolean
  isPremium?: boolean
  isFeatured?: boolean
  activePromotionTypes?: string[] | null
  status?: string | null
  isPublic?: boolean | null
}
export type PromotedListingBlocks = { premiumListings:PublicListingCard[]; vipListings:PublicListingCard[]; featuredListings:PublicListingCard[]; rotationBucket:number }

export type PublicListingSearchParams = {
  query?: string
  brandId?: number
  modelId?: number
  carGenerationId?: number
  bodyCodeId?: number
  engineCodeId?: number
  categoryId?: number
  partSubCategoryId?: number
  cityId?: number
  sellerProfileId?: number
  minPrice?: number
  maxPrice?: number
  oemNumber?: string
  partNumber?: string
  alternativePartNumber?: string
  partAliasKeyword?: string
  compatibilityKeyword?: string
  sortBy?: string
  page?: number
  pageSize?: number
}

export type PublicListingCompatibility = {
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
  yearFrom?: number | null
  yearTo?: number | null
}

export type ListingSearchResponse = {
  items?: PublicListingCard[]
  totalCount?: number
  page?: number
  pageSize?: number
  totalPages?: number
  hasNextPage?: boolean
  hasPreviousPage?: boolean
}

export type PublicListingImage = {
  id?: number
  imageUrl?: string | null
  url?: string | null
  altText?: string | null
  isMain?: boolean | null
  displayOrder?: number | null
}

export type PublicListingContact = {
  contactName?: string | null
  phoneNumber?: string | null
  whatsAppNumber?: string | null
  email?: string | null
  showPhone?: boolean | null
  showWhatsApp?: boolean | null
}

export type PublicListingDetail = PublicListingCard & {
  description?: string | null
  images?: PublicListingImage[]
  sellerType?: "Store" | "Individual" | "Guest" | string | null
  sellerDisplayName?: string | null
  sellerCityName?: string | null
  sellerSlug?: string | null
  sellerLogoUrl?: string | null
  sellerLatitude?: number | null
  sellerLongitude?: number | null
  individualSellerSlug?: string | null
  isVerifiedSeller?: boolean | null
  sellerId?: number | null
  sellerProfileId?: number | null
  sellerPhone?: string | null
  contactPhone?: string | null
  contactWhatsApp?: string | null
  contactName?: string | null
  contactPhoneMasked?: string | null
  whatsappNumber?: string | null
  canRevealPhone?: boolean | null
  canOpenWhatsapp?: boolean | null
  contact?: PublicListingContact | null
  brandName?: string | null
  carModelName?: string | null
  carGenerationName?: string | null
  bodyCode?: string | null
  engineCode?: string | null
  partCategoryName?: string | null
  partSubCategoryName?: string | null
  viewCount?: number | null
  status?: string | null
  isPublic?: boolean | null
  compatibility?: string[] | null
  compatibilities?: PublicListingCompatibility[] | null
  oemNumbers?: string[] | null
  alternativeNumbers?: string[] | null
  alternativePartNumbers?: string[] | null
}
