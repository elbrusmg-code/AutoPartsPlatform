"use client"

import { useState } from "react"
import { Plus, Save, X } from "lucide-react"
import { useQueryClient } from "@tanstack/react-query"
import { toast } from "sonner"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { useCurrencies } from "@/features/public-catalog/hooks"
import { getApiErrorMessage } from "@/lib/api-client"
import { formatMoney } from "@/lib/format"
import { promotionKeys, useAdminPromotionPackages, useChangePromotionPackageStatus, useCreatePromotionPackage, useUpdatePromotionPackage } from "@/features/promotions/hooks"
import type { PromotionPackage, UpsertPromotionPackagePayload } from "@/features/promotions/types"

const packageTypes = ["ManualBump", "AutoBump", "Vip", "Premium", "Featured", "SearchBoost", "StorePremium", "SellerPlan"]
const targets = ["listing", "seller", "store"]

const emptyForm: UpsertPromotionPackagePayload = {
  code: "", name: "", packageType: "ManualBump", targetType: "listing", price: 0,
  futurePrice: null, isFreeCurrently: true, currencyId: 0, durationDays: null,
  manualBumpCreditAmount: null, autoBumpIntervalMinutes: null, autoBumpMaxCount: null,
  enablesVip: false, enablesPremium: false, enablesSearchBoost: false, makesFeatured: false,
  highlightsListing: false, movesToTop: false, displayPriority: 0, isActive: true,
}

