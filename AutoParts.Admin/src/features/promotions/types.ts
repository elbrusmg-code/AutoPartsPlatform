export type PromotionPackage = {
  id: number
  code?: string | null
  name: string
  packageType?: string | null
  type?: string | null
  promotionTypeCode?: string | null
  description?: string | null
  price?: number | null
  futurePrice?: number | null
  isFreeCurrently?: boolean | null
  currencyId?: number | null
  currencyCode?: string | null
  currencySymbol?: string | null
  targetType?: string | null
  durationDays?: number | null
  manualBumpCreditAmount?: number | null
  autoBumpIntervalMinutes?: number | null
  autoBumpMaxCount?: number | null
  placement?: string | null
  isActive?: boolean | null
  makesVip?: boolean | null
  enablesVip?: boolean | null
  enablesPremium?: boolean | null
  enablesSearchBoost?: boolean | null
  makesFeatured?: boolean | null
  movesToTop?: boolean | null
  highlightsListing?: boolean | null
  displayPriority?: number | null
  allowedSellerType?: string | null
  notes?: string | null
  plans?: PromotionPackagePlan[]
}
export type PromotionPackagePlan={id:number;promotionPackageId:number;label:string;code:string;price:number;currencyId:number;durationDays?:number|null;manualBumpCreditAmount?:number|null;autoBumpIntervalMinutes?:number|null;autoBumpMaxCount?:number|null;enablesVip:boolean;enablesPremium:boolean;enablesSearchBoost:boolean;makesFeatured:boolean;highlightsListing:boolean;isPopular:boolean;isRecommended:boolean;displayOrder:number;isActive:boolean;notes?:string|null}
export type UpsertPromotionPackagePlanPayload=Omit<PromotionPackagePlan,"id"|"promotionPackageId">

export type UpsertPromotionPackagePayload = {
  code: string; name: string; description?: string; packageType: string; targetType: string
  price: number; futurePrice?: number | null; isFreeCurrently: boolean; currencyId: number
  durationDays?: number | null; manualBumpCreditAmount?: number | null
  autoBumpIntervalMinutes?: number | null; autoBumpMaxCount?: number | null
  enablesVip: boolean; enablesPremium: boolean; enablesSearchBoost: boolean
  makesFeatured: boolean; highlightsListing: boolean; movesToTop: boolean
  displayPriority: number; allowedSellerType?: string; notes?: string; isActive: boolean
}

export type ListingPromotion = {
  id: number
  listingId?: number | null
  promotionPackageId?: number | null
  packageName?: string | null
  packageCode?: string | null
  promotionTypeCode?: string | null
  durationDays?: number | null
  type?: string | null
  statusCode?: string | null
  rejectionReason?: string | null
  startsAt?: string | null
  endsAt?: string | null
  amount?: number | null
  futurePrice?: number | null
  currencyCode?: string | null
  paymentTransactionId?: number | null
  paymentTransactionNumber?: string | null
  isFree?: boolean | null
  isFreeCurrently?: boolean | null
  makesVip?: boolean | null
  makesFeatured?: boolean | null
  movesToTop?: boolean | null
  highlightsListing?: boolean | null
  approvedAt?: string | null
  approvedByAdminId?: number | null
  requestedByUserId?: number | null
  ownerUserId?: number | null
  sellerProfileId?: number | null
  listingTitle?: string | null
  listingSlug?: string | null
  createdAt?: string | null
}

export type CreateListingPromotionPayload = {
  packageId: number
  note?: string
  paymentMethod?: "Manual" | "Balance" | "Online"
}

export type RejectListingPromotionPayload = {
  reason: string
}

