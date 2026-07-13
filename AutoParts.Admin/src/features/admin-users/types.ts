export type AdminUserListItem = {
  id: number
  fullName?: string | null
  email?: string | null
  phoneNumber?: string | null
  role?: string | null
  isActive?: boolean
  isBanned?: boolean
  isBlocked?: boolean
  createdAt?: string
  lastLoginAt?: string | null
}

export type AdminUserActivityLog = {
  id?: number
  action?: string | null
  ipAddress?: string | null
  userAgent?: string | null
  createdAt?: string
}

export type AdminUserSellerProfile = {
  id: number
  name?: string | null
  slug?: string | null
  status?: string | null
  isActive?: boolean
}

export type AdminUserListingSummary = {
  totalListings?: number
  activeListings?: number
  pendingListings?: number
  rejectedListings?: number
  blockedListings?: number
}

export type AdminUserLatestListing = {
  id: number
  title?: string | null
  slug?: string | null
  status?: string | null
  price?: number
  currencyCode?: string | null
  createdAt?: string
}

export type AdminUserReportSummary = {
  reportedByUserCount?: number
  reportsAboutUserCount?: number
  pendingCount?: number
}

export type AdminUserPromotionSummary = {
  activePromotionsCount?: number
  pendingPromotionsCount?: number
}

export type AdminUserLatestPromotion = {
  id: number
  listingId: number
  listingTitle?: string | null
  packageName?: string | null
  promotionTypeCode?: string | null
  statusCode?: string | null
  createdAt?: string
  startsAt?: string | null
  endsAt?: string | null
}

export type AdminUserDetail = AdminUserListItem & {
  updatedAt?: string | null
  banReason?: string | null
  bannedAt?: string | null
  sellerProfile?: AdminUserSellerProfile | null
  listingSummary?: AdminUserListingSummary
  latestListings?: AdminUserLatestListing[]
  reports?: AdminUserReportSummary
  promotionSummary?: AdminUserPromotionSummary
  latestPromotions?: AdminUserLatestPromotion[]
  recentActivityLogs?: AdminUserActivityLog[]
  activityLogs?: AdminUserActivityLog[]
}

export type AdminUserMutationResult = {
  userId: number
  role?: string | null
  isActive?: boolean
  isBanned?: boolean
  isBlocked?: boolean
}

export type ChangeUserBlockStatusPayload = {
  isBanned: boolean
  reason?: string
}

export const adminUserRoles = ["Customer", "Seller", "Admin", "SuperAdmin"] as const

export type AdminUserRole = (typeof adminUserRoles)[number]
