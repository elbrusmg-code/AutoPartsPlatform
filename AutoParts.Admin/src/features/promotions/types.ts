export type PromotionPackage = {
  id: number
  code?: string | null
  name: string
  type?: string | null
  description?: string | null
  price?: number | null
  currencyCode?: string | null
  durationDays?: number | null
  placement?: string | null
  isActive?: boolean | null
  makesVip?: boolean | null
  makesFeatured?: boolean | null
  movesToTop?: boolean | null
  highlightsListing?: boolean | null
}

export type ListingPromotion = {
  id: number
  listingId?: number | null
  promotionPackageId?: number | null
  packageName?: string | null
  type?: string | null
  statusCode?: string | null
  rejectionReason?: string | null
  startsAt?: string | null
  endsAt?: string | null
  amount?: number | null
  currencyCode?: string | null
  paymentTransactionId?: number | null
  paymentTransactionNumber?: string | null
  ownerUserId?: number | null
  sellerProfileId?: number | null
  listingTitle?: string | null
  listingSlug?: string | null
  createdAt?: string | null
}

export type CreateListingPromotionPayload = {
  packageId: number
  note?: string
  paymentMethod?: "Manual" | "Balance" | "Online"
}

export type RejectListingPromotionPayload = {
  reason: string
}
