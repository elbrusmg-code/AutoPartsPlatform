import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  ListingImageUploadResult,
  ListingMutationPayload,
  ListingMutationResult,
  ListingStatusChangeResult,
  MyListingDetail,
} from "./types"

export async function getMyListingDetail(id: number) {
  const response = await apiClient.get<
    MyListingDetail | { data: MyListingDetail }
  >(`/api/my/listings/${id}`)

  return unwrapApiResponse<MyListingDetail>(response.data)
}

export async function createMyListing(payload: ListingMutationPayload) {
  const response = await apiClient.post<
    ListingMutationResult | { data: ListingMutationResult }
  >("/api/my/listings", toListingRequest(payload, true))

  return unwrapApiResponse<ListingMutationResult>(response.data)
}

export async function createGuestListing(payload: ListingMutationPayload) {
  const response = await apiClient.post<
    ListingMutationResult | { data: ListingMutationResult }
  >("/api/listings/guest", toListingRequest(payload, true))

  return unwrapApiResponse<ListingMutationResult>(response.data)
}

export async function updateMyListing(
  id: number,
  payload: ListingMutationPayload
) {
  const response = await apiClient.put<
    ListingMutationResult | { data: ListingMutationResult }
  >(`/api/my/listings/${id}`, toListingRequest(payload, false))

  return unwrapApiResponse<ListingMutationResult>(response.data)
}

export async function resubmitMyListing(id: number) {
  const response = await apiClient.post<
    ListingStatusChangeResult | { data: ListingStatusChangeResult }
  >(`/api/my/listings/${id}/resubmit`)

  return unwrapApiResponse<ListingStatusChangeResult>(response.data)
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

function toListingRequest(
  payload: ListingMutationPayload,
  includeSellerProfileId: boolean
) {
  const imageUrls = payload.imageUrls ?? []
  const mainImageUrl = payload.mainImageUrl ?? imageUrls[0]
  const orderedImageUrls = [
    ...(mainImageUrl ? [mainImageUrl] : []),
    ...imageUrls.filter((url) => url && url !== mainImageUrl),
  ]

  return {
    sellerProfileId: includeSellerProfileId ? payload.sellerProfileId : undefined,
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
