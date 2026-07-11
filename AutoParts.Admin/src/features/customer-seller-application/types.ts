export type SellerApplicationStatus =
  | "none"
  | "pending"
  | "approved"
  | "rejected"
  | "blocked"
  | "unknown"

export type MySellerProfile = {
  id?: number
  sellerProfileId?: number
  slug?: string | null
  displayName?: string | null
  storeName?: string | null
  companyName?: string | null
  name?: string | null
  profileType?: string | null
  sellerProfileTypeId?: number | null
  sellerTypeName?: string | null
  status?: string | null
  isActive?: boolean | null
  cityId?: number | null
  cityName?: string | null
  phoneNumber?: string | null
  whatsappNumber?: string | null
  whatsAppNumber?: string | null
  email?: string | null
  address?: string | null
  description?: string | null
  latitude?: number | null
  longitude?: number | null
  logoUrl?: string | null
  coverUrl?: string | null
  bannerUrl?: string | null
  rejectionReason?: string | null
  createdAt?: string | null
  updatedAt?: string | null
}

export type SellerApplicationPayload = {
  displayName?: string
  storeName?: string
  companyName?: string
  profileType?: string
  sellerProfileTypeId?: number
  cityId?: number
  phoneNumber?: string
  whatsappNumber?: string
  email?: string
  address?: string
  description?: string
  logoUrl?: string
  coverUrl?: string
}

export type SellerProfileTypeOption = {
  id: number
  code: string
  name: string
  displayOrder?: number | null
}

export type SellerMutationResult = {
  id?: number
  slug?: string | null
}

export type SellerImageUploadResult = {
  url: string
  scope?: string | null
}
