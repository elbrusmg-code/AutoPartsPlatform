"use client"

import { useState } from "react"
import { toast } from "sonner"

import { Button } from "@/components/ui/button"
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog"
import { Input } from "@/components/ui/input"
import { Label } from "@/components/ui/label"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { getApiErrorMessage } from "@/lib/api-client"

import type {
  AdminBodyCode,
  AdminBrand,
  AdminCarGeneration,
  AdminCarModel,
  AdminCity,
  AdminEngineCode,
  AdminPartCategory,
  AdminPartSubCategory,
  CatalogKind,
  SaveCatalogItemRequest,
} from "../types"

type CatalogItem =
  | AdminPartCategory
  | AdminPartSubCategory
  | AdminBrand
  | AdminCity
  | AdminCarModel
  | AdminCarGeneration
  | AdminEngineCode
  | AdminBodyCode

export function CatalogItemDialog({
  kind,
  open,
  onOpenChange,
  item,
  parentCategories,
  brands,
  carModels,
  carGenerations,
  onSubmit,
  loading,
}: {
  kind: CatalogKind
  open: boolean
  onOpenChange: (open: boolean) => void
  item?: CatalogItem | null
  parentCategories?: AdminPartCategory[]
  brands?: AdminBrand[]
  carModels?: AdminCarModel[]
  carGenerations?: AdminCarGeneration[]
  onSubmit: (payload: SaveCatalogItemRequest, id?: number) => Promise<unknown>
  loading?: boolean
}) {
  const initialTranslations = item?.nameTranslations ?? {}
  const sub = kind === "part-subcategories" ? (item as AdminPartSubCategory | undefined) : undefined
  const brandItem = kind === "brands" ? (item as AdminBrand | undefined) : undefined
  const carModelItem = kind === "car-models" ? (item as AdminCarModel | undefined) : undefined
  const generationItem = kind === "car-generations" ? (item as AdminCarGeneration | undefined) : undefined
  const engineItem = kind === "engine-codes" ? (item as AdminEngineCode | undefined) : undefined
  const bodyItem = kind === "body-codes" ? (item as AdminBodyCode | undefined) : undefined

  const isCodeKind = kind === "engine-codes" || kind === "body-codes"
  const initialName = item ? (item as { name?: string; code?: string }).name ?? (item as { code?: string }).code ?? "" : ""

  const [az, setAz] = useState(initialTranslations.az ?? initialName)
  const [ru, setRu] = useState(initialTranslations.ru ?? "")
  const [en, setEn] = useState(initialTranslations.en ?? "")
  const [slug, setSlug] = useState((item as { slug?: string | null } | undefined)?.slug ?? "")
  const [displayOrder, setDisplayOrder] = useState(
    String((item as { displayOrder?: number } | undefined)?.displayOrder ?? 0)
  )
  const [isActive, setIsActive] = useState(item?.isActive ?? true)
  const [partCategoryId, setPartCategoryId] = useState<string>(
    sub?.partCategoryId ? String(sub.partCategoryId) : ""
  )
  const [countryName, setCountryName] = useState(brandItem?.countryName ?? "")
  const [logoUrl, setLogoUrl] = useState(brandItem?.logoUrl ?? "")

  const [brandId, setBrandId] = useState<string>(
    carModelItem?.brandId ? String(carModelItem.brandId) : ""
  )
  const [displayName, setDisplayName] = useState(carModelItem?.displayName ?? "")
  const [carModelId, setCarModelId] = useState<string>(
    generationItem?.carModelId
      ? String(generationItem.carModelId)
      : engineItem?.carModelId
        ? String(engineItem.carModelId)
        : bodyItem?.carModelId
          ? String(bodyItem.carModelId)
          : ""
  )
  const [carGenerationId, setCarGenerationId] = useState<string>(
    engineItem?.carGenerationId
      ? String(engineItem.carGenerationId)
      : bodyItem?.carGenerationId
        ? String(bodyItem.carGenerationId)
        : ""
  )
  const [mainCode, setMainCode] = useState(generationItem?.mainCode ?? "")
  const [code, setCode] = useState(engineItem?.code ?? bodyItem?.code ?? "")
  const [fuelTypeName, setFuelTypeName] = useState(engineItem?.fuelTypeName ?? "")
  const [displacement, setDisplacement] = useState(
    engineItem?.displacement != null ? String(engineItem.displacement) : ""
  )
  const [bodyTypeName, setBodyTypeName] = useState(bodyItem?.bodyTypeName ?? "")
  const [yearFrom, setYearFrom] = useState(
    (generationItem?.yearFrom ?? engineItem?.yearFrom ?? bodyItem?.yearFrom)?.toString() ?? ""
  )
  const [yearTo, setYearTo] = useState(
    (generationItem?.yearTo ?? engineItem?.yearTo ?? bodyItem?.yearTo)?.toString() ?? ""
  )

  const filteredGenerations = (carGenerations ?? []).filter(
    (g) => !carModelId || g.carModelId === Number(carModelId)
  )

  async function handleSubmit() {
    if (!az.trim() && !isCodeKind) {
      toast.error("AZ adı tələb olunur.")
      return
    }
    if (isCodeKind && !code.trim()) {
      toast.error("Kod tələb olunur.")
      return
    }
    if (kind === "part-subcategories" && !partCategoryId) {
      toast.error("Ana kateqoriya seçin.")
      return
    }
    if (kind === "car-models" && !brandId) {
      toast.error("Marka seçin.")
      return
    }
    if ((kind === "car-generations" || isCodeKind) && !carModelId) {
      toast.error("Model seçin.")
      return
    }

    const payload: SaveCatalogItemRequest = {
      name: (az.trim() || code.trim()),
      slug: slug.trim() || null,
      displayOrder: Number(displayOrder) || 0,
      isActive,
      nameTranslations: {
        az: az.trim(),
        ru: ru.trim(),
        en: en.trim(),
      },
    }
    if (kind === "part-subcategories") payload.partCategoryId = Number(partCategoryId)
    if (kind === "brands") {
      payload.countryName = countryName.trim() || null
      payload.logoUrl = logoUrl.trim() || null
    }
    if (kind === "car-models") {
      payload.brandId = Number(brandId)
      payload.displayName = displayName.trim() || null
    }
    if (kind === "car-generations") {
      payload.carModelId = Number(carModelId)
      payload.mainCode = mainCode.trim() || null
      if (yearFrom) payload.yearFrom = Number(yearFrom)
      if (yearTo) payload.yearTo = Number(yearTo)
    }
    if (isCodeKind) {
      payload.carModelId = Number(carModelId)
      if (carGenerationId) payload.carGenerationId = Number(carGenerationId)
      payload.code = code.trim()
      if (yearFrom) payload.yearFrom = Number(yearFrom)
      if (yearTo) payload.yearTo = Number(yearTo)
    }
    if (kind === "engine-codes") {
      payload.fuelTypeName = fuelTypeName.trim() || null
      if (displacement) payload.displacement = Number(displacement)
    }
    if (kind === "body-codes") payload.bodyTypeName = bodyTypeName.trim() || null

    try {
      await onSubmit(payload, item?.id)
      toast.success(item ? "Yeniləndi" : "Yaradıldı")
      onOpenChange(false)
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-w-lg max-h-[85vh] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>{item ? "Redaktə et" : "Yeni element"}</DialogTitle>
          <DialogDescription>
            AZ tələb olunur (kod tipində — kod). RU/EN opsional.
          </DialogDescription>
        </DialogHeader>

        <div className="grid gap-3">
          {kind === "part-subcategories" && (
            <ParentSelect
              label="Ana kateqoriya"
              value={partCategoryId}
              onChange={setPartCategoryId}
              options={parentCategories ?? []}
            />
          )}
          {kind === "car-models" && (
            <ParentSelect
              label="Marka"
              value={brandId}
              onChange={setBrandId}
              options={brands ?? []}
            />
          )}
          {(kind === "car-generations" || isCodeKind) && (
            <ParentSelect
              label="Model"
              value={carModelId}
              onChange={(v) => {
                setCarModelId(v)
                setCarGenerationId("")
              }}
              options={carModels ?? []}
              labelFn={(o) => `${(o as AdminCarModel).brandName ?? ""} ${o.name}`.trim()}
            />
          )}
          {isCodeKind && (
            <ParentSelect
              label="Generasiya (opsional)"
              value={carGenerationId}
              onChange={setCarGenerationId}
              options={filteredGenerations}
              allowEmpty
            />
          )}

          {isCodeKind && (
            <div className="grid gap-2">
              <Label>Kod *</Label>
              <Input value={code} onChange={(e) => setCode(e.target.value)} placeholder="N47, F30" />
            </div>
          )}

          <div className="grid gap-2">
            <Label>{isCodeKind ? "Ad (AZ)" : "Ad (AZ) *"}</Label>
            <Input value={az} onChange={(e) => setAz(e.target.value)} />
          </div>
          <div className="grid gap-2">
            <Label>Ad (RU)</Label>
            <Input value={ru} onChange={(e) => setRu(e.target.value)} />
          </div>
          <div className="grid gap-2">
            <Label>Ad (EN)</Label>
            <Input value={en} onChange={(e) => setEn(e.target.value)} />
          </div>

          {(kind === "part-categories" ||
            kind === "part-subcategories" ||
            kind === "brands" ||
            kind === "cities" ||
            kind === "car-models") && (
            <div className="grid grid-cols-2 gap-3">
              <div className="grid gap-2">
                <Label>Slug (opsional)</Label>
                <Input value={slug} onChange={(e) => setSlug(e.target.value)} />
              </div>
              <div className="grid gap-2">
                <Label>Sıra</Label>
                <Input
                  value={displayOrder}
                  onChange={(e) => setDisplayOrder(e.target.value)}
                  inputMode="numeric"
                />
              </div>
            </div>
          )}

          {(kind === "car-generations" || kind === "body-codes") && (
            <div className="grid grid-cols-2 gap-3">
              <div className="grid gap-2">
                <Label>Sıra</Label>
                <Input
                  value={displayOrder}
                  onChange={(e) => setDisplayOrder(e.target.value)}
                  inputMode="numeric"
                />
              </div>
              {kind === "car-generations" && (
                <div className="grid gap-2">
                  <Label>Əsas kod</Label>
                  <Input value={mainCode} onChange={(e) => setMainCode(e.target.value)} />
                </div>
              )}
              {kind === "body-codes" && (
                <div className="grid gap-2">
                  <Label>Body type</Label>
                  <Input value={bodyTypeName} onChange={(e) => setBodyTypeName(e.target.value)} />
                </div>
              )}
            </div>
          )}

          {(kind === "car-generations" || isCodeKind) && (
            <div className="grid grid-cols-2 gap-3">
              <div className="grid gap-2">
                <Label>İldən</Label>
                <Input
                  value={yearFrom}
                  onChange={(e) => setYearFrom(e.target.value)}
                  inputMode="numeric"
                />
              </div>
              <div className="grid gap-2">
                <Label>İlə qədər</Label>
                <Input
                  value={yearTo}
                  onChange={(e) => setYearTo(e.target.value)}
                  inputMode="numeric"
                />
              </div>
            </div>
          )}

          {kind === "car-models" && (
            <div className="grid gap-2">
              <Label>Display name</Label>
              <Input value={displayName} onChange={(e) => setDisplayName(e.target.value)} />
            </div>
          )}

          {kind === "brands" && (
            <div className="grid grid-cols-2 gap-3">
              <div className="grid gap-2">
                <Label>Ölkə</Label>
                <Input value={countryName} onChange={(e) => setCountryName(e.target.value)} />
              </div>
              <div className="grid gap-2">
                <Label>Logo URL</Label>
                <Input value={logoUrl} onChange={(e) => setLogoUrl(e.target.value)} />
              </div>
            </div>
          )}

          {kind === "engine-codes" && (
            <div className="grid grid-cols-2 gap-3">
              <div className="grid gap-2">
                <Label>Yanacaq tipi</Label>
                <Input value={fuelTypeName} onChange={(e) => setFuelTypeName(e.target.value)} />
              </div>
              <div className="grid gap-2">
                <Label>Həcm (L)</Label>
                <Input
                  value={displacement}
                  onChange={(e) => setDisplacement(e.target.value)}
                  inputMode="decimal"
                />
              </div>
            </div>
          )}

          <label className="flex items-center gap-2 text-sm">
            <input
              type="checkbox"
              checked={isActive}
              onChange={(e) => setIsActive(e.target.checked)}
            />
            Aktivdir
          </label>
        </div>

        <DialogFooter>
          <Button type="button" variant="outline" onClick={() => onOpenChange(false)}>
            Ləğv et
          </Button>
          <Button type="button" onClick={handleSubmit} disabled={loading}>
            Yadda saxla
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}

function ParentSelect<T extends { id: number; name: string }>({
  label,
  value,
  onChange,
  options,
  allowEmpty,
  labelFn,
}: {
  label: string
  value: string
  onChange: (value: string) => void
  options: T[]
  allowEmpty?: boolean
  labelFn?: (option: T) => string
}) {
  return (
    <div className="grid gap-2">
      <Label>{label}</Label>
      <Select value={value || (allowEmpty ? "0" : "")} onValueChange={(v) => onChange(v === "0" ? "" : v)}>
        <SelectTrigger className="h-10 w-full">
          <SelectValue placeholder="Seçin" />
        </SelectTrigger>
        <SelectContent>
          {allowEmpty && <SelectItem value="0">— Yoxdur —</SelectItem>}
          {options.map((o) => (
            <SelectItem key={o.id} value={String(o.id)}>
              {labelFn ? labelFn(o) : o.name}
            </SelectItem>
          ))}
        </SelectContent>
      </Select>
    </div>
  )
}
