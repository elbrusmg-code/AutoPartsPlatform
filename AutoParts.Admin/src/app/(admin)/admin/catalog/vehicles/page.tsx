"use client"

import { AdminCatalogManager } from "@/features/admin-catalog/components/admin-catalog-manager"

export default function AdminVehicleCatalogPage() {
  return (
    <AdminCatalogManager
      title="Vehicle Catalog"
      description="Markalar, modellər, generasiyalar, mühərrik kodları və body kodları."
      tabs={[
        { key: "brands", label: "Markalar" },
        { key: "car-models", label: "Modellər" },
        { key: "car-generations", label: "Generasiyalar" },
        { key: "engine-codes", label: "Mühərrik kodları" },
        { key: "body-codes", label: "Body kodları" },
      ]}
    />
  )
}
