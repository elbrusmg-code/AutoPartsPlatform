"use client"

import Image from "next/image"
import Link from "next/link"
import { useEffect, useRef, useState } from "react"
import { zodResolver } from "@hookform/resolvers/zod"
import { useQueryClient } from "@tanstack/react-query"
import {
  ArrowLeft,
  CarFront,
  ImageIcon,
  Loader2,
  MapPin,
  PackageSearch,
  Phone,
  Send,
  Trash2,
  UploadCloud,
} from "lucide-react"
import { useRouter } from "next/navigation"
import { useForm, useWatch } from "react-hook-form"
import { toast } from "sonner"
import { z } from "zod"

import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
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
import {
  customerPartRequestKeys,
  useCreatePartRequest,
  useUploadPartRequestImages,
} from "@/features/customer-part-requests/hooks"
import type { CreatePartRequestPayload } from "@/features/customer-part-requests/types"
import { useCurrentUser } from "@/features/public-auth/hooks"
import {
  useBodyCodesByModel,
  useBrands,
  useCities,
  useCurrencies,
  useEngineCodesByModel,
  useGenerationsByModel,
  useModelsByBrand,
  usePartCategories,
  useSubCategoriesByCategory,
} from "@/features/public-catalog/hooks"
import { getLocalizedName } from "@/features/language/helpers"
import { useCurrentLanguage } from "@/features/language/hooks"
import { getApiErrorMessage } from "@/lib/api-client"

const noneValue = "none"

const partRequestSchema = z.object({
  title: z.string().trim().min(1, "Sorğu başlığı vacibdir."),
  partName: z.string().trim().min(1, "Hissə adı vacibdir."),
  description: z.string().trim().min(20, "Təsvir ən azı 20 simvol olmalıdır."),
  partCategoryId: z.string().optional(),
  partSubCategoryId: z.string().optional(),
  brandId: z.string().optional(),
  carModelId: z.string().optional(),
  carGenerationId: z.string().optional(),
  bodyCodeId: z.string().optional(),
  engineCodeId: z.string().optional(),
  oemCode: z.string().trim().optional(),
  alternativeCode: z.string().trim().optional(),
  cityId: z
    .string()
    .min(1, "Şəhər seçilməlidir.")
    .refine((value) => Number(value) > 0, "Şəhər seçilməlidir."),
  maxBudget: z
    .string()
    .optional()
    .refine(
      (value) => !value || Number(value) >= 0,
      "Büdcə maksimumu 0-dan kiçik ola bilməz."
    ),
  currencyId: z.string().optional(),
  contactName: z.string().trim().optional(),
  phoneNumber: z.string().trim().optional(),
  whatsAppNumber: z.string().trim().optional(),
  email: z
    .string()
    .trim()
    .optional()
    .refine((value) => !value || /.+@.+\..+/.test(value), "Email düzgün deyil."),
})

type PartRequestFormValues = z.infer<typeof partRequestSchema>

type SelectedImage = {
  id: string
  file: File
  previewUrl: string
}

