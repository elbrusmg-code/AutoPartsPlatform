"use client"

import { useState } from "react"
import { Gift } from "lucide-react"
import { toast } from "sonner"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { useGrantPromotionCredits } from "@/features/promotions/hooks"
import { getApiErrorMessage } from "@/lib/api-client"

export default function PromotionCreditsPage() {
  const grant = useGrantPromotionCredits()
  const [target, setTarget] = useState<"seller" | "user">("seller")
  const [targetId, setTargetId] = useState("")
  const [quantity, setQuantity] = useState("3")
  const [reason, setReason] = useState("Manual bump test krediti")

  async function submit() {
    try {
      const id = Number(targetId)
      const result = await grant.mutateAsync({
        sellerProfileId: target === "seller" ? id : undefined,
        userId: target === "user" ? id : undefined,
        creditType: "ManualListingBump",
        quantity: Number(quantity), reason, idempotencyKey: crypto.randomUUID(),
      })
      toast.success(`Kredit əlavə edildi. Yeni balans: ${result?.balance ?? "-"}`)
    } catch (error) { toast.error(getApiErrorMessage(error) || "Kredit əlavə edilmədi.") }
  }

  return <div className="mx-auto max-w-3xl space-y-5">
    <section className="rounded-lg border bg-white p-5 shadow-sm"><p className="text-xs font-bold uppercase text-blue-700">Promotion Pro-3</p><h1 className="mt-1 text-2xl font-bold">Manual bump kreditləri</h1><p className="mt-2 text-sm text-slate-600">Ödəniş fulfillment-i olmadan admin test/foundation krediti əlavə edir. Hər grant ledger və admin log yaradır.</p></section>
    <Card><CardHeader><CardTitle>Kredit əlavə et</CardTitle></CardHeader><CardContent className="grid gap-4 sm:grid-cols-2">
      <Field label="Hədəf"><select value={target} onChange={(e) => setTarget(e.target.value as "seller" | "user")}><option value="seller">Seller profile</option><option value="user">User</option></select></Field>
      <Field label={target === "seller" ? "Seller profile ID" : "User ID"}><input type="number" min="1" value={targetId} onChange={(e) => setTargetId(e.target.value)} /></Field>
      <Field label="Kredit sayı"><input type="number" min="1" value={quantity} onChange={(e) => setQuantity(e.target.value)} /></Field>
      <Field label="Səbəb"><input value={reason} onChange={(e) => setReason(e.target.value)} /></Field>
      <div className="sm:col-span-2 flex justify-end"><Button disabled={grant.isPending || !targetId || Number(quantity) <= 0 || !reason.trim()} onClick={submit}><Gift className="size-4" />{grant.isPending ? "Əlavə edilir..." : "Kredit əlavə et"}</Button></div>
    </CardContent></Card>
  </div>
}

function Field({ label, children }: { label: string; children: React.ReactNode }) { return <label className="grid gap-1 text-sm font-medium"><span>{label}</span><div className="[&_input]:h-10 [&_input]:w-full [&_input]:rounded-md [&_input]:border [&_input]:px-3 [&_select]:h-10 [&_select]:w-full [&_select]:rounded-md [&_select]:border [&_select]:px-3">{children}</div></label> }
