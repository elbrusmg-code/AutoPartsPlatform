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
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { Textarea } from "@/components/ui/textarea"
import { getApiErrorMessage } from "@/lib/api-client"

import { normalizeReportStatus } from "../api"
import { useChangeAdminReportStatus } from "../hooks"
import {
  reportMutationStatusOptions,
  type AdminReportItem,
} from "../types"

export function ChangeReportStatusDialog({
  report,
  open,
  onOpenChange,
}: {
  report?: AdminReportItem | null
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  const [status, setStatus] = useState(
    normalizeReportStatus(report?.statusCode ?? report?.status) || "reviewing"
  )
  const [note, setNote] = useState("")
  const mutation = useChangeAdminReportStatus()
  const requiresNote =
    status === "resolved" || status === "rejected" || status === "closed"

  async function handleSubmit() {
    if (!report?.id) {
      toast.error("Şikayət ID tapılmadı.")
      return
    }

    if (requiresNote && !note.trim()) {
      toast.error("Qeyd daxil edin.")
      return
    }

    try {
      await mutation.mutateAsync({
        reportId: report.id,
        payload: {
          status,
          note: note.trim() || undefined,
        },
      })
      toast.success("Şikayət statusu yeniləndi.")
      onOpenChange(false)
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Şikayət statusunu dəyiş</DialogTitle>
          <DialogDescription>
            Şikayət #{report?.id ?? "-"} üçün yeni status seçin.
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
                {reportMutationStatusOptions.map((item) => (
                  <SelectItem key={item.value} value={item.value}>
                    {item.label}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>

          <div className="grid gap-2">
            <Label htmlFor="report-status-note">
              Qeyd {requiresNote ? "" : "(istəyə bağlı)"}
            </Label>
            <Textarea
              id="report-status-note"
              value={note}
              onChange={(event) => setNote(event.target.value)}
              placeholder="Status dəyişikliyi üçün admin qeydi..."
              className="min-h-28 resize-none"
            />
            <p className="text-xs text-slate-500">
              Həll edildi, rədd edildi və bağlandı statusları üçün qeyd tələb
              olunur.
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
