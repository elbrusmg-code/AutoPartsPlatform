"use client"

import { FormEvent, useCallback, useEffect, useMemo, useState } from "react"
import { Plus, RefreshCcw, Trash2 } from "lucide-react"
import { toast } from "sonner"

import { PageHeader } from "@/components/admin/page-header"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Input } from "@/components/ui/input"
import { Label } from "@/components/ui/label"
import { Textarea } from "@/components/ui/textarea"
import {
  addAlias,
  addFitment,
  changePartCodeStatus,
  createPartCode,
  deleteAlias,
  deleteFitment,
  listPartCodes,
  updatePartCode,
  type Fitment,
  type FitmentPayload,
  type Item,
  type ItemPayload,
} from "@/features/part-codes/api"
import {
  getBodyCodesByModel,
  getBrands,
  getEngineCodesByModel,
  getGenerationsByModel,
  getModelsByBrand,
} from "@/features/public-catalog/api"
import type {
  BodyCodeOption,
  BrandOption,
  CarGenerationOption,
  CarModelOption,
  EngineCodeOption,
} from "@/features/public-catalog/types"
import { getApiErrorMessage } from "@/lib/api-client"

const emptyItem: ItemPayload = {
  primaryCode: "",
  partName: "",
  brandName: "",
  sourceType: 2,
  verificationStatus: 1,
  notes: "",
  isActive: true,
}

type FitmentForm = Record<keyof Required<FitmentPayload>, string>
const emptyFitment: FitmentForm = {
  brandId: "",
  carModelId: "",
  carGenerationId: "",
  bodyCodeId: "",
  engineCodeId: "",
  yearFrom: "",
  yearTo: "",
  notes: "",
}

const selectClass = "h-9 w-full min-w-0 rounded-lg border bg-background px-3 text-sm disabled:cursor-not-allowed disabled:opacity-50"

