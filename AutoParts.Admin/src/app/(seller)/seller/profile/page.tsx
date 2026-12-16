"use client"

import { useEffect, useMemo, useRef, useState } from "react"
import Link from "next/link"
import { zodResolver } from "@hookform/resolvers/zod"
import { useQueryClient } from "@tanstack/react-query"
import {
  AtSign,
  Clock,
  ExternalLink,
  ImageIcon,
  Mail,
  MapPin,
  Phone,
  Save,
  Share2,
  Store,
  UploadCloud,
  Video,
  X,
} from "lucide-react"
import { useForm, useWatch } from "react-hook-form"
import { toast } from "sonner"
import { z } from "zod"

import { Alert, AlertDescription } from "@/components/ui/alert"
import { SellerLocationMapPicker } from "@/components/seller/seller-location-map-picker"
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
  useSellerDashboardProfile,
  useSellerWorkingHours,
  useUpdateSellerStoreProfile,
  useUpdateSellerWorkingHours,
  useUploadSellerStoreImage,
} from "@/features/seller-dashboard/hooks"
import type {
  SellerDashboardProfile,
  SellerWorkingHourFormRow,
} from "@/features/seller-dashboard/types"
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
  latitude: string
  longitude: string
  websiteUrl: string
  instagramUrl: string
  facebookUrl: string
  tikTokUrl: string
  description: string
  logoUrl: string
  coverUrl: string
}

const DAY_LABEL_KEYS: Record<number, string> = {
  1: "sellerProfile.monday",
  2: "sellerProfile.tuesday",
  3: "sellerProfile.wednesday",
  4: "sellerProfile.thursday",
  5: "sellerProfile.friday",
  6: "sellerProfile.saturday",
  7: "sellerProfile.sunday",
}

function buildDefaultWorkingHours(): SellerWorkingHourFormRow[] {
  return Array.from({ length: 7 }, (_, index) => ({
    dayOfWeek: index + 1,
    isClosed: false,
    opensAt: "09:00",
    closesAt: "18:00",
  }))
}

function normalizeTimeInput(value?: string | null): string {
  if (!value) {
    return ""
  }
  const trimmed = value.trim()
  const match = trimmed.match(/^(\d{1,2}):(\d{2})/)
  if (!match) {
    return ""
  }
  return `${match[1].padStart(2, "0")}:${match[2]}`
}

function isCoordinateInRange(value: string, min: number, max: number) {
  const parsed = Number(value.replace(",", "."))
  return Number.isFinite(parsed) && parsed >= min && parsed <= max
}

function parseOptionalCoordinate(value: string) {
  const trimmed = value.trim()
  if (!trimmed) {
    return null
  }

  return Number(trimmed.replace(",", "."))
}

function formatCoordinate(value?: number | null) {
  return typeof value === "number" ? String(value) : ""
}

