import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type { BlockedKeyword, SaveBlockedKeywordRequest } from "./types"

function unwrap<T>(data: unknown, fallback: T): T {
  const value = unwrapApiResponse<T>(data as never)
  return (value ?? fallback) as T
}

export async function getBlockedKeywords() {
  const response = await apiClient.get("/api/admin/blocked-keywords")
  return unwrap<BlockedKeyword[]>(response.data, [])
}

export async function createBlockedKeyword(payload: SaveBlockedKeywordRequest) {
  const response = await apiClient.post("/api/admin/blocked-keywords", payload)
  return unwrapApiResponse<BlockedKeyword>(response.data as never)
}

export async function updateBlockedKeyword(id: number, payload: SaveBlockedKeywordRequest) {
  const response = await apiClient.put(`/api/admin/blocked-keywords/${id}`, payload)
  return unwrapApiResponse<BlockedKeyword>(response.data as never)
}

export async function deleteBlockedKeyword(id: number) {
  const response = await apiClient.delete(`/api/admin/blocked-keywords/${id}`)
  return unwrapApiResponse<boolean>(response.data as never)
}
