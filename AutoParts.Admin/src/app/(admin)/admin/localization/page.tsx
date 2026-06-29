"use client"

import { useMemo, useState } from "react"
import { FileText, Languages, Plus, RefreshCcw, Search } from "lucide-react"
import { toast } from "sonner"

import { ConfirmActionDialog } from "@/components/admin/confirm-action-dialog"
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
import { EntityTranslationEditDialog } from "@/features/admin-localization/components/entity-translation-edit-dialog"
import { EntityTranslationsTable } from "@/features/admin-localization/components/entity-translations-table"
import { StaticContentTable } from "@/features/admin-localization/components/static-content-table"
import { StaticContentTranslationDialog } from "@/features/admin-localization/components/static-content-translation-dialog"
import {
  useDeleteEntityTranslation,
  useEntityTranslations,
  useLanguages,
  useStaticContent,
  useStaticContentTranslation,
} from "@/features/admin-localization/hooks"
import type {
  EntityTranslation,
  EntityTranslationsFilters,
} from "@/features/admin-localization/types"
import { getApiErrorMessage } from "@/lib/api-client"
import { cn } from "@/lib/utils"

type LocalizationTab = "entity" | "static"

export default function AdminLocalizationPage() {
  const [activeTab, setActiveTab] = useState<LocalizationTab>("entity")
  const [entityName, setEntityName] = useState("")
  const [entityId, setEntityId] = useState("")
  const [entityLanguageId, setEntityLanguageId] = useState("")
  const [take, setTake] = useState("25")
  const [entityFilters, setEntityFilters] =
    useState<EntityTranslationsFilters | null>(null)
  const [editTranslation, setEditTranslation] =
    useState<EntityTranslation | null>(null)
  const [isCreatingTranslation, setIsCreatingTranslation] = useState(false)
  const [deleteTranslation, setDeleteTranslation] =
    useState<EntityTranslation | null>(null)

  const [staticCode, setStaticCode] = useState("")
  const [staticLanguageId, setStaticLanguageId] = useState("")
  const [staticLookupCode, setStaticLookupCode] = useState<string | null>(null)
  const [isStaticDialogOpen, setIsStaticDialogOpen] = useState(false)

  const languagesQuery = useLanguages()
  const translationsQuery = useEntityTranslations(entityFilters)
  const staticContentQuery = useStaticContent(staticLookupCode)
  const staticTranslationQuery = useStaticContentTranslation(
    staticContentQuery.data?.id,
    Number(staticLanguageId) || null
  )
  const deleteMutation = useDeleteEntityTranslation()

  const visibleTranslations = useMemo(() => {
    const limit = Math.max(1, Number(take) || 25)
    return (translationsQuery.data ?? []).slice(0, limit)
  }, [take, translationsQuery.data])

  const currentEntityDefaults = entityFilters ?? {
    entityName,
    entityId: Number(entityId) || 0,
    languageId: Number(entityLanguageId) || 0,
  }

  function searchEntityTranslations() {
    const parsedEntityId = Number(entityId)
    const parsedLanguageId = Number(entityLanguageId)

    if (
      !entityName.trim() ||
      !Number.isFinite(parsedEntityId) ||
      parsedEntityId <= 0 ||
      !Number.isFinite(parsedLanguageId) ||
      parsedLanguageId <= 0
    ) {
      toast.error("Entity, entity ID və dil seçimi tələb olunur.")
      return
    }

    setEntityFilters({
      entityName: entityName.trim(),
      entityId: parsedEntityId,
      languageId: parsedLanguageId,
    })
  }

  function searchStaticContent() {
    if (!staticCode.trim()) {
      toast.error("Statik mətn kodu tələb olunur.")
      return
    }

    setStaticLookupCode(staticCode.trim())
  }

  async function confirmDeleteTranslation() {
    if (!deleteTranslation) {
      return
    }

    try {
      await deleteMutation.mutateAsync({
        entityName: deleteTranslation.entityName,
        entityId: deleteTranslation.entityId,
        fieldName: deleteTranslation.fieldName,
        languageId: deleteTranslation.languageId,
        value: deleteTranslation.value,
      })
      toast.success("Tərcümə silindi.")
      setDeleteTranslation(null)
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Localization"
        description="Entity tərcümələri və statik mətn lokalizasiyasını idarə edin."
        actions={
          activeTab === "entity" ? (
            <Button type="button" onClick={() => setIsCreatingTranslation(true)}>
              <Plus className="size-4" />
              Yeni tərcümə
            </Button>
          ) : null
        }
      />

      <div className="inline-flex rounded-lg border border-slate-200 bg-white p-1 shadow-sm shadow-slate-200/60">
        <TabButton
          active={activeTab === "entity"}
          onClick={() => setActiveTab("entity")}
          icon={Languages}
        >
          Entity tərcümələri
        </TabButton>
        <TabButton
          active={activeTab === "static"}
          onClick={() => setActiveTab("static")}
          icon={FileText}
        >
          Statik mətnlər
        </TabButton>
      </div>

      {activeTab === "entity" ? (
        <>
          <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm shadow-slate-200/60">
            <div className="grid gap-3 md:grid-cols-2 xl:grid-cols-[1fr_10rem_13rem_8rem_auto] xl:items-end">
              <div className="grid gap-2">
                <Label>Entity adı</Label>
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
              <LanguageSelect
                value={entityLanguageId}
                onValueChange={setEntityLanguageId}
                languages={languagesQuery.data ?? []}
                label="Dil"
              />
              <div className="grid gap-2">
                <Label>Take</Label>
                <Input
                  value={take}
                  onChange={(event) => setTake(event.target.value)}
                  inputMode="numeric"
                  placeholder="25"
                />
              </div>
              <div className="flex gap-2">
                <Button type="button" onClick={searchEntityTranslations}>
                  <Search className="size-4" />
                  Axtar
                </Button>
                <Button
                  type="button"
                  variant="outline"
                  disabled={translationsQuery.isFetching || !entityFilters}
                  onClick={() => void translationsQuery.refetch()}
                >
                  <RefreshCcw className="size-4" />
                </Button>
              </div>
            </div>
          </section>

          {translationsQuery.isLoading ? (
            <LoadingCard rows={5} />
          ) : translationsQuery.isError ? (
            <Alert variant="destructive">
              <AlertTitle>Tərcümələr yüklənmədi</AlertTitle>
              <AlertDescription>
                {getApiErrorMessage(translationsQuery.error)}
              </AlertDescription>
            </Alert>
          ) : visibleTranslations.length ? (
            <EntityTranslationsTable
              translations={visibleTranslations}
              onEdit={setEditTranslation}
              onDelete={setDeleteTranslation}
            />
          ) : (
            <EmptyState
              icon={Languages}
              title={
                entityFilters ? "Tərcümə tapılmadı" : "Axtarış parametrlərini seçin"
              }
              description={
                entityFilters
                  ? "Bu entity və dil üçün backend tərcümə qaytarmadı."
                  : "Backend list endpoint-i tələb etmir; entity adı, ID və dil ID ilə dəqiq axtarış edin."
              }
            />
          )}
        </>
      ) : (
        <>
          <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm shadow-slate-200/60">
            <div className="grid gap-3 md:grid-cols-[1fr_13rem_auto] md:items-end">
              <div className="grid gap-2">
                <Label>Statik mətn kodu</Label>
                <Input
                  value={staticCode}
                  onChange={(event) => setStaticCode(event.target.value)}
                  placeholder="about"
                />
              </div>
              <LanguageSelect
                value={staticLanguageId}
                onValueChange={setStaticLanguageId}
                languages={languagesQuery.data ?? []}
                label="Tərcümə dili"
              />
              <Button type="button" onClick={searchStaticContent}>
                <Search className="size-4" />
                Axtar
              </Button>
            </div>
          </section>

          {staticContentQuery.isLoading ? (
            <LoadingCard rows={4} />
          ) : staticContentQuery.isError ? (
            <Alert variant="destructive">
              <AlertTitle>Statik mətn yüklənmədi</AlertTitle>
              <AlertDescription>
                {getApiErrorMessage(staticContentQuery.error)}
              </AlertDescription>
            </Alert>
          ) : staticContentQuery.data ? (
            <StaticContentTable
              content={staticContentQuery.data}
              translation={staticTranslationQuery.data}
              canEditTranslation={Boolean(staticLanguageId)}
              onEditTranslation={() => setIsStaticDialogOpen(true)}
            />
          ) : (
            <EmptyState
              icon={FileText}
              title="Statik mətn kodu ilə axtarın"
              description="Backend bu sahədə siyahı endpoint-i vermir; mövcud kod daxil edildikdə mətn və seçilmiş dil üzrə tərcümə göstərilir."
            />
          )}
        </>
      )}

      <EntityTranslationEditDialog
        key={
          editTranslation
            ? `edit-${editTranslation.id}`
            : isCreatingTranslation
              ? "create-entity-translation"
              : "entity-translation-empty"
        }
        translation={editTranslation}
        defaults={currentEntityDefaults}
        languages={languagesQuery.data ?? []}
        open={Boolean(editTranslation) || isCreatingTranslation}
        onOpenChange={(open) => {
          if (!open) {
            setEditTranslation(null)
            setIsCreatingTranslation(false)
          }
        }}
      />

      <StaticContentTranslationDialog
        key={`${staticContentQuery.data?.id ?? "static"}-${staticLanguageId}`}
        content={staticContentQuery.data}
        translation={staticTranslationQuery.data}
        languageId={Number(staticLanguageId) || null}
        open={isStaticDialogOpen}
        onOpenChange={setIsStaticDialogOpen}
      />

      <ConfirmActionDialog
        open={Boolean(deleteTranslation)}
        onOpenChange={(open) => {
          if (!open) {
            setDeleteTranslation(null)
          }
        }}
        title="Tərcümə silinsin?"
        description="Bu əməliyyat backend-də entity tərcüməsini siləcək."
        confirmLabel="Sil"
        destructive
        loading={deleteMutation.isPending}
        onConfirm={confirmDeleteTranslation}
      />
    </div>
  )
}

function TabButton({
  active,
  onClick,
  icon: Icon,
  children,
}: {
  active: boolean
  onClick: () => void
  icon: typeof Languages
  children: string
}) {
  return (
    <button
      type="button"
      onClick={onClick}
      className={cn(
        "flex h-9 items-center gap-2 rounded-md px-3 text-sm font-medium text-slate-600 transition-colors",
        active && "bg-slate-950 text-white shadow-sm"
      )}
    >
      <Icon className="size-4" />
      {children}
    </button>
  )
}

function LanguageSelect({
  value,
  onValueChange,
  languages,
  label,
}: {
  value: string
  onValueChange: (value: string) => void
  languages: { id: number; code: string; name: string }[]
  label: string
}) {
  return (
    <div className="grid gap-2">
      <Label>{label}</Label>
      <Select value={value} onValueChange={onValueChange}>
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
  )
}