export default function PromotionPackagesPage() {
  const queryClient = useQueryClient()
  const packagesQuery = useAdminPromotionPackages()
  const currenciesQuery = useCurrencies()
  const create = useCreatePromotionPackage()
  const update = useUpdatePromotionPackage()
  const status = useChangePromotionPackageStatus()
  const [editingId, setEditingId] = useState<number | null>(null)
  const [showForm, setShowForm] = useState(false)
  const [form, setForm] = useState(emptyForm)
  const currencies = currenciesQuery.data ?? []

  function edit(item: PromotionPackage) {
    setEditingId(item.id); setShowForm(true)
    setForm({
      code: item.code ?? "", name: item.name, description: item.description ?? "",
      packageType: item.packageType ?? item.promotionTypeCode ?? "Featured", targetType: normalizeTarget(item.targetType),
      price: item.price ?? 0, futurePrice: item.futurePrice ?? null, isFreeCurrently: item.isFreeCurrently ?? true,
      currencyId: item.currencyId ?? currencies[0]?.id ?? 0, durationDays: item.durationDays ?? null,
      manualBumpCreditAmount: item.manualBumpCreditAmount ?? null, autoBumpIntervalMinutes: item.autoBumpIntervalMinutes ?? null,
      autoBumpMaxCount: item.autoBumpMaxCount ?? null, enablesVip: item.enablesVip ?? item.makesVip ?? false,
      enablesPremium: item.enablesPremium ?? false, enablesSearchBoost: item.enablesSearchBoost ?? item.movesToTop ?? false,
      makesFeatured: item.makesFeatured ?? false, highlightsListing: item.highlightsListing ?? false,
      movesToTop: item.movesToTop ?? false, displayPriority: item.displayPriority ?? 0,
      allowedSellerType: item.allowedSellerType ?? "", notes: item.notes ?? "", isActive: item.isActive ?? true,
    })
  }

  async function save() {
    try {
      if (editingId) await update.mutateAsync({ id: editingId, payload: form })
      else await create.mutateAsync(form)
      await queryClient.invalidateQueries({ queryKey: promotionKeys.adminPackages })
      await queryClient.invalidateQueries({ queryKey: promotionKeys.packages })
      toast.success(editingId ? "Paket yeniləndi." : "Paket yaradıldı.")
      closeForm()
    } catch (error) { toast.error(getApiErrorMessage(error) || "Paket saxlanmadı.") }
  }

  async function toggle(item: PromotionPackage) {
    try {
      await status.mutateAsync({ id: item.id, isActive: !(item.isActive ?? true) })
      await Promise.all([
        queryClient.invalidateQueries({ queryKey: promotionKeys.adminPackages }),
        queryClient.invalidateQueries({ queryKey: promotionKeys.packages }),
      ])
      toast.success("Paket statusu yeniləndi.")
    } catch (error) { toast.error(getApiErrorMessage(error) || "Status dəyişmədi.") }
  }

  function closeForm() { setEditingId(null); setShowForm(false); setForm({ ...emptyForm, currencyId: currencies.find((x) => x.isDefault)?.id ?? currencies[0]?.id ?? 0 }) }

  return <div className="space-y-5">
    <section className="flex flex-col gap-3 rounded-lg border bg-white p-5 shadow-sm sm:flex-row sm:items-center sm:justify-between">
      <div><p className="text-xs font-bold uppercase text-blue-700">Promotion Pro-2</p><h1 className="mt-1 text-2xl font-bold">Promotion paketləri</h1><p className="mt-1 text-sm text-slate-500">Paket kataloqu və gələcək kredit/auto-bump parametrləri.</p></div>
      <Button onClick={() => { closeForm(); setShowForm(true) }}><Plus className="size-4" /> Yeni paket</Button>
    </section>

    {showForm ? <PackageForm form={form} setForm={setForm} editing={Boolean(editingId)} busy={create.isPending || update.isPending} onSave={save} onClose={closeForm} /> : null}

    <Card><CardHeader><CardTitle>Paket kataloqu</CardTitle></CardHeader><CardContent className="space-y-3">
      {packagesQuery.isLoading ? <p className="text-sm text-slate-500">Yüklənir...</p> : packagesQuery.isError ? <p className="text-sm text-rose-700">Paketlər yüklənmədi.</p> : (packagesQuery.data ?? []).map((item) =>
        <article key={item.id} className="grid gap-3 rounded-lg border p-4 lg:grid-cols-[1fr_auto] lg:items-center">
          <div className="min-w-0 space-y-2"><div className="flex flex-wrap items-center gap-2"><h2 className="font-bold">{item.name}</h2><Badge>{item.packageType ?? item.promotionTypeCode}</Badge><Badge variant="outline">{normalizeTarget(item.targetType)}</Badge><Badge className={item.isActive ? "bg-emerald-100 text-emerald-800" : "bg-slate-100 text-slate-700"}>{item.isActive ? "Aktiv" : "Passiv"}</Badge></div>
            <p className="font-mono text-xs text-slate-500">{item.code}</p>
            <div className="flex flex-wrap gap-x-4 gap-y-1 text-sm text-slate-600"><span>{item.isFreeCurrently ? "Hazırda pulsuz" : formatMoney(item.price, item.currencyCode ?? "AZN")}</span>{item.durationDays ? <span>{item.durationDays} gün</span> : null}{item.manualBumpCreditAmount ? <span>{item.manualBumpCreditAmount} kredit</span> : null}{item.autoBumpIntervalMinutes ? <span>Hər {item.autoBumpIntervalMinutes} dəq. / max {item.autoBumpMaxCount}</span> : null}</div>
            <div className="flex flex-wrap gap-1">{benefits(item).map((x) => <Badge key={x} variant="outline">{x}</Badge>)}</div>{item.notes ? <p className="text-sm text-slate-500">{item.notes}</p> : null}
          </div><div className="flex gap-2"><Button variant="outline" onClick={() => edit(item)}>Redaktə</Button><Button variant="outline" disabled={status.isPending} onClick={() => toggle(item)}>{item.isActive ? "Deaktiv et" : "Aktiv et"}</Button></div>
        </article>)}
    </CardContent></Card>
  </div>
}

