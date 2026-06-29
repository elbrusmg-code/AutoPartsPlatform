export type AdminListingModerationItem = {
  id: number
  targetType?: string | null
  title?: string | null
  partName?: string | null
  slug?: string | null
  price?: number | null
  currencyCode?: string | null
  status?: string | null
  moderationStatus?: string | null
  sellerName?: string | null
  ownerName?: string | null
  ownerUserId?: number | null
  cityName?: string | null
  mainImageUrl?: string | null
  imageUrl?: string | null
  createdAt?: string | null
}

export type AdminListingModerationResult = {
  id: number
  targetType?: string | null
  ownerUserId?: number | null
  status?: string | null
  moderationStatus?: string | null
}

export type GetAdminListingsModerationParams = {
  status?: string
  take?: number
}

export type ChangeListingModerationStatusRequest = {
  status: string
  reason?: string
  note?: string
}

export const listingModerationStatusOptions = [
  { value: "all", label: "Hamısı" },
  { value: "pendingapproval", label: "Gözləyir" },
  { value: "approved", label: "Təsdiqlənib" },
  { value: "rejected", label: "Rədd edilib" },
  { value: "blocked", label: "Bloklanıb" },
] as const

export const listingModerationActions = {
  approve: {
    status: "approved",
    title: "Elanı təsdiqlə",
    description: "Bu elan moderasiyadan keçmiş kimi işarələnəcək.",
    buttonLabel: "Təsdiqlə",
  },
  reject: {
    status: "rejected",
    title: "Elanı rədd et",
    description: "Elan rədd ediləcək. Səbəb daxil etmək tövsiyə olunur.",
    buttonLabel: "Rədd et",
  },
  block: {
    status: "blocked",
    title: "Elanı blokla",
    description: "Elan platformada bloklanacaq. Səbəb daxil etmək tövsiyə olunur.",
    buttonLabel: "Blokla",
  },
} as const

export type ListingModerationAction = keyof typeof listingModerationActions
