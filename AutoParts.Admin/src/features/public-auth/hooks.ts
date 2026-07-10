"use client"

import { useMutation, useQuery } from "@tanstack/react-query"

import {
  getCurrentUser,
  loginCustomer,
  logoutCustomer,
  registerCustomer,
} from "./api"

export function useLoginCustomer() {
  return useMutation({
    mutationFn: loginCustomer,
    retry: false,
  })
}

export function useRegisterCustomer() {
  return useMutation({
    mutationFn: registerCustomer,
  })
}

export function useLogoutCustomer() {
  return useMutation({
    mutationFn: logoutCustomer,
  })
}

export function useCurrentUser(enabled = true) {
  return useQuery({
    queryKey: ["public-auth", "me"],
    queryFn: getCurrentUser,
    enabled,
    retry: false,
    staleTime: 60_000,
  })
}

export function useHasAccessToken() {
  const currentUserQuery = useCurrentUser(true)
  return Boolean(currentUserQuery.data)
}
