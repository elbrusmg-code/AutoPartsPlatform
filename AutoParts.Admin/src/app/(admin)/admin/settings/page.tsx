"use client"

import { useEffect, useMemo, useState } from "react"
import { AlertCircle, Save } from "lucide-react"
import { toast } from "sonner"
import { PageHeader } from "@/components/admin/page-header"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Input } from "@/components/ui/input"
import { Label } from "@/components/ui/label"
import { Skeleton } from "@/components/ui/skeleton"
import { Textarea } from "@/components/ui/textarea"
import { useAdminSettings, useUpdateAdminSettings } from "@/features/admin-settings/hooks"
import type { AdminPlatformSettings } from "@/features/admin-settings/types"
import { getApiErrorMessage } from "@/lib/api-client"

type Field = { key: string; label: string; kind?: "textarea" | "boolean" | "number" | "severity"; max?: number }
const sections: { group: string; title: string; fields: Field[] }[] = [
  { group: "General", title: "Ümumi", fields: [{ key: "site.name", label: "Platformanın adı", max: 80 }, { key: "site.description", label: "Platformanın təsviri", kind: "textarea", max: 300 }] },
  { group: "PublicContact", title: "İctimai əlaqə", fields: [{ key: "contact.supportEmail", label: "Dəstək emaili", max: 254 }, { key: "contact.phone", label: "Telefon", max: 50 }, { key: "contact.whatsapp", label: "WhatsApp linki", max: 500 }, { key: "contact.address", label: "Ünvan", max: 200 }, { key: "contact.workingHours", label: "İş saatları", max: 120 }] },
  { group: "Banner", title: "İctimai bildiriş banneri", fields: [{ key: "publicBanner.enabled", label: "Banner aktivdir", kind: "boolean" }, { key: "publicBanner.title", label: "Başlıq", max: 120 }, { key: "publicBanner.message", label: "Mətn", kind: "textarea", max: 500 }, { key: "publicBanner.severity", label: "Səviyyə", kind: "severity" }, { key: "publicBanner.linkLabel", label: "Link mətni", max: 80 }, { key: "publicBanner.linkUrl", label: "Link URL-i", max: 500 }] },
  { group: "Marketplace", title: "Marketplace qaydaları", fields: [{ key: "marketplace.listingApprovalRequired", label: "Elan təsdiqi tələb olunur", kind: "boolean" }, { key: "marketplace.sellerApprovalRequired", label: "Satıcı təsdiqi tələb olunur", kind: "boolean" }] },
  { group: "Promotions", title: "Promosiyalar", fields: [{ key: "promotions.homepagePromotedFeedEnabled", label: "Ana səhifə promo axını aktivdir", kind: "boolean" }, { key: "promotions.maxHomepagePromotedCards", label: "Maksimum promo kart sayı", kind: "number" }] },
]

function flatten(data: AdminPlatformSettings) { return Object.fromEntries(data.groups.flatMap((g) => g.settings.map((s) => [s.key, s.value ?? ""]))) }

export default function AdminSettingsPage() {
  const query = useAdminSettings()
  return <div className="min-w-0 space-y-6"><PageHeader title="Platform ayarları" description="İctimai görünüşü və təhlükəsiz marketplace qaydalarını idarə edin." />{query.isLoading ? <Loading /> : query.isError || !query.data ? <Alert variant="destructive"><AlertCircle className="size-4"/><AlertTitle>Ayarlar yüklənmədi</AlertTitle><AlertDescription><Button variant="outline" className="mt-3" onClick={() => query.refetch()}>Təkrar yoxla</Button></AlertDescription></Alert> : <SettingsForm key={JSON.stringify(query.data)} data={query.data} />}</div>
}

function SettingsForm({ data }: { data: AdminPlatformSettings }) {
  const initial = useMemo(() => flatten(data), [data])
  const [values, setValues] = useState<Record<string, string>>(initial)
  const [baseline, setBaseline] = useState<Record<string, string>>(initial)
  const mutation = useUpdateAdminSettings()
  const dirty = JSON.stringify(values) !== JSON.stringify(baseline)
  useEffect(() => { const warn = (event: BeforeUnloadEvent) => { if (dirty) event.preventDefault() }; window.addEventListener("beforeunload", warn); return () => window.removeEventListener("beforeunload", warn) }, [dirty])
  async function save() {
    const max = Number(values["promotions.maxHomepagePromotedCards"])
    if (!Number.isInteger(max) || max < 1 || max > 12) { toast.error("Promo kart sayı 1–12 aralığında olmalıdır."); return }
    try { const result = await mutation.mutateAsync({ settings: Object.entries(values).map(([key, value]) => ({ key, value })) }); const next = flatten(result); setValues(next); setBaseline(next); toast.success("Ayarlar yadda saxlanıldı.") } catch (error) { toast.error(getApiErrorMessage(error)) }
  }
  return <>
    <div className="grid min-w-0 gap-4 xl:grid-cols-2">{sections.map((section) => <Card key={section.group} className="min-w-0 border-slate-200"><CardHeader><CardTitle className="text-base">{section.title}</CardTitle></CardHeader><CardContent className="space-y-4">{section.fields.map((field) => <SettingField key={field.key} field={field} value={values[field.key] ?? ""} disabled={mutation.isPending} onChange={(value) => setValues((current) => ({ ...current, [field.key]: value }))} />)}</CardContent></Card>)}</div>
    <div className="sticky bottom-3 z-10 flex flex-col gap-3 rounded-xl border bg-white p-3 shadow-lg sm:flex-row sm:items-center sm:justify-between"><span className="text-sm text-slate-600">{dirty ? "Yadda saxlanmamış dəyişikliklər var." : "Bütün dəyişikliklər yadda saxlanılıb."}</span><div className="flex gap-2"><Button variant="outline" disabled={!dirty || mutation.isPending} onClick={() => setValues(baseline)}>Ləğv et</Button><Button disabled={!dirty || mutation.isPending} onClick={save}><Save className="size-4"/>{mutation.isPending ? "Saxlanılır..." : "Yadda saxla"}</Button></div></div>
  </>
}

function SettingField({ field, value, disabled, onChange }: { field: Field; value: string; disabled: boolean; onChange: (value: string) => void }) {
  return <div className="min-w-0 space-y-2"><Label htmlFor={field.key}>{field.label}</Label>{field.kind === "boolean" ? <label className="flex items-center gap-3 rounded-lg border p-3 text-sm"><input id={field.key} type="checkbox" checked={value === "true"} disabled={disabled} onChange={(e) => onChange(String(e.target.checked))}/><span>{value === "true" ? "Aktiv" : "Deaktiv"}</span></label> : field.kind === "severity" ? <select id={field.key} value={value} disabled={disabled} onChange={(e) => onChange(e.target.value)} className="h-10 w-full rounded-md border bg-white px-3 text-sm"><option value="info">Məlumat</option><option value="warning">Xəbərdarlıq</option><option value="danger">Təhlükə</option></select> : field.kind === "textarea" ? <Textarea id={field.key} value={value} maxLength={field.max} disabled={disabled} onChange={(e) => onChange(e.target.value)} /> : <Input id={field.key} type={field.kind === "number" ? "number" : "text"} min={field.kind === "number" ? 1 : undefined} max={field.kind === "number" ? 12 : undefined} maxLength={field.max} value={value} disabled={disabled} onChange={(e) => onChange(e.target.value)} />}</div>
}
function Loading() { return <div className="grid gap-4 xl:grid-cols-2">{Array.from({ length: 5 }).map((_, i) => <Skeleton key={i} className="h-64 rounded-xl" />)}</div> }
