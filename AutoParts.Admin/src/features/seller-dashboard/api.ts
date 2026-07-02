import axios from "axios"

import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  SellerDashboardProfile,
  CreateSellerListingPayload,
  ListingImageUploadResult,
  SellerListingMutationResult,
  SellerListingItem,
  SellerListingsParams,
  SellerListingsResponse,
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
