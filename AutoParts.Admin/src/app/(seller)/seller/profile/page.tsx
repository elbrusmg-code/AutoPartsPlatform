"use client"

import { useEffect, useMemo, useRef } from "react"
import Link from "next/link"
import { zodResolver } from "@hookform/resolvers/zod"
import { useQueryClient } from "@tanstack/react-query"
import {
  ExternalLink,
  ImageIcon,
  Mail,
  MapPin,
  Phone,
  Save,
  Store,
  UploadCloud,
  X,
} from "lucide-react"
import { useForm, useWatch } from "react-hook-form"
import { toast } from "sonner"
import { z } from "zod"

import { Alert, AlertDescription } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import {
  Card,
  CardContent,
  CardHeader,
  CardTitle,
} from "@/components/ui/card"
import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form"
import { Input } from "@/components/ui/input"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { Skeleton } from "@/components/ui/skeleton"
import { Textarea } from "@/components/ui/textarea"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import { useCities } from "@/features/public-catalog/hooks"
import { useSellerProfileTypes } from "@/features/customer-seller-application/hooks"
import {
  getSellerDashboardName,
  getSellerDashboardWhatsapp,
  getSellerStoreCoverUrl,
  resolveSellerDashboardStatus,
} from "@/features/seller-dashboard/api"
import {
  sellerDashboardKeys,
  useSellerDashboardProfile,
  useUpdateSellerStoreProfile,
  useUploadSellerStoreImage,
} from "@/features/seller-dashboard/hooks"
import type { SellerDashboardProfile } from "@/features/seller-dashboard/types"
import { cn } from "@/lib/utils"
import { getApiBaseUrl } from "@/lib/runtime-config"

type StoreProfileFormValues = {
  storeName: string
  sellerProfileTypeId: string
  cityId: string
  phoneNumber: string
  whatsappNumber: string
  email: string
  address: string
  websiteUrl: string
  description: string
  logoUrl: string
  coverUrl: string
}

