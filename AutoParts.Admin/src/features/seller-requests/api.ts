import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  CreateSellerOfferPayload,
  SellerOffer,
  SellerOfferImageUploadResult,
  SellerOfferMutationResult,
  SellerOpenPartRequest,
} from "./types"

export async function getOpenPartRequests(params: { take?: number } = {}) {
  const response = await apiClient.get<
    SellerOpenPartRequest[] | { data: SellerOpenPartRequest[] }
  >("/api/part-requests/open", {
    params: {
      take: params.take ?? 50,
    },
  })

  return unwrapApiResponse<SellerOpenPartRequest[]>(response.data) ?? []
}

export async function getSellerPartRequestDetail(id: number) {
  const response = await apiClient.get<
    SellerOpenPartRequest | { data: SellerOpenPartRequest }
  >(`/api/part-requests/${id}`)

  return unwrapApiResponse<SellerOpenPartRequest>(response.data)
}

export async function getRequestOffers(partRequestId: number) {
  const response = await apiClient.get<
    SellerOffer[] | { data: SellerOffer[] }
  >(`/api/part-requests/${partRequestId}/offers`)

  return unwrapApiResponse<SellerOffer[]>(response.data) ?? []
}

export async function createSellerOffer(
  partRequestId: number,
  payload: CreateSellerOfferPayload
) {
  const response = await apiClient.post<
    SellerOfferMutationResult | { data: SellerOfferMutationResult }
  >(`/api/part-requests/${partRequestId}/offers`, toCreateOfferRequest(payload))

  return unwrapApiResponse<SellerOfferMutationResult>(response.data)
}

export async function uploadSellerOfferImages(files: File[]) {
  const formData = new FormData()
  files.forEach((file) => formData.append("files", file))

  const response = await apiClient.post<
    SellerOfferImageUploadResult[] | { data: SellerOfferImageUploadResult[] }
  >("/api/uploads/seller-offer-images/many", formData, {
    headers: { "Content-Type": "multipart/form-data" },
  })

  return unwrapApiResponse<SellerOfferImageUploadResult[]>(response.data) ?? []
}

function toCreateOfferRequest(payload: CreateSellerOfferPayload) {
  return {
    sellerProfileId: payload.sellerProfileId,
    price: payload.price,
    currencyId: payload.currencyId,
    message: payload.message?.trim(),
    deliveryNote: payload.deliveryNote?.trim(),
    images: (payload.imageUrls ?? []).map((url, index) => ({
      imageUrl: url,
      altText: payload.message?.trim() || "Seller offer",
      displayOrder: index,
    })),
  }
}
