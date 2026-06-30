export type FavoriteListing = {
  id?: number
  listingId?: number
  title?: string | null
  partName?: string | null
  slug?: string | null
  price?: number | null
  currencyCode?: string | null
  cityName?: string | null
  sellerName?: string | null
  mainImageUrl?: string | null
  createdAt?: string | null
  addedAt?: string | null
  isVip?: boolean
  isFeatured?: boolean
}

export type FavoriteStatus = {
  listingId?: number
  userId?: number
  isFavorite?: boolean
}
