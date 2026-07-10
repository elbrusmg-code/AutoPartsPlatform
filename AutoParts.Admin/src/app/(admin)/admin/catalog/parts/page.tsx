"use client"

import { AdminCatalogManager } from "@/features/admin-catalog/components/admin-catalog-manager"

export default function AdminPartCatalogPage() {
  return (
    <AdminCatalogManager
      title="Part Catalog"
      description="Ehtiyat hissə kateqoriyaları və alt kateqoriyaları."
      tabs={[
        { key: "part-categories", label: "Kateqoriyalar" },
        { key: "part-subcategories", label: "Alt kateqoriyalar" },
      ]}
    />
  )
}
