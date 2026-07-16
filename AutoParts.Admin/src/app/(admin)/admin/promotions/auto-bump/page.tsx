"use client"

import Link from "next/link"
import { useState } from "react"
import { toast } from "sonner"
import { Button } from "@/components/ui/button"
import { Badge } from "@/components/ui/badge"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { promotionKeys, useActivateAutoBump, useAdminAutoBumps, useAutoBumpRuns, useChangeAutoBump } from "@/features/promotions/hooks"
import { getApiErrorMessage } from "@/lib/api-client"
import { formatDate } from "@/lib/format"
import { useQueryClient } from "@tanstack/react-query"

export default function AutoBumpPage(){
 const qc=useQueryClient(), subscriptions=useAdminAutoBumps(), runs=useAutoBumpRuns(), activate=useActivateAutoBump(), change=useChangeAutoBump()
 const [listingId,setListingId]=useState("34"),[interval,setInterval]=useState("30"),[days,setDays]=useState("1"),[max,setMax]=useState("2"),[reason,setReason]=useState("Auto Bump QA aktivləşdirməsi")
 const refresh=()=>Promise.all([qc.invalidateQueries({queryKey:promotionKeys.adminAutoBumps}),qc.invalidateQueries({queryKey:promotionKeys.autoBumpRuns})])
 async function submit(){try{await activate.mutateAsync({listingId:+listingId,intervalMinutes:+interval,durationDays:+days,maxBumpCount:+max,reason,startImmediately:true});await refresh();toast.success("Auto Bump aktiv edildi.")}catch(e){toast.error(getApiErrorMessage(e)||"Aktivləşdirmə alınmadı.")}}
 async function action(id:number,a:"cancel"|"suspend"|"resume"){try{await change.mutateAsync({id,action:a,reason:`Admin ${a}`});await refresh();toast.success("Status yeniləndi.")}catch(e){toast.error(getApiErrorMessage(e)||"Status yenilənmədi.")}}
 return <div className="space-y-5"><section className="rounded-lg border bg-white p-5 shadow-sm"><p className="text-xs font-bold uppercase text-blue-700">Promotion Pro-4</p><h1 className="mt-1 text-2xl font-bold">Auto Bump</h1><p className="mt-2 text-sm text-slate-600">Avtomatik irəli çəkmə abunəlikləri və worker icraları.</p></section>
 <Card><CardHeader><CardTitle>Test abunəliyi aktiv et</CardTitle></CardHeader><CardContent className="grid gap-3 sm:grid-cols-5"><Field label="Listing ID" value={listingId} set={setListingId}/><label className="grid gap-1 text-sm">Interval<select className="h-10 rounded-md border px-2" value={interval} onChange={e=>setInterval(e.target.value)}>{[30,60,120,240,480,1440].map(x=><option key={x}>{x}</option>)}</select></label><Field label="Gün" value={days} set={setDays}/><Field label="Maksimum" value={max} set={setMax}/><Field label="Səbəb" value={reason} set={setReason}/><Button className="sm:col-span-5 sm:justify-self-end" disabled={activate.isPending||!reason.trim()} onClick={submit}>Aktiv et</Button></CardContent></Card>
 <Card><CardHeader><CardTitle>Abunəliklər</CardTitle></CardHeader><CardContent className="space-y-3">{subscriptions.data?.map(x=><div key={x.id} className="grid gap-2 rounded-lg border p-3 text-sm lg:grid-cols-[1.5fr_repeat(5,1fr)_auto]"><div><Link className="font-semibold text-blue-700" href={`/listings/${x.listingSlug}`}>{x.listingTitle}</Link><p className="text-slate-500">{x.sellerName}</p></div><div><Badge variant="outline">{x.status}</Badge></div><p>{x.intervalMinutes} dəq.</p><p>{x.completedBumpCount}/{x.maxBumpCount}</p><p>Növbəti: {formatDate(x.nextRunAt)}</p><p>Bitir: {formatDate(x.endsAt)}</p><div className="flex flex-wrap gap-1">{x.status==="Active"?<><Button size="sm" variant="outline" onClick={()=>action(x.id,"suspend")}>Dayandır</Button><Button size="sm" variant="destructive" onClick={()=>action(x.id,"cancel")}>Ləğv et</Button></>:x.status==="Suspended"?<Button size="sm" onClick={()=>action(x.id,"resume")}>Davam et</Button>:null}</div>{x.lastError?<p className="text-red-600 lg:col-span-7">{x.lastError}</p>:null}</div>)}</CardContent></Card>
 <Card><CardHeader><CardTitle>Worker icraları</CardTitle></CardHeader><CardContent className="space-y-2">{runs.data?.map(x=><div key={x.id} className="flex flex-wrap gap-x-5 gap-y-1 rounded border p-3 text-sm"><b>#{x.id}</b><span>{formatDate(x.startedAt)}</span><span>Claimed {x.claimedCount}</span><span className="text-green-700">Succeeded {x.succeededCount}</span><span>Skipped {x.skippedCount}</span><span className="text-red-700">Failed {x.failedCount}</span></div>)}</CardContent></Card></div>
}
function Field({label,value,set}:{label:string;value:string;set:(x:string)=>void}){return <label className="grid gap-1 text-sm">{label}<input className="h-10 min-w-0 rounded-md border px-3" value={value} onChange={e=>set(e.target.value)}/></label>}