export default function SellerStoreProfilePage() {
  const language = useCurrentLanguage()
  const queryClient = useQueryClient()
  const profileQuery = useSellerDashboardProfile(true)
  const citiesQuery = useCities()
  const typesQuery = useSellerProfileTypes(true)
  const updateMutation = useUpdateSellerStoreProfile()
  const imageUpload = useUploadSellerStoreImage()
  const profile = profileQuery.data
  const status = resolveSellerDashboardStatus(profile)

  const schema = useMemo(
    () =>
      z
        .object({
          storeName: z.string().trim().min(1, t("sellerProfile.requiredName", language)),
          sellerProfileTypeId: z.string().min(1),
          cityId: z
            .string()
            .min(1, t("sellerProfile.requiredCity", language))
            .refine((value) => Number(value) > 0, t("sellerProfile.requiredCity", language)),
          phoneNumber: z.string().trim(),
          whatsappNumber: z.string().trim(),
          email: z
            .string()
            .trim()
            .refine((value) => !value || /.+@.+\..+/.test(value), "Email"),
          address: z.string().trim(),
          websiteUrl: z.string().trim(),
          description: z
            .string()
            .trim()
            .refine(
              (value) => !value || value.length >= 20,
              t("sellerProfile.descriptionMin", language)
            ),
          logoUrl: z.string().trim(),
          coverUrl: z.string().trim(),
        })
        .refine(
          (value) =>
            Boolean(
              value.phoneNumber?.trim() ||
                value.whatsappNumber?.trim() ||
                value.email?.trim()
            ),
          {
            message: t("sellerProfile.requiredContact", language),
            path: ["phoneNumber"],
          }
        ),
    [language]
  )

  const form = useForm<StoreProfileFormValues>({
    resolver: zodResolver(schema),
    defaultValues: {
      storeName: "",
      sellerProfileTypeId: "",
      cityId: "",
      phoneNumber: "",
      whatsappNumber: "",
      email: "",
      address: "",
      websiteUrl: "",
      description: "",
      logoUrl: "",
      coverUrl: "",
    },
  })
  const logoUrl = useWatch({ control: form.control, name: "logoUrl" })
  const coverUrl = useWatch({ control: form.control, name: "coverUrl" })

  useEffect(() => {
    if (!profile) {
      return
    }

    form.reset({
      storeName: getSellerDashboardName(profile),
      sellerProfileTypeId: profile.sellerProfileTypeId
        ? String(profile.sellerProfileTypeId)
        : "",
      cityId: profile.cityId ? String(profile.cityId) : "",
      phoneNumber: profile.phoneNumber ?? "",
      whatsappNumber: getSellerDashboardWhatsapp(profile) ?? "",
      email: profile.email ?? "",
      address: profile.address ?? "",
      websiteUrl: profile.websiteUrl ?? "",
      description: profile.description ?? "",
      logoUrl: profile.logoUrl ?? "",
      coverUrl: getSellerStoreCoverUrl(profile) ?? "",
    })
  }, [form, profile])

  async function handleUpload(kind: "logo" | "cover", file?: File) {
    if (!file) {
      return
    }

    try {
      const result = await imageUpload.mutateAsync({
        scope: kind === "logo" ? "seller-logos" : "seller-covers",
        file,
      })
      const url = result?.url ?? null
      if (kind === "logo") {
        form.setValue("logoUrl", url ?? "", { shouldDirty: true })
      } else {
        form.setValue("coverUrl", url ?? "", { shouldDirty: true })
      }
    } catch {
      toast.error(t("sellerProfile.uploadError", language))
    }
  }

  async function onSubmit(values: StoreProfileFormValues) {
    if (!profile?.id) {
      toast.error(t("sellerProfile.noProfile", language))
      return
    }

    try {
      await updateMutation.mutateAsync({
        id: profile.id,
        payload: {
          storeName: values.storeName,
          sellerProfileTypeId: Number(values.sellerProfileTypeId),
          cityId: Number(values.cityId),
          phoneNumber: values.phoneNumber,
          whatsappNumber: values.whatsappNumber,
          email: values.email,
          address: values.address,
          websiteUrl: values.websiteUrl,
          description: values.description,
          logoUrl: values.logoUrl,
          coverUrl: values.coverUrl,
          brandIds: (profile.brands ?? [])
            .map((brand) => brand.brandId)
            .filter((brandId): brandId is number => typeof brandId === "number"),
        },
      })

      await Promise.all([
        queryClient.invalidateQueries({ queryKey: sellerDashboardKeys.profile }),
        queryClient.invalidateQueries({ queryKey: ["customer-seller-application"] }),
        queryClient.invalidateQueries({ queryKey: ["public-sellers"] }),
      ])
      toast.success(t("sellerProfile.saveSuccess", language))
    } catch {
      toast.error(t("sellerProfile.saveError", language))
    }
  }

  if (profileQuery.isLoading) {
    return <ProfileSkeleton />
  }

  if (profileQuery.isError || !profile || status !== "approved") {
    return (
      <div className="mx-auto max-w-3xl">
        <Alert className="border-amber-200 bg-amber-50 text-amber-900">
          <AlertDescription>{t("sellerProfile.noProfile", language)}</AlertDescription>
        </Alert>
      </div>
    )
  }

  const publicHref = profile.slug ? `/sellers/${profile.slug}` : "/sellers"
  const saving = updateMutation.isPending
  const uploading = imageUpload.isPending

  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
          <div className="min-w-0">
            <p className="text-xs font-bold uppercase text-blue-700">
              {t("sellerDashboard.approvedStore", language)}
            </p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950 sm:text-3xl">
              {t("sellerProfile.title", language)}
            </h1>
            <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-600">
              {t("sellerProfile.subtitle", language)}
            </p>
          </div>
          <Button asChild variant="outline" className="h-11">
            <Link href={publicHref}>
              <ExternalLink className="size-4" />
              {t("sellerProfile.openPublic", language)}
            </Link>
          </Button>
        </div>
      </section>

      <div className="grid gap-5 lg:grid-cols-[minmax(0,1fr)_360px]">
        <Form {...form}>
          <form className="space-y-5" onSubmit={form.handleSubmit(onSubmit)}>
            <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
              <CardHeader className="border-b border-slate-100">
                <CardTitle className="flex items-center gap-2 text-lg">
                  <Store className="size-5 text-blue-700" />
                  {t("sellerProfile.identity", language)}
                </CardTitle>
              </CardHeader>
              <CardContent className="grid gap-5 p-5">
                <FormField
                  control={form.control}
                  name="storeName"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>{t("sellerProfile.storeName", language)}</FormLabel>
                      <FormControl>
                        <Input className="h-11" {...field} />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />

                <div className="grid gap-5 sm:grid-cols-2">
                  <FormField
                    control={form.control}
                    name="sellerProfileTypeId"
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>
                          {t("sellerProfile.profileType", language)}
                        </FormLabel>
                        <Select value={field.value} onValueChange={field.onChange}>
                          <FormControl>
                            <SelectTrigger className="h-11 w-full">
                              <SelectValue />
                            </SelectTrigger>
                          </FormControl>
                          <SelectContent>
                            {(typesQuery.data ?? []).map((type) => (
                              <SelectItem key={type.id} value={String(type.id)}>
                                {type.name}
                              </SelectItem>
                            ))}
                          </SelectContent>
                        </Select>
                        <FormMessage />
                      </FormItem>
                    )}
                  />

                  <FormField
                    control={form.control}
                    name="cityId"
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>{t("sellerProfile.city", language)}</FormLabel>
                        <Select value={field.value} onValueChange={field.onChange}>
                          <FormControl>
                            <SelectTrigger className="h-11 w-full">
                              <SelectValue />
                            </SelectTrigger>
                          </FormControl>
                          <SelectContent>
                            {(citiesQuery.data ?? []).map((city) => (
                              <SelectItem key={city.id} value={String(city.id)}>
                                {city.name}
                              </SelectItem>
                            ))}
                          </SelectContent>
                        </Select>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                </div>

                <FormField
                  control={form.control}
                  name="description"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>{t("sellerProfile.description", language)}</FormLabel>
                      <FormControl>
                        <Textarea className="min-h-32" {...field} />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
              </CardContent>
            </Card>

            <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
              <CardHeader className="border-b border-slate-100">
                <CardTitle className="flex items-center gap-2 text-lg">
                  <Phone className="size-5 text-blue-700" />
                  {t("sellerProfile.contact", language)}
                </CardTitle>
              </CardHeader>
              <CardContent className="grid gap-5 p-5">
                <div className="grid gap-5 sm:grid-cols-2">
                  <FormField
                    control={form.control}
                    name="phoneNumber"
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>{t("sellerProfile.phone", language)}</FormLabel>
                        <FormControl>
                          <Input className="h-11" inputMode="tel" {...field} />
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                  <FormField
                    control={form.control}
                    name="whatsappNumber"
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>{t("sellerProfile.whatsapp", language)}</FormLabel>
                        <FormControl>
                          <Input className="h-11" inputMode="tel" {...field} />
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                </div>
                <div className="grid gap-5 sm:grid-cols-2">
                  <FormField
                    control={form.control}
                    name="email"
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>{t("sellerProfile.email", language)}</FormLabel>
                        <FormControl>
                          <Input className="h-11" type="email" {...field} />
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                  <FormField
                    control={form.control}
                    name="websiteUrl"
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>{t("sellerProfile.website", language)}</FormLabel>
                        <FormControl>
                          <Input className="h-11" inputMode="url" {...field} />
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                </div>
                <FormField
                  control={form.control}
                  name="address"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>{t("sellerProfile.address", language)}</FormLabel>
                      <FormControl>
                        <Input className="h-11" {...field} />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
              </CardContent>
            </Card>

            <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
              <CardHeader className="border-b border-slate-100">
                <CardTitle className="flex items-center gap-2 text-lg">
                  <ImageIcon className="size-5 text-blue-700" />
                  {t("sellerProfile.media", language)}
                </CardTitle>
              </CardHeader>
              <CardContent className="grid gap-5 p-5 sm:grid-cols-2">
                <ImageUploadField
                  label={t("sellerProfile.logo", language)}
                  url={logoUrl}
                  uploading={uploading}
                  language={language}
                  onSelect={(file) => handleUpload("logo", file)}
                  onClear={() =>
                    form.setValue("logoUrl", "", { shouldDirty: true })
                  }
                />
                <ImageUploadField
                  label={t("sellerProfile.cover", language)}
                  url={coverUrl}
                  uploading={uploading}
                  language={language}
                  wide
                  onSelect={(file) => handleUpload("cover", file)}
                  onClear={() =>
                    form.setValue("coverUrl", "", { shouldDirty: true })
                  }
                />
              </CardContent>
            </Card>

            <div className="flex justify-end">
              <Button
                type="submit"
                className="h-11 bg-blue-700 text-white hover:bg-blue-800"
                disabled={saving || uploading}
              >
                <Save className="size-4" />
                {saving ? t("common.loading", language) : t("common.save", language)}
              </Button>
            </div>
          </form>
        </Form>

        <aside className="space-y-4 lg:sticky lg:top-20 lg:self-start">
          <StorePreview
            profile={profile}
            logoUrl={logoUrl}
            coverUrl={coverUrl}
            language={language}
          />
        </aside>
      </div>
    </div>
  )
}

