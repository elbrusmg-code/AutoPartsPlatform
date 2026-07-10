import axios from "axios"

import { apiClient, getApiErrorMessage, unwrapApiResponse } from "@/lib/api-client"
import { clearAccessToken } from "@/lib/token-storage"

import type {
  BackendLoginPayload,
  BackendRegisterPayload,
  LoginPayload,
  PublicAuthResponse,
  PublicAuthUser,
  RegisterPayload,
} from "./types"

export async function loginCustomer(payload: LoginPayload) {
  const backendPayload: BackendLoginPayload = {
    login: payload.email,
    password: payload.password,
  }

  const response = await apiClient.post<
    PublicAuthResponse | { data: PublicAuthResponse }
  >("/api/auth/login", backendPayload)

  return unwrapApiResponse<PublicAuthResponse>(response.data)
}

export async function registerCustomer(payload: RegisterPayload) {
  const backendPayload: BackendRegisterPayload = {
    fullName: getFullName(payload),
    email: payload.email,
    phoneNumber: payload.phoneNumber || undefined,
    password: payload.password,
  }

  const response = await apiClient.post<
    PublicAuthResponse | { data: PublicAuthResponse }
  >("/api/auth/register", backendPayload)

  return unwrapApiResponse<PublicAuthResponse>(response.data)
}

export async function logoutCustomer(refreshToken = "") {
  try {
    await apiClient.post("/api/auth/logout", { refreshToken })
  } finally {
    clearAccessToken()
  }
}

export async function getCurrentUser() {
  // Guests hitting a public page will receive 401 from /auth/me. That is the
  // expected "not logged in" state, so normalize it to `null` instead of
  // throwing — throwing would trip TanStack Query's error state and produce
  // console noise on every public visit.
  try {
    const response = await apiClient.get<
      PublicAuthUser | { data: PublicAuthUser }
    >("/api/auth/me")

    return unwrapApiResponse<PublicAuthUser>(response.data)
  } catch (error) {
    if (axios.isAxiosError(error) && error.response?.status === 401) {
      return null
    }

    throw error
  }
}

export function getAuthAccessToken(response?: PublicAuthResponse | null) {
  void response
  return null
}

export function isAdminRole(role?: string | null) {
  return role === "Admin" || role === "SuperAdmin"
}

export function getUserRole(user?: PublicAuthUser | null) {
  return user?.role ?? user?.userRole ?? null
}

export function getFriendlyAuthError(error: unknown, fallback: string) {
  if (axios.isAxiosError(error) && !error.response) {
    return "Serverlə əlaqə alınmadı. Bir az sonra yenidən cəhd edin."
  }

  if (axios.isAxiosError(error) && error.response?.status === 429) {
    return getApiErrorMessage(error)
  }

  return fallback
}

function getFullName(payload: RegisterPayload) {
  const explicitName = payload.fullName?.trim()

  if (explicitName) {
    return explicitName
  }

  return [payload.firstName, payload.lastName]
    .map((item) => item?.trim())
    .filter(Boolean)
    .join(" ")
}
