"use client"

import { AdminCatalogManager } from "@/features/admin-catalog/components/admin-catalog-manager"

export default function AdminLocationsPage() {
  return (
    <AdminCatalogManager
      title="Locations"
      description="Şəhər və lokasiya datasını idarə edin."
      tabs={[{ key: "cities", label: "Şəhərlər" }]}
    />
  )
}