function ImageUploadField({
  label,
  url,
  uploading,
  language,
  wide = false,
  onSelect,
  onClear,
}: {
  label: string
  url: string | null
  uploading: boolean
  language: ReturnType<typeof useCurrentLanguage>
  wide?: boolean
  onSelect: (file?: File) => void
  onClear: () => void
}) {
  const inputRef = useRef<HTMLInputElement>(null)
  const imageUrl = resolveImageUrl(url)

  return (
    <div className="space-y-2">
      <p className="text-sm font-medium text-slate-900">{label}</p>
      <div className="rounded-lg border border-dashed border-slate-300 bg-slate-50 p-3">
        {imageUrl ? (
          <div className="flex items-center gap-3">
            <span
              role="img"
              aria-label={label}
              className={cn(
                "shrink-0 rounded-md border border-slate-200 bg-slate-100 bg-cover bg-center",
                wide ? "h-14 w-24" : "size-14"
              )}
              style={{ backgroundImage: `url("${imageUrl}")` }}
            />
            <span className="min-w-0 flex-1 truncate text-xs font-medium text-emerald-700">
              {t("sellerProfile.uploaded", language)}
            </span>
            <Button
              type="button"
              variant="ghost"
              size="icon"
              className="text-slate-500 hover:text-red-600"
              onClick={onClear}
            >
              <X className="size-4" />
            </Button>
          </div>
        ) : (
          <div className="flex items-center gap-3">
            <span className="flex size-10 items-center justify-center rounded-md bg-white text-slate-400 ring-1 ring-slate-200">
              <UploadCloud className="size-5" />
            </span>
            <Button
              type="button"
              variant="outline"
              size="sm"
              disabled={uploading}
              onClick={() => inputRef.current?.click()}
            >
              {uploading
                ? t("sellerProfile.uploading", language)
                : t("sellerProfile.uploadButton", language)}
            </Button>
          </div>
        )}
        <input
          ref={inputRef}
          type="file"
          accept="image/png,image/jpeg,image/webp,image/gif"
          className="hidden"
          onChange={(event) => {
            onSelect(event.target.files?.[0])
            event.target.value = ""
          }}
        />
      </div>
      <p className="text-[11px] text-slate-400">
        {t("sellerProfile.uploadHint", language)}
      </p>
    </div>
  )
}

