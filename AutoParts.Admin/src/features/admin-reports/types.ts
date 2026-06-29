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
  createdAt?: string | null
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
