import { CreditCard, ShieldCheck } from "lucide-react"

import { StatusBadge } from "@/components/admin/status-badge"
import { Card, CardContent } from "@/components/ui/card"

import type { AdminPaymentProvider } from "../types"

export function PaymentProviderCard({
  provider,
}: {
  provider: AdminPaymentProvider
}) {
  return (
    <Card className="border-slate-200 bg-white shadow-sm shadow-slate-200/60">
      <CardContent className="flex items-start gap-3 p-4">
        <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
          <CreditCard className="size-5" />
        </span>
        <div className="min-w-0 flex-1">
          <div className="flex items-start justify-between gap-3">
            <div className="min-w-0">
              <p className="truncate text-sm font-semibold text-slate-950">
                {provider.name || "Adsız provider"}
              </p>
              <p className="text-xs text-slate-500">{provider.code || "-"}</p>
            </div>
            <StatusBadge value={provider.isActive ?? false} />
          </div>
          <div className="mt-3 flex flex-wrap gap-2">
            {provider.isManual ? (
              <span className="rounded-md bg-slate-100 px-2 py-1 text-xs font-medium text-slate-600">
                Manual
              </span>
            ) : null}
            {provider.supports3DSecure ? (
              <span className="inline-flex items-center gap-1 rounded-md bg-emerald-50 px-2 py-1 text-xs font-medium text-emerald-700">
                <ShieldCheck className="size-3" />
                3D Secure
              </span>
            ) : null}
          </div>
        </div>
      </CardContent>
    </Card>
  )
}
