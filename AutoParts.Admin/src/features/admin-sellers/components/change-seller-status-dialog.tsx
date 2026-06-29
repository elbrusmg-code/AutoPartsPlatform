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
import { Label } from "@/components/ui/label"
import { Textarea } from "@/components/ui/textarea"
import { getApiErrorMessage } from "@/lib/api-client"

import { useChangeAdminSellerModerationStatus } from "../hooks"
import {
  sellerModerationActions,
  type AdminSellerModerationItem,
  type SellerModerationAction,
} from "../types"

export function ChangeSellerStatusDialog({
  seller,
  action,
  open,
  onOpenChange,
}: {
  seller?: AdminSellerModerationItem | null
  action?: SellerModerationAction | null
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  const [reason, setReason] = useState("")
  const mutation = useChangeAdminSellerModerationStatus()
  const actionConfig = action ? sellerModerationActions[action] : null
  const requiresReason = action === "reject" || action === "block"

  async function handleSubmit() {
    const sellerProfileId = seller ? getSellerProfileId(seller) : null

    if (!sellerProfileId) {
      toast.error("Satıcı profili ID tapılmadı.")
      return
    }

    if (!actionConfig) {
      toast.error("Status əməliyyatı seçilməyib.")
      return
    }

    if (requiresReason && !reason.trim()) {
      toast.error("Səbəb daxil edin.")
      return
    }

    try {
      await mutation.mutateAsync({
        sellerProfileId,
        payload: {
          status: actionConfig.status,
          reason: reason.trim() || undefined,
        },
      })
      toast.success(getSuccessMessage(action))
      onOpenChange(false)
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{actionConfig?.title ?? "Statusu dəyiş"}</DialogTitle>
          <DialogDescription>
            {seller ? getSellerName(seller) : "Seçilmiş satıcı"} üçün status
            dəyişikliyi.
          </DialogDescription>
        </DialogHeader>

        {actionConfig ? (
          <div className="space-y-3">
            <div className="rounded-lg border border-slate-100 bg-slate-50 p-3 text-sm text-slate-600">
              {actionConfig.description}
            </div>
            <div className="grid gap-2">
              <Label htmlFor="seller-moderation-reason">
                Səbəb {requiresReason ? "" : "(istəyə bağlı)"}
              </Label>
              <Textarea
                id="seller-moderation-reason"
                value={reason}
                onChange={(event) => setReason(event.target.value)}
                placeholder="Qərarın səbəbini yazın..."
                className="min-h-28 resize-none"
              />
              <p className="text-xs text-slate-500">
                Səbəb audit tarixçəsi və moderasiya qeydləri üçün saxlanılır.
              </p>
            </div>
          </div>
        ) : null}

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
            variant={action === "block" || action === "reject" ? "destructive" : "default"}
            disabled={mutation.isPending}
            onClick={handleSubmit}
          >
            {mutation.isPending
              ? "Gözləyin..."
              : actionConfig?.buttonLabel ?? "Yadda saxla"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}

function getSellerName(seller: AdminSellerModerationItem) {
  return (
    seller.displayName ||
    seller.storeName ||
    seller.companyName ||
    seller.title ||
    seller.ownerName ||
    "Adsız satıcı"
  )
}

function getSellerProfileId(seller: AdminSellerModerationItem) {
  return seller.sellerProfileId ?? seller.id
}

function getSuccessMessage(action?: SellerModerationAction | null) {
  if (action === "approve") {
    return "Satıcı təsdiqləndi."
  }

  if (action === "reject") {
    return "Satıcı rədd edildi."
  }

  if (action === "block") {
    return "Satıcı bloklandı."
  }

  return "Satıcı statusu yeniləndi."
}
