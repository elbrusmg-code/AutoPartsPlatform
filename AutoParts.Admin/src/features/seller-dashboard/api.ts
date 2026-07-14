import axios from "axios"

import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  SellerDashboardProfile,
  CreateSellerListingPayload,
  SellerDashboardWorkingHour,
  SellerImageUploadResult,
  ListingImageUploadResult,
  SellerListingMutationResult,
  SellerListingItem,
  SellerListingsParams,
  SellerListingsResponse,
  UpdateSellerStoreProfilePayload,
  UpdateSellerWorkingHoursPayload,
} from "./types"

export async function getSellerDashboardProfile(): Promise<SellerDashboardProfile | null> {
  try {
    const response = await apiClient.get<
      SellerDashboardProfile | { data: SellerDashboardProfile }
    >("/api/my/seller-profile")

    return unwrapApiResponse<SellerDashboardProfile>(response.data) ?? null
  } catch (error) {
    if (axios.isAxiosError(error)) {
      const status = error.response?.status
      if (status === 400 || status === 401 || status === 404) {
        return null
      }
    }

    throw error
  }
}

/**
 * Updates the seller store profile and returns the FRESH full profile so the
 * caller can `setQueryData` immediately (Stage 21B). This avoids the stale
 * refetch race that previously made city/profile-type look empty after save.
 */
export async function updateSellerStoreProfile(
  id: number,
  payload: UpdateSellerStoreProfilePayload
): Promise<SellerDashboardProfile> {
  const response = await apiClient.put<
    SellerDashboardProfile | { data: SellerDashboardProfile }
  >(`/api/my/seller-profile/${id}`, toStoreProfileRequest(payload))

  return unwrapApiResponse<SellerDashboardProfile>(response.data)
}

export async function getSellerWorkingHours(
  sellerProfileId: number
): Promise<SellerDashboardWorkingHour[]> {
  const response = await apiClient.get<
    SellerDashboardWorkingHour[] | { data: SellerDashboardWorkingHour[] }
  >(`/api/my/seller-profile/${sellerProfileId}/working-hours`)

  return unwrapApiResponse<SellerDashboardWorkingHour[]>(response.data) ?? []
}

export async function updateSellerWorkingHours(
  sellerProfileId: number,
  payload: UpdateSellerWorkingHoursPayload
): Promise<SellerDashboardWorkingHour[]> {
  const response = await apiClient.put<
    SellerDashboardWorkingHour[] | { data: SellerDashboardWorkingHour[] }
  >(
    `/api/my/seller-profile/${sellerProfileId}/working-hours`,
    toWorkingHoursRequest(payload)
  )

  return unwrapApiResponse<SellerDashboardWorkingHour[]>(response.data) ?? []
}

export async function getMySellerListings(
  params: SellerListingsParams = {}
): Promise<SellerListingsResponse> {
  const response = await apiClient.get<
    | SellerListingItem[]
    | SellerListingsResponse
    | { data: SellerListingItem[] | SellerListingsResponse }
  >("/api/my/listings", {
    params: {
      take: params.take,
      page: params.page,
      pageSize: params.pageSize,
      status: params.status || undefined,
    },
  })

  const data = unwrapApiResponse<SellerListingItem[] | SellerListingsResponse>(
    response.data
  )

  if (Array.isArray(data)) {
    return {
      items: data,
      totalCount: data.length,
      page: 1,
      pageSize: data.length,
    }
  }

  return data ?? { items: [] }
}

export async function createSellerListing(
  payload: CreateSellerListingPayload
) {
  const response = await apiClient.post<
    SellerListingMutationResult | { data: SellerListingMutationResult }
  >("/api/my/listings", toCreateListingRequest(payload))

  return unwrapApiResponse<SellerListingMutationResult>(response.data)
}

export async function createGuestListing(
  payload: CreateSellerListingPayload
) {
  const response = await apiClient.post<
    SellerListingMutationResult | { data: SellerListingMutationResult }
  >("/api/listings/guest", toCreateListingRequest(payload))

  return unwrapApiResponse<SellerListingMutationResult>(response.data)
}

export async function uploadListingImage(file: File) {
  const formData = new FormData()
  formData.append("file", file)

  const response = await apiClient.post<
    ListingImageUploadResult | { data: ListingImageUploadResult }
  >("/api/uploads/listing-images/single", formData, {
    headers: { "Content-Type": "multipart/form-data" },
  })

  return unwrapApiResponse<ListingImageUploadResult>(response.data)
}

export async function uploadListingImages(files: File[]) {
  const formData = new FormData()
  files.forEach((file) => formData.append("files", file))

  const response = await apiClient.post<
    ListingImageUploadResult[] | { data: ListingImageUploadResult[] }
  >("/api/uploads/listing-images/many", formData, {
    headers: { "Content-Type": "multipart/form-data" },
  })

  return unwrapApiResponse<ListingImageUploadResult[]>(response.data) ?? []
}

