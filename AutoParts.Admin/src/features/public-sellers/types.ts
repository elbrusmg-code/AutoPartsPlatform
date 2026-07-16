export type PublicSellerCard = {
  id: number
  userId?: number | null
  name?: string | null
  slug?: string | null
  displayName?: string | null
  storeName?: string | null
  companyName?: string | null
  description?: string | null
  profileType?: string | null
  sellerTypeName?: string | null
  sellerProfileTypeId?: number | null
  cityId?: number | null
  cityName?: string | null
  phoneNumber?: string | null
  whatsappNumber?: string | null
  latitude?: number | null
  longitude?: number | null
  logoUrl?: string | null
  ratingAverage?: number | null
  listingsCount?: number | null
  workingHoursPreview?: string | null
  isVerified?: boolean | null
  isStorePremium?: boolean | null
  storeBadgeLabel?: string | null
  storeFeaturedUntil?: string | null
  storePriority?: number | null
  activeSellerSubscriptionEndsAt?: string | null
  createdAt?: string | null
}

export type PublicSellerWorkingHour = {
  id?: number
  sellerProfileId?: number
  dayOfWeek?: string | number | null
  openTime?: string | null
  closeTime?: string | null
  opensAt?: string | null
  closesAt?: string | null
  isClosed?: boolean
}

export type PublicSellerBranch = {
  id?: number
  sellerProfileId?: number
  name?: string | null
  cityId?: number | null
  cityName?: string | null
  address?: string | null
  addressLine?: string | null
  phoneNumber?: string | null
  whatsAppNumber?: string | null
  whatsappNumber?: string | null
  isMain?: boolean | null
}

export type PublicSellerBrand = {
  id?: number
  sellerProfileId?: number
  brandId?: number
  brandName?: string | null
}

export type PublicSellerDetail = PublicSellerCard & {
  about?: string | null
  email?: string | null
  address?: string | null
  addressLine?: string | null
  latitude?: number | null
  longitude?: number | null
  websiteUrl?: string | null
  coverUrl?: string | null
  bannerUrl?: string | null
  workingHours?: PublicSellerWorkingHour[]
  branches?: PublicSellerBranch[]
  brands?: PublicSellerBrand[]
}

export type PublicIndividualSellerDetail = {
  slug: string
  displayName?: string | null
  cityName?: string | null
  listingsCount?: number | null
  memberSince?: string | null
  listings?: import("@/features/public-listings/types").PublicListingCard[]
}
