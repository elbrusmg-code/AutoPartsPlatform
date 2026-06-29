export type CatalogOption = {
  id: number
  name: string
  slug?: string | null
  displayOrder?: number | null
}

export type BrandOption = CatalogOption & {
  logoUrl?: string | null
  countryName?: string | null
}

export type PartCategoryOption = CatalogOption & {
  description?: string | null
  iconUrl?: string | null
}

export type CityOption = CatalogOption

export type CarModelOption = CatalogOption & {
  brandId?: number | null
}
