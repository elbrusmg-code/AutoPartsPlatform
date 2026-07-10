"use client"

import { useMemo, useState } from "react"
import { BookOpen, Plus } from "lucide-react"
import { toast } from "sonner"

import { EmptyState } from "@/components/admin/empty-state"
import { LoadingCard } from "@/components/admin/loading-card"
import { PageHeader } from "@/components/admin/page-header"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { getApiErrorMessage } from "@/lib/api-client"
import { cn } from "@/lib/utils"

import {
  useBodyCodes,
  useBrands,
  useCarGenerations,
  useCarModels,
  useCities,
  useEngineCodes,
  usePartCategories,
  usePartSubCategories,
  useSaveBodyCode,
  useSaveBrand,
  useSaveCarGeneration,
  useSaveCarModel,
  useSaveCity,
  useSaveEngineCode,
  useSavePartCategory,
  useSavePartSubCategory,
  useSetBodyCodeStatus,
  useSetBrandStatus,
  useSetCarGenerationStatus,
  useSetCarModelStatus,
  useSetCityStatus,
  useSetEngineCodeStatus,
  useSetPartCategoryStatus,
  useSetPartSubCategoryStatus,
} from "../hooks"
import type { CatalogKind, SaveCatalogItemRequest } from "../types"
import { CatalogItemDialog } from "./catalog-item-dialog"

type CatalogTab = {
  key: CatalogKind
  label: string
}

type CatalogRow = {
  id: number
  name?: string
  code?: string
  slug?: string | null
  displayOrder?: number
  isActive: boolean
  nameTranslations: Record<string, string>
  partCategoryName?: string | null
  brandName?: string | null
  carModelName?: string | null
  carGenerationName?: string | null
  countryName?: string | null
  bodyTypeName?: string | null
  fuelTypeName?: string | null
}

