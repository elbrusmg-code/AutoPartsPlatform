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
import type { LanguageOption } from "@/features/admin-localization/types"
import { getApiErrorMessage } from "@/lib/api-client"

import { useSaveSeoMetadata } from "../hooks"
import type { SeoMetadata, SeoMetadataFilters } from "../types"

const globalLanguageValue = "__global__"

export function SeoMetadataEditDialog({
  metadata,
  defaults,
  languages,
  open,
  onOpenChange,
}: {
  metadata?: SeoMetadata | null
  defaults?: SeoMetadataFilters | null
  languages: LanguageOption[]
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  const [pageCode, setPageCode] = useState(
    metadata?.pageCode ?? defaults?.pageCode ?? ""
  )
  const [languageId, setLanguageId] = useState(
    metadata?.languageId
      ? String(metadata.languageId)
      : defaults?.languageId
        ? String(defaults.languageId)
        : globalLanguageValue
  )
  const [entityName, setEntityName] = useState(
    metadata?.entityName ?? defaults?.entityName ?? ""
  )
  const [entityId, setEntityId] = useState(
    String(metadata?.entityId ?? defaults?.entityId ?? "")
  )
  const [metaTitle, setMetaTitle] = useState(metadata?.metaTitle ?? "")
  const [metaDescription, setMetaDescription] = useState(
    metadata?.metaDescription ?? ""
  )
  const [metaKeywords, setMetaKeywords] = useState(metadata?.metaKeywords ?? "")
  const [ogTitle, setOgTitle] = useState(metadata?.ogTitle ?? "")
  const [ogDescription, setOgDescription] = useState(
    metadata?.ogDescription ?? ""
  )
  const [ogImageUrl, setOgImageUrl] = useState(metadata?.ogImageUrl ?? "")
  const [canonicalUrl, setCanonicalUrl] = useState(metadata?.canonicalUrl ?? "")
  const mutation = useSaveSeoMetadata()

  async function handleSubmit() {
    if (!pageCode.trim()) {
      toast.error("Page code tələb olunur.")
      return
    }

    const parsedEntityId = entityId.trim() ? Number(entityId) : null

    if (entityId.trim() && (!Number.isFinite(parsedEntityId) || parsedEntityId! <= 0)) {
      toast.error("Entity ID müsbət rəqəm olmalıdır.")
      return
    }

    try {
      await mutation.mutateAsync({
        pageCode: pageCode.trim(),
        languageId:
          languageId === globalLanguageValue ? null : Number(languageId),
        entityName: entityName.trim() || null,
        entityId: parsedEntityId,
        metaTitle,
        metaDescription,
        metaKeywords,
        ogTitle,
        ogDescription,
        ogImageUrl,
        canonicalUrl,
      })
      toast.success("SEO metadata yadda saxlandı.")
      onOpenChange(false)
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-2xl">
        <DialogHeader>
          <DialogTitle>
            {metadata ? "SEO metadata redaktəsi" : "Yeni SEO metadata"}
          </DialogTitle>
          <DialogDescription>
            Səhifə, dil və optional entity açarı üzrə metadata saxlayın.
          </DialogDescription>
        </DialogHeader>

        <div className="grid max-h-[70vh] gap-4 overflow-y-auto pr-1 sm:grid-cols-2">
          <div className="grid gap-2">
            <Label>Page code</Label>
            <Input
              value={pageCode}
              onChange={(event) => setPageCode(event.target.value)}
              placeholder="home"
            />
          </div>
          <div className="grid gap-2">
            <Label>Dil</Label>
            <Select value={languageId} onValueChange={setLanguageId}>
              <SelectTrigger className="h-10 w-full">
                <SelectValue placeholder="Dil seçin" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value={globalLanguageValue}>Global</SelectItem>
                {languages.map((language) => (
                  <SelectItem key={language.id} value={String(language.id)}>
                    {language.code} - {language.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>
          <div className="grid gap-2">
            <Label>Entity name</Label>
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
          <div className="grid gap-2 sm:col-span-2">
            <Label>Meta title</Label>
            <Input
              value={metaTitle}
              onChange={(event) => setMetaTitle(event.target.value)}
              placeholder="Səhifə başlığı"
            />
          </div>
          <div className="grid gap-2 sm:col-span-2">
            <Label>Meta description</Label>
            <Textarea
              value={metaDescription}
              onChange={(event) => setMetaDescription(event.target.value)}
              placeholder="Axtarış təsviri..."
              className="min-h-24 resize-none"
            />
          </div>
          <div className="grid gap-2 sm:col-span-2">
            <Label>Keywords</Label>
            <Input
              value={metaKeywords}
              onChange={(event) => setMetaKeywords(event.target.value)}
              placeholder="auto parts, baku"
            />
          </div>
          <div className="grid gap-2">
            <Label>OG title</Label>
            <Input
              value={ogTitle}
              onChange={(event) => setOgTitle(event.target.value)}
            />
          </div>
          <div className="grid gap-2">
            <Label>OG image URL</Label>
            <Input
              value={ogImageUrl}
              onChange={(event) => setOgImageUrl(event.target.value)}
            />
          </div>
          <div className="grid gap-2 sm:col-span-2">
            <Label>OG description</Label>
            <Textarea
              value={ogDescription}
              onChange={(event) => setOgDescription(event.target.value)}
              className="min-h-24 resize-none"
            />
          </div>
          <div className="grid gap-2 sm:col-span-2">
            <Label>Canonical URL</Label>
            <Input
              value={canonicalUrl}
              onChange={(event) => setCanonicalUrl(event.target.value)}
              placeholder="https://example.com/page"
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
