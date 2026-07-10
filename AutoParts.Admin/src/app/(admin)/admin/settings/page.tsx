"use client"

import { useMemo, useState } from "react"
import {
  AlertCircle,
  RefreshCcw,
  Settings,
  SlidersHorizontal,
} from "lucide-react"
import { toast } from "sonner"

import { PageHeader } from "@/components/admin/page-header"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Input } from "@/components/ui/input"
import { Label } from "@/components/ui/label"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { Skeleton } from "@/components/ui/skeleton"
import { Textarea } from "@/components/ui/textarea"
import {
  useAdminSettingsByKeys,
  useUpdateAdminSetting,
} from "@/features/admin-settings/hooks"
import type { AdminSetting } from "@/features/admin-settings/types"
import { getApiErrorMessage } from "@/lib/api-client"

type SettingControlType =
  | "text"
  | "email"
  | "phone"
  | "number"
  | "language"
  | "boolean"
  | "textarea"
  | "url"

type SettingDefinition = {
  key: string
  label: string
  description: string
  type: SettingControlType
  placeholder?: string
  min?: number
  max?: number
}

type SettingSection = {
  title: string
  description: string
  definitions: SettingDefinition[]
}

const settingsSections: SettingSection[] = [
  {
    title: "General",
    description: "Platform adı, əsas dil və dəstək əlaqələri.",
    definitions: [
      {
        key: "site_name",
        label: "Platform name",
        description: "Public səhifələrdə göstərilən platforma adı.",
        type: "text",
        placeholder: "AutoParts",
      },
      {
        key: "default_language",
        label: "Default language",
        description: "Yeni sessiyalar və public kontent üçün əsas dil.",
        type: "language",
      },
      {
        key: "support_email",
        label: "Support email",
        description: "İstifadəçilərin dəstək üçün yazacağı email.",
        type: "email",
        placeholder: "support@example.com",
      },
      {
        key: "support_phone",
        label: "Support phone",
        description: "Dəstək üçün əsas telefon nömrəsi.",
        type: "phone",
        placeholder: "+994...",
      },
      {
        key: "support_whatsapp_number",
        label: "Support WhatsApp",
        description: "WhatsApp əlaqə nömrəsi.",
        type: "phone",
        placeholder: "+994...",
      },
    ],
  },
  {
    title: "Listings",
    description: "Elan müddəti və media limitləri.",
    definitions: [
      {
        key: "listing_auto_expire_days",
        label: "Listing expiry days",
        description: "Elanın avtomatik bitmə müddəti.",
        type: "number",
        min: 1,
        max: 365,
      },
      {
        key: "max_listing_images",
        label: "Max images per listing",
        description: "Bir elana əlavə edilə bilən maksimum şəkil sayı.",
        type: "number",
        min: 1,
        max: 50,
      },
      {
        key: "max_part_request_images",
        label: "Max images per part request",
        description: "Bir hissə sorğusuna əlavə edilə bilən maksimum şəkil sayı.",
        type: "number",
        min: 0,
        max: 20,
      },
      {
        key: "listing_edit_limit",
        label: "Listing edit/update limit",
        description: "Backend-də ayrıca edit limiti varsa burada idarə olunur.",
        type: "number",
        min: 0,
        max: 100,
      },
    ],
  },
  {
    title: "Moderation",
    description: "Təsdiq və mətn təhlükəsizliyi davranışı.",
    definitions: [
      {
        key: "seller_approval_required",
        label: "Seller approval required",
        description: "Yeni satıcıların admin təsdiqindən keçməsi.",
        type: "boolean",
      },
      {
        key: "listing_approval_required",
        label: "Listing approval required",
        description: "Yeni elanların admin təsdiqindən keçməsi.",
        type: "boolean",
      },
      {
        key: "blocked_keyword_enforcement_enabled",
        label: "Blocked keyword enforcement",
        description: "Qadağan söz validasiyasının aktivliyi.",
        type: "boolean",
      },
      {
        key: "blocked_keyword_scope",
        label: "Blocked keyword scope",
        description: "Backend scope ayarı varsa burada göstərilir.",
        type: "text",
        placeholder: "listing",
      },
    ],
  },
  {
    title: "SEO Defaults",
    description: "Global SEO fallback dəyərləri.",
    definitions: [
      {
        key: "default_site_title",
        label: "Default site title",
        description: "Səhifəyə xüsusi title verilməyəndə istifadə olunur.",
        type: "text",
      },
      {
        key: "default_site_description",
        label: "Default description",
        description: "Səhifəyə xüsusi description verilməyəndə istifadə olunur.",
        type: "textarea",
      },
      {
        key: "default_og_image",
        label: "Default OG image",
        description: "Paylaşım preview üçün default şəkil URL-i.",
        type: "url",
        placeholder: "/uploads/...",
      },
    ],
  },
]

const knownSettingKeys = settingsSections.flatMap((section) =>
  section.definitions.map((definition) => definition.key)
)

