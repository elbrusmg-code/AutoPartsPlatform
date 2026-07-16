"use client"

import Link from "next/link"
import { useState } from "react"
import { ArrowLeft, BadgeCheck, Clock3, Coins, Loader2, Rocket, Store } from "lucide-react"
import { useQueryClient } from "@tanstack/react-query"
import { useRouter } from "next/navigation"
import { toast } from "sonner"

import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { listingManagementKeys, useMyListingDetail } from "@/features/listing-management/hooks"
import type { ListingPromotionSummary } from "@/features/listing-management/types"
import { promotionKeys, useActivatePromotionShop, useManualBumpListing, useMyEntitlements, usePromotionShop } from "@/features/promotions/hooks"
import type { PromotionShopPackage, PromotionShopPlan } from "@/features/promotions/types"
import { sellerDashboardKeys } from "@/features/seller-dashboard/hooks"
import { getApiErrorMessage } from "@/lib/api-client"
import { formatDate } from "@/lib/format"
import { cn } from "@/lib/utils"

export function ListingPromotePanel({ listingId, backHref, successHref }: { listingId: number; backHref: string; successHref: string }) {
  const router = useRouter()
  const queryClient = useQueryClient()
  const listingQuery = useMyListingDetail(listingId, Number.isFinite(listingId))
  const shop = usePromotionShop()
  const entitlements = useMyEntitlements()
  const activate = useActivatePromotionShop()
  const manualBump = useManualBumpListing()
  const [packageCode, setPackageCode] = useState<string | null>(null)
  const [planId, setPlanId] = useState<number | null>(null)
  const selectedPackage = shop.data?.packages.find((item) => item.code === packageCode) ?? null
  const selectedPlan = selectedPackage?.plans.find((plan) => plan.id === planId) ?? null
  const listing = listingQuery.data
  const balance = entitlements.data?.manualBump.balance ?? 0
  const blockingPromotion = listing?.activePromotions?.find((promotion) => isBlockingPromotionStatus(promotion.status))

  async function refresh() {
    await Promise.all([
      queryClient.invalidateQueries({ queryKey: promotionKeys.entitlements }),
      queryClient.invalidateQueries({ queryKey: listingManagementKeys.detail(listingId) }),
      queryClient.invalidateQueries({ queryKey: sellerDashboardKeys.listings({ take: 100 }) }),
      queryClient.invalidateQueries({ queryKey: ["public-listings"] }),
    ])
  }

  async function bumpListing() {
    try {
      const result = await manualBump.mutateAsync({ listingId, idempotencyKey: crypto.randomUUID() })
      await refresh()
      toast.success(`Elan yuxarı çəkildi. Qalıq: ${result.remainingBalance} haqq.`)
    } catch (error) { toast.error(getApiErrorMessage(error) || "Elanı yuxarı çəkmək mümkün olmadı.") }
  }

  async function activatePlan() {
    if (!selectedPackage || !selectedPlan) { toast.error("Plan seçin."); return }
    if (selectedPlan.disabledReason) { toast.error("Ödəniş sistemi hələ aktiv deyil."); return }
    const listingLevel = !selectedPackage.targetType.includes("seller") && !selectedPackage.targetType.includes("store") && selectedPackage.packageType !== "ManualBump"
    if (listingLevel && blockingPromotion && selectedPackage.packageType !== "AutoBump") { toast.error("Bu elanda artıq aktiv və ya gözləyən promosyon var."); return }
    try {
      const result = await activate.mutateAsync({ planId: selectedPlan.id, listingId: listingLevel ? listingId : undefined, idempotencyKey: crypto.randomUUID() })
      await refresh()
      toast.success(result.message)
      if (["Vip", "Premium"].includes(selectedPackage.packageType)) router.replace(successHref)
    } catch (error) { toast.error(getApiErrorMessage(error)) }
  }

  if (!Number.isFinite(listingId) || listingId <= 0) return <PromoteError backHref={backHref} message="Elan tapılmadı." />
  if (listingQuery.isLoading || shop.isLoading || entitlements.isLoading) return <PromoteSkeleton />
  if (listingQuery.isError || !listing) return <PromoteError backHref={backHref} message={getApiErrorMessage(listingQuery.error) || "Elan tapılmadı."} />
  const canPromote = listing.canPromote ?? listing.isPublic

  return <div className="mx-auto max-w-5xl space-y-5 overflow-x-hidden">
    <header className="flex flex-col gap-3 rounded-xl border bg-white p-4 shadow-sm sm:flex-row sm:items-center sm:justify-between">
      <div className="min-w-0"><p className="text-xs font-bold uppercase text-blue-700">Elanı önə çıxar</p><h1 className="mt-1 truncate text-xl font-bold text-slate-950 sm:text-2xl">{listing.title || listing.partName || `Elan #${listing.id}`}</h1><p className="mt-1 text-sm text-slate-600">Əvvəl paketi, sonra onun planını seçin.</p></div>
      <Button asChild variant="outline"><Link href={backHref}><ArrowLeft className="size-4" />Geri</Link></Button>
    </header>

    {!canPromote ? <Alert className="border-amber-200 bg-amber-50"><Rocket className="size-4" /><AlertTitle>Elan hələ promosyon üçün hazır deyil</AlertTitle><AlertDescription>Yalnız təsdiqlənmiş və public görünən elanlar önə çıxarıla bilər.</AlertDescription></Alert> : null}

    <Card className="border-blue-200 bg-blue-50/40"><CardContent className="flex flex-col gap-3 p-4 sm:flex-row sm:items-center sm:justify-between"><div><div className="flex items-center gap-2"><Coins className="size-5 text-blue-700" /><strong>Yuxarı çəkmə haqqı</strong></div><div className="mt-2 flex flex-wrap gap-2"><Badge>Qalıq: {balance} haqq</Badge><Badge variant="outline">İstifadə olunub: {entitlements.data?.manualBump.usedCount??0}</Badge></div><p className="mt-2 text-sm text-slate-600">1 haqq istifadə edərək bu elanı siyahıda yuxarı çəkin.</p></div><Button disabled={!canPromote || balance<=0 || manualBump.isPending} onClick={bumpListing}>{manualBump.isPending?<Loader2 className="size-4 animate-spin"/>:<Rocket className="size-4"/>}Elanı yuxarı çək</Button></CardContent></Card>

    {listing.activePromotions?.length ? <CurrentPromotions promotions={listing.activePromotions} /> : null}

    <section><div className="mb-3"><h2 className="text-lg font-bold">1. Paket seçin</h2><p className="text-sm text-slate-500">Beş məhsul qrupundan sizə uyğun olanı açın.</p></div><div className="grid grid-cols-2 gap-2 sm:grid-cols-3 lg:grid-cols-5">{(shop.data?.packages??[]).map((item)=><PackageButton key={item.code} item={item} selected={item.code===packageCode} select={()=>{setPackageCode(item.code);setPlanId(null)}}/>)}</div></section>

    <section className="rounded-xl border bg-white p-4"><div className="mb-3"><h2 className="text-lg font-bold">2. Plan seçin</h2><p className="text-sm text-slate-500">{selectedPackage ? `${selectedPackage.name} üçün real planlar` : "Davam etmək üçün əvvəl paket seçin."}</p></div>{selectedPackage ? <div className="grid gap-2 sm:grid-cols-2 lg:grid-cols-3">{selectedPackage.plans.map((plan)=><PlanButton key={plan.id} plan={plan} selected={plan.id===planId} select={()=>setPlanId(plan.id)}/>)}</div> : <div className="rounded-lg border border-dashed p-6 text-center text-sm font-medium text-slate-500">Plan seçin</div>}</section>

    <div className="sticky bottom-3 z-10 flex flex-col gap-3 rounded-xl border bg-white/95 p-4 shadow-lg backdrop-blur sm:flex-row sm:items-center sm:justify-between"><div><p className="font-bold">{selectedPackage?.name ?? "Paket seçilməyib"}</p><p className="text-sm text-slate-500">{selectedPlan ? planSummary(selectedPlan) : "Plan seçin"}</p>{selectedPlan?.disabledReason ? <p className="text-xs font-medium text-amber-700">Ödəniş sistemi hələ aktiv deyil.</p> : null}</div><Button className="h-11" disabled={!canPromote||!selectedPlan||Boolean(selectedPlan.disabledReason)||activate.isPending} onClick={activatePlan}>{activate.isPending?<Loader2 className="size-4 animate-spin"/>:null}{ctaLabel(selectedPackage)}</Button></div>
  </div>
}