export async function uploadSellerStoreImage(
  scope: "seller-logos" | "seller-covers",
  file: File
) {
  const formData = new FormData()
  formData.append("file", file)

  const response = await apiClient.post<
    SellerImageUploadResult | { data: SellerImageUploadResult }
  >(`/api/uploads/${scope}/single`, formData, {
    headers: { "Content-Type": "multipart/form-data" },
  })

  return unwrapApiResponse<SellerImageUploadResult>(response.data)
}

export function resolveSellerDashboardStatus(
  profile: SellerDashboardProfile | null | undefined
) {
  return (profile?.status ?? "").trim().toLowerCase()
}

export function getSellerDashboardName(
  profile: SellerDashboardProfile | null | undefined
) {
  return (
    profile?.storeName ??
    profile?.displayName ??
    profile?.companyName ??
    profile?.name ??
    "Satıcı"
  )
}

export function getSellerStoreCoverUrl(
  profile: SellerDashboardProfile | null | undefined
) {
  return profile?.coverUrl ?? profile?.bannerUrl ?? null
}

export function getSellerDashboardWhatsapp(
  profile: SellerDashboardProfile | null | undefined
) {
  return profile?.whatsappNumber ?? profile?.whatsAppNumber ?? null
}

function toStoreProfileRequest(payload: UpdateSellerStoreProfilePayload) {
  return {
    name: payload.storeName.trim(),
    sellerProfileTypeId: payload.sellerProfileTypeId,
    cityId: payload.cityId,
    phoneNumber: emptyToUndefined(payload.phoneNumber),
    whatsAppNumber: emptyToUndefined(payload.whatsappNumber),
    email: emptyToUndefined(payload.email),
    address: emptyToUndefined(payload.address),
    description: emptyToUndefined(payload.description),
    websiteUrl: emptyToUndefined(payload.websiteUrl),
    instagramUrl: emptyToUndefined(payload.instagramUrl),
    facebookUrl: emptyToUndefined(payload.facebookUrl),
    tikTokUrl: emptyToUndefined(payload.tikTokUrl),
    latitude: payload.latitude ?? null,
    longitude: payload.longitude ?? null,
    logoUrl: emptyToUndefined(payload.logoUrl),
    bannerUrl: emptyToUndefined(payload.coverUrl),
    brandIds: payload.brandIds ?? [],
  }
}

function toWorkingHoursRequest(payload: UpdateSellerWorkingHoursPayload) {
  return {
    workingHours: payload.workingHours.map((row) => ({
      dayOfWeek: row.dayOfWeek,
      isClosed: row.isClosed,
      opensAt: row.isClosed
        ? null
        : normalizeTimeString(row.opensAt),
      closesAt: row.isClosed
        ? null
        : normalizeTimeString(row.closesAt),
    })),
  }
}

// Backend TimeSpan? deserializes from "HH:mm" or "HH:mm:ss". Send "HH:mm:ss"
// to be explicit and avoid ambiguity.
function normalizeTimeString(value?: string | null): string | null {
  const trimmed = value?.trim()
  if (!trimmed) {
    return null
  }

  const match = trimmed.match(/^(\d{1,2}):(\d{2})(?::(\d{2}))?$/)
  if (!match) {
    return null
  }

  const hh = match[1].padStart(2, "0")
  const mm = match[2]
  const ss = match[3] ?? "00"
  return `${hh}:${mm}:${ss}`
}

function toCreateListingRequest(payload: CreateSellerListingPayload) {
  const imageUrls = payload.imageUrls ?? []
  const mainImageUrl = payload.mainImageUrl ?? imageUrls[0]
  const orderedImageUrls = [
    ...(mainImageUrl ? [mainImageUrl] : []),
    ...imageUrls.filter((url) => url && url !== mainImageUrl),
  ]

  return {
    sellerProfileId: payload.sellerProfileId,
    title: payload.title.trim(),
    partName: payload.partName.trim(),
    description: payload.description?.trim(),
    price: payload.price,
    currencyId: payload.currencyId,
    cityId: payload.cityId,
    partCategoryId: payload.partCategoryId,
    partSubCategoryId: payload.partSubCategoryId,
    brandId: payload.brandId,
    carModelId: payload.carModelId,
    carGenerationId: payload.carGenerationId,
    bodyCodeId: payload.bodyCodeId,
    engineCodeId: payload.engineCodeId,
    yearFrom: payload.yearFrom,
    yearTo: payload.yearTo,
    fitments: payload.fitments,
    oemCode: payload.oemCode?.trim(),
    alternativeCode: payload.alternativeCode?.trim(),
    contact: {
      contactName: payload.contactName?.trim(),
      phoneNumber: payload.contactPhone.trim(),
      whatsAppNumber: payload.contactWhatsApp?.trim(),
      email: payload.contactEmail?.trim(),
      showPhone: true,
      showWhatsApp: Boolean(payload.contactWhatsApp?.trim()),
    },
    images: orderedImageUrls.map((url, index) => ({
      imageUrl: url,
      altText: payload.title.trim(),
      isMain: index === 0,
      displayOrder: index,
    })),
  }
}

function emptyToUndefined(value?: string | null) {
  if (value === undefined || value === null) {
    return undefined
  }

  const trimmed = value.trim()
  return trimmed.length > 0 ? trimmed : undefined
}
