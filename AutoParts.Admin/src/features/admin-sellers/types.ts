export type AdminSellerModerationItem = {
  id: number
  sellerProfileId?: number
  targetType?: string | null
  title?: string | null
  ownerName?: string | null
  ownerUserId?: number | null
  userId?: number | null
  displayName?: string | null
  storeName?: string | null
  companyName?: string | null
  profileType?: string | null
  phoneNumber?: string | null
  email?: string | null
  cityName?: string | null
  status?: string | null
  moderationStatus?: string | null
  logoUrl?: string | null
  coverUrl?: string | null
  createdAt?: string | null
}

export type AdminSellerModerationResult = {
  id: number
  targetType?: string | null
  ownerUserId?: number | null
  status?: string | null
  moderationStatus?: string | null
}

export type AdminSellerWorkingHour = {
  dayOfWeek: number
  opensAt?: string | null
  closesAt?: string | null
  isClosed?: boolean
}

export type AdminSellerLatestListing = {
  id: number
  title?: string | null
  slug?: string | null
  status?: string | null
  price?: number | null
  currencyCode?: string | null
  mainImageUrl?: string | null
  createdAt?: string | null
}

export type AdminSellerLatestPromotion = {
  id: number
  listingId: number
  listingTitle?: string | null
  packageName?: string | null
  promotionTypeCode?: string | null
  statusCode?: string | null
  createdAt?: string | null
  startsAt?: string | null
  endsAt?: string | null
}

export type AdminSellerDetail = {
  id: number
  sellerProfileId: number
  storeName?: string | null
  displayName?: string | null
  slug?: string | null
  profileType?: string | null
  status?: string | null
  moderationStatus?: string | null
  rejectionReason?: string | null
  ownerUserId?: number | null
  ownerName?: string | null
  ownerEmail?: string | null
  ownerPhoneNumber?: string | null
  cityName?: string | null
  addressLine?: string | null
  phoneNumber?: string | null
  whatsAppNumber?: string | null
  email?: string | null
  logoUrl?: string | null
  coverImageUrl?: string | null
  latitude?: number | null
  longitude?: number | null
  createdAt?: string | null
  updatedAt?: string | null
  approvedAt?: string | null
  rejectedAt?: string | null
  workingHours?: AdminSellerWorkingHour[]
  listingSummary?: {
    totalListings: number
    pendingListings: number
    activeListings: number
    rejectedListings: number
    blockedListings: number
  }
  latestListings?: AdminSellerLatestListing[]
  promotionSummary?: {
    activePromotionsCount: number
    pendingPromotionsCount: number
  }
  latestPromotions?: AdminSellerLatestPromotion[]
  reports?: {
    totalCount: number
    pendingCount: number
  }
  uploads?: {
    hasLogo: boolean
    hasCover: boolean
    listingImageCount: number
  }
}

export type GetAdminSellersModerationParams = {
  status?: string
  take?: number
}

export type ChangeSellerModerationStatusRequest = {
  status: string
  reason?: string
  note?: string
}

export const sellerModerationStatusOptions = [
  { value: "all", label: "Hamısı" },
  { value: "pending", label: "Gözləyir" },
  { value: "approved", label: "Təsdiqlənib" },
  { value: "rejected", label: "Rədd edilib" },
  { value: "blocked", label: "Bloklanıb" },
] as const

export const sellerModerationActions = {
  approve: {
    status: "approved",
    title: "Satıcını təsdiqlə",
    description: "Bu satıcı profili moderasiyadan keçmiş kimi işarələnəcək.",
    buttonLabel: "Təsdiqlə",
  },
  reject: {
    status: "rejected",
    title: "Satıcını rədd et",
    description: "Satıcı profili rədd ediləcək. Səbəb daxil etmək tövsiyə olunur.",
    buttonLabel: "Rədd et",
  },
  block: {
    status: "blocked",
    title: "Satıcını blokla",
    description: "Satıcı profili platformada bloklanacaq. Səbəb daxil etmək tövsiyə olunur.",
    buttonLabel: "Blokla",
  },
  unblock: {
    status: "approved",
    title: "Satici blokunu ac",
    description: "Satici profili yeniden tesdiqlenmis aktiv magazaya qaytarilacaq.",
    buttonLabel: "Bloku ac",
  },
} as const

export type SellerModerationAction = keyof typeof sellerModerationActions
