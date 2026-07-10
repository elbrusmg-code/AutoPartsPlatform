import axios, { AxiosError, type InternalAxiosRequestConfig } from "axios"

import { getLanguageSnapshot } from "@/features/language/store"
import { clearAccessToken, clearLegacyTokenStorage } from "@/lib/token-storage"
import { getApiBaseUrl } from "@/lib/runtime-config"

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
const tooManyAttemptsMessage = "Çox cəhd edildi, bir az sonra yenidən yoxlayın."
let refreshPromise: Promise<unknown> | null = null

export const apiClient = axios.create({
  baseURL: getApiBaseUrl(),
  withCredentials: true,
  headers: {
    Accept: "application/json",
    "Content-Type": "application/json",
  },
})

apiClient.interceptors.request.use((config) => {
  clearLegacyTokenStorage()
  config.headers.set("Accept-Language", getLanguageSnapshot())

  if (isUnsafeMethod(config.method)) {
    const xsrfToken = getCookie(xsrfCookieName)
    if (xsrfToken) {
      config.headers.set(xsrfHeaderName, xsrfToken)
    }
  }

  return config
})

// Auth endpoints must never trigger the refresh flow. `/auth/me` in particular
// is called on every public page load to detect the guest state; refreshing on
// its 401 caused a guest console spam (`/auth/refresh` 400/429).
function isAuthEndpoint(url?: string) {
  if (!url) {
    return false
  }

  return (
    url.includes("/api/auth/me") ||
    url.includes("/api/auth/login") ||
    url.includes("/api/auth/register") ||
    url.includes("/api/auth/refresh") ||
    url.includes("/api/auth/logout")
  )
}

apiClient.interceptors.response.use(
  (response) => response,
  async (error: AxiosError<ApiEnvelope<unknown>>) => {
    const originalRequest = error.config as RetryableRequestConfig | undefined

    if (
      error.response?.status === 401 &&
      originalRequest &&
      !originalRequest._retry &&
      !isAuthEndpoint(originalRequest.url)
    ) {
      originalRequest._retry = true

      try {
        refreshPromise ??= apiClient
          .post("/api/auth/refresh", {})
          .finally(() => {
            refreshPromise = null
          })
        await refreshPromise
        return apiClient(originalRequest)
      } catch {
        handleUnauthorizedRedirect()
      }
    } else if (
      error.response?.status === 401 &&
      !isAuthEndpoint(originalRequest?.url)
    ) {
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
    if (error.response?.status === 429) {
      return tooManyAttemptsMessage
    }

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

  const pathname = window.location.pathname

  // Only the seller dashboard (`/seller`, `/seller/...`) is protected. The
  // public seller directory/detail lives under `/sellers` and must stay
  // guest-accessible, so match the dashboard exactly rather than by prefix.
  const isSellerDashboard =
    pathname === "/seller" || pathname.startsWith("/seller/")

  if (pathname.startsWith("/admin") && pathname !== "/admin/login") {
    window.location.assign("/admin/login")
  } else if (pathname.startsWith("/account") || isSellerDashboard) {
    window.location.assign(`/login?returnUrl=${encodeURIComponent(pathname)}`)
  }
}