export function RequestCreateForm({
  mode = "account",
}: {
  mode?: "account" | "public"
}) {
  const router = useRouter()
  const queryClient = useQueryClient()
  const currentUserQuery = useCurrentUser(true)
  const isPublicMode = mode === "public"
  const createRequest = useCreatePartRequest()
  const uploadImages = useUploadPartRequestImages()
  const language = useCurrentLanguage()

  const brandsQuery = useBrands()
  const citiesQuery = useCities()
  const currenciesQuery = useCurrencies()
  const categoriesQuery = usePartCategories()

  const [images, setImages] = useState<SelectedImage[]>([])
  const imagesRef = useRef<SelectedImage[]>([])
  const [errorMessage, setErrorMessage] = useState<string | null>(null)

  const form = useForm<PartRequestFormValues>({
    resolver: zodResolver(partRequestSchema),
    defaultValues: {
      title: "",
      partName: "",
      description: "",
      partCategoryId: noneValue,
      partSubCategoryId: noneValue,
      brandId: noneValue,
      carModelId: noneValue,
      carGenerationId: noneValue,
      bodyCodeId: noneValue,
      engineCodeId: noneValue,
      oemCode: "",
      alternativeCode: "",
      cityId: "",
      maxBudget: "",
      currencyId: "",
      contactName: "",
      phoneNumber: "",
      whatsAppNumber: "",
      email: "",
    },
  })

  const [watchedCategoryId, watchedBrandId, watchedModelId] = useWatch({
    control: form.control,
    name: ["partCategoryId", "brandId", "carModelId"],
  })
  const categoryId = toOptionalNumber(watchedCategoryId)
  const brandId = toOptionalNumber(watchedBrandId)
  const modelId = toOptionalNumber(watchedModelId)

  const subCategoriesQuery = useSubCategoriesByCategory(categoryId)
  const modelsQuery = useModelsByBrand(brandId)
  const generationsQuery = useGenerationsByModel(modelId)
  const bodyCodesQuery = useBodyCodesByModel(modelId)
  const engineCodesQuery = useEngineCodesByModel(modelId)

  useEffect(() => {
    const defaultCurrency = currenciesQuery.data?.find((item) => item.isDefault)
    if (defaultCurrency && !form.getValues("currencyId")) {
      form.setValue("currencyId", String(defaultCurrency.id))
    }
  }, [currenciesQuery.data, form])

  useEffect(() => {
    const user = currentUserQuery.data
    if (!user) {
      return
    }

    form.setValue("contactName", user.fullName ?? "")
    form.setValue("phoneNumber", user.phoneNumber ?? "")
    form.setValue("email", user.email ?? "")
  }, [currentUserQuery.data, form])

  useEffect(() => {
    imagesRef.current = images
  }, [images])

  useEffect(() => {
    return () => {
      imagesRef.current.forEach((image) => URL.revokeObjectURL(image.previewUrl))
    }
  }, [])

  const isCatalogLoading =
    brandsQuery.isLoading ||
    citiesQuery.isLoading ||
    currenciesQuery.isLoading ||
    categoriesQuery.isLoading
  const submitting = createRequest.isPending || uploadImages.isPending

  function handleImageSelect(files: FileList | null) {
    if (!files?.length) {
      return
    }

    const selected = Array.from(files)
      .filter((file) => file.type.startsWith("image/"))
      .slice(0, Math.max(0, 8 - images.length))
      .map((file) => ({
        id: `${file.name}-${file.lastModified}-${crypto.randomUUID()}`,
        file,
        previewUrl: URL.createObjectURL(file),
      }))

    setImages((current) => [...current, ...selected])
  }

  function removeImage(id: string) {
    setImages((current) => {
      const removed = current.find((image) => image.id === id)
      if (removed) {
        URL.revokeObjectURL(removed.previewUrl)
      }

      return current.filter((image) => image.id !== id)
    })
  }

  async function onSubmit(values: PartRequestFormValues) {
    setErrorMessage(null)

    if (
      !values.phoneNumber?.trim() &&
      !values.whatsAppNumber?.trim() &&
      !values.email?.trim()
    ) {
      const message = "Ən azı bir əlaqə məlumatı daxil edilməlidir."
      form.setError("phoneNumber", { message })
      setErrorMessage(message)
      return
    }

    try {
      const uploadedImages =
        images.length > 0
          ? await uploadImages.mutateAsync(images.map((image) => image.file))
          : []
      const imageUrls = uploadedImages.map((image) => image.url).filter(Boolean)
      const result = await createRequest.mutateAsync(toPayload(values, imageUrls))

      if (currentUserQuery.data) {
        await queryClient.invalidateQueries({
          queryKey: customerPartRequestKeys.my(50),
        })
      }

      toast.success(
        "Sorğunuz göndərildi. Satıcılar uyğun təklif göndərə biləcəklər.",
        {
          description: result?.id ? `Sorğu №${result.id}` : undefined,
        }
      )
      router.replace(currentUserQuery.data ? "/account/requests" : "/")
    } catch (error) {
      const message = getFriendlyCreateError(error)
      setErrorMessage(message)
      toast.error(message)
    }
  }

  if ((currentUserQuery.isLoading && !isPublicMode) || isCatalogLoading) {
    return <CreateSkeleton />
  }

  return (
    <div className="mx-auto max-w-5xl space-y-5">
      <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
          <div className="min-w-0">
            <p className="text-xs font-bold uppercase text-blue-700">
              Hissə sorğusu
            </p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950 sm:text-3xl">
              Hissə sorğusu yarat
            </h1>
            <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-600">
              Axtardığınız hissəni tapmadınızsa, sorğu yaradın. Satıcılar sizə
              uyğun təklif göndərə bilsin.
            </p>
          </div>
          <Button asChild variant="outline" className="h-10">
            <Link href={currentUserQuery.data ? "/account/requests" : "/"}>
              <ArrowLeft className="size-4" />
              Sorğularıma qayıt
            </Link>
          </Button>
        </div>
      </section>

      {errorMessage ? (
        <Alert variant="destructive">
          <AlertTitle>Sorğu göndərilmədi</AlertTitle>
          <AlertDescription>{errorMessage}</AlertDescription>
        </Alert>
      ) : null}

      <Form {...form}>
        <form className="space-y-5" onSubmit={form.handleSubmit(onSubmit)}>
          <FormSection
            icon={PackageSearch}
            title="Hansı hissə lazımdır?"
            description="Hissənin adını, kateqoriyasını və problemin qısa təsvirini yazın."
          >
            <div className="grid gap-4 md:grid-cols-2">
              <TextField
                control={form.control}
                name="title"
                label="Sorğu başlığı"
                placeholder="Məsələn: W211 üçün radiator axtarıram"
              />
              <TextField
                control={form.control}
                name="partName"
                label="Hissə adı"
                placeholder="Radiator"
              />
              <SelectField
                control={form.control}
                name="partCategoryId"
                label="Kateqoriya"
                placeholder="Kateqoriya seçin"
                options={[
                  { value: noneValue, label: "Seçilməyib" },
                  ...(categoriesQuery.data ?? []).map((item) => ({
                    value: String(item.id),
                    label: getLocalizedName(item, language),
                  })),
                ]}
                onChangeExtra={() => form.setValue("partSubCategoryId", noneValue)}
              />
              <SelectField
                control={form.control}
                name="partSubCategoryId"
                label="Alt kateqoriya"
                placeholder="Alt kateqoriya seçin"
                options={[
                  { value: noneValue, label: "Seçilməyib" },
                  ...(subCategoriesQuery.data ?? []).map((item) => ({
                    value: String(item.id),
                    label: getLocalizedName(item, language),
                  })),
                ]}
                disabled={!categoryId || subCategoriesQuery.isLoading}
              />
            </div>
            <FormField
              control={form.control}
              name="description"
              render={({ field }) => (
                <FormItem>
                  <FormLabel>Təsvir</FormLabel>
                  <FormControl>
                    <Textarea
                      className="min-h-32 border-slate-200 bg-slate-50 focus-visible:ring-blue-200"
                      placeholder="Hissənin vəziyyəti, uyğun model, üzərindəki kod və istədiyiniz vəziyyət barədə yazın."
                      {...field}
                    />
                  </FormControl>
                  <FormMessage />
                </FormItem>
              )}
            />
          </FormSection>

          <FormSection
            icon={CarFront}
            title="Avtomobil məlumatları"
            description="Marka və model seçmək satıcıların daha uyğun təklif göndərməsinə kömək edir."
          >
            <div className="grid gap-4 md:grid-cols-2">
              <SelectField
                control={form.control}
                name="brandId"
                label="Marka"
                placeholder="Marka seçin"
                options={[
                  { value: noneValue, label: "Seçilməyib" },
                  ...(brandsQuery.data ?? []).map((item) => ({
                    value: String(item.id),
                    label: item.name,
                  })),
                ]}
                onChangeExtra={() => {
                  form.setValue("carModelId", noneValue)
                  form.setValue("carGenerationId", noneValue)
                  form.setValue("bodyCodeId", noneValue)
                  form.setValue("engineCodeId", noneValue)
                }}
              />
              <SelectField
                control={form.control}
                name="carModelId"
                label="Model"
                placeholder="Model seçin"
                options={[
                  { value: noneValue, label: "Seçilməyib" },
                  ...(modelsQuery.data ?? []).map((item) => ({
                    value: String(item.id),
                    label: item.displayName || item.name,
                  })),
                ]}
                disabled={!brandId || modelsQuery.isLoading}
                onChangeExtra={() => {
                  form.setValue("carGenerationId", noneValue)
                  form.setValue("bodyCodeId", noneValue)
                  form.setValue("engineCodeId", noneValue)
                }}
              />
              <SelectField
                control={form.control}
                name="carGenerationId"
                label="Nəsil"
                placeholder="Nəsil seçin"
                options={[
                  { value: noneValue, label: "Seçilməyib" },
                  ...(generationsQuery.data ?? []).map((item) => ({
                    value: String(item.id),
                    label: formatGenerationLabel(item),
                  })),
                ]}
                disabled={!modelId || generationsQuery.isLoading}
              />
              <SelectField
                control={form.control}
                name="bodyCodeId"
                label="Kuzov kodu"
                placeholder="Kuzov kodu seçin"
                options={[
                  { value: noneValue, label: "Seçilməyib" },
                  ...(bodyCodesQuery.data ?? []).map((item) => ({
                    value: String(item.id),
                    label: item.bodyTypeName
                      ? `${item.code} - ${item.bodyTypeName}`
                      : item.code,
                  })),
                ]}
                disabled={!modelId || bodyCodesQuery.isLoading}
              />
              <SelectField
                control={form.control}
                name="engineCodeId"
                label="Mühərrik kodu"
                placeholder="Mühərrik kodu seçin"
                options={[
                  { value: noneValue, label: "Seçilməyib" },
                  ...(engineCodesQuery.data ?? []).map((item) => ({
                    value: String(item.id),
                    label: item.name ? `${item.code} - ${item.name}` : item.code,
                  })),
                ]}
                disabled={!modelId || engineCodesQuery.isLoading}
              />
              <TextField
                control={form.control}
                name="oemCode"
                label="OEM nömrəsi"
                placeholder="8K0941003"
              />
              <TextField
                control={form.control}
                name="alternativeCode"
                label="Alternativ hissə kodu"
                placeholder="1K0..."
              />
            </div>
          </FormSection>

          <FormSection
            icon={MapPin}
            title="Şəhər və büdcə"
            description="Şəhər vacibdir. Maksimum büdcə istəyə bağlıdır."
          >
            <div className="grid gap-4 md:grid-cols-3">
              <SelectField
                control={form.control}
                name="cityId"
                label="Şəhər"
                placeholder="Şəhər seçin"
                options={(citiesQuery.data ?? []).map((item) => ({
                  value: String(item.id),
                  label: item.name,
                }))}
              />
              <TextField
                control={form.control}
                name="maxBudget"
                label="Büdcə maksimum"
                placeholder="250"
                type="number"
                inputMode="decimal"
              />
              <SelectField
                control={form.control}
                name="currencyId"
                label="Valyuta"
                placeholder="Valyuta seçin"
                options={[
                  { value: noneValue, label: "Seçilməyib" },
                  ...(currenciesQuery.data ?? []).map((item) => ({
                    value: String(item.id),
                    label: `${item.code}${item.symbol ? ` (${item.symbol})` : ""}`,
                  })),
                ]}
              />
            </div>
          </FormSection>

          <FormSection
            icon={Phone}
            title="Əlaqə"
            description="Satıcıların sizinlə əlaqə saxlaya bilməsi üçün ən azı bir əlaqə məlumatı daxil edin."
          >
            <div className="grid gap-4 md:grid-cols-2">
              <TextField
                control={form.control}
                name="contactName"
                label="Əlaqə adı"
                placeholder="Ad Soyad"
              />
              <TextField
                control={form.control}
                name="phoneNumber"
                label="Telefon"
                placeholder="+994..."
                inputMode="tel"
              />
              <TextField
                control={form.control}
                name="whatsAppNumber"
                label="WhatsApp"
                placeholder="+994..."
                inputMode="tel"
              />
              <TextField
                control={form.control}
                name="email"
                label="Email"
                placeholder="name@example.com"
                type="email"
              />
            </div>
          </FormSection>

          <FormSection
            icon={ImageIcon}
            title="Şəkillər"
            description="Hissənin üzərində kod, ölçü və ya zədə görünürsə, şəkil əlavə edin."
          >
            <div className="rounded-lg border border-dashed border-slate-300 bg-slate-50 p-4">
              <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                <div>
                  <p className="font-semibold text-slate-900">Köhnə və ya axtarılan hissənin şəkilləri</p>
                  <p className="mt-1 text-sm text-slate-500">
                    PNG, JPG, WEBP və GIF formatları. Maksimum 8 şəkil.
                  </p>
                </div>
                <Button
                  type="button"
                  variant="outline"
                  disabled={images.length >= 8 || submitting}
                  onClick={() => document.getElementById("part-request-images")?.click()}
                >
                  <UploadCloud className="size-4" />
                  Şəkil seç
                </Button>
                <input
                  id="part-request-images"
                  type="file"
                  accept="image/png,image/jpeg,image/webp,image/gif"
                  multiple
                  className="hidden"
                  onChange={(event) => {
                    handleImageSelect(event.target.files)
                    event.target.value = ""
                  }}
                />
              </div>
              {images.length > 0 ? (
                <div className="mt-4 grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
                  {images.map((image, index) => (
                    <div
                      key={image.id}
                      className="overflow-hidden rounded-lg border border-slate-200 bg-white"
                    >
                      <div className="relative aspect-[4/3] bg-slate-100">
                        <Image
                          src={image.previewUrl}
                          alt={image.file.name}
                          fill
                          sizes="(max-width: 640px) 50vw, 220px"
                          className="object-cover"
                        />
                      </div>
                      <div className="flex items-center justify-between gap-2 p-2">
                        <span className="min-w-0 truncate text-xs font-medium text-slate-600">
                          {index === 0 ? "Əsas şəkil" : image.file.name}
                        </span>
                        <Button
                          type="button"
                          size="icon"
                          variant="ghost"
                          className="size-8 shrink-0 text-slate-500 hover:text-red-600"
                          disabled={submitting}
                          onClick={() => removeImage(image.id)}
                          title="Şəkli sil"
                        >
                          <Trash2 className="size-4" />
                        </Button>
                      </div>
                    </div>
                  ))}
                </div>
              ) : null}
            </div>
          </FormSection>

          <div className="flex flex-col gap-3 rounded-lg border border-slate-200 bg-white p-4 shadow-sm sm:flex-row sm:items-center sm:justify-between">
            <Button asChild variant="outline" className="h-11">
              <Link href={currentUserQuery.data ? "/account/requests" : "/"}>
                <ArrowLeft className="size-4" />
                Ləğv et
              </Link>
            </Button>
            <Button
              type="submit"
              className="h-11 bg-blue-700 text-white hover:bg-blue-800"
              disabled={submitting}
            >
              {submitting ? (
                <Loader2 className="size-4 animate-spin" />
              ) : (
                <Send className="size-4" />
              )}
              {submitting ? "Sorğu göndərilir" : "Sorğunu göndər"}
            </Button>
          </div>
        </form>
      </Form>
    </div>
  )
}