export default function AdminSettingsPage() {
  const settingQueries = useAdminSettingsByKeys(knownSettingKeys)
  const settingsByKey = useMemo(() => {
    const map = new Map<string, AdminSetting>()

    settingQueries.forEach((query) => {
      if (query.data?.key) {
        map.set(query.data.key, query.data)
      }
    })

    return map
  }, [settingQueries])

  const isLoading = settingQueries.some((query) => query.isLoading)
  const failedQuery = settingQueries.find((query) => query.isError)
  const supportedCount = settingsByKey.size

  function retry() {
    settingQueries.forEach((query) => {
      void query.refetch()
    })
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Sistem ayarları"
        description="Real backend ayarlarını bölmələr üzrə təhlükəsiz idarə edin."
      />

      <section className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm shadow-slate-200/60">
        <div className="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
          <div className="flex items-start gap-3">
            <span className="mt-0.5 flex size-9 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
              <SlidersHorizontal className="size-4" />
            </span>
            <div>
              <h2 className="text-sm font-semibold text-slate-950">
                Meaningful controls
              </h2>
              <p className="mt-1 max-w-3xl text-sm text-slate-500">
                Bu səhifə yalnız `SystemSettings` cədvəlində mövcud olan açarları
                redaktə edir. Mövcud olmayan ayarlar üçün işləməyən control
                göstərilmir.
              </p>
            </div>
          </div>

          <Button
            type="button"
            variant="outline"
            className="h-10 w-full sm:w-fit"
            onClick={retry}
            disabled={settingQueries.some((query) => query.isFetching)}
          >
            <RefreshCcw className="size-4" />
            Yenilə
          </Button>
        </div>
      </section>

      {isLoading ? (
        <SettingsSkeleton />
      ) : failedQuery ? (
        <Alert variant="destructive">
          <AlertCircle className="size-4" />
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
      ) : (
        <>
          <div className="grid gap-4 xl:grid-cols-2">
            {settingsSections.map((section) => (
              <SettingsSectionCard
                key={section.title}
                section={section}
                settingsByKey={settingsByKey}
              />
            ))}
          </div>

          <div className="rounded-lg border border-slate-200 bg-slate-50 px-4 py-3 text-sm text-slate-600">
            <span className="font-medium text-slate-900">{supportedCount}</span>{" "}
            real setting key aktivdir. Qalan sətirlər backend-də key mövcud
            olmadığı üçün yalnız məlumat kimi göstərilir.
          </div>
        </>
      )}
    </div>
  )
}

function SettingsSectionCard({
  section,
  settingsByKey,
}: {
  section: SettingSection
  settingsByKey: Map<string, AdminSetting>
}) {
  return (
    <Card className="border-slate-200 bg-white shadow-sm shadow-slate-200/60">
      <CardHeader>
        <CardTitle className="flex items-center gap-2 text-base text-slate-950">
          <Settings className="size-4 text-blue-600" />
          {section.title}
        </CardTitle>
        <p className="text-sm text-slate-500">{section.description}</p>
      </CardHeader>
      <CardContent className="space-y-4">
        {section.definitions.map((definition) => {
          const setting = settingsByKey.get(definition.key)

          if (!setting) {
            return (
              <UnsupportedSettingRow
                key={definition.key}
                definition={definition}
              />
            )
          }

          return (
            <SettingControl
              key={`${definition.key}-${setting.value ?? ""}`}
              definition={definition}
              setting={setting}
            />
          )
        })}
      </CardContent>
    </Card>
  )
}

function SettingControl({
  definition,
  setting,
}: {
  definition: SettingDefinition
  setting: AdminSetting
}) {
  const [value, setValue] = useState(setting.value ?? "")
  const [error, setError] = useState<string | null>(null)
  const mutation = useUpdateAdminSetting()

  const isDirty = value !== (setting.value ?? "")

  async function save() {
    const validationError = validateSettingValue(definition, value)
    if (validationError) {
      setError(validationError)
      return
    }

    setError(null)

    try {
      await mutation.mutateAsync({
        key: setting.key,
        payload: { value: value.trim() },
      })
      toast.success("Ayar yeniləndi.")
    } catch (saveError) {
      toast.error(getApiErrorMessage(saveError))
    }
  }

  return (
    <div className="rounded-lg border border-slate-100 bg-slate-50 p-4">
      <div className="flex flex-col gap-4 lg:flex-row lg:items-start lg:justify-between">
        <div className="min-w-0 flex-1 space-y-2">
          <div className="flex flex-wrap items-center gap-2">
            <Label
              htmlFor={definition.key}
              className="text-sm font-semibold text-slate-950"
            >
              {definition.label}
            </Label>
            <span className="rounded-full bg-white px-2 py-0.5 text-[11px] font-medium text-slate-500 ring-1 ring-slate-200">
              {setting.key}
            </span>
          </div>
          <p className="text-xs leading-5 text-slate-500">
            {setting.description || definition.description}
          </p>

          <SettingInput
            definition={definition}
            value={value}
            disabled={mutation.isPending}
            onChange={(nextValue) => {
              setValue(nextValue)
              setError(null)
            }}
          />

          {error ? <p className="text-xs text-red-600">{error}</p> : null}
        </div>

        <div className="flex w-full gap-2 sm:w-auto">
          <Button
            type="button"
            variant="outline"
            className="flex-1 sm:flex-none"
            disabled={!isDirty || mutation.isPending}
            onClick={() => {
              setValue(setting.value ?? "")
              setError(null)
            }}
          >
            Ləğv et
          </Button>
          <Button
            type="button"
            className="flex-1 sm:flex-none"
            disabled={!isDirty || mutation.isPending}
            onClick={save}
          >
            {mutation.isPending ? "Yadda saxlanır..." : "Yadda saxla"}
          </Button>
        </div>
      </div>
    </div>
  )
}

