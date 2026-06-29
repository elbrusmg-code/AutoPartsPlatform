export type ListingSellerSummary = {
  sellerProfileId?: number | null
  sellerName?: string | null
  sellerSlug?: string | null
  sellerLogoUrl?: string | null
  sellerTypeName?: string | null
  isVerified?: boolean | null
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
  mainImageUrl?: string | null
  createdAt?: string | null
  isVip?: boolean
  isFeatured?: boolean
}

export type PublicListingSearchParams = {
  query?: string
  brandId?: number
  modelId?: number
  categoryId?: number
  cityId?: number
  sellerProfileId?: number
  minPrice?: number
  maxPrice?: number
  sortBy?: string
  page?: number
  pageSize?: number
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
  sellerId?: number | null
  sellerProfileId?: number | null
  sellerPhone?: string | null
  contactPhone?: string | null
  contactWhatsApp?: string | null
  contact?: PublicListingContact | null
  brandName?: string | null
  carModelName?: string | null
  carGenerationName?: string | null
  bodyCode?: string | null
  engineCode?: string | null
  partCategoryName?: string | null
  partSubCategoryName?: string | null
  viewCount?: number | null
  compatibility?: string[] | null
  oemNumbers?: string[] | null
  alternativeNumbers?: string[] | null
}
