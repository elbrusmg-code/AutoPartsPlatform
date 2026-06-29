"use client"

import { useMemo, useState } from "react"
import { RefreshCcw, Search, Settings } from "lucide-react"

import { EmptyState } from "@/components/admin/empty-state"
import { LoadingCard } from "@/components/admin/loading-card"
import { PageHeader } from "@/components/admin/page-header"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import { SettingEditDialog } from "@/features/admin-settings/components/setting-edit-dialog"
import { SettingsTable } from "@/features/admin-settings/components/settings-table"
import { useAdminSettings } from "@/features/admin-settings/hooks"
import type { AdminSetting } from "@/features/admin-settings/types"

export default function AdminSettingsPage() {
  const [query, setQuery] = useState("")
  const [editSetting, setEditSetting] = useState<AdminSetting | null>(null)
  const settingsQuery = useAdminSettings()
  const filteredSettings = useMemo(() => {
    const settings = settingsQuery.data ?? []
    const normalizedQuery = query.trim().toLowerCase()

    if (!normalizedQuery) {
      return settings
    }

    return settings.filter((setting) => {
      const haystack = [
        setting.key,
        setting.value,
        setting.valueType,
        setting.type,
        setting.groupName,
        setting.group,
        setting.description,
      ]
        .filter(Boolean)
        .join(" ")
        .toLowerCase()

      return haystack.includes(normalizedQuery)
    })
  }, [query, settingsQuery.data])

  function retry() {
    void settingsQuery.refetch()
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Sistem ayarları"
        description="Platformun əsas ayarlarını idarə edin."
      />

      <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm shadow-slate-200/60">
        <div className="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
          <div className="relative w-full lg:max-w-md">
            <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-slate-400" />
            <Input
              value={query}
              onChange={(event) => setQuery(event.target.value)}
              placeholder="Açar, qrup və ya təsvir ilə axtar..."
              className="h-10 border-slate-200 bg-slate-50 pl-9"
            />
          </div>

          <Button
            type="button"
            variant="outline"
            className="h-10 w-full sm:w-fit"
            onClick={retry}
            disabled={settingsQuery.isFetching}
          >
            <RefreshCcw className="size-4" />
            Yenilə
          </Button>
        </div>
      </section>

      {settingsQuery.isLoading ? (
        <LoadingCard rows={8} />
      ) : settingsQuery.isError ? (
        <Alert variant="destructive">
          <AlertTitle>Ayarlar yüklənmədi</AlertTitle>
          <AlertDescription className="mt-2">
            Sistem ayarlarını almaq mümkün olmadı. API bağlantısını və admin
            icazəsini yoxlayın.
          </AlertDescription>
          <Button
            type="button"
            variant="outline"
            className="mt-4 w-fit bg-white"
            onClick={retry}
          >
            Təkrar yoxla
          </Button>
        </Alert>
      ) : filteredSettings.length ? (
        <SettingsTable settings={filteredSettings} onEdit={setEditSetting} />
      ) : (
        <EmptyState
          icon={Settings}
          title="Ayar tapılmadı"
          description={
            query.trim()
              ? "Axtarış şərtinə uyğun ayar yoxdur."
              : "Göstəriləcək public ayar yoxdur."
          }
        />
      )}

      <SettingEditDialog
        key={editSetting?.key ?? "setting-empty"}
        setting={editSetting}
        open={Boolean(editSetting)}
        onOpenChange={(open) => {
          if (!open) {
            setEditSetting(null)
          }
        }}
      />
    </div>
  )
}
