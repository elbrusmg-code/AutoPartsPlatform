import { useMutation } from "@tanstack/react-query"

import { uploadAdminFiles } from "./api"

export function useUploadAdminFiles() {
  return useMutation({
    mutationFn: (files: File[]) => uploadAdminFiles(files),
  })
}