function StorePreview({
  profile,
  logoUrl,
  coverUrl,
  language,
}: {
  profile: SellerDashboardProfile
  logoUrl: string | null
  coverUrl: string | null
  language: ReturnType<typeof useCurrentLanguage>
}) {
  const name = getSellerDashboardName(profile)
  const resolvedCover = resolveImageUrl(coverUrl)
  const resolvedLogo = resolveImageUrl(logoUrl)

  return (
    <Card className="overflow-hidden rounded-lg border-slate-200 bg-white shadow-sm">
      <div
        className="h-28 bg-slate-900 bg-cover bg-center"
        style={
          resolvedCover
            ? { backgroundImage: `url("${resolvedCover}")` }
            : {
                backgroundImage:
                  "linear-gradient(135deg, #0f172a 0%, #2563eb 55%, #059669 100%)",
              }
        }
      />
      <CardContent className="space-y-4 p-5">
        <div className="-mt-12 flex items-end gap-3">
          <span
            className="flex size-20 shrink-0 items-center justify-center rounded-lg border-4 border-white bg-blue-50 bg-cover bg-center text-blue-700 shadow-sm"
            style={
              resolvedLogo ? { backgroundImage: `url("${resolvedLogo}")` } : undefined
            }
          >
            {resolvedLogo ? null : <Store className="size-8" />}
          </span>
          <div className="min-w-0 pb-1">
            <p className="text-xs font-bold uppercase text-blue-700">
              {t("sellerProfile.preview", language)}
            </p>
            <h2 className="truncate text-lg font-bold text-slate-950">{name}</h2>
          </div>
        </div>

        <p className="text-sm leading-6 text-slate-600">
          {profile.description || t("sellers.noAbout", language)}
        </p>

        <div className="grid gap-2 text-sm text-slate-600">
          <PreviewLine icon={MapPin} value={profile.cityName} />
          <PreviewLine icon={Phone} value={profile.phoneNumber} />
          <PreviewLine icon={Mail} value={profile.email} />
        </div>
        <p className="rounded-lg bg-slate-50 p-3 text-xs leading-5 text-slate-500">
          {t("sellerDashboard.profileHint", language)}
        </p>
      </CardContent>
    </Card>
  )
}

function PreviewLine({
  icon: Icon,
  value,
}: {
  icon: typeof MapPin
  value?: string | null
}) {
  if (!value) {
    return null
  }

  return (
    <span className="flex items-center gap-2">
      <Icon className="size-4 text-slate-400" />
      <span className="min-w-0 truncate">{value}</span>
    </span>
  )
}

function ProfileSkeleton() {
  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <Skeleton className="h-32 rounded-lg" />
      <div className="grid gap-5 lg:grid-cols-[minmax(0,1fr)_360px]">
        <div className="space-y-5">
          <Skeleton className="h-72 rounded-lg" />
          <Skeleton className="h-64 rounded-lg" />
        </div>
        <Skeleton className="h-96 rounded-lg" />
      </div>
    </div>
  )
}

function resolveImageUrl(value?: string | null) {
  if (!value?.trim()) {
    return null
  }

  if (/^https?:\/\//i.test(value)) {
    return value
  }

  const baseUrl = getApiBaseUrl()
  return `${baseUrl.replace(/\/$/, "")}/${value.replace(/^\//, "")}`
}
