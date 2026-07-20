"use client"

import axios from "axios"
import { Flag, LoaderCircle } from "lucide-react"
import { usePathname, useRouter } from "next/navigation"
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
import { useCurrentUser } from "@/features/public-auth/hooks"
import { cn } from "@/lib/utils"

import {
  createReport,
  type ReportReasonType,
  type ReportTargetType,
} from "./api"

const reasons: Array<{ value: ReportReasonType; label: string }> = [
  { value: "Spam", label: "Spam" },
  { value: "Fraud", label: "Dələduzluq şübhəsi" },
  { value: "WrongInformation", label: "Yanlış məlumat" },
  { value: "ProhibitedItem", label: "Qadağan olunmuş məhsul" },
  { value: "Duplicate", label: "Təkrar elan" },
  { value: "SellerBehavior", label: "Satıcı davranışı" },
  { value: "Other", label: "Digər" },
]

export function ReportButton({
  targetType,
  targetId,
  label,
  className,
}: {
  targetType: ReportTargetType
  targetId: number
  label: string
  className?: string
}) {
  const router = useRouter()
  const pathname = usePathname()
  const currentUser = useCurrentUser(true)
  const [open, setOpen] = useState(false)
  const [reasonType, setReasonType] = useState<ReportReasonType>("Spam")
  const [description, setDescription] = useState("")
  const [submitting, setSubmitting] = useState(false)

  function handleTrigger() {
    if (!currentUser.isLoading && !currentUser.data) {
      toast.info("Şikayət göndərmək üçün hesaba daxil olun.")
      router.push(`/login?returnUrl=${encodeURIComponent(pathname || "/")}`)
      return
    }
    setOpen(true)
  }

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setSubmitting(true)
    try {
      await createReport({
        targetType,
        targetId,
        reasonType,
        description: description.trim() || undefined,
      })
      setOpen(false)
      setDescription("")
      setReasonType("Spam")
      toast.success("Şikayətiniz adminə göndərildi.")
    } catch (error) {
      const message = axios.isAxiosError<{ message?: string }>(error)
        ? error.response?.data?.message
        : undefined
      toast.error(message || "Şikayət göndərilə bilmədi.")
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <Dialog open={open} onOpenChange={setOpen}>
      <Button
        type="button"
        variant="ghost"
        className={cn("text-slate-500 hover:text-red-700", className)}
        onClick={handleTrigger}
      >
        <Flag className="size-4" />
        {label}
      </Button>
      <DialogContent className="max-h-[calc(100dvh-2rem)] w-[calc(100%-2rem)] max-w-md overflow-y-auto">
        <form onSubmit={handleSubmit} className="grid gap-4">
          <DialogHeader>
            <DialogTitle>Şikayət göndər</DialogTitle>
            <DialogDescription>
              Səbəbi seçin. Əlavə izah məcburi deyil.
            </DialogDescription>
          </DialogHeader>

          <div className="grid min-w-0 gap-2">
            <Label htmlFor={`report-reason-${targetType}`}>Səbəb</Label>
            <select
              id={`report-reason-${targetType}`}
              value={reasonType}
              onChange={(event) => setReasonType(event.target.value as ReportReasonType)}
              className="h-10 w-full min-w-0 rounded-md border border-input bg-background px-3 text-sm outline-none focus:border-ring focus:ring-2 focus:ring-ring/30"
            >
              {reasons.map((reason) => (
                <option key={reason.value} value={reason.value}>
                  {reason.label}
                </option>
              ))}
            </select>
          </div>

          <div className="grid min-w-0 gap-2">
            <Label htmlFor={`report-description-${targetType}`}>Əlavə məlumat</Label>
            <textarea
              id={`report-description-${targetType}`}
              value={description}
              onChange={(event) => setDescription(event.target.value)}
              maxLength={3000}
              rows={4}
              placeholder="Problemi qısa təsvir edin (istəyə bağlı)"
              className="w-full min-w-0 resize-y rounded-md border border-input bg-background px-3 py-2 text-sm outline-none placeholder:text-muted-foreground focus:border-ring focus:ring-2 focus:ring-ring/30"
            />
          </div>

          <DialogFooter className="mx-0 mb-0 px-0 pb-0">
            <Button type="button" variant="outline" onClick={() => setOpen(false)} disabled={submitting}>
              Ləğv et
            </Button>
            <Button type="submit" disabled={submitting}>
              {submitting ? <LoaderCircle className="size-4 animate-spin" /> : null}
              Göndər
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}
