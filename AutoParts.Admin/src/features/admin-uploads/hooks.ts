import { useMutation } from "@tanstack/react-query"
import { useQuery } from "@tanstack/react-query"

import { getAdminUploadInventory, uploadAdminFiles } from "./api"
import type { AdminUploadInventoryParams } from "./types"

export const adminUploadKeys = {
  all: ["admin-uploads"] as const,
  inventory: (params: AdminUploadInventoryParams) =>
    ["admin-uploads", "inventory", params] as const,
}

export function useAdminUploadInventory(params: AdminUploadInventoryParams) {
  return useQuery({
    queryKey: adminUploadKeys.inventory(params),
    queryFn: () => getAdminUploadInventory(params),
  })
}

export function useUploadAdminFiles() {
  return useMutation({
    mutationFn: (files: File[]) => uploadAdminFiles(files),
  })
}
