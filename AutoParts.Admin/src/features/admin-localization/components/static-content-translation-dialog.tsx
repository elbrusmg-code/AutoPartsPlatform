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
import { Textarea } from "@/components/ui/textarea"
import { getApiErrorMessage } from "@/lib/api-client"

import { useSaveStaticContentTranslation } from "../hooks"
import type { StaticContent, StaticContentTranslation } from "../types"

export function StaticContentTranslationDialog({
  content,
  translation,
  languageId,
  open,
  onOpenChange,
}: {
  content?: StaticContent | null
  translation?: StaticContentTranslation | null
  languageId?: number | null
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  const [title, setTitle] = useState(
    translation?.title ?? content?.defaultTitle ?? ""
  )
  const [body, setBody] = useState(translation?.body ?? content?.defaultBody ?? "")
  const mutation = useSaveStaticContentTranslation()

  async function handleSubmit() {
    if (!content?.id || !languageId) {
      toast.error("Statik mətn və dil seçimi tələb olunur.")
      return
    }

    try {
      await mutation.mutateAsync({
        staticContentId: content.id,
        languageId,
        title,
        body,
      })
      toast.success("Statik mətn tərcüməsi yadda saxlandı.")
      onOpenChange(false)
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Statik mətn tərcüməsi</DialogTitle>
          <DialogDescription>
            Backend mövcud statik mətn kodu üçün yalnız tərcümə saxlamağı dəstəkləyir.
          </DialogDescription>
        </DialogHeader>

        <div className="space-y-4">
          <div className="grid gap-2">
            <Label>Kod</Label>
            <Input value={content?.code ?? ""} readOnly className="bg-slate-50" />
          </div>
          <div className="grid gap-2">
            <Label>Başlıq</Label>
            <Input
              value={title}
              onChange={(event) => setTitle(event.target.value)}
              placeholder="Tərcümə başlığı"
            />
          </div>
          <div className="grid gap-2">
            <Label>Mətn</Label>
            <Textarea
              value={body}
              onChange={(event) => setBody(event.target.value)}
              placeholder="Tərcümə mətni..."
              className="min-h-40 resize-none"
            />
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