function buildGoogleMapsHref(latitude?: string | null, longitude?: string | null) {
  const lat = latitude?.trim()
  const lng = longitude?.trim()

  if (!lat || !lng) {
    return null
  }

  const normalizedLat = lat.replace(",", ".")
  const normalizedLng = lng.replace(",", ".")

  if (
    !isCoordinateInRange(normalizedLat, -90, 90) ||
    !isCoordinateInRange(normalizedLng, -180, 180)
  ) {
    return null
  }

  return `https://www.google.com/maps?q=${encodeURIComponent(`${normalizedLat},${normalizedLng}`)}`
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
          latitude: z
            .string()
            .trim()
            .refine(
              (value) => !value || isCoordinateInRange(value, -90, 90),
              "Latitude düzgün deyil."
            ),
          longitude: z
            .string()
            .trim()
            .refine(
              (value) => !value || isCoordinateInRange(value, -180, 180),
              "Longitude düzgün deyil."
            ),
          websiteUrl: z.string().trim(),
          instagramUrl: z.string().trim(),
          facebookUrl: z.string().trim(),
          tikTokUrl: z.string().trim(),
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
      latitude: "",
      longitude: "",
      websiteUrl: "",
      instagramUrl: "",
      facebookUrl: "",
      tikTokUrl: "",
      description: "",
      logoUrl: "",
      coverUrl: "",
    },
  })
  const logoUrl = useWatch({ control: form.control, name: "logoUrl" })
  const coverUrl = useWatch({ control: form.control, name: "coverUrl" })
  const latitude = useWatch({ control: form.control, name: "latitude" })
  const longitude = useWatch({ control: form.control, name: "longitude" })
  const mapsHref = buildGoogleMapsHref(latitude, longitude)

  const citiesReady = !citiesQuery.isLoading
  const typesReady = !typesQuery.isLoading
  const profileTypeOptions = useMemo(() => {
    const options = [...(typesQuery.data ?? [])]
    const currentId = profile?.sellerProfileTypeId
    const hasCurrent = currentId
      ? options.some((type) => type.id === currentId)
      : true

    if (currentId && !hasCurrent) {
      options.push({
        id: currentId,
        code: "current",
        name: profile.sellerTypeName || t("sellerProfile.profileType", language),
      })
    }

    return options
  }, [language, profile, typesQuery.data])
  const cityOptions = useMemo(() => {
    const options = [...(citiesQuery.data ?? [])]
    const currentId = profile?.cityId
    const hasCurrent = currentId
      ? options.some((city) => city.id === currentId)
      : true

    if (currentId && !hasCurrent) {
      options.push({
        id: currentId,
        name: profile.cityName || t("sellerProfile.city", language),
      })
    }

    return options
  }, [citiesQuery.data, language, profile])
  const selectedTypeReady =
    !profile?.sellerProfileTypeId ||
    profileTypeOptions.some((type) => type.id === profile.sellerProfileTypeId)
  const selectedCityReady =
    !profile?.cityId || cityOptions.some((city) => city.id === profile.cityId)

  useEffect(() => {
    // Wait until both the profile and the dropdown option lists have loaded.
    // If we reset the form while the option lists are still empty, the
    // Radix Select cannot resolve `value="1"` to an item and briefly shows
    // the placeholder — the Stage 21A "city görünmür" race.
    if (
      !profile ||
      !citiesReady ||
      !typesReady ||
      !selectedCityReady ||
      !selectedTypeReady
    ) {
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
      latitude: formatCoordinate(profile.latitude),
      longitude: formatCoordinate(profile.longitude),
      websiteUrl: profile.websiteUrl ?? "",
      instagramUrl: profile.instagramUrl ?? "",
      facebookUrl: profile.facebookUrl ?? "",
      tikTokUrl: profile.tikTokUrl ?? "",
      description: profile.description ?? "",
      logoUrl: profile.logoUrl ?? "",
      coverUrl: getSellerStoreCoverUrl(profile) ?? "",
    })
  }, [
    form,
    profile,
    citiesReady,
    typesReady,
    selectedCityReady,
    selectedTypeReady,
  ])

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
      // The hook's onSuccess runs `queryClient.setQueryData(profile, fresh)`
      // synchronously so the form/preview already show the saved values.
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
          latitude: parseOptionalCoordinate(values.latitude),
          longitude: parseOptionalCoordinate(values.longitude),
          websiteUrl: values.websiteUrl,
          instagramUrl: values.instagramUrl,
          facebookUrl: values.facebookUrl,
          tikTokUrl: values.tikTokUrl,
          description: values.description,
          logoUrl: values.logoUrl,
          coverUrl: values.coverUrl,
          brandIds: (profile.brands ?? [])
            .map((brand) => brand.brandId)
            .filter((brandId): brandId is number => typeof brandId === "number"),
        },
      })

      // Belt-and-braces: refresh related public/customer caches so subsequent
      // navigations use the new store name/city.
      await Promise.all([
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
                        <Select
                          value={field.value}
                          onValueChange={field.onChange}
                          disabled={!typesReady}
                        >
                          <FormControl>
                            <SelectTrigger className="h-11 w-full">
                              <SelectValue placeholder={t("sellerProfile.profileType", language)} />
                            </SelectTrigger>
                          </FormControl>
                          <SelectContent>
                            {profileTypeOptions.map((type) => (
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
                        <Select
                          value={field.value}
                          onValueChange={field.onChange}
                          disabled={!citiesReady}
                        >
                          <FormControl>
                            <SelectTrigger className="h-11 w-full">
                              <SelectValue placeholder={t("sellerProfile.city", language)} />
                            </SelectTrigger>
                          </FormControl>
                          <SelectContent>
                            {cityOptions.map((city) => (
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
                  <MapPin className="size-5 text-blue-700" />
                  Dəqiq məkan
                </CardTitle>
              </CardHeader>
              <CardContent className="grid gap-5 p-5">
                <p className="text-sm leading-6 text-slate-600">
                  Xəritədə mağazanın yerini seçin və ya koordinatları əl ilə daxil edin.
                </p>
                <SellerLocationMapPicker
                  latitude={latitude}
                  longitude={longitude}
                  onChange={(nextLatitude, nextLongitude) => {
                    form.setValue("latitude", nextLatitude.toFixed(6), {
                      shouldDirty: true,
                      shouldValidate: true,
                    })
                    form.setValue("longitude", nextLongitude.toFixed(6), {
                      shouldDirty: true,
                      shouldValidate: true,
                    })
                  }}
                />
                <div className="grid gap-5 sm:grid-cols-2">
                  <FormField
                    control={form.control}
                    name="latitude"
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>Latitude</FormLabel>
                        <FormControl>
                          <Input
                            className="h-11"
                            inputMode="decimal"
                            placeholder="40.409264"
                            {...field}
                          />
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                  <FormField
                    control={form.control}
                    name="longitude"
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>Longitude</FormLabel>
                        <FormControl>
                          <Input
                            className="h-11"
                            inputMode="decimal"
                            placeholder="49.867092"
                            {...field}
                          />
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                </div>
                {mapsHref ? (
                  <Button asChild variant="outline" className="h-11 justify-center sm:w-fit">
                    <a href={mapsHref} target="_blank" rel="noreferrer">
                      <ExternalLink className="size-4" />
                      Google Maps-də aç
                    </a>
                  </Button>
                ) : null}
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
                  <Share2 className="size-5 text-blue-700" />
                  {t("sellerProfile.socialLinks", language)}
                </CardTitle>
              </CardHeader>
              <CardContent className="grid gap-5 p-5 sm:grid-cols-3">
                <FormField
                  control={form.control}
                  name="instagramUrl"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel className="flex items-center gap-1.5">
                        <AtSign className="size-4 text-pink-600" />
                        {t("sellerProfile.instagram", language)}
                      </FormLabel>
                      <FormControl>
                        <Input
                          className="h-11"
                          inputMode="url"
                          placeholder="https://instagram.com/..."
                          {...field}
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
                <FormField
                  control={form.control}
                  name="facebookUrl"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel className="flex items-center gap-1.5">
                        <Share2 className="size-4 text-blue-700" />
                        {t("sellerProfile.facebook", language)}
                      </FormLabel>
                      <FormControl>
                        <Input
                          className="h-11"
                          inputMode="url"
                          placeholder="https://facebook.com/..."
                          {...field}
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
                <FormField
                  control={form.control}
                  name="tikTokUrl"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel className="flex items-center gap-1.5">
                        <Video className="size-4 text-slate-900" />
                        {t("sellerProfile.tiktok", language)}
                      </FormLabel>
                      <FormControl>
                        <Input
                          className="h-11"
                          inputMode="url"
                          placeholder="https://tiktok.com/@..."
                          {...field}
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
              </CardContent>
            </Card>

            <WorkingHoursEditor
              sellerProfileId={profile.id}
              language={language}
            />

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

function WorkingHoursEditor({
  sellerProfileId,
  language,
}: {
  sellerProfileId?: number
  language: ReturnType<typeof useCurrentLanguage>
}) {
  const hoursQuery = useSellerWorkingHours(sellerProfileId)
  const updateHours = useUpdateSellerWorkingHours(sellerProfileId)
  const [overrides, setOverrides] = useState<
    Partial<Record<number, Partial<SellerWorkingHourFormRow>>>
  >({})
  const [error, setError] = useState<string | null>(null)

  // Derive the visible rows at render time from the server + local overrides.
  // No state-syncing effect — the query result is the source of truth and
  // in-flight edits sit in an overrides map keyed by dayOfWeek.
  const rows = useMemo<SellerWorkingHourFormRow[]>(() => {
    const remote = hoursQuery.data ?? []
    const byDay = new Map(remote.map((row) => [row.dayOfWeek, row]))
    const defaults = buildDefaultWorkingHours()

    return defaults.map((defaultRow) => {
      const match = byDay.get(defaultRow.dayOfWeek)
      const base: SellerWorkingHourFormRow = match
        ? {
            dayOfWeek: defaultRow.dayOfWeek,
            isClosed: Boolean(match.isClosed),
            opensAt: normalizeTimeInput(match.opensAt ?? match.openTime),
            closesAt: normalizeTimeInput(match.closesAt ?? match.closeTime),
          }
        : defaultRow

      const override = overrides[defaultRow.dayOfWeek]
      return override ? { ...base, ...override } : base
    })
  }, [hoursQuery.data, overrides])

  function updateRow(
    dayOfWeek: number,
    changes: Partial<SellerWorkingHourFormRow>
  ) {
    setOverrides((current) => ({
      ...current,
      [dayOfWeek]: { ...(current[dayOfWeek] ?? {}), ...changes },
    }))
  }

  function validate(): string | null {
    for (const row of rows) {
      if (row.isClosed) {
        continue
      }
      if (!row.opensAt || !row.closesAt) {
        return t("sellerProfile.workingHoursRequiredTimes", language)
      }
      if (row.opensAt >= row.closesAt) {
        return t("sellerProfile.workingHoursOpensBeforeCloses", language)
      }
    }
    return null
  }

  async function handleSave() {
    setError(null)
    const validationError = validate()
    if (validationError) {
      setError(validationError)
      toast.error(validationError)
      return
    }

    try {
      await updateHours.mutateAsync({ workingHours: rows })
      // Clear local edits so the fresh server data drives the UI.
      setOverrides({})
      toast.success(t("sellerProfile.workingHoursSaved", language))
    } catch {
      toast.error(t("sellerProfile.workingHoursSaveError", language))
    }
  }

  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardHeader className="border-b border-slate-100">
        <CardTitle className="flex items-center gap-2 text-lg">
          <Clock className="size-5 text-blue-700" />
          {t("sellerProfile.workingHours", language)}
        </CardTitle>
      </CardHeader>
      <CardContent className="space-y-3 p-5">
        {hoursQuery.isLoading ? (
          <div className="space-y-2">
            {Array.from({ length: 7 }).map((_, index) => (
              <Skeleton key={index} className="h-11 rounded-lg" />
            ))}
          </div>
        ) : (
          <div className="space-y-2">
            {rows.map((row) => (
              <div
                key={row.dayOfWeek}
                className="grid grid-cols-[minmax(0,7rem)_auto] gap-3 rounded-lg border border-slate-200 bg-slate-50/60 p-3 sm:grid-cols-[minmax(0,7rem)_auto_1fr_1fr]"
              >
                <p className="text-sm font-semibold text-slate-900 self-center">
                  {t(DAY_LABEL_KEYS[row.dayOfWeek], language)}
                </p>
                <label className="inline-flex cursor-pointer items-center gap-2 self-center text-xs font-semibold text-slate-600">
                  <input
                    type="checkbox"
                    className="size-4 rounded border-slate-300 text-blue-700 focus-visible:ring-blue-200"
                    checked={row.isClosed}
                    onChange={(event) =>
                      updateRow(row.dayOfWeek, {
                        isClosed: event.target.checked,
                      })
                    }
                  />
                  {t("sellerProfile.closed", language)}
                </label>
                <div className="col-span-2 grid grid-cols-2 gap-2 sm:col-span-1 sm:col-start-3 sm:grid-cols-1">
                  <div className="flex flex-col gap-1">
                    <span className="text-[11px] font-medium text-slate-500">
                      {t("sellerProfile.opensAt", language)}
                    </span>
                    <Input
                      type="time"
                      value={row.opensAt}
                      disabled={row.isClosed}
                      onChange={(event) =>
                        updateRow(row.dayOfWeek, {
                          opensAt: event.target.value,
                        })
                      }
                      className="h-10"
                    />
                  </div>
                </div>
                <div className="col-span-2 grid grid-cols-2 gap-2 sm:col-span-1 sm:col-start-4 sm:grid-cols-1">
                  <div className="flex flex-col gap-1">
                    <span className="text-[11px] font-medium text-slate-500">
                      {t("sellerProfile.closesAt", language)}
                    </span>
                    <Input
                      type="time"
                      value={row.closesAt}
                      disabled={row.isClosed}
                      onChange={(event) =>
                        updateRow(row.dayOfWeek, {
                          closesAt: event.target.value,
                        })
                      }
                      className="h-10"
                    />
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}

        {error ? (
          <Alert className="border-red-200 bg-red-50 text-red-900">
            <AlertDescription>{error}</AlertDescription>
          </Alert>
        ) : null}

        <div className="flex justify-end">
          <Button
            type="button"
            onClick={handleSave}
            disabled={updateHours.isPending || hoursQuery.isLoading}
            className="h-11 bg-blue-700 text-white hover:bg-blue-800"
          >
            <Save className="size-4" />
            {updateHours.isPending
              ? t("common.loading", language)
              : t("sellerProfile.saveWorkingHours", language)}
          </Button>
        </div>
      </CardContent>
    </Card>
  )
}
