import { useMutation } from "@tanstack/react-query"
import { useQuery } from "@tanstack/react-query"

import { getAdminUploadInventory, getAdminUploadOrphans, uploadAdminFiles } from "./api"
import type { AdminUploadInventoryParams, AdminUploadOrphanParams } from "./types"

export const adminUploadKeys = {
  all: ["admin-uploads"] as const,
  inventory: (params: AdminUploadInventoryParams) =>
    ["admin-uploads", "inventory", params] as const,
  orphans: (params: AdminUploadOrphanParams) =>
    ["admin-uploads", "orphans", params] as const,
}

export function useAdminUploadInventory(params: AdminUploadInventoryParams) {
  return useQuery({
    queryKey: adminUploadKeys.inventory(params),
    queryFn: () => getAdminUploadInventory(params),
  })
}

export function useAdminUploadOrphans(params: AdminUploadOrphanParams) {
  return useQuery({
    queryKey: adminUploadKeys.orphans(params),
    queryFn: () => getAdminUploadOrphans(params),
  })
}

export function useUploadAdminFiles() {
  return useMutation({
    mutationFn: (files: File[]) => uploadAdminFiles(files),
  })
}
