"use client"

import { useState } from "react"
import { ArrowLeft, Clock3, Coins, ShieldCheck, Store, Trash2 } from "lucide-react"
import { useQueryClient } from "@tanstack/react-query"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import {
  promotionKeys,
  useActivatePromotionShop,
  useManualBumpListing,
  useMyEntitlements,
  usePromotionListingOptions,
  usePromotionShop,
  useRemoveAutoBumpListing,
} from "@/features/promotions/hooks"
import type { PromotionShopPackage, PromotionShopPlan } from "@/features/promotions/types"
import { getApiErrorMessage } from "@/lib/api-client"
import { cn } from "@/lib/utils"

const dateTime = (value?: string | null) => value ? new Date(value).toLocaleString("az-AZ") : "—"
const date = (value?: string | null) => value ? new Date(value).toLocaleDateString("az-AZ") : "—"

export default function SellerPromotionsPage() {
  const shop = usePromotionShop()
  const entitlements = useMyEntitlements()
  const options = usePromotionListingOptions()
  const activate = useActivatePromotionShop()
  const bump = useManualBumpListing()
  const removeAuto = useRemoveAutoBumpListing()
  const queryClient = useQueryClient()
  const [packageCode, setPackageCode] = useState<string | null>(null)
  const [planId, setPlanId] = useState<number | null>(null)
  const [listingId, setListingId] = useState("")
  const [manualListingId, setManualListingId] = useState("")
  const [message, setMessage] = useState<string | null>(null)
  const [manualMessage, setManualMessage] = useState<string | null>(null)
  const selected = shop.data?.packages.find((item) => item.code === packageCode) ?? null

  function openPackage(item: PromotionShopPackage) {
    setPackageCode(item.code)
    setPlanId(item.plans[0]?.id ?? null)
    setListingId("")
    setMessage(null)
  }

  async function activatePlan() {
    if (!selected || !planId) return
    const needsListing = selected.packageType !== "ManualBump" && !selected.targetType.includes("seller") && !selected.targetType.includes("store")
    if (needsListing && !listingId) { setMessage("Elan seçin."); return }
    try {
      const result = await activate.mutateAsync({ planId, listingId: needsListing ? Number(listingId) : undefined, idempotencyKey: crypto.randomUUID() })
      setMessage(result.message)
      await queryClient.invalidateQueries({ queryKey: promotionKeys.entitlements })
    } catch (error) { setMessage(getApiErrorMessage(error)) }
  }

  async function bumpListing() {
    if (!manualListingId) { setManualMessage("Elan seçin."); return }
    try {
      const result = await bump.mutateAsync({ listingId: Number(manualListingId), idempotencyKey: crypto.randomUUID() })
      setManualMessage(`Elan yuxarı çəkildi. Qalıq: ${result.remainingBalance} haqq.`)
      await queryClient.invalidateQueries({ queryKey: promotionKeys.entitlements })
    } catch (error) { setManualMessage(getApiErrorMessage(error)) }
  }

  async function removeListing(subscriptionId: number, attachedListingId: number) {
    try {
      await removeAuto.mutateAsync({ subscriptionId, listingId: attachedListingId })
      setManualMessage("Elan avtomatik yuxarı çəkmədən çıxarıldı.")
      await queryClient.invalidateQueries({ queryKey: promotionKeys.entitlements })
    } catch (error) { setManualMessage(getApiErrorMessage(error)) }
  }

  return <div className="mx-auto max-w-7xl space-y-8 overflow-x-hidden">
    <header className="rounded-xl border bg-white p-5">
      <p className="text-xs font-bold uppercase text-blue-700">Seller promotions</p>
      <h1 className="mt-1 text-2xl font-bold sm:text-3xl">Promosyon paketləri</h1>
      <p className="mt-2 text-sm text-slate-600">Paket seçin və aktiv paketlərinizi bir səhifədən idarə edin.</p>
    </header>

    {!selected ? <PackageShop packages={shop.data?.packages ?? []} open={openPackage} /> :
      <PackageDetail item={selected} planId={planId} setPlanId={setPlanId} listingId={listingId} setListingId={setListingId} listings={options.data ?? []} busy={activate.isPending} message={message} back={() => setPackageCode(null)} submit={activatePlan} />}

    <ActivePackages data={entitlements.data} listings={options.data ?? []} manualListingId={manualListingId} setManualListingId={setManualListingId} bump={bumpListing} bumpBusy={bump.isPending} message={manualMessage} remove={removeListing} removeBusy={removeAuto.isPending} />
  </div>
}

