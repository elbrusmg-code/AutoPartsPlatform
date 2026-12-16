"use client"

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import {
  getCurrentUser,
  loginCustomer,
  logoutCustomer,
  registerCustomer,
} from "./api"
import { stopAllRealtimeConnections } from "@/features/realtime/connection-manager"

export const publicAuthKeys = {
  all: ["public-auth"] as const,
  me: ["public-auth", "me"] as const,
}

export function useLoginCustomer() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: loginCustomer,
    retry: false,
    onSuccess: (session) => {
      if (session.user) {
        queryClient.setQueryData(publicAuthKeys.me, session.user)
      }
      void queryClient.invalidateQueries({ queryKey: publicAuthKeys.me })
    },
  })
}

export function useRegisterCustomer() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: registerCustomer,
    onSuccess: (session) => {
      if (session.user) {
        queryClient.setQueryData(publicAuthKeys.me, session.user)
      }
      void queryClient.invalidateQueries({ queryKey: publicAuthKeys.me })
    },
  })
}

export function useLogoutCustomer() {
  const queryClient = useQueryClient()

  return useMutation<void, unknown, string>({
    mutationFn: async (refreshToken = "") => {
      await stopAllRealtimeConnections()
      await logoutCustomer(refreshToken)
    },
    onMutate: async () => {
      await queryClient.cancelQueries({ queryKey: publicAuthKeys.all })
      queryClient.setQueryData(publicAuthKeys.me, null)
    },
    onSettled: () => {
      queryClient.removeQueries({ queryKey: ["notifications"] })
      queryClient.removeQueries({ queryKey: ["messaging"] })
    },
  })
}

export function useCurrentUser(enabled = true) {
  return useQuery({
    queryKey: publicAuthKeys.me,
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
