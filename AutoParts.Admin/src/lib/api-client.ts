import axios, { AxiosError, type InternalAxiosRequestConfig } from "axios"

import { clearAccessToken, clearLegacyTokenStorage } from "@/lib/token-storage"

export type ApiEnvelope<T> = {
  success?: boolean
  message?: string
  data?: T
  errors?: Record<string, string[]>
}

type RetryableRequestConfig = InternalAxiosRequestConfig & {
  _retry?: boolean
}

const xsrfCookieName = "XSRF-TOKEN"
const xsrfHeaderName = "X-XSRF-TOKEN"

export const apiClient = axios.create({
  baseURL: process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5000",
  withCredentials: true,
  headers: {
    Accept: "application/json",
    "Content-Type": "application/json",
  },
})

apiClient.interceptors.request.use((config) => {
  clearLegacyTokenStorage()

  if (isUnsafeMethod(config.method)) {
    const xsrfToken = getCookie(xsrfCookieName)
    if (xsrfToken) {
      config.headers.set(xsrfHeaderName, xsrfToken)
    }
  }

  return config
})

apiClient.interceptors.response.use(
  (response) => response,
  async (error: AxiosError<ApiEnvelope<unknown>>) => {
    const originalRequest = error.config as RetryableRequestConfig | undefined

    if (
      error.response?.status === 401 &&
      originalRequest &&
      !originalRequest._retry &&
      !originalRequest.url?.includes("/api/auth/login") &&
      !originalRequest.url?.includes("/api/auth/refresh") &&
      !originalRequest.url?.includes("/api/auth/logout")
    ) {
      originalRequest._retry = true

      try {
        await apiClient.post("/api/auth/refresh", {})
        return apiClient(originalRequest)
      } catch {
        handleUnauthorizedRedirect()
      }
    } else if (error.response?.status === 401) {
      handleUnauthorizedRedirect()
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

function isUnsafeMethod(method?: string) {
  const normalized = method?.toUpperCase() ?? "GET"
  return !["GET", "HEAD", "OPTIONS"].includes(normalized)
}

function getCookie(name: string) {
  if (typeof document === "undefined") {
    return null
  }

  const cookie = document.cookie
    .split("; ")
    .find((item) => item.startsWith(`${name}=`))

  return cookie ? decodeURIComponent(cookie.split("=").slice(1).join("=")) : null
}

function handleUnauthorizedRedirect() {
  clearAccessToken()

  if (typeof window === "undefined") {
    return
  }

  if (
    window.location.pathname.startsWith("/admin") &&
    window.location.pathname !== "/admin/login"
  ) {
    window.location.assign("/admin/login")
  } else if (
    window.location.pathname.startsWith("/account") ||
    window.location.pathname.startsWith("/seller")
  ) {
    const returnUrl = window.location.pathname
    window.location.assign(`/login?returnUrl=${encodeURIComponent(returnUrl)}`)
  }
}
