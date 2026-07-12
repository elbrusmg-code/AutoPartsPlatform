export type AdminUploadItem = {
  url: string
  fileName: string
  originalFileName: string
  contentType: string
  sizeBytes: number
  scope: string
  uploadedAt?: string
}

export type AdminUploadInventoryItem = {
  id: string
  sourceType: string
  url?: string | null
  publicId?: string | null
  fileName?: string | null
  contentType?: string | null
  sizeInBytes?: number | null
  relatedEntityType: string
  relatedEntityId: number
  relatedTitle?: string | null
  relatedSlug?: string | null
  ownerUserId?: number | null
  sellerProfileId?: number | null
  listingId?: number | null
  listingSlug?: string | null
  sellerSlug?: string | null
  partRequestId?: number | null
  sellerOfferId?: number | null
  createdAt?: string | null
  isDeleted?: boolean
  isActive?: boolean
  isPrivateMetadataOnly?: boolean
}

export type AdminUploadInventoryResponse = {
  items?: AdminUploadInventoryItem[]
  page?: number
  pageSize?: number
  totalCount?: number
  totalPages?: number
}

export type AdminUploadInventoryParams = {
  page?: number
  pageSize?: number
  sourceType?: string
  search?: string
}

export type AdminUploadOrphanItem = {
  scope: string
  relativePath: string
  publicUrl?: string | null
  fileName: string
  extension: string
  sizeInBytes?: number | null
  lastModified?: string | null
  reason: string
  privacyLevel: "public-safe" | "private-metadata-only" | string
}

export type AdminUploadOrphanResponse = {
  items?: AdminUploadOrphanItem[]
  page?: number
  pageSize?: number
  totalCount?: number
  totalPages?: number
  isAvailable?: boolean
  provider?: string
  message?: string | null
}

export type AdminUploadOrphanParams = {
  page?: number
  pageSize?: number
  scope?: string
}