function PackageButton({item,selected,select}:{item:PromotionShopPackage;selected:boolean;select:()=>void}) { const Icon=item.packageType==="ManualBump"?Coins:item.packageType==="AutoBump"?Clock3:item.targetType.includes("store")?Store:Rocket;return <button onClick={select} className={cn("min-h-28 rounded-xl border p-3 text-left transition",selected?"border-blue-600 bg-blue-50 ring-2 ring-blue-100":"bg-white hover:border-blue-300")}><div className="flex items-start justify-between gap-2"><Icon className="size-5 text-blue-700" />{selected?<BadgeCheck className="size-5 text-blue-700"/>:null}</div><p className="mt-3 text-sm font-bold leading-tight">{item.name}</p><p className="mt-1 text-xs text-slate-500">{item.plans.length} plan</p></button> }

function PlanButton({plan,selected,select}:{plan:PromotionShopPlan;selected:boolean;select:()=>void}) { return <button onClick={select} className={cn("rounded-lg border p-3 text-left transition",selected?"border-blue-600 bg-blue-50 ring-2 ring-blue-100":"hover:border-blue-300")}><div className="flex items-center justify-between gap-2"><strong>{plan.label}</strong>{selected?<Badge>Seçildi</Badge>:null}</div><p className="mt-2 text-sm text-slate-600">{planSummary(plan)}</p>{plan.notes?<p className="mt-1 text-xs leading-5 text-slate-500">{plan.notes}</p>:null}<p className="mt-2 text-sm font-bold text-emerald-700">{plan.disabledReason?"Hazırda əlçatan deyil":plan.price>0?`${plan.price} ${plan.currency}`:"Hazırda pulsuz"}</p>{plan.autoBumpIntervalMinutes?<p className="mt-1 text-xs text-slate-500">Hər {plan.autoBumpIntervalMinutes/60} saat · maksimum {plan.autoBumpMaxCount} dəfə</p>:null}</button> }

