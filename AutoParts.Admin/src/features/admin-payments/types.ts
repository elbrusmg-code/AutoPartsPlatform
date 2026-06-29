export type AdminPaymentProvider = {
  id: number
  name?: string | null
  code?: string | null
  isActive?: boolean
  isManual?: boolean
  supports3DSecure?: boolean
}

export type AdminPaymentTransaction = {
  id?: number
  transactionNumber: string
  paymentProviderId?: number | null
  providerName?: string | null
  providerCode?: string | null
  userId?: number | null
  userFullName?: string | null
  userEmail?: string | null
  amount?: number | null
  currencyCode?: string | null
  status?: string | null
  statusCode?: string | null
  purpose?: string | null
  purposeType?: string | null
  targetType?: string | null
  targetId?: number | null
  relatedEntityId?: number | null
  providerReference?: string | null
  reason?: string | null
  note?: string | null
  createdAt?: string | null
  paidAt?: string | null
  failedAt?: string | null
}

export type ChangePaymentStatusRequest = {
  status: string
  reason?: string
  providerReference?: string
}

export type GetAdminPaymentTransactionsParams = {
  status?: string
  take?: number
}

export const paymentStatusOptions = [
  { value: "all", label: "Hamısı" },
  { value: "pending", label: "Gözləyir" },
  { value: "paid", label: "Ödənilib" },
  { value: "failed", label: "Uğursuz" },
  { value: "cancelled", label: "Ləğv edilib" },
  { value: "refunded", label: "Geri qaytarılıb" },
] as const

export const paymentMutationStatusOptions = paymentStatusOptions.filter(
  (item) => item.value !== "all"
)