export function AdminCatalogManager({
  title,
  description,
  tabs,
}: {
  title: string
  description: string
  tabs: CatalogTab[]
}) {
  const [tab, setTab] = useState<CatalogKind>(tabs[0]?.key ?? "part-categories")
  const [editing, setEditing] = useState<unknown | null>(null)
  const [isCreating, setIsCreating] = useState(false)

  const categoriesQuery = usePartCategories()
  const subCategoriesQuery = usePartSubCategories(null)
  const brandsQuery = useBrands()
  const citiesQuery = useCities()
  const carModelsQuery = useCarModels(null)
  const carGenerationsQuery = useCarGenerations(null)
  const engineCodesQuery = useEngineCodes(null, null)
  const bodyCodesQuery = useBodyCodes(null, null)

  const savePartCategory = useSavePartCategory()
  const savePartSubCategory = useSavePartSubCategory()
  const saveBrand = useSaveBrand()
  const saveCity = useSaveCity()
  const saveCarModel = useSaveCarModel()
  const saveCarGeneration = useSaveCarGeneration()
  const saveEngineCode = useSaveEngineCode()
  const saveBodyCode = useSaveBodyCode()

  const setPartCategoryStatus = useSetPartCategoryStatus()
  const setPartSubCategoryStatus = useSetPartSubCategoryStatus()
  const setBrandStatus = useSetBrandStatus()
  const setCityStatus = useSetCityStatus()
  const setCarModelStatus = useSetCarModelStatus()
  const setCarGenerationStatus = useSetCarGenerationStatus()
  const setEngineCodeStatus = useSetEngineCodeStatus()
  const setBodyCodeStatus = useSetBodyCodeStatus()

  const activeQuery = useMemo(() => {
    switch (tab) {
      case "part-categories":
        return categoriesQuery
      case "part-subcategories":
        return subCategoriesQuery
      case "brands":
        return brandsQuery
      case "cities":
        return citiesQuery
      case "car-models":
        return carModelsQuery
      case "car-generations":
        return carGenerationsQuery
      case "engine-codes":
        return engineCodesQuery
      case "body-codes":
        return bodyCodesQuery
    }
  }, [
    tab,
    categoriesQuery,
    subCategoriesQuery,
    brandsQuery,
    citiesQuery,
    carModelsQuery,
    carGenerationsQuery,
    engineCodesQuery,
    bodyCodesQuery,
  ])

  async function handleSubmit(payload: SaveCatalogItemRequest, id?: number) {
    switch (tab) {
      case "part-categories":
        return savePartCategory.mutateAsync({ id, payload })
      case "part-subcategories":
        return savePartSubCategory.mutateAsync({ id, payload })
      case "brands":
        return saveBrand.mutateAsync({ id, payload })
      case "cities":
        return saveCity.mutateAsync({ id, payload })
      case "car-models":
        return saveCarModel.mutateAsync({ id, payload })
      case "car-generations":
        return saveCarGeneration.mutateAsync({ id, payload })
      case "engine-codes":
        return saveEngineCode.mutateAsync({ id, payload })
      case "body-codes":
        return saveBodyCode.mutateAsync({ id, payload })
    }
  }

  async function toggleStatus(id: number, isActive: boolean) {
    try {
      switch (tab) {
        case "part-categories":
          await setPartCategoryStatus.mutateAsync({ id, isActive })
          break
        case "part-subcategories":
          await setPartSubCategoryStatus.mutateAsync({ id, isActive })
          break
        case "brands":
          await setBrandStatus.mutateAsync({ id, isActive })
          break
        case "cities":
          await setCityStatus.mutateAsync({ id, isActive })
          break
        case "car-models":
          await setCarModelStatus.mutateAsync({ id, isActive })
          break
        case "car-generations":
          await setCarGenerationStatus.mutateAsync({ id, isActive })
          break
        case "engine-codes":
          await setEngineCodeStatus.mutateAsync({ id, isActive })
          break
        case "body-codes":
          await setBodyCodeStatus.mutateAsync({ id, isActive })
          break
      }
      toast.success(isActive ? "Aktiv edildi" : "Deaktiv edildi")
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  const isCodeKind = tab === "engine-codes" || tab === "body-codes"
  const rows = (activeQuery.data ?? []) as CatalogRow[]

  return (
    <div className="space-y-6">
      <PageHeader
        title={title}
        description={description}
        actions={
          <Button type="button" onClick={() => setIsCreating(true)}>
            <Plus className="size-4" />
            Yeni
          </Button>
        }
      />

      {tabs.length > 1 ? (
        <div className="flex flex-wrap gap-1 rounded-lg border border-slate-200 bg-white p-1 shadow-sm shadow-slate-200/60">
          {tabs.map((item) => (
            <button
              key={item.key}
              type="button"
              onClick={() => setTab(item.key)}
              className={cn(
                "flex h-9 min-w-[8rem] flex-1 items-center justify-center rounded-md px-3 text-sm font-medium text-slate-600 transition-colors",
                tab === item.key && "bg-slate-950 text-white shadow-sm"
              )}
            >
              {item.label}
            </button>
          ))}
        </div>
      ) : null}

      {activeQuery.isLoading ? (
        <LoadingCard rows={6} />
      ) : activeQuery.isError ? (
        <Alert variant="destructive">
          <AlertTitle>Yüklənmədi</AlertTitle>
          <AlertDescription>{getApiErrorMessage(activeQuery.error)}</AlertDescription>
        </Alert>
      ) : rows.length === 0 ? (
        <EmptyState
          icon={BookOpen}
          title="Element yoxdur"
          description="Yeni element əlavə edin."
        />
      ) : (
        <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white shadow-sm shadow-slate-200/60">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>{isCodeKind ? "Kod" : "Ad"}</TableHead>
                <TableHead>AZ / RU / EN</TableHead>
                {tab === "part-subcategories" && <TableHead>Ana kateqoriya</TableHead>}
                {tab === "brands" && <TableHead>Ölkə</TableHead>}
                {tab === "car-models" && <TableHead>Marka</TableHead>}
                {tab === "car-generations" && <TableHead>Model</TableHead>}
                {isCodeKind && <TableHead>Model / Gen</TableHead>}
                {tab === "body-codes" && <TableHead>Body type</TableHead>}
                {tab === "engine-codes" && <TableHead>Yanacaq</TableHead>}
                <TableHead>Status</TableHead>
                <TableHead className="text-right">Əməliyyat</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {rows.map((row) => (
                <TableRow key={row.id}>
                  <TableCell className="font-medium">{row.name ?? row.code}</TableCell>
                  <TableCell className="text-xs text-slate-500">
                    <div>AZ: {row.nameTranslations?.az ?? "-"}</div>
                    <div>RU: {row.nameTranslations?.ru ?? "-"}</div>
                    <div>EN: {row.nameTranslations?.en ?? "-"}</div>
                  </TableCell>
                  {tab === "part-subcategories" && (
                    <TableCell>{row.partCategoryName ?? "-"}</TableCell>
                  )}
                  {tab === "brands" && <TableCell>{row.countryName ?? "-"}</TableCell>}
                  {tab === "car-models" && <TableCell>{row.brandName ?? "-"}</TableCell>}
                  {tab === "car-generations" && (
                    <TableCell>{row.carModelName ?? "-"}</TableCell>
                  )}
                  {isCodeKind && (
                    <TableCell className="text-xs">
                      {row.carModelName ?? "-"}
                      {row.carGenerationName ? ` / ${row.carGenerationName}` : ""}
                    </TableCell>
                  )}
                  {tab === "body-codes" && <TableCell>{row.bodyTypeName ?? "-"}</TableCell>}
                  {tab === "engine-codes" && <TableCell>{row.fuelTypeName ?? "-"}</TableCell>}
                  <TableCell>
                    <span
                      className={cn(
                        "inline-flex rounded-full px-2 py-0.5 text-xs font-medium",
                        row.isActive
                          ? "bg-emerald-50 text-emerald-700"
                          : "bg-slate-100 text-slate-500"
                      )}
                    >
                      {row.isActive ? "Aktiv" : "Deaktiv"}
                    </span>
                  </TableCell>
                  <TableCell className="text-right">
                    <div className="flex justify-end gap-2">
                      <Button size="sm" variant="outline" onClick={() => setEditing(row)}>
                        Redaktə
                      </Button>
                      <Button
                        size="sm"
                        variant={row.isActive ? "outline" : "default"}
                        onClick={() => toggleStatus(row.id, !row.isActive)}
                      >
                        {row.isActive ? "Deaktiv et" : "Aktiv et"}
                      </Button>
                    </div>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </div>
      )}

      <CatalogItemDialog
        key={
          editing
            ? `edit-${(editing as { id: number }).id}`
            : isCreating
              ? `create-${tab}`
              : "closed"
        }
        kind={tab}
        open={Boolean(editing) || isCreating}
        onOpenChange={(open) => {
          if (!open) {
            setEditing(null)
            setIsCreating(false)
          }
        }}
        item={editing as never}
        parentCategories={categoriesQuery.data ?? []}
        brands={brandsQuery.data ?? []}
        carModels={carModelsQuery.data ?? []}
        carGenerations={carGenerationsQuery.data ?? []}
        onSubmit={handleSubmit}
        loading={
          savePartCategory.isPending ||
          savePartSubCategory.isPending ||
          saveBrand.isPending ||
          saveCity.isPending ||
          saveCarModel.isPending ||
          saveCarGeneration.isPending ||
          saveEngineCode.isPending ||
          saveBodyCode.isPending
        }
      />
    </div>
  )
}
