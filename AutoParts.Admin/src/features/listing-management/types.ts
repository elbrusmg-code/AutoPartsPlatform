export type ListingOwnerMode = "guest" | "user" | "seller"

export type ListingImage = {
  id?: number
  imageUrl: string
  altText?: string | null
  isMain?: boolean | null
  displayOrder?: number | null
}

export type ListingContact = {
  contactName?: string | null
  phoneNumber?: string | null
  whatsAppNumber?: string | null
  whatsappNumber?: string | null
  email?: string | null
  showPhone?: boolean | null
  showWhatsApp?: boolean | null
}

export type ListingPromotionSummary = {
  id: number
  type?: string | null
  packageName?: string | null
  status?: string | null
  startsAt?: string | null
  endsAt?: string | null
}

export type ListingFitmentInput = {
  brandId?: number | null
  carModelId?: number | null
  carGenerationId?: number | null
  bodyCodeId?: number | null
  engineCodeId?: number | null
  yearFrom?: number | null
  yearTo?: number | null
}

export type MyListingDetail = {
  id: number
  slug?: string | null
  title?: string | null
  description?: string | null
  partName?: string | null
  price?: number | null
  currencyId?: number | null
  currencyCode?: string | null
  currencySymbol?: string | null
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
  compatibilities?: ListingFitmentInput[] | null
  oemCode?: string | null
  alternativeCode?: string | null
  partCategoryId?: number | null
  partCategoryName?: string | null
  partSubCategoryId?: number | null
  partSubCategoryName?: string | null
  cityId?: number | null
  cityName?: string | null
  status?: string | null
  statusLabel?: string | null
  rejectionReason?: string | null
  lastModeratedAt?: string | null
  lastBumpedAt?: string | null
  isPublic?: boolean | null
  canEdit?: boolean | null
  canResubmit?: boolean | null
  activePromotionTypes?: string[] | null
  activePromotions?: ListingPromotionSummary[] | null
  canPromote?: boolean | null
  contact?: ListingContact | null
  images?: ListingImage[] | null
  statusHistory?: ListingStatusHistoryItem[] | null
}

export type ListingStatusHistoryItem = {
  id?: number
  listingId?: number
  oldStatus?: string | null
  newStatus?: string | null
  reason?: string | null
  note?: string | null
  changedByUserId?: number | null
  changedAt?: string | null
}

export type ListingMutationPayload = {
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
  fitments?: ListingFitmentInput[]
  oemCode?: string
  alternativeCode?: string
  contactName?: string
  contactPhone: string
  contactWhatsApp?: string
  contactEmail?: string
  imageUrls?: string[]
  mainImageUrl?: string
}

export type ListingMutationResult = {
  id?: number
  slug?: string | null
}

export type ListingStatusChangeResult = {
  listingId?: number
  status?: string | null
  changedAt?: string | null
}

export type ListingImageUploadResult = {
  url: string
  fileName?: string | null
  originalFileName?: string | null
  contentType?: string | null
  sizeBytes?: number | null
  scope?: string | null
}