function PackageShop({ packages, open }: { packages: PromotionShopPackage[]; open: (item: PromotionShopPackage) => void }) {
  return <section><h2 className="mb-3 text-xl font-bold">Paket mağazası</h2><div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-5">{packages.map((item) =>
    <button key={item.code} onClick={() => open(item)} className="min-h-44 rounded-xl border bg-white p-4 text-left shadow-sm transition hover:border-blue-400 hover:shadow-md">
      <Badge variant="outline">{item.plans.length} plan</Badge><h3 className="mt-3 font-bold text-slate-950">{item.name}</h3><p className="mt-2 line-clamp-3 text-sm text-slate-600">{item.description}</p><span className="mt-4 inline-block text-sm font-bold text-blue-700">Planlara bax</span>
    </button>)}</div></section>
}

function PackageDetail({ item, planId, setPlanId, listingId, setListingId, listings, busy, message, back, submit }: { item: PromotionShopPackage; planId: number | null; setPlanId: (id: number) => void; listingId: string; setListingId: (id: string) => void; listings: Array<{id:number;title:string}>; busy: boolean; message: string | null; back: () => void; submit: () => void }) {
  const needsListing = item.packageType !== "ManualBump" && !item.targetType.includes("seller") && !item.targetType.includes("store")
  const chosen = item.plans.find((plan) => plan.id === planId)
  const moderation = item.packageType === "Vip" || item.packageType === "Premium"
  return <section className="space-y-4"><Button variant="ghost" onClick={back}><ArrowLeft className="size-4" />Paketlərə qayıt</Button><Card><CardHeader><CardTitle>{item.name}</CardTitle><p className="text-sm text-slate-600">{item.description}</p><div className="flex flex-wrap gap-1">{item.benefits.map((benefit) => <Badge key={benefit} variant="outline">{benefit}</Badge>)}</div></CardHeader><CardContent className="space-y-5"><div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">{item.plans.map((plan) => <PlanCard key={plan.id} plan={plan} selected={plan.id === planId} choose={() => setPlanId(plan.id)} />)}</div>{needsListing ? <label className="grid max-w-xl gap-1 text-sm font-semibold">Elan seçin<select className="h-11 min-w-0 rounded-md border bg-white px-3" value={listingId} onChange={(event) => setListingId(event.target.value)}><option value="">Elan seçin</option>{listings.map((listing) => <option key={listing.id} value={listing.id}>{listing.title}</option>)}</select></label> : null}{message ? <p className="rounded-md bg-slate-100 p-3 text-sm">{message}</p> : null}<Button disabled={!chosen || Boolean(chosen.disabledReason) || busy} onClick={submit}>{chosen?.disabledReason ? "Paket almaq mümkün deyil" : moderation ? "Təsdiqə göndər" : "Paketi aktiv et"}</Button>{chosen?.disabledReason ? <p className="text-sm text-amber-700">Ödəniş sistemi hələ aktiv deyil.</p> : null}</CardContent></Card></section>
}

function PlanCard({ plan, selected, choose }: { plan: PromotionShopPlan; selected: boolean; choose: () => void }) {
  return <button onClick={choose} className={cn("rounded-lg border p-4 text-left", selected ? "border-blue-600 bg-blue-50 ring-1 ring-blue-600" : "bg-white hover:border-blue-300")}><div className="flex items-center justify-between gap-2"><strong>{plan.label}</strong>{plan.isRecommended ? <Badge>Tövsiyə</Badge> : plan.isPopular ? <Badge variant="secondary">Populyar</Badge> : null}</div><p className="mt-2 text-lg font-bold">{plan.price} {plan.currency}</p>{plan.manualBumpCreditAmount ? <p className="mt-2 text-xs text-slate-600">{plan.manualBumpCreditAmount} haqq</p> : null}{plan.autoBumpIntervalMinutes ? <p className="mt-2 text-xs text-slate-600">Hər {plan.autoBumpIntervalMinutes / 60} saat · maksimum {plan.autoBumpMaxCount} dəfə</p> : null}</button>
}

