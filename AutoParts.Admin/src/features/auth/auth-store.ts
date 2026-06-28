import type { AdminUserDto } from "./types"

let currentAdmin: AdminUserDto | null = null

export function getCurrentAdminSnapshot() {
  return currentAdmin
}

export function setCurrentAdminSnapshot(admin: AdminUserDto | null) {
  currentAdmin = admin
}