export type PromotionCreditLedgerEntry = { id: number; entryType: string; quantitySigned: number; balanceAfter: number; listingId?: number | null; reason?: string | null; createdAt: string }
export type PromotionCredits = { manualListingBumpBalance: number; recentLedgerEntries: PromotionCreditLedgerEntry[] }
export type ManualBumpResult = { listingId: number; remainingBalance: number; lastBumpedAt: string; bumpEventId: number; wasIdempotentReplay: boolean }
export type AdminGrantCreditsPayload = { userId?: number; sellerProfileId?: number; creditType: "ManualListingBump"; quantity: number; reason: string; idempotencyKey?: string }
export type PromotionCreditGrantResult = { accountId: number; balance: number; ledgerEntryId: number; wasIdempotentReplay: boolean }
export type AutoBumpSubscription = { id:number; listingId:number; listingTitle:string; listingSlug:string; sellerProfileId:number; sellerName:string; sellerSlug:string; promotionPackageId?:number|null; status:string; intervalMinutes:number; maxBumpCount:number; completedBumpCount:number; startsAt:string; endsAt:string; nextRunAt:string; lastRunAt?:string|null; lastBumpEventId?:number|null; lastBumpEventSource?:string|null; failureCount:number; lastError?:string|null }
export type AutoBumpWorkerRun = { id:number; startedAt:string; completedAt?:string|null; claimedCount:number; succeededCount:number; skippedCount:number; failedCount:number; hostName?:string|null; errorSummary?:string|null }
export type ActivateAutoBumpPayload = { listingId:number; packageId?:number; intervalMinutes:number; durationDays:number; maxBumpCount:number; reason:string; startImmediately:boolean }
export type SellerPackageSubscription={id:number;sellerProfileId:number;sellerName:string;sellerSlug:string;promotionPackageId:number;status:string;packageCode:string;packageName:string;packageType:string;startsAt:string;endsAt:string;storeBadgeEnabled:boolean;storeFeaturedEnabled:boolean;storePriorityBoostEnabled:boolean;monthlyManualBumpCredits?:number|null;discountPercent?:number|null;displayPriority:number;grantedManualBumpCreditsTotal:number;lastCreditGrantAt?:string|null;nextCreditGrantAt?:string|null;cancelReason?:string|null}
export type ActivateSellerPackagePayload={sellerProfileId:number;packageId:number;durationDays?:number;storeBadgeEnabled?:boolean;storeFeaturedEnabled?:boolean;storePriorityBoostEnabled?:boolean;monthlyManualBumpCredits?:number;discountPercent?:number;reason:string}
export type PromotionShopPlan={id:number;code:string;label:string;price:number;currency:string;durationDays?:number|null;manualBumpCreditAmount?:number|null;autoBumpIntervalMinutes?:number|null;autoBumpMaxCount?:number|null;enablesVip:boolean;enablesPremium:boolean;enablesSearchBoost:boolean;makesFeatured:boolean;highlightsListing:boolean;isPopular:boolean;isRecommended:boolean;notes?:string|null;disabledReason?:string|null}
export type PromotionShopPackage={id:number;name:string;code:string;packageType:string;targetType:string;description?:string|null;benefits:string[];displayPriority:number;allowedSellerType?:string|null;status:string;plans:PromotionShopPlan[]}
export type PromotionShop={packages:PromotionShopPackage[]}
export type PromotionListingOption={id:number;title:string;slug:string}
export type SellerAutoBumpEntitlement={id:number;packageName:string;planName:string;status:string;statusLabel:string;intervalMinutes:number;maxBumpCount:number;completedBumpCount:number;activeListingCount:number;listingCapacity:number;capacityRemaining:number;nextRunAt:string;endsAt:string;listings:PromotionListingOption[]}
export type SellerListingPromotionEntitlement={id:number;listingTitle:string;listingSlug:string;packageName:string;planName:string;type:string;status:string;statusLabel:string;startsAt?:string|null;endsAt?:string|null;rejectionReason?:string|null}
export type SellerStoreEntitlement={packageName:string;planName:string;status:string;statusLabel:string;endsAt:string;benefits:string[]}
export type PromotionEntitlements={manualBump:{balance:number;usedCount:number;lastUsedAt?:string|null};autoBumpSubscriptions:SellerAutoBumpEntitlement[];listingPromotions:SellerListingPromotionEntitlement[];storeSubscription?:SellerStoreEntitlement|null}
export type ActivatePromotionShopPayload={planId:number;listingId?:number;selectedListingIds?:number[];idempotencyKey:string}
export type PromotionShopActivation={purchaseId:number;entitlementType:string;entitlementId?:number|null;wasIdempotentReplay:boolean;message:string}
