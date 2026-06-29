export type AdminLogType = "admin-actions" | "audit"

export type AdminLogItem = {
  id: number
  type?: AdminLogType
  action?: string | null
  actionCode?: string | null
  entityName?: string | null
  entityId?: number | null
  adminUserId?: number | null
  userId?: number | null
  ipAddress?: string | null
  userAgent?: string | null
  createdAt?: string | null
  description?: string | null
  oldValues?: string | null
  newValues?: string | null
  changedColumns?: string | null
}
