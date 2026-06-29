import { useQuery } from "@tanstack/react-query"

import {
  getLatestSellers,
  getSellerDetailById,
  getSellerDetailBySlug,
} from "./api"

export function useLatestSellers(take = 4) {
  return useQuery({
    queryKey: ["public-sellers", "latest", take],
    queryFn: () => getLatestSellers(take),
  })
}

export function useSellerDetailBySlug(slug: string) {
  return useQuery({
    queryKey: ["public-sellers", "detail", "slug", slug],
    queryFn: () => getSellerDetailBySlug(slug),
    enabled: Boolean(slug),
  })
}

export function useSellerDetailById(id?: number) {
  return useQuery({
    queryKey: ["public-sellers", "detail", "id", id],
    queryFn: () => getSellerDetailById(id as number),
    enabled: typeof id === "number" && !Number.isNaN(id),
  })
}
