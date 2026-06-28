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

import { useChangeAdminUserBlockStatus } from "../hooks"
import type { AdminUserListItem } from "../types"

export function ChangeUserBlockStatusDialog({
  user,
  open,
  onOpenChange,
}: {
  user?: AdminUserListItem | null
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  const [reason, setReason] = useState("")
  const mutation = useChangeAdminUserBlockStatus()
  const isBlocked = Boolean(user?.isBlocked ?? user?.isBanned)
  const title = isBlocked ? "Bloku aç" : "İstifadəçini blokla"

  async function handleSubmit() {
    if (!user?.id) {
      toast.error("İstifadəçi ID tapılmadı.")
      return
    }

    if (!isBlocked && !reason.trim()) {
      toast.error("Bloklama səbəbini daxil edin.")
      return
    }

    try {
      await mutation.mutateAsync({
        userId: user.id,
        payload: {
          isBanned: !isBlocked,
          reason: reason.trim() || undefined,
        },
      })
      toast.success(isBlocked ? "İstifadəçi bloku açıldı." : "İstifadəçi bloklandı.")
      onOpenChange(false)
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{title}</DialogTitle>
          <DialogDescription>
            {user?.fullName || user?.email || "İstifadəçi"} üçün status dəyişikliyi.
          </DialogDescription>
        </DialogHeader>

        {!isBlocked ? (
          <div className="grid gap-2">
            <Label htmlFor="block-reason">Səbəb</Label>
            <Textarea
              id="block-reason"
              value={reason}
              onChange={(event) => setReason(event.target.value)}
              placeholder="Bloklama səbəbini yazın..."
              className="min-h-28 resize-none"
            />
            <p className="text-xs text-slate-500">
              Səbəb audit üçün saxlanılır və admin tarixçəsində görünə bilər.
            </p>
          </div>
        ) : (
          <div className="rounded-lg border border-blue-100 bg-blue-50 p-3 text-sm text-blue-800">
            Bu istifadəçinin bloku açılacaq və hesab yenidən aktiv ediləcək.
          </div>
        )}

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
            variant={isBlocked ? "default" : "destructive"}
            disabled={mutation.isPending}
            onClick={handleSubmit}
          >
            {mutation.isPending
              ? "Gözləyin..."
              : isBlocked
                ? "Bloku aç"
                : "Blokla"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
