export type AdminReportItem = {
  id: number
  reasonTypeName?: string | null
  reasonName?: string | null
  reasonCode?: string | null
  description?: string | null
  status?: string | null
  statusCode?: string | null
  targetType?: string | null
  targetId?: number | null
  reporterUserId?: number | null
  reporterName?: string | null
  reporterEmail?: string | null
  reporterPhoneNumber?: string | null
  updatedAt?: string | null
  createdAt?: string | null
}

export type AdminReportTargetContext = {
  targetType?: string | null
  targetId?: number | null
  title?: string | null
  slug?: string | null
  status?: string | null
  ownerUserId?: number | null
  sellerProfileId?: number | null
  sellerName?: string | null
  customerUserId?: number | null
  email?: string | null
  name?: string | null
  adminPath?: string | null
  publicPath?: string | null
  isPrivateContentRedacted?: boolean
  privacyNote?: string | null
}

export type AdminReportStatusHistory =
  | string
  | {
      id?: number
      oldStatus?: string | null
      newStatus?: string | null
      reason?: string | null
      changedAt?: string | null
      changedByUserId?: number | null
    }

export type AdminReportDetail = AdminReportItem & {
  statusHistory?: AdminReportStatusHistory[]
  adminNote?: string | null
  reviewNote?: string | null
  reviewedByUserId?: number | null
  reviewedAt?: string | null
  targetContext?: AdminReportTargetContext | null
}

export type ChangeReportStatusRequest = {
  status: string
  note?: string
}

export type GetPendingAdminReportsParams = {
  status?: string
  take?: number
}

export const reportStatusFilterOptions = [
  { value: "all", label: "Hamısı" },
  { value: "pending", label: "Gözləyir" },
  { value: "reviewing", label: "Baxılır" },
  { value: "resolved", label: "Həll edildi" },
  { value: "rejected", label: "Rədd edildi" },
] as const

export const reportMutationStatusOptions = [
  { value: "pending", label: "Gözləyir" },
  { value: "reviewing", label: "Baxılır" },
  { value: "resolved", label: "Həll edildi" },
  { value: "rejected", label: "Rədd edildi" },
  { value: "closed", label: "Bağlandı" },
] as const
