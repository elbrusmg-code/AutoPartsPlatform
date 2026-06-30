export type PublicAuthUser = {
  id?: number
  email?: string | null
  fullName?: string | null
  firstName?: string | null
  lastName?: string | null
  phoneNumber?: string | null
  role?: string | null
  userRole?: string | null
  isActive?: boolean
  createdAt?: string | null
}

export type LoginPayload = {
  email: string
  password: string
}

export type BackendLoginPayload = {
  login: string
  password: string
}

export type RegisterPayload = {
  firstName?: string
  lastName?: string
  fullName?: string
  email: string
  phoneNumber?: string
  password: string
  confirmPassword?: string
}

export type BackendRegisterPayload = {
  fullName: string
  email?: string
  phoneNumber?: string
  password: string
}

export type PublicAuthToken = {
  accessToken?: string
  accessTokenExpiresAt?: string
  refreshToken?: string
  refreshTokenExpiresAt?: string
}

export type PublicAuthResponse = {
  user?: PublicAuthUser
  tokens?: PublicAuthToken
  accessToken?: string
  refreshToken?: string
}
