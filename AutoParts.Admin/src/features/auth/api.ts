import { apiClient, unwrapApiResponse } from "@/lib/api-client"
import { clearAccessToken } from "@/lib/token-storage"

import type {
  AdminUserDto,
  AuthResponseDto,
  BackendLoginRequest,
  LoginRequest,
} from "./types"

export async function loginAdmin(request: LoginRequest) {
  const backendRequest: BackendLoginRequest = {
    login: request.email,
    password: request.password,
  }

  const response = await apiClient.post<AuthResponseDto | { data: AuthResponseDto }>(
    "/api/auth/login",
    backendRequest
  )

  return unwrapApiResponse<AuthResponseDto>(response.data)
}

export async function getCurrentAdmin() {
  const response = await apiClient.get<AdminUserDto | { data: AdminUserDto }>(
    "/api/auth/me"
  )

  return unwrapApiResponse<AdminUserDto>(response.data)
}

export async function logoutAdmin(refreshToken = "") {
  try {
    await apiClient.post("/api/auth/logout", { refreshToken })
  } finally {
    clearAccessToken()
  }
}
