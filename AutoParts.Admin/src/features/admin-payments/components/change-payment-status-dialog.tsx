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
import { Textarea } from "@/components/ui/textarea"
import { getApiErrorMessage } from "@/lib/api-client"

import { useChangeAdminPaymentTransactionStatus } from "../hooks"
import {
  paymentMutationStatusOptions,
  type AdminPaymentTransaction,
} from "../types"

export function ChangePaymentStatusDialog({
  transaction,
  open,
  onOpenChange,
}: {
  transaction?: AdminPaymentTransaction | null
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  const [status, setStatus] = useState(
    normalizeStatus(transaction?.statusCode ?? transaction?.status) || "paid"
  )
  const [reason, setReason] = useState("")
  const [providerReference, setProviderReference] = useState(
    transaction?.providerReference ?? ""
  )
  const mutation = useChangeAdminPaymentTransactionStatus()
  const requiresReason =
    status === "failed" || status === "cancelled" || status === "refunded"

  async function handleSubmit() {
    if (!transaction?.transactionNumber) {
      toast.error("Tranzaksiya nömrəsi tapılmadı.")
      return
    }

    if (requiresReason && !reason.trim()) {
      toast.error("Səbəb daxil edin.")
      return
    }

    try {
      await mutation.mutateAsync({
        transactionNumber: transaction.transactionNumber,
        payload: {
          status,
          reason: reason.trim() || undefined,
          providerReference: providerReference.trim() || undefined,
        },
      })
      toast.success("Ödəniş statusu yeniləndi.")
      onOpenChange(false)
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Ödəniş statusunu dəyiş</DialogTitle>
          <DialogDescription>
            {transaction?.transactionNumber || "Seçilmiş tranzaksiya"} üçün
            yeni status seçin.
          </DialogDescription>
        </DialogHeader>

        <div className="space-y-4">
          <div className="grid gap-2">
            <Label>Status</Label>
            <Select value={status} onValueChange={setStatus}>
              <SelectTrigger className="h-10 w-full">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {paymentMutationStatusOptions.map((item) => (
                  <SelectItem key={item.value} value={item.value}>
                    {item.label}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>

          <div className="grid gap-2">
            <Label htmlFor="provider-reference">
              Provider referansı (istəyə bağlı)
            </Label>
            <Input
              id="provider-reference"
              value={providerReference}
              onChange={(event) => setProviderReference(event.target.value)}
              placeholder="Provider referansı..."
            />
          </div>

          <div className="grid gap-2">
            <Label htmlFor="payment-status-reason">
              Səbəb {requiresReason ? "" : "(istəyə bağlı)"}
            </Label>
            <Textarea
              id="payment-status-reason"
              value={reason}
              onChange={(event) => setReason(event.target.value)}
              placeholder="Status dəyişikliyinin səbəbini yazın..."
              className="min-h-28 resize-none"
            />
            <p className="text-xs text-slate-500">
              Uğursuz, ləğv edilmiş və geri qaytarılmış ödənişlər üçün səbəb
              tələb olunur.
            </p>
          </div>
        </div>

        <DialogFooter>
          <Button
            type="button"
            variant="outline"
            disabled={mutation.isPending}
            onClick={() => onOpenChange(false)}
          >
            Ləğv et
          </Button>
          <Button
            type="button"
            disabled={mutation.isPending}
            onClick={handleSubmit}
          >
            {mutation.isPending ? "Gözləyin..." : "Yadda saxla"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}

function normalizeStatus(value?: string | null) {
  return (value ?? "").trim().replace(/[\s_-]/g, "").toLowerCase()
}
