export type DashboardMetrics = {
  totalListings: number
  pendingListings: number
  approvedListings: number
  rejectedListings: number
  activeSellerProfiles: number
  pendingSellerProfiles: number
  totalUsers: number
  newUsersLast7Days: number
  openReports: number
  reportsPendingReview: number
  totalPartRequests: number
  openPartRequests: number
  activePromotionPackages: number
  activePremiumListings: number
  activeVipListings: number
  activeAutoBumpSubscriptions: number
  oemCatalogItems: number
  oemCatalogUnverifiedItems: number
}

export type DashboardTrends = {
  newListingsLast7Days: number
  newUsersLast7Days: number
  newReportsLast7Days: number
  newPartRequestsLast7Days: number
}

export type DashboardAttentionItem = {
  type: string
  title: string
  count: number
  adminUrl: string
  severity: "low" | "medium" | "high"
}

export type DashboardRecentActivity = {
  type: string
  title?: string | null
  status?: string | null
  adminUrl?: string | null
  createdAt: string
}

export type DashboardSummary = {
  counts: { code: string; label: string; count: number }[]
  payments: {
    totalTransactions: number
    pendingTransactions: number
    paidTransactions: number
    failedTransactions: number
    totalPaidAmount: number
    currencyCode: string
  }
  moderation: {
    pendingListings: number
    approvedListings: number
    rejectedListings: number
    blockedListings: number
    pendingSellers: number
    approvedSellers: number
    rejectedSellers: number
    blockedSellers: number
  }
  metrics: DashboardMetrics
  trends: DashboardTrends
  attentionQueue: DashboardAttentionItem[]
  recentActivities: DashboardRecentActivity[]
}