function FormSection({
  icon: Icon,
  title,
  description,
  children,
}: {
  icon: typeof PackageSearch
  title: string
  description: string
  children: React.ReactNode
}) {
  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardHeader className="border-b border-slate-100 pb-4">
        <CardTitle className="flex items-start gap-3 text-lg">
          <span className="mt-0.5 flex size-9 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
            <Icon className="size-5" />
          </span>
          <span>
            <span className="block">{title}</span>
            <span className="mt-1 block text-sm font-normal leading-6 text-slate-500">
              {description}
            </span>
          </span>
        </CardTitle>
      </CardHeader>
      <CardContent className="space-y-4 p-5">{children}</CardContent>
    </Card>
  )
}

function TextField({
  control,
  name,
  label,
  placeholder,
  type = "text",
  inputMode,
}: {
  control: ReturnType<typeof useForm<PartRequestFormValues>>["control"]
  name: keyof PartRequestFormValues
  label: string
  placeholder?: string
  type?: string
  inputMode?: React.HTMLAttributes<HTMLInputElement>["inputMode"]
}) {
  return (
    <FormField
      control={control}
      name={name}
      render={({ field }) => (
        <FormItem>
          <FormLabel>{label}</FormLabel>
          <FormControl>
            <Input
              className="h-11 border-slate-200 bg-slate-50 focus-visible:ring-blue-200"
              placeholder={placeholder}
              type={type}
              inputMode={inputMode}
              {...field}
            />
          </FormControl>
          <FormMessage />
        </FormItem>
      )}
    />
  )
}