function planSummary(plan:PromotionShopPlan){if(plan.manualBumpCreditAmount)return `${plan.manualBumpCreditAmount} yuxarı çəkmə haqqı`;if(plan.durationDays)return `${plan.durationDays} gün`;return plan.label}
function ctaLabel(item:PromotionShopPackage|null){if(!item)return "Plan seçin";if(item.packageType==="Vip"||item.packageType==="Premium")return "Sorğu göndər";if(item.targetType.includes("store"))return "Mağaza paketini aktiv et";return "Paketi aktiv et"}

function CurrentPromotions({promotions}:{promotions:ListingPromotionSummary[]}){return <Card><CardHeader className="pb-2"><CardTitle className="text-base">Cari promosyon statusu</CardTitle></CardHeader><CardContent className="space-y-2">{promotions.map((promotion)=><div key={promotion.id} className="flex items-center justify-between gap-3 rounded-lg bg-slate-50 px-3 py-2 text-sm"><div><strong>{promotion.packageName||promotion.type}</strong><p className="text-xs text-slate-500">{formatPromotionStatus(promotion.status)}</p></div><span className="shrink-0 text-xs text-slate-500">{promotion.endsAt?formatDate(promotion.endsAt):"—"}</span></div>)}</CardContent></Card>}
function formatPromotionStatus(value?:string|null){return ({active:"Aktiv",pending:"Admin təsdiqi gözləyir",rejected:"Rədd edildi",expired:"Bitib",cancelled:"Ləğv edildi"} as Record<string,string>)[(value??"").toLowerCase()]??"Admin təsdiqi gözləyir"}
function isBlockingPromotionStatus(value?:string|null){return ["pending","pendingapproval","active"].includes((value??"").toLowerCase())}
function PromoteError({backHref,message}:{backHref:string;message:string}){return <Alert variant="destructive"><AlertTitle>Promosyon səhifəsi açılmadı</AlertTitle><AlertDescription>{message}</AlertDescription><Button asChild variant="outline" className="mt-3"><Link href={backHref}>Geri</Link></Button></Alert>}
function PromoteSkeleton(){return <div className="mx-auto max-w-5xl space-y-4"><Skeleton className="h-24"/><Skeleton className="h-32"/><Skeleton className="h-56"/></div>}
