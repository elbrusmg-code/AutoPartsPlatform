"use client"

import { useQuery } from "@tanstack/react-query"

import {
  getPublicPartRequestDetail,
  getPublicPartRequests,
} from "./api"
import type { PublicPartRequestParams } from "./types"

export const publicRequestKeys = {
  root: ["public-requests"] as const,
  list: (params: PublicPartRequestParams = {}) =>
    ["public-requests", "list", params] as const,
  detail: (id?: number) => ["public-requests", "detail", id] as const,
}

export function usePublicPartRequests(params: PublicPartRequestParams = {}) {
  return useQuery({
    queryKey: publicRequestKeys.list(params),
    queryFn: () => getPublicPartRequests(params),
    staleTime: 30_000,
  })
}

export function usePublicPartRequestDetail(id?: number) {
  return useQuery({
    queryKey: publicRequestKeys.detail(id),
    queryFn: () => getPublicPartRequestDetail(id as number),
    enabled: typeof id === "number" && id > 0,
    staleTime: 30_000,
  })
}