function PackageForm({ form, setForm, editing, busy, onSave, onClose }: { form: UpsertPromotionPackagePayload; setForm: React.Dispatch<React.SetStateAction<UpsertPromotionPackagePayload>>; editing: boolean; busy: boolean; onSave: () => void; onClose: () => void }) {
  const currencies = useCurrencies().data ?? []
  const set = <K extends keyof UpsertPromotionPackagePayload>(key: K, value: UpsertPromotionPackagePayload[K]) => setForm((x) => ({ ...x, [key]: value }))
  return <Card><CardHeader className="flex-row items-center justify-between"><CardTitle>{editing ? "Paketi redaktə et" : "Yeni paket"}</CardTitle><Button size="icon" variant="ghost" onClick={onClose}><X className="size-4" /></Button></CardHeader><CardContent className="grid gap-4 md:grid-cols-2 lg:grid-cols-3">
    <Field label="Ad"><input value={form.name} onChange={(e) => set("name", e.target.value)} /></Field><Field label="Kod"><input value={form.code} onChange={(e) => set("code", e.target.value)} /></Field>
    <Field label="Paket tipi"><select value={form.packageType} onChange={(e) => set("packageType", e.target.value)}>{packageTypes.map((x) => <option key={x}>{x}</option>)}</select></Field>
    <Field label="Hədəf"><select value={form.targetType} onChange={(e) => set("targetType", e.target.value)}>{targets.map((x) => <option key={x}>{x}</option>)}</select></Field>
    <Field label="Valyuta"><select value={form.currencyId} onChange={(e) => set("currencyId", Number(e.target.value))}>{currencies.map((x) => <option key={x.id} value={x.id}>{x.code}</option>)}</select></Field>
    <NumberField label="Qiymət" value={form.price} onChange={(x) => set("price", x ?? 0)} /><NumberField label="Gələcək qiymət" value={form.futurePrice} onChange={(x) => set("futurePrice", x)} />
    <NumberField label="Müddət (gün)" value={form.durationDays} onChange={(x) => set("durationDays", x)} /><NumberField label="Manual bump krediti" value={form.manualBumpCreditAmount} onChange={(x) => set("manualBumpCreditAmount", x)} />
    <NumberField label="Auto-bump intervalı (dəq.)" value={form.autoBumpIntervalMinutes} onChange={(x) => set("autoBumpIntervalMinutes", x)} /><NumberField label="Auto-bump max sayı" value={form.autoBumpMaxCount} onChange={(x) => set("autoBumpMaxCount", x)} /><NumberField label="Display priority" value={form.displayPriority} onChange={(x) => set("displayPriority", x ?? 0)} />
    <Field label="İcazəli seller tipi"><input value={form.allowedSellerType ?? ""} onChange={(e) => set("allowedSellerType", e.target.value)} /></Field>
    <div className="md:col-span-2 lg:col-span-3 flex flex-wrap gap-4">{([['isFreeCurrently','Hazırda pulsuz'],['enablesVip','VIP'],['enablesPremium','Premium'],['enablesSearchBoost','SearchBoost'],['makesFeatured','Featured'],['highlightsListing','Highlight'],['movesToTop','MovesToTop'],['isActive','Aktiv']] as const).map(([key,label]) => <label key={key} className="flex items-center gap-2 text-sm"><input type="checkbox" checked={form[key]} onChange={(e) => set(key, e.target.checked)} />{label}</label>)}</div>
    <Field label="Qeyd" wide><textarea rows={3} value={form.notes ?? ""} onChange={(e) => set("notes", e.target.value)} /></Field>
    <div className="md:col-span-2 lg:col-span-3 flex justify-end gap-2"><Button variant="outline" onClick={onClose}>İmtina</Button><Button disabled={busy} onClick={onSave}><Save className="size-4" /> Saxla</Button></div>
  </CardContent></Card>
}

function Field({ label, children, wide = false }: { label: string; children: React.ReactNode; wide?: boolean }) { return <label className={`grid gap-1 text-sm font-medium ${wide ? "md:col-span-2 lg:col-span-3" : ""}`}><span>{label}</span><div className="[&_input]:h-10 [&_input]:w-full [&_input]:rounded-md [&_input]:border [&_input]:px-3 [&_select]:h-10 [&_select]:w-full [&_select]:rounded-md [&_select]:border [&_select]:px-3 [&_textarea]:w-full [&_textarea]:rounded-md [&_textarea]:border [&_textarea]:p-3">{children}</div></label> }
function NumberField({ label, value, onChange }: { label: string; value?: number | null; onChange: (value: number | null) => void }) { return <Field label={label}><input type="number" min="0" value={value ?? ""} onChange={(e) => onChange(e.target.value === "" ? null : Number(e.target.value))} /></Field> }
function normalizeTarget(value?: string | null) { return value?.toLowerCase() === "seller_profile" ? "seller" : value?.toLowerCase() || "listing" }
function benefits(item: PromotionPackage) { const result: string[] = []; if (item.enablesVip || item.makesVip) result.push("VIP"); if (item.enablesPremium) result.push("Premium"); if (item.enablesSearchBoost || item.movesToTop) result.push("SearchBoost"); if (item.makesFeatured) result.push("Featured"); if (item.highlightsListing) result.push("Highlight"); return result }
