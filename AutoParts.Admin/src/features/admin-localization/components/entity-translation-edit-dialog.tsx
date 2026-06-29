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

import { useSaveEntityTranslation } from "../hooks"
import type {
  EntityTranslation,
  EntityTranslationsFilters,
  LanguageOption,
} from "../types"

export function EntityTranslationEditDialog({
  translation,
  defaults,
  languages,
  open,
  onOpenChange,
}: {
  translation?: EntityTranslation | null
  defaults?: EntityTranslationsFilters | null
  languages: LanguageOption[]
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  const [entityName, setEntityName] = useState(
    translation?.entityName ?? defaults?.entityName ?? ""
  )
  const [entityId, setEntityId] = useState(
    String(translation?.entityId ?? defaults?.entityId ?? "")
  )
  const [fieldName, setFieldName] = useState(translation?.fieldName ?? "")
  const [languageId, setLanguageId] = useState(
    String(translation?.languageId ?? defaults?.languageId ?? "")
  )
  const [value, setValue] = useState(translation?.value ?? "")
  const mutation = useSaveEntityTranslation()

  async function handleSubmit() {
    const parsedEntityId = Number(entityId)
    const parsedLanguageId = Number(languageId)

    if (
      !entityName.trim() ||
      !fieldName.trim() ||
      !Number.isFinite(parsedEntityId) ||
      parsedEntityId <= 0 ||
      !Number.isFinite(parsedLanguageId) ||
      parsedLanguageId <= 0
    ) {
      toast.error("Entity, field, entity ID və dil seçimi tələb olunur.")
      return
    }

    try {
      await mutation.mutateAsync({
        entityName: entityName.trim(),
        entityId: parsedEntityId,
        fieldName: fieldName.trim(),
        languageId: parsedLanguageId,
        value,
      })
      toast.success("Tərcümə yadda saxlandı.")
      onOpenChange(false)
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>
            {translation ? "Tərcüməni redaktə et" : "Yeni tərcümə"}
          </DialogTitle>
          <DialogDescription>
            Entity sahəsi üçün admin lokalizasiya dəyərini yeniləyin.
          </DialogDescription>
        </DialogHeader>

        <div className="grid gap-4 sm:grid-cols-2">
          <div className="grid gap-2">
            <Label>Entity</Label>
            <Input
              value={entityName}
              onChange={(event) => setEntityName(event.target.value)}
              placeholder="Listing"
            />
          </div>
          <div className="grid gap-2">
            <Label>Entity ID</Label>
            <Input
              value={entityId}
              onChange={(event) => setEntityId(event.target.value)}
              inputMode="numeric"
              placeholder="1"
            />
          </div>
          <div className="grid gap-2">
            <Label>Field</Label>
            <Input
              value={fieldName}
              onChange={(event) => setFieldName(event.target.value)}
              placeholder="Title"
            />
          </div>
          <div className="grid gap-2">
            <Label>Dil</Label>
            <Select value={languageId} onValueChange={setLanguageId}>
              <SelectTrigger className="h-10 w-full">
                <SelectValue placeholder="Dil seçin" />
              </SelectTrigger>
              <SelectContent>
                {languages.map((language) => (
                  <SelectItem key={language.id} value={String(language.id)}>
                    {language.code} - {language.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>
          <div className="grid gap-2 sm:col-span-2">
            <Label>Dəyər</Label>
            <Textarea
              value={value}
              onChange={(event) => setValue(event.target.value)}
              placeholder="Tərcümə dəyəri..."
              className="min-h-32 resize-none"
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
