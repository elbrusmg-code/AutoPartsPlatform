"use client"

import { useState } from "react"
import { Plus, RefreshCcw, Search } from "lucide-react"
import { toast } from "sonner"

import { EmptyState } from "@/components/admin/empty-state"
import { LoadingCard } from "@/components/admin/loading-card"
import { PageHeader } from "@/components/admin/page-header"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import { Label } from "@/components/ui/label"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { useLanguages } from "@/features/admin-localization/hooks"
import { SeoMetadataEditDialog } from "@/features/admin-seo/components/seo-metadata-edit-dialog"
import { SeoMetadataTable } from "@/features/admin-seo/components/seo-metadata-table"
import { useSeoMetadata } from "@/features/admin-seo/hooks"
import type { SeoMetadata, SeoMetadataFilters } from "@/features/admin-seo/types"
import { getApiErrorMessage } from "@/lib/api-client"

const globalLanguageValue = "__global__"

export default function AdminSeoPage() {
  const [pageCode, setPageCode] = useState("")
  const [languageId, setLanguageId] = useState(globalLanguageValue)
  const [entityName, setEntityName] = useState("")
  const [entityId, setEntityId] = useState("")
  const [filters, setFilters] = useState<SeoMetadataFilters | null>(null)
  const [editMetadata, setEditMetadata] = useState<SeoMetadata | null>(null)
  const [isCreateDialogOpen, setIsCreateDialogOpen] = useState(false)

  const languagesQuery = useLanguages()
  const metadataQuery = useSeoMetadata(filters)
  const metadataItems = metadataQuery.data ? [metadataQuery.data] : []

  const currentDefaults = filters ?? {
    pageCode,
    languageId:
      languageId === globalLanguageValue ? null : Number(languageId) || null,
    entityName: entityName.trim() || null,
    entityId: Number(entityId) || null,
  }

  function searchMetadata() {
    if (!pageCode.trim()) {
      toast.error("Page code tələb olunur.")
      return
    }

    const parsedEntityId = entityId.trim() ? Number(entityId) : null

    if (entityId.trim() && (!Number.isFinite(parsedEntityId) || parsedEntityId! <= 0)) {
      toast.error("Entity ID müsbət rəqəm olmalıdır.")
      return
    }

    setFilters({
      pageCode: pageCode.trim(),
      languageId:
        languageId === globalLanguageValue ? null : Number(languageId),
      entityName: entityName.trim() || null,
      entityId: parsedEntityId,
    })
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="SEO"
        description="Səhifə açarı, dil və optional entity üzrə SEO metadata idarəsi."
        actions={
          <Button type="button" onClick={() => setIsCreateDialogOpen(true)}>
            <Plus className="size-4" />
            Yeni metadata
          </Button>
        }
      />

      <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm shadow-slate-200/60">
        <div className="grid gap-3 md:grid-cols-2 xl:grid-cols-[1fr_13rem_12rem_10rem_auto] xl:items-end">
          <div className="grid gap-2">
            <Label>Page key / path</Label>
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
                {(languagesQuery.data ?? []).map((language) => (
                  <SelectItem key={language.id} value={String(language.id)}>
                    {language.code} - {language.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>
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
          <div className="flex gap-2">
            <Button type="button" onClick={searchMetadata}>
              <Search className="size-4" />
              Axtar
            </Button>
            <Button
              type="button"
              variant="outline"
              disabled={metadataQuery.isFetching || !filters}
              onClick={() => void metadataQuery.refetch()}
            >
              <RefreshCcw className="size-4" />
            </Button>
          </div>
        </div>
      </section>

      {metadataQuery.isLoading ? (
        <LoadingCard rows={5} />
      ) : metadataQuery.isError ? (
        <Alert variant="destructive">
          <AlertTitle>SEO metadata yüklənmədi</AlertTitle>
          <AlertDescription>
            {getApiErrorMessage(metadataQuery.error)}
          </AlertDescription>
        </Alert>
      ) : metadataItems.length ? (
        <SeoMetadataTable items={metadataItems} onEdit={setEditMetadata} />
      ) : (
        <EmptyState
          icon={Search}
          title={filters ? "SEO metadata tapılmadı" : "Axtarış açarı daxil edin"}
          description={
            filters
              ? "Bu page/dil/entity açarı üçün backend metadata qaytarmadı."
              : "Backend siyahı endpoint-i vermir; page key və optional dil/entity ilə dəqiq axtarış edin."
          }
        />
      )}

      <SeoMetadataEditDialog
        key={
          editMetadata
            ? `seo-${editMetadata.id}`
            : isCreateDialogOpen
              ? "seo-create"
              : "seo-empty"
        }
        metadata={editMetadata}
        defaults={currentDefaults}
        languages={languagesQuery.data ?? []}
        open={Boolean(editMetadata) || isCreateDialogOpen}
        onOpenChange={(open) => {
          if (!open) {
            setEditMetadata(null)
            setIsCreateDialogOpen(false)
          }
        }}
      />
    </div>
  )
}