function SelectField({
  control,
  name,
  label,
  placeholder,
  options,
  disabled = false,
  onChangeExtra,
}: {
  control: ReturnType<typeof useForm<PartRequestFormValues>>["control"]
  name: keyof PartRequestFormValues
  label: string
  placeholder: string
  options: Array<{ value: string; label: string }>
  disabled?: boolean
  onChangeExtra?: () => void
}) {
  return (
    <FormField
      control={control}
      name={name}
      render={({ field }) => (
        <FormItem>
          <FormLabel>{label}</FormLabel>
          <Select
            value={field.value}
            onValueChange={(value) => {
              field.onChange(value)
              onChangeExtra?.()
            }}
            disabled={disabled}
          >
            <FormControl>
              <SelectTrigger className="h-11 w-full border-slate-200 bg-slate-50">
                <SelectValue placeholder={placeholder} />
              </SelectTrigger>
            </FormControl>
            <SelectContent>
              {options.map((item) => (
                <SelectItem key={item.value} value={item.value}>
                  {item.label}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
          <FormMessage />
        </FormItem>
      )}
    />
  )
}

function toPayload(
  values: PartRequestFormValues,
  imageUrls: string[]
): CreatePartRequestPayload {
  return {
    title: values.title,
    partName: values.partName,
    description: values.description,
    partCategoryId: toOptionalNumber(values.partCategoryId),
    partSubCategoryId: toOptionalNumber(values.partSubCategoryId),
    brandId: toOptionalNumber(values.brandId),
    carModelId: toOptionalNumber(values.carModelId),
    carGenerationId: toOptionalNumber(values.carGenerationId),
    bodyCodeId: toOptionalNumber(values.bodyCodeId),
    engineCodeId: toOptionalNumber(values.engineCodeId),
    oemCode: values.oemCode,
    alternativeCode: values.alternativeCode,
    cityId: Number(values.cityId),
    maxBudget: toOptionalDecimal(values.maxBudget),
    currencyId: toOptionalNumber(values.currencyId),
    contactName: values.contactName,
    phoneNumber: values.phoneNumber,
    whatsAppNumber: values.whatsAppNumber,
    email: values.email,
    imageUrls,
  }
}

function toOptionalNumber(value?: string | null) {
  if (!value || value === noneValue) {
    return undefined
  }

  const numeric = Number(value)
  return Number.isFinite(numeric) && numeric > 0 ? numeric : undefined
}

function toOptionalDecimal(value?: string | null) {
  if (!value) {
    return undefined
  }

  const numeric = Number(value)
  return Number.isFinite(numeric) && numeric >= 0 ? numeric : undefined
}

function formatGenerationLabel(item: {
  name: string
  mainCode?: string | null
  yearFrom?: number | null
  yearTo?: number | null
}) {
  const code = item.mainCode ? ` (${item.mainCode})` : ""
  const years =
    item.yearFrom || item.yearTo
      ? `, ${item.yearFrom ?? "?"}-${item.yearTo ?? "?"}`
      : ""

  return `${item.name}${code}${years}`
}

function getFriendlyCreateError(error: unknown) {
  const message = getApiErrorMessage(error)

  if (/network|server|əlaq/i.test(message)) {
    return "Serverlə əlaqə alınmadı."
  }

  if (/upload|şəkil|image/i.test(message)) {
    return "Şəkil yüklənmədi."
  }

  return "Sorğu göndərilmədi. Məlumatları yoxlayın."
}

function CreateSkeleton() {
  return (
    <div className="mx-auto max-w-5xl space-y-5">
      <Skeleton className="h-32 rounded-lg" />
      <Skeleton className="h-72 rounded-lg" />
      <Skeleton className="h-48 rounded-lg" />
      <Skeleton className="h-64 rounded-lg" />
    </div>
  )
}
