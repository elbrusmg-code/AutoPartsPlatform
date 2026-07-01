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
  partCategoryId?: number | null
  partCategoryName?: string | null
  partSubCategoryId?: number | null
  partSubCategoryName?: string | null
  cityId?: number | null
  cityName?: string | null
  status?: string | null
  contact?: ListingContact | null
  images?: ListingImage[] | null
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

export type ListingImageUploadResult = {
  url: string
  fileName?: string | null
  originalFileName?: string | null
  contentType?: string | null
  sizeBytes?: number | null
  scope?: string | null
}