export default function AdminPartCodesPage() {
  const [rows, setRows] = useState<Item[]>([])
  const [selected, setSelected] = useState<Item | null>(null)
  const [form, setForm] = useState<ItemPayload>(emptyItem)
  const [query, setQuery] = useState("")
  const [busy, setBusy] = useState(false)
  const [alias, setAlias] = useState("")
  const [aliasType, setAliasType] = useState(1)
  const [fit, setFit] = useState<FitmentForm>(emptyFitment)
  const [fitmentError, setFitmentError] = useState("")
  const [brands, setBrands] = useState<BrandOption[]>([])
  const [models, setModels] = useState<CarModelOption[]>([])
  const [generations, setGenerations] = useState<CarGenerationOption[]>([])
  const [bodyCodes, setBodyCodes] = useState<BodyCodeOption[]>([])
  const [engineCodes, setEngineCodes] = useState<EngineCodeOption[]>([])
  const [catalogBusy, setCatalogBusy] = useState(false)

  const load = useCallback(async (search: string) => {
    setBusy(true)
    try {
      setRows(await listPartCodes(search))
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    } finally {
      setBusy(false)
    }
  }, [])

  useEffect(() => {
    const timer = window.setTimeout(() => {
      void load("")
      getBrands().then(setBrands).catch((error) => toast.error(getApiErrorMessage(error)))
    }, 0)
    return () => window.clearTimeout(timer)
  }, [load])

  const visibleBodyCodes = useMemo(
    () => fit.carGenerationId
      ? bodyCodes.filter((x) => !x.carGenerationId || String(x.carGenerationId) === fit.carGenerationId)
      : bodyCodes,
    [bodyCodes, fit.carGenerationId]
  )
  const visibleEngineCodes = useMemo(
    () => fit.carGenerationId
      ? engineCodes.filter((x) => !x.carGenerationId || String(x.carGenerationId) === fit.carGenerationId)
      : engineCodes,
    [engineCodes, fit.carGenerationId]
  )

  function edit(item: Item) {
    setSelected(item)
    setForm({
      primaryCode: item.primaryCode,
      partName: item.partName,
      brandName: item.brandName,
      categoryId: item.categoryId,
      subCategoryId: item.subCategoryId,
      sourceType: sourceValue(item.sourceType),
      verificationStatus: statusValue(item.verificationStatus),
      confidenceScore: item.confidenceScore,
      notes: item.notes,
      isActive: item.isActive,
    })
  }

  async function reload(id?: number) {
    const data = await listPartCodes(query)
    setRows(data)
    if (id) setSelected(data.find((x) => x.id === id) ?? null)
  }

  async function save(event: FormEvent) {
    event.preventDefault()
    setBusy(true)
    try {
      const item = selected ? await updatePartCode(selected.id, form) : await createPartCode(form)
      toast.success(selected ? "Kataloq elementi yeniləndi" : "Kataloq elementi yaradıldı")
      setSelected(item)
      await reload(item.id)
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    } finally {
      setBusy(false)
    }
  }

  async function addAliasNow(event: FormEvent) {
    event.preventDefault()
    if (!selected || !alias.trim()) return
    try {
      await addAlias(selected.id, alias, aliasType)
      setAlias("")
      await reload(selected.id)
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  async function selectBrand(brandId: string) {
    setFit({ ...emptyFitment, brandId })
    setModels([])
    setGenerations([])
    setBodyCodes([])
    setEngineCodes([])
    setFitmentError("")
    if (!brandId) return
    setCatalogBusy(true)
    try {
      setModels(await getModelsByBrand(Number(brandId)))
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    } finally {
      setCatalogBusy(false)
    }
  }

  async function selectModel(carModelId: string) {
    setFit((current) => ({ ...emptyFitment, brandId: current.brandId, carModelId }))
    setGenerations([])
    setBodyCodes([])
    setEngineCodes([])
    setFitmentError("")
    if (!carModelId) return
    setCatalogBusy(true)
    try {
      const [nextGenerations, nextBodyCodes, nextEngineCodes] = await Promise.all([
        getGenerationsByModel(Number(carModelId)),
        getBodyCodesByModel(Number(carModelId)),
        getEngineCodesByModel(Number(carModelId)),
      ])
      setGenerations(nextGenerations)
      setBodyCodes(nextBodyCodes)
      setEngineCodes(nextEngineCodes)
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    } finally {
      setCatalogBusy(false)
    }
  }

  function selectGeneration(carGenerationId: string) {
    setFit((current) => ({ ...current, carGenerationId, bodyCodeId: "", engineCodeId: "" }))
    setFitmentError("")
  }

  async function addFitmentNow(event: FormEvent) {
    event.preventDefault()
    if (!selected) return
    const yearFrom = fit.yearFrom ? Number(fit.yearFrom) : undefined
    const yearTo = fit.yearTo ? Number(fit.yearTo) : undefined
    if (yearFrom !== undefined && yearTo !== undefined && yearFrom > yearTo) {
      setFitmentError("Başlanğıc ili son ildən böyük ola bilməz.")
      return
    }
    const payload: FitmentPayload = {
      brandId: numberOrUndefined(fit.brandId),
      carModelId: numberOrUndefined(fit.carModelId),
      carGenerationId: numberOrUndefined(fit.carGenerationId),
      bodyCodeId: numberOrUndefined(fit.bodyCodeId),
      engineCodeId: numberOrUndefined(fit.engineCodeId),
      yearFrom,
      yearTo,
      notes: fit.notes.trim() || undefined,
    }
    if (!payload.brandId && !payload.carModelId && !payload.carGenerationId && !payload.bodyCodeId && !payload.engineCodeId && yearFrom === undefined && yearTo === undefined) {
      setFitmentError("Tamamilə boş uyğunluq əlavə edilə bilməz.")
      return
    }
    if (selected.fitments.some((item) => sameFitment(item, payload))) {
      setFitmentError("Bu uyğunluq artıq əlavə edilib.")
      return
    }
    setFitmentError("")
    try {
      await addFitment(selected.id, payload)
      setFit(emptyFitment)
      setModels([])
      setGenerations([])
      setBodyCodes([])
      setEngineCodes([])
      await reload(selected.id)
      toast.success("Uyğunluq əlavə edildi")
    } catch (error) {
      setFitmentError(getApiErrorMessage(error))
    }
  }

  return <div className="space-y-6 overflow-x-hidden">
    <PageHeader title="OEM / hissə kodları" description="Daxili kataloq, alias və uyğunluqları idarə edin. Xarici provider bağlantısı yoxdur." actions={<Button variant="outline" onClick={() => void load(query)} disabled={busy}><RefreshCcw className="size-4" />Yenilə</Button>} />
    <Card><CardContent className="p-4"><div className="flex flex-col gap-2 sm:flex-row"><Input className="min-w-0" value={query} onChange={(e) => setQuery(e.target.value)} placeholder="Kod və ya hissə adı" /><Button onClick={() => void load(query)}>Axtar</Button><Button variant="outline" onClick={() => { setSelected(null); setForm(emptyItem) }}><Plus className="size-4" />Yeni</Button></div><div className="mt-4 grid gap-2 sm:grid-cols-2 lg:grid-cols-3">{rows.map((item) => <button key={item.id} onClick={() => edit(item)} className="min-w-0 rounded-lg border p-3 text-left hover:border-blue-400"><strong className="block truncate">{item.partName}</strong><span className="font-mono text-sm break-all">{item.primaryCode}</span><span className="mt-1 block text-xs text-slate-500">{item.verificationStatus} · {item.isActive ? "Aktiv" : "Passiv"}</span></button>)}</div></CardContent></Card>
    <div className="grid min-w-0 gap-6 xl:grid-cols-2">
      <Card className="min-w-0"><CardHeader><CardTitle>{selected ? "Elementi redaktə et" : "Yeni element"}</CardTitle></CardHeader><CardContent><form onSubmit={save} className="grid gap-3 sm:grid-cols-2"><Field label="Əsas kod"><Input required value={form.primaryCode} onChange={(e) => setForm({ ...form, primaryCode: e.target.value })} /></Field><Field label="Hissə adı"><Input required value={form.partName} onChange={(e) => setForm({ ...form, partName: e.target.value })} /></Field><Field label="Brend adı"><Input value={form.brandName ?? ""} onChange={(e) => setForm({ ...form, brandName: e.target.value })} /></Field><Field label="Mənbə"><select className={selectClass} value={form.sourceType} onChange={(e) => setForm({ ...form, sourceType: Number(e.target.value) })}><option value="1">InternalSeed</option><option value="2">Admin</option><option value="3">ExternalProvider</option></select></Field><Field label="Təsdiq statusu"><select className={selectClass} value={form.verificationStatus} onChange={(e) => setForm({ ...form, verificationStatus: Number(e.target.value) })}><option value="1">Unverified</option><option value="2">AdminReviewed</option><option value="3">ProviderVerified</option><option value="4">Rejected</option></select></Field><label className="flex items-center gap-2 pt-6"><input type="checkbox" checked={form.isActive} onChange={(e) => setForm({ ...form, isActive: e.target.checked })} />Aktiv</label><div className="sm:col-span-2"><Label>Qeyd</Label><Textarea value={form.notes ?? ""} onChange={(e) => setForm({ ...form, notes: e.target.value })} /></div><Button disabled={busy} className="sm:col-span-2">Yadda saxla</Button></form>{selected ? <Button className="mt-3 w-full" variant="outline" onClick={async () => { await changePartCodeStatus(selected.id, statusValue(selected.verificationStatus), !selected.isActive); await reload(selected.id) }}>{selected.isActive ? "Passiv et" : "Aktiv et"}</Button> : null}</CardContent></Card>
      <div className="min-w-0 space-y-6">
        <Card className="min-w-0"><CardHeader><CardTitle>Alias kodlar</CardTitle></CardHeader><CardContent>{selected ? <><form onSubmit={addAliasNow} className="flex flex-col gap-2 sm:flex-row"><Input className="min-w-0" value={alias} onChange={(e) => setAlias(e.target.value)} placeholder="Alias kod" /><select className={selectClass} value={aliasType} onChange={(e) => setAliasType(Number(e.target.value))}><option value="1">OEM</option><option value="2">Alternative</option><option value="3">Manufacturer</option><option value="4">SearchKeyword</option></select><Button>Əlavə et</Button></form><div className="mt-3 space-y-2">{selected.aliases.map((item) => <div key={item.id} className="flex min-w-0 items-center justify-between gap-2 rounded border p-2"><span className="min-w-0 break-all font-mono text-sm">{item.code} · {item.aliasType}</span><Button size="icon-sm" variant="ghost" onClick={async () => { await deleteAlias(selected.id, item.id); await reload(selected.id) }} aria-label="Aliası sil"><Trash2 className="size-4" /></Button></div>)}</div></> : <p className="text-sm text-slate-500">Əvvəl element seçin.</p>}</CardContent></Card>
        <Card className="min-w-0"><CardHeader><CardTitle>Uyğun avtomobillər</CardTitle></CardHeader><CardContent>{selected ? <><form onSubmit={addFitmentNow} className="grid min-w-0 gap-3 sm:grid-cols-2">
          <SelectField label="Marka" value={fit.brandId} onChange={(value) => void selectBrand(value)} disabled={catalogBusy}><option value="">Marka seçin</option>{brands.map((item) => <option key={item.id} value={item.id}>{item.name}</option>)}</SelectField>
          <SelectField label="Model" value={fit.carModelId} onChange={(value) => void selectModel(value)} disabled={!fit.brandId || catalogBusy}><option value="">Model seçin</option>{models.map((item) => <option key={item.id} value={item.id}>{item.displayName || item.name}</option>)}</SelectField>
          <SelectField label="Nəsil" value={fit.carGenerationId} onChange={selectGeneration} disabled={!fit.carModelId || catalogBusy}><option value="">Nəsil seçin (ixtiyari)</option>{generations.map((item) => <option key={item.id} value={item.id}>{generationLabel(item)}</option>)}</SelectField>
          <SelectField label="Kuzov" value={fit.bodyCodeId} onChange={(value) => setFit((current) => ({ ...current, bodyCodeId: value }))} disabled={!fit.carModelId || catalogBusy}><option value="">Kuzov seçin (ixtiyari)</option>{visibleBodyCodes.map((item) => <option key={item.id} value={item.id}>{item.bodyTypeName ? `${item.code} · ${item.bodyTypeName}` : item.code}</option>)}</SelectField>
          <SelectField label="Motor" value={fit.engineCodeId} onChange={(value) => setFit((current) => ({ ...current, engineCodeId: value }))} disabled={!fit.carModelId || catalogBusy}><option value="">Motor seçin (ixtiyari)</option>{visibleEngineCodes.map((item) => <option key={item.id} value={item.id}>{item.name ? `${item.code} · ${item.name}` : item.code}</option>)}</SelectField>
          <Field label="İldən"><Input type="number" inputMode="numeric" value={fit.yearFrom} onChange={(e) => { setFit({ ...fit, yearFrom: e.target.value }); setFitmentError("") }} /></Field>
          <Field label="İlə qədər"><Input type="number" inputMode="numeric" value={fit.yearTo} onChange={(e) => { setFit({ ...fit, yearTo: e.target.value }); setFitmentError("") }} /></Field>
          <div className="sm:col-span-2"><Label>Qeyd</Label><Textarea value={fit.notes} onChange={(e) => setFit({ ...fit, notes: e.target.value })} /></div>
          {fitmentError ? <p role="alert" className="text-sm text-destructive sm:col-span-2">{fitmentError}</p> : null}
          <Button className="sm:col-span-2" disabled={catalogBusy}>Uyğunluğu əlavə et</Button>
        </form><div className="mt-4 space-y-2">{selected.fitments.map((item) => <div key={item.id} className="flex min-w-0 items-center justify-between gap-2 rounded border p-2"><span className="min-w-0 text-sm leading-5">{fitmentLabel(item)}{item.notes ? <span className="block text-xs text-muted-foreground">{item.notes}</span> : null}</span><Button size="icon-sm" variant="ghost" onClick={async () => { await deleteFitment(selected.id, item.id); await reload(selected.id) }} aria-label="Uyğunluğu sil"><Trash2 className="size-4" /></Button></div>)}</div></> : <p className="text-sm text-slate-500">Əvvəl element seçin.</p>}</CardContent></Card>
      </div>
    </div>
  </div>
}

function Field({ label, children }: { label: string; children: React.ReactNode }) {
  return <div className="min-w-0 space-y-1"><Label>{label}</Label>{children}</div>
}

function SelectField({ label, value, onChange, disabled, children }: { label: string; value: string; onChange: (value: string) => void; disabled?: boolean; children: React.ReactNode }) {
  return <Field label={label}><select className={selectClass} value={value} onChange={(e) => onChange(e.target.value)} disabled={disabled}>{children}</select></Field>
}

function generationLabel(item: CarGenerationOption) {
  const years = item.yearFrom || item.yearTo ? ` · ${item.yearFrom ?? "?"}–${item.yearTo ?? "?"}` : ""
  return `${item.name}${item.mainCode && item.mainCode !== item.name ? ` (${item.mainCode})` : ""}${years}`
}

function fitmentLabel(item: Fitment) {
  const vehicle = [item.brandName, item.carModelName, item.carGenerationName, item.bodyCode, item.engineCode].filter(Boolean)
  const years = item.yearFrom || item.yearTo ? `${item.yearFrom ?? "?"}–${item.yearTo ?? "?"}` : null
  return [...vehicle, years].filter(Boolean).join(" · ") || "Ümumi uyğunluq"
}

function sameFitment(item: Fitment, payload: FitmentPayload) {
  return (item.brandId ?? undefined) === payload.brandId &&
    (item.carModelId ?? undefined) === payload.carModelId &&
    (item.carGenerationId ?? undefined) === payload.carGenerationId &&
    (item.bodyCodeId ?? undefined) === payload.bodyCodeId &&
    (item.engineCodeId ?? undefined) === payload.engineCodeId &&
    (item.yearFrom ?? undefined) === payload.yearFrom &&
    (item.yearTo ?? undefined) === payload.yearTo
}

function numberOrUndefined(value: string) { return value ? Number(value) : undefined }
function sourceValue(value: string) { return value === "InternalSeed" ? 1 : value === "ExternalProvider" ? 3 : 2 }
function statusValue(value: string) { return value === "AdminReviewed" ? 2 : value === "ProviderVerified" ? 3 : value === "Rejected" ? 4 : 1 }
