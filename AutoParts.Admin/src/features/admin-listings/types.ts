export type AdminListingModerationItem = {
  id: number
  targetType?: string | null
  title?: string | null
  partName?: string | null
  slug?: string | null
  ownerUserId?: number | null
  sellerProfileId?: number | null
  sellerName?: string | null
  ownerName?: string | null
  isGuestListing?: boolean | null
  price?: number | null
  currencyCode?: string | null
  status?: string | null
  moderationStatus?: string | null
  rejectionReason?: string | null
  cityName?: string | null
  mainImageUrl?: string | null
  imageUrl?: string | null
  guestContactName?: string | null
  guestPhoneNumber?: string | null
  guestWhatsAppNumber?: string | null
  guestEmail?: string | null
  brandName?: string | null
  carModelName?: string | null
  carGenerationName?: string | null
  bodyCode?: string | null
  engineCode?: string | null
  yearFrom?: number | null
  yearTo?: number | null
  partCategoryName?: string | null
  partSubCategoryName?: string | null
  oemCode?: string | null
  alternativeCode?: string | null
  imageUrls?: string[] | null
  statusHistory?: string[] | null
  createdAt?: string | null
  updatedAt?: string | null
  approvedAt?: string | null
  rejectedAt?: string | null
}

export type AdminListingModerationResult = {
  id: number
  targetType?: string | null
  ownerUserId?: number | null
  status?: string | null
  moderationStatus?: string | null
  sellerProfileId?: number | null
  rejectionReason?: string | null
}

export type AdminListingImage = {
  id: number
  url: string
  altText?: string | null
  isMain?: boolean
  displayOrder?: number
}

export type AdminListingPromotionSummary = {
  id: number
  packageName?: string | null
  promotionTypeCode?: string | null
  statusCode?: string | null
  startsAt?: string | null
  endsAt?: string | null
}

export type AdminListingReportSummary = {
  totalCount: number
  pendingCount: number
  resolvedCount: number
}

export type AdminListingDetail = {
  id: number
  title?: string | null
  slug?: string | null
  description?: string | null
  partName?: string | null
  price?: number | null
  currencyCode?: string | null
  status?: string | null
  moderationStatus?: string | null
  rejectionReason?: string | null
  createdAt?: string | null
  updatedAt?: string | null
  approvedAt?: string | null
  rejectedAt?: string | null
  expiresAt?: string | null
  cityName?: string | null
  partCategoryName?: string | null
  partSubCategoryName?: string | null
  brandName?: string | null
  carModelName?: string | null
  carGenerationName?: string | null
  bodyCode?: string | null
  engineCode?: string | null
  yearFrom?: number | null
  yearTo?: number | null
  oemCode?: string | null
  alternativeCode?: string | null
  sellerProfileId?: number | null
  sellerName?: string | null
  sellerSlug?: string | null
  ownerUserId?: number | null
  ownerName?: string | null
  isGuestListing?: boolean
  guestContactName?: string | null
  guestPhoneNumber?: string | null
  guestWhatsAppNumber?: string | null
  guestEmail?: string | null
  images?: AdminListingImage[]
  activePromotions?: AdminListingPromotionSummary[]
  activePromotionTypes?: string[]
  reports?: AdminListingReportSummary
  uploadImageCount?: number
  statusHistory?: string[]
}

export type GetAdminListingsModerationParams = {
  status?: string
  take?: number
}

export type ChangeListingModerationStatusRequest = {
  status: string
  reason?: string
  note?: string
}

export const listingModerationStatusOptions = [
  { value: "all", label: "Hamısı" },
  { value: "pendingapproval", label: "Gözləyir" },
  { value: "approved", label: "Təsdiqlənib" },
  { value: "rejected", label: "Rədd edilib" },
  { value: "blocked", label: "Bloklanıb" },
] as const

export const listingModerationActions = {
  approve: {
    status: "approved",
    title: "Elanı təsdiqlə",
    description: "Bu elan moderasiyadan keçmiş kimi işarələnəcək.",
    buttonLabel: "Təsdiqlə",
  },
  reject: {
    status: "rejected",
    title: "Elanı rədd et",
    description: "Elan rədd ediləcək. Səbəb daxil etmək tövsiyə olunur.",
    buttonLabel: "Rədd et",
  },
  block: {
    status: "blocked",
    title: "Elanı blokla",
    description: "Elan platformada bloklanacaq. Səbəb daxil etmək tövsiyə olunur.",
    buttonLabel: "Blokla",
  },
} as const

export type ListingModerationAction = keyof typeof listingModerationActions
