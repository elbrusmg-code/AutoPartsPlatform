import { useMutation, useQuery } from "@tanstack/react-query"

import { getCurrentAdmin, loginAdmin, logoutAdmin } from "./api"

export function useLoginAdmin() {
  return useMutation({
    mutationFn: loginAdmin,
    retry: false,
  })
}

export function useCurrentAdmin(enabled: boolean) {
  return useQuery({
    queryKey: ["auth", "me"],
    queryFn: getCurrentAdmin,
    enabled,
    retry: false,
  })
}

export function useLogoutAdmin() {
  return useMutation({
    mutationFn: logoutAdmin,
  })
}
