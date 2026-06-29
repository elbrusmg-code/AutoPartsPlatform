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

import { useUpdateAdminSetting } from "../hooks"
import type { AdminSetting } from "../types"

export function SettingEditDialog({
  setting,
  open,
  onOpenChange,
}: {
  setting?: AdminSetting | null
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  const [value, setValue] = useState(setting?.value ?? "")
  const mutation = useUpdateAdminSetting()
  const valueType = normalizeType(setting?.valueType ?? setting?.type)
  const isBoolean = valueType === "boolean" || valueType === "bool"

  async function handleSubmit() {
    if (!setting?.key) {
      toast.error("Ayar açarı tapılmadı.")
      return
    }

    try {
      await mutation.mutateAsync({
        key: setting.key,
        payload: { value },
      })
      toast.success("Ayar yeniləndi.")
      onOpenChange(false)
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Ayarı redaktə et</DialogTitle>
          <DialogDescription>
            Public sistem ayarının dəyərini yeniləyin.
          </DialogDescription>
        </DialogHeader>

        <div className="space-y-4">
          <div className="grid gap-2">
            <Label>Açar</Label>
            <Input value={setting?.key ?? ""} readOnly className="bg-slate-50" />
          </div>

          <div className="grid gap-2">
            <Label>Dəyər</Label>
            {isBoolean ? (
              <div className="flex gap-2">
                <Button
                  type="button"
                  variant={value === "true" ? "default" : "outline"}
                  onClick={() => setValue("true")}
                >
                  Aktiv
                </Button>
                <Button
                  type="button"
                  variant={value === "false" ? "default" : "outline"}
                  onClick={() => setValue("false")}
                >
                  Deaktiv
                </Button>
              </div>
            ) : valueType === "json" || (setting?.value?.length ?? 0) > 80 ? (
              <Textarea
                value={value}
                onChange={(event) => setValue(event.target.value)}
                placeholder="Yeni dəyəri yazın..."
                className="min-h-32 resize-none"
              />
            ) : (
              <Input
                value={value}
                onChange={(event) => setValue(event.target.value)}
                placeholder="Yeni dəyəri yazın..."
              />
            )}
          </div>

          {setting?.description ? (
            <div className="rounded-lg border border-slate-100 bg-slate-50 p-3 text-sm text-slate-600">
              {setting.description}
            </div>
          ) : null}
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

function normalizeType(value?: string | null) {
  return (value ?? "").trim().toLowerCase()
}
