export type DashboardCountCard = {
  code: string
  label: string
  count: number
}

export type DashboardPaymentSummary = {
  totalTransactions: number
  pendingTransactions: number
  paidTransactions: number
  failedTransactions: number
  totalPaidAmount: number
  currencyCode: string
}

export type DashboardModerationSummary = {
  pendingListings: number
  approvedListings: number
  rejectedListings: number
  blockedListings: number
  pendingSellers: number
  approvedSellers: number
  rejectedSellers: number
  blockedSellers: number
}

export type DashboardRecentActivity = {
  type: string
  title?: string | null
  actor?: string | null
  createdAt: string
}

export type DashboardSummary = {
  counts: DashboardCountCard[]
  payments: DashboardPaymentSummary
  moderation: DashboardModerationSummary
  recentActivities: DashboardRecentActivity[]
}