function ActivePackages({ data, listings, manualListingId, setManualListingId, bump, bumpBusy, message, remove, removeBusy }: { data: ReturnType<typeof useMyEntitlements>["data"]; listings: Array<{id:number;title:string}>; manualListingId: string; setManualListingId: (id:string)=>void; bump:()=>void; bumpBusy:boolean; message:string|null; remove:(subscriptionId:number,listingId:number)=>void; removeBusy:boolean }) {
  const balance = data?.manualBump.balance ?? 0
  return <section className="space-y-4"><div><h2 className="text-xl font-bold">Aktiv paketlərim</h2><p className="text-sm text-slate-600">Haqlarınızı, avtomatik qaldırmaları və promosyon statuslarını idarə edin.</p></div>
    <div className="grid gap-4 lg:grid-cols-2">
      <Card><CardHeader><CardTitle className="flex items-center gap-2"><Coins className="size-5 text-blue-700" />Yuxarı çəkmə haqqı</CardTitle></CardHeader><CardContent className="space-y-3"><p className="text-3xl font-bold">Qalıq: {balance} haqq</p>{data?.manualBump.lastUsedAt ? <p className="text-sm text-slate-500">Son istifadə: {dateTime(data.manualBump.lastUsedAt)}</p> : null}{balance > 0 ? <><label className="grid gap-1 text-sm font-semibold">Elan seç və yuxarı çək<select className="h-11 min-w-0 rounded-md border bg-white px-3" value={manualListingId} onChange={(event)=>setManualListingId(event.target.value)}><option value="">Elan seçin</option>{listings.map((listing)=><option key={listing.id} value={listing.id}>{listing.title}</option>)}</select></label><Button onClick={bump} disabled={bumpBusy || !manualListingId}>Elanı yuxarı çək</Button></> : <p className="rounded-md bg-amber-50 p-3 text-sm text-amber-800">Yuxarı çəkmə haqqınız yoxdur. Paket alın.</p>}{message ? <p className="rounded-md bg-emerald-50 p-3 text-sm text-emerald-800">{message}</p> : null}</CardContent></Card>

      {data?.autoBumpSubscriptions.map((subscription)=><Card key={subscription.id}><CardHeader><CardTitle className="flex items-center gap-2"><Clock3 className="size-5 text-blue-700" />Avtomatik yuxarı çəkmə</CardTitle></CardHeader><CardContent className="space-y-3"><div className="flex flex-wrap gap-2"><Badge>{subscription.statusLabel}</Badge><Badge variant="outline">{subscription.planName}</Badge></div><dl className="grid grid-cols-2 gap-2 text-sm"><div><dt className="text-slate-500">Interval</dt><dd className="font-semibold">Hər {subscription.intervalMinutes/60} saatdan bir</dd></div><div><dt className="text-slate-500">İstifadə</dt><dd className="font-semibold">{subscription.completedBumpCount} / {subscription.maxBumpCount} dəfə</dd></div><div><dt className="text-slate-500">Aktiv elan</dt><dd className="font-semibold">{subscription.activeListingCount} / {subscription.listingCapacity}</dd></div><div><dt className="text-slate-500">Növbəti daşıma</dt><dd className="font-semibold">{dateTime(subscription.nextRunAt)}</dd></div><div className="col-span-2"><dt className="text-slate-500">Bitmə tarixi</dt><dd className="font-semibold">{dateTime(subscription.endsAt)}</dd></div></dl>{subscription.listings.map((listing)=><div key={listing.id} className="flex items-center justify-between gap-3 rounded-md border p-3"><span className="min-w-0 truncate text-sm font-semibold">{listing.title}</span><Button size="sm" variant="outline" disabled={removeBusy} onClick={()=>remove(subscription.id,listing.id)}><Trash2 className="size-4" />Çıxar</Button></div>)}</CardContent></Card>)}

      <Card><CardHeader><CardTitle className="flex items-center gap-2"><ShieldCheck className="size-5 text-blue-700" />VIP/Premium müraciətlərim</CardTitle></CardHeader><CardContent className="space-y-3">{data?.listingPromotions.length ? data.listingPromotions.map((promotion)=><div key={promotion.id} className="rounded-lg border p-3"><div className="flex flex-wrap items-center gap-2"><strong>{promotion.packageName}</strong><Badge variant={promotion.status==="Active"?"default":"outline"}>{promotion.statusLabel}</Badge></div><p className="mt-1 text-sm">{promotion.listingTitle}</p><p className="text-xs text-slate-500">Plan: {promotion.planName} · {date(promotion.startsAt)} — {date(promotion.endsAt)}</p>{promotion.status==="Active" ? <p className="mt-1 text-xs text-emerald-700">Public {promotion.type} blokunda görünür.</p> : null}{promotion.rejectionReason ? <p className="mt-1 text-xs text-red-700">Səbəb: {promotion.rejectionReason}</p> : null}</div>) : <p className="text-sm text-slate-500">VIP/Premium müraciəti yoxdur.</p>}</CardContent></Card>

      <Card><CardHeader><CardTitle className="flex items-center gap-2"><Store className="size-5 text-blue-700" />Premium mağaza</CardTitle></CardHeader><CardContent className="space-y-3">{data?.storeSubscription ? <><div className="flex flex-wrap gap-2"><Badge>{data.storeSubscription.statusLabel}</Badge><Badge variant="outline">{data.storeSubscription.planName}</Badge></div><p className="text-sm">Bitmə tarixi: <strong>{dateTime(data.storeSubscription.endsAt)}</strong></p><ul className="list-disc space-y-1 pl-5 text-sm text-slate-600">{data.storeSubscription.benefits.map((benefit)=><li key={benefit}>{benefit}</li>)}</ul></> : <p className="text-sm text-slate-500">Premium mağaza paketi aktiv deyil.</p>}</CardContent></Card>
    </div>
  </section>
}