function SettingInput({
  definition,
  value,
  disabled,
  onChange,
}: {
  definition: SettingDefinition
  value: string
  disabled: boolean
  onChange: (value: string) => void
}) {
  if (definition.type === "language") {
    return (
      <Select value={value} onValueChange={onChange} disabled={disabled}>
        <SelectTrigger id={definition.key} className="h-10 w-full bg-white">
          <SelectValue placeholder="Dil seçin" />
        </SelectTrigger>
        <SelectContent>
          <SelectItem value="az">Azərbaycan dili</SelectItem>
          <SelectItem value="en">English</SelectItem>
          <SelectItem value="ru">Русский</SelectItem>
        </SelectContent>
      </Select>
    )
  }

  if (definition.type === "boolean") {
    return (
      <Select value={value} onValueChange={onChange} disabled={disabled}>
        <SelectTrigger id={definition.key} className="h-10 w-full bg-white">
          <SelectValue placeholder="Status seçin" />
        </SelectTrigger>
        <SelectContent>
          <SelectItem value="true">Aktiv</SelectItem>
          <SelectItem value="false">Deaktiv</SelectItem>
        </SelectContent>
      </Select>
    )
  }

  if (definition.type === "textarea") {
    return (
      <Textarea
        id={definition.key}
        value={value}
        disabled={disabled}
        onChange={(event) => onChange(event.target.value)}
        placeholder={definition.placeholder}
        className="min-h-24 bg-white"
      />
    )
  }

  return (
    <Input
      id={definition.key}
      value={value}
      disabled={disabled}
      onChange={(event) => onChange(event.target.value)}
      type={definition.type === "number" ? "number" : "text"}
      min={definition.min}
      max={definition.max}
      placeholder={definition.placeholder}
      className="h-10 bg-white"
    />
  )
}

function UnsupportedSettingRow({
  definition,
}: {
  definition: SettingDefinition
}) {
  return (
    <div className="rounded-lg border border-dashed border-slate-200 bg-slate-50 p-4">
      <div className="flex flex-col gap-2 sm:flex-row sm:items-start sm:justify-between">
        <div>
          <div className="font-medium text-slate-700">{definition.label}</div>
          <p className="mt-1 text-xs leading-5 text-slate-500">
            {definition.description}
          </p>
        </div>
        <span className="w-fit rounded-full bg-slate-100 px-2.5 py-1 text-xs font-medium text-slate-500">
          Backend key yoxdur
        </span>
      </div>
      <div className="mt-2 font-mono text-xs text-slate-400">
        {definition.key}
      </div>
    </div>
  )
}

function SettingsSkeleton() {
  return (
    <div className="grid gap-4 xl:grid-cols-2">
      {Array.from({ length: 4 }).map((_, index) => (
        <Card key={index} className="border-slate-200 bg-white">
          <CardHeader>
            <Skeleton className="h-5 w-40" />
            <Skeleton className="h-4 w-64" />
          </CardHeader>
          <CardContent className="space-y-4">
            <Skeleton className="h-28 rounded-lg" />
            <Skeleton className="h-28 rounded-lg" />
          </CardContent>
        </Card>
      ))}
    </div>
  )
}

function validateSettingValue(definition: SettingDefinition, value: string) {
  const trimmed = value.trim()

  if (definition.type === "number") {
    const parsed = Number(trimmed)
    if (!Number.isInteger(parsed)) {
      return "Dəyər tam rəqəm olmalıdır."
    }

    if (definition.min !== undefined && parsed < definition.min) {
      return `Dəyər ən az ${definition.min} olmalıdır.`
    }

    if (definition.max !== undefined && parsed > definition.max) {
      return `Dəyər ən çox ${definition.max} olmalıdır.`
    }
  }

  if (definition.type === "language" && !["az", "en", "ru"].includes(trimmed)) {
    return "Dil az, en və ya ru olmalıdır."
  }

  if (definition.type === "boolean" && !["true", "false"].includes(trimmed)) {
    return "Dəyər true və ya false olmalıdır."
  }

  if (
    definition.type === "email" &&
    trimmed &&
    !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(trimmed)
  ) {
    return "Email formatı düzgün deyil."
  }

  if (
    definition.type === "url" &&
    trimmed &&
    !trimmed.startsWith("/") &&
    !/^https?:\/\//i.test(trimmed)
  ) {
    return "URL / ilə başlamalı və ya http(s) link olmalıdır."
  }

  return null
}
