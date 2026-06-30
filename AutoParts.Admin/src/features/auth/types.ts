export type LoginRequest = {
  email: string
  password: string
}

export type BackendLoginRequest = {
  login: string
  password: string
}

export type AuthTokenDto = {
  accessToken?: string
  accessTokenExpiresAt?: string
  refreshToken?: string
  refreshTokenExpiresAt?: string
}

export type AdminUserDto = {
  id: number
  fullName?: string
  email?: string | null
  phoneNumber?: string | null
  role?: string
  isActive?: boolean
  createdAt?: string
}

export type AuthResponseDto = {
  user: AdminUserDto
  tokens?: AuthTokenDto
  accessTokenExpiresAt?: string
  refreshTokenExpiresAt?: string
}
