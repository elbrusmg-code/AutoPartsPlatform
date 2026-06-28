export type AdminUserListItem = {
  id: number
  fullName?: string | null
  email?: string | null
  phoneNumber?: string | null
  role?: string | null
  isActive?: boolean
  isBanned?: boolean
  isBlocked?: boolean
  createdAt?: string
  lastLoginAt?: string | null
}

export type AdminUserActivityLog = {
  id?: number
  action?: string | null
  ipAddress?: string | null
  userAgent?: string | null
  createdAt?: string
}

export type AdminUserDetail = AdminUserListItem & {
  banReason?: string | null
  bannedAt?: string | null
  recentActivityLogs?: AdminUserActivityLog[]
  activityLogs?: AdminUserActivityLog[]
}

export type AdminUserMutationResult = {
  userId: number
  role?: string | null
  isActive?: boolean
  isBanned?: boolean
  isBlocked?: boolean
}

export type ChangeUserBlockStatusPayload = {
  isBanned: boolean
  reason?: string
}

export const adminUserRoles = ["Customer", "Seller", "Admin", "SuperAdmin"] as const

export type AdminUserRole = (typeof adminUserRoles)[number]
