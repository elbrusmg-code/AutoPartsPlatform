import axios, { AxiosError } from "axios"

import { clearAccessToken, getAccessToken } from "@/lib/token-storage"

export type ApiEnvelope<T> = {
  success?: boolean
  message?: string
  data?: T
  errors?: Record<string, string[]>
}

export const apiClient = axios.create({
  baseURL: process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5000",
  headers: {
    Accept: "application/json",
    "Content-Type": "application/json",
  },
})

apiClient.interceptors.request.use((config) => {
  const token = getAccessToken()

  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }

  return config
})

apiClient.interceptors.response.use(
  (response) => response,
  (error: AxiosError<ApiEnvelope<unknown>>) => {
    if (error.response?.status === 401 && typeof window !== "undefined") {
      clearAccessToken()

      if (window.location.pathname !== "/admin/login") {
        window.location.assign("/admin/login")
      }
    }

    return Promise.reject(error)
  }
)

export function unwrapApiResponse<T>(payload: T | ApiEnvelope<T>): T {
  if (
    payload &&
    typeof payload === "object" &&
    "data" in payload &&
    (("success" in payload && typeof payload.success === "boolean") ||
      "message" in payload)
  ) {
    return (payload as ApiEnvelope<T>).data as T
  }

  return payload as T
}

export function getApiErrorMessage(error: unknown) {
  if (axios.isAxiosError<ApiEnvelope<unknown>>(error)) {
    return (
      error.response?.data?.message ??
      error.message ??
      "Sorğu yerinə yetirilə bilmədi."
    )
  }

  if (error instanceof Error) {
    return error.message
  }

  return "Sorğu yerinə yetirilə bilmədi."
}
