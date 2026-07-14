"use client"

import Image from "next/image"
import Link from "next/link"
import { useEffect, useRef, useState } from "react"
import { zodResolver } from "@hookform/resolvers/zod"
import { useQueryClient } from "@tanstack/react-query"
import {
  ArrowLeft,
  ArrowDown,
  ArrowUp,
  CarFront,
  Hash,
  ImageIcon,
  Loader2,
  MapPin,
  PackageCheck,
  Phone,
  PlusCircle,
  Trash2,
  UploadCloud,
} from "lucide-react"
import { useRouter } from "next/navigation"
import { useFieldArray, useForm, useWatch, type Path } from "react-hook-form"
import { toast } from "sonner"
import { z } from "zod"

import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import {
  Form,
  FormControl,
  FormDescription,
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
import { t } from "@/features/language/dictionary"
import { getLocalizedName } from "@/features/language/helpers"
import { useCurrentLanguage } from "@/features/language/hooks"
import {
  getSellerDashboardName,
  resolveSellerDashboardStatus,
} from "@/features/seller-dashboard/api"
import {
  sellerDashboardKeys,
  useSellerDashboardProfile,
} from "@/features/seller-dashboard/hooks"
import { createGuestListing } from "@/features/listing-management/api"
import {
  listingManagementKeys,
  useCreateMyListing,
  useResubmitMyListing,
  useUpdateMyListing,
  useUploadListingImages,
} from "@/features/listing-management/hooks"
import type {
  ListingMutationPayload,
  MyListingDetail,
} from "@/features/listing-management/types"
import type { PublicAuthUser } from "@/features/public-auth/types"
import { getApiErrorMessage } from "@/lib/api-client"
import {
  canResubmitListing,
  getListingStatusBannerClass,
  getListingStatusDescription,
  getListingStatusLabel,
} from "@/lib/listing-status"

const noneValue = "none"

const fitmentSchema = z.object({
  brandId: z.string().optional(),
  carModelId: z.string().optional(),
  carGenerationId: z.string().optional(),
  bodyCodeId: z.string().optional(),
  engineCodeId: z.string().optional(),
  yearFrom: z.string().optional(),
  yearTo: z.string().optional(),
})

const createListingSchema = z.object({
  title: z.string().trim().min(1, "Elan başlığı vacibdir"),
  partName: z.string().trim().min(1, "Hissə adı vacibdir"),
  partCategoryId: z
    .string()
    .min(1, "Kateqoriya seçilməlidir")
    .refine((value) => Number(value) > 0, "Kateqoriya seçilməlidir"),
  partSubCategoryId: z.string().optional(),
  description: z.string().trim().min(20, "Təsvir ən azı 20 simvol olmalıdır"),
  price: z
    .string()
    .min(1, "Qiymət vacibdir")
    .refine((value) => Number(value) > 0, "Qiymət 0-dan böyük olmalıdır"),
  currencyId: z
    .string()
    .min(1, "Valyuta seçilməlidir")
    .refine((value) => Number(value) > 0, "Valyuta seçilməlidir"),
  cityId: z
    .string()
    .min(1, "Şəhər seçilməlidir")
    .refine((value) => Number(value) > 0, "Şəhər seçilməlidir"),
  brandId: z.string().optional(),
  carModelId: z.string().optional(),
  carGenerationId: z.string().optional(),
  bodyCodeId: z.string().optional(),
  engineCodeId: z.string().optional(),
  yearFrom: z
    .string()
    .optional()
    .refine((value) => !value || Number(value) > 1900, "İl düzgün deyil"),
  yearTo: z
    .string()
    .optional()
    .refine((value) => !value || Number(value) > 1900, "İl düzgün deyil"),
  fitments: z.array(fitmentSchema),
  oemCode: z.string().trim().optional(),
  alternativeCode: z.string().trim().optional(),
  contactName: z.string().trim().optional(),
  contactPhone: z.string().trim().min(1, "Telefon nömrəsi vacibdir"),
  contactWhatsApp: z.string().trim().optional(),
  contactEmail: z
    .string()
    .trim()
    .optional()
    .refine((value) => !value || /.+@.+\..+/.test(value), "Email düzgün deyil"),
}).superRefine((values, context) => {
  if (
    values.yearFrom &&
    values.yearTo &&
    Number(values.yearFrom) > Number(values.yearTo)
  ) {
    context.addIssue({
      code: "custom",
      message: "Başlanğıc ili son ildən böyük ola bilməz",
      path: ["yearTo"],
    })
  }

  values.fitments.forEach((fitment, index) => {
    const hasData = [
      fitment.brandId,
      fitment.carModelId,
      fitment.carGenerationId,
      fitment.bodyCodeId,
      fitment.engineCodeId,
      fitment.yearFrom,
      fitment.yearTo,
    ].some((value) => value && value !== noneValue)

    if (!hasData) {
      context.addIssue({
        code: "custom",
        message: "Avtomobil məlumatı qeyd olunmalıdır",
        path: ["fitments", index, "brandId"],
      })
    }

    if (fitment.yearFrom && fitment.yearTo && Number(fitment.yearFrom) > Number(fitment.yearTo)) {
      context.addIssue({
        code: "custom",
        message: "Başlanğıc ili son ildən böyük ola bilməz",
        path: ["fitments", index, "yearTo"],
      })
    }
  })
})

type CreateListingFormValues = z.infer<typeof createListingSchema>

type SelectedImage = {
  id: string
  file: File
  previewUrl: string
}

type ExistingImage = {
  id: string
  imageUrl: string
  altText?: string | null
}

export type ListingFormMode = "create" | "edit"
export type ListingOwnerMode = "guest" | "user" | "seller"

type ListingCreateFormProps = {
  mode: ListingOwnerMode
  formMode?: ListingFormMode
  currentUser?: PublicAuthUser | null
  initialListing?: MyListingDetail | null
}

const modeConfig: Record<
  ListingOwnerMode,
  {
    eyebrow: string
    createTitle: string
    editTitle: string
    subtitle: string
    editSubtitle: string
    backHref: string
    backLabel: string
    contactDescription: string
    successRedirect: string
  }
> = {
  guest: {
    eyebrow: "Qonaq elan",
    createTitle: "Elan paylaş",
    editTitle: "Elanı redaktə et",
    subtitle:
      "Qonaq kimi elan göndərə bilərsiniz. Elan admin yoxlamasından sonra yayımlanacaq.",
    editSubtitle: "Qonaq elan redaktəsi bu mərhələdə aktiv deyil.",
    backHref: "/listings",
    backLabel: "Elanlara qayıt",
    contactDescription:
      "Qonaq elanında ad və telefon vacibdir. Email istəyə bağlıdır.",
    successRedirect: "/listings",
  },
  user: {
    eyebrow: "Hesab elanları",
    createTitle: "Yeni elan yerləşdir",
    editTitle: "Elanı redaktə et",
    subtitle:
      "Şəxsi hesabınızdan elan göndərin və statusunu hesab bölməsində izləyin.",
    editSubtitle:
      "Şəxsi elan məlumatlarınızı yeniləyin. Dəyişikliklər admin yoxlamasına göndərilə bilər.",
    backHref: "/account/listings",
    backLabel: "Elanlarıma qayıt",
    contactDescription:
      "Əlaqə məlumatları hesabınızdan doldurulur, istəsəniz bu elan üçün dəyişə bilərsiniz.",
    successRedirect: "/account/listings",
  },
  seller: {
    eyebrow: "Professional mağaza paneli",
    createTitle: "Yeni elan yerləşdir",
    editTitle: "Elanı redaktə et",
    subtitle:
      "Mağaza adından elan göndərin. Elan admin yoxlamasından sonra yayımlanacaq.",
    editSubtitle:
      "Mağaza elanını yeniləyin, mövcud şəkilləri sıralayın və yeni şəkillər əlavə edin.",
    backHref: "/seller/listings",
    backLabel: "Elanlara qayıt",
    contactDescription:
      "Məlumatlar satıcı profilinizdən doldurulur, istəsəniz bu elan üçün dəyişə bilərsiniz.",
    successRedirect: "/seller/listings",
  },
}

export function ListingCreateForm({
  mode,
  formMode = "create",
  currentUser,
  initialListing,
}: ListingCreateFormProps) {
  const router = useRouter()
  const queryClient = useQueryClient()
  const profileQuery = useSellerDashboardProfile(mode === "seller")
  const createListing = useCreateMyListing()
  const updateListing = useUpdateMyListing()
  const resubmitListing = useResubmitMyListing()
  const uploadImages = useUploadListingImages()
  const language = useCurrentLanguage()

  const brandsQuery = useBrands()
  const citiesQuery = useCities()
  const currenciesQuery = useCurrencies()
  const categoriesQuery = usePartCategories()

  const [images, setImages] = useState<SelectedImage[]>([])
  const [existingImages, setExistingImages] = useState<ExistingImage[]>(() =>
    toExistingImages(initialListing)
  )
  const imagesRef = useRef<SelectedImage[]>([])
  const [errorMessage, setErrorMessage] = useState<string | null>(null)

  const profile = profileQuery.data
  const sellerStatus = resolveSellerDashboardStatus(profile)
  const sellerName = getSellerDashboardName(profile)
  const config = modeConfig[mode]
  const isEditMode = formMode === "edit"

  const form = useForm<CreateListingFormValues>({
    resolver: zodResolver(createListingSchema),
    defaultValues: {
      title: "",
      partName: "",
      partCategoryId: "",
      partSubCategoryId: noneValue,
      description: "",
      price: "",
      currencyId: "",
      cityId: "",
      brandId: noneValue,
      carModelId: noneValue,
      carGenerationId: noneValue,
      bodyCodeId: noneValue,
      engineCodeId: noneValue,
      yearFrom: "",
      yearTo: "",
      fitments: [],
      oemCode: "",
      alternativeCode: "",
      contactName: "",
      contactPhone: "",
      contactWhatsApp: "",
      contactEmail: "",
    },
  })

  const fitmentFields = useFieldArray({
    control: form.control,
    name: "fitments",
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
    if (isEditMode) {
      return
    }

    const defaultCurrency = currenciesQuery.data?.find((item) => item.isDefault)
    if (defaultCurrency && !form.getValues("currencyId")) {
      form.setValue("currencyId", String(defaultCurrency.id))
    }
  }, [currenciesQuery.data, form, isEditMode])

  useEffect(() => {
    if (isEditMode || mode !== "seller" || !profile) {
      return
    }

    form.setValue("contactName", sellerName)
    form.setValue("contactPhone", profile.phoneNumber ?? "")
    form.setValue(
      "contactWhatsApp",
      profile.whatsAppNumber ?? profile.whatsappNumber ?? ""
    )
    form.setValue("contactEmail", profile.email ?? "")
  }, [form, isEditMode, mode, profile, sellerName])

  useEffect(() => {
    if (isEditMode || mode !== "user" || !currentUser) {
      return
    }

    form.setValue("contactName", currentUser.fullName ?? "")
    form.setValue("contactPhone", currentUser.phoneNumber ?? "")
    form.setValue("contactEmail", currentUser.email ?? "")
  }, [currentUser, form, isEditMode, mode])

  useEffect(() => {
    if (!isEditMode || !initialListing) {
      return
    }

    const currencyId =
      initialListing.currencyId ??
      currenciesQuery.data?.find(
        (item) => item.code === initialListing.currencyCode
      )?.id

    form.reset({
      title: initialListing.title ?? "",
      partName: initialListing.partName ?? "",
      partCategoryId: toRequiredString(initialListing.partCategoryId),
      partSubCategoryId: toOptionalString(initialListing.partSubCategoryId),
      description: initialListing.description ?? "",
      price:
        initialListing.price !== null && initialListing.price !== undefined
          ? String(initialListing.price)
          : "",
      currencyId: currencyId ? String(currencyId) : "",
      cityId: toRequiredString(initialListing.cityId),
      brandId: toOptionalString(initialListing.brandId),
      carModelId: toOptionalString(initialListing.carModelId),
      carGenerationId: toOptionalString(initialListing.carGenerationId),
      bodyCodeId: toOptionalString(initialListing.bodyCodeId),
      engineCodeId: toOptionalString(initialListing.engineCodeId),
      yearFrom: initialListing.yearFrom ? String(initialListing.yearFrom) : "",
      yearTo: initialListing.yearTo ? String(initialListing.yearTo) : "",
      fitments: (initialListing.compatibilities ?? []).slice(1).map((fitment) => ({
        brandId: toOptionalString(fitment.brandId),
        carModelId: toOptionalString(fitment.carModelId),
        carGenerationId: toOptionalString(fitment.carGenerationId),
        bodyCodeId: toOptionalString(fitment.bodyCodeId),
        engineCodeId: toOptionalString(fitment.engineCodeId),
        yearFrom: fitment.yearFrom ? String(fitment.yearFrom) : "",
        yearTo: fitment.yearTo ? String(fitment.yearTo) : "",
      })),
      oemCode: initialListing.oemCode ?? "",
      alternativeCode: initialListing.alternativeCode ?? "",
      contactName: initialListing.contact?.contactName ?? "",
      contactPhone: initialListing.contact?.phoneNumber ?? "",
      contactWhatsApp:
        initialListing.contact?.whatsAppNumber ??
        initialListing.contact?.whatsappNumber ??
        "",
      contactEmail: initialListing.contact?.email ?? "",
    })

  }, [currenciesQuery.data, form, initialListing, isEditMode])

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

  const submitting =
    createListing.isPending ||
    updateListing.isPending ||
    resubmitListing.isPending ||
    uploadImages.isPending
  const totalImageCount = existingImages.length + images.length

  function handleImageSelect(files: FileList | null) {
    if (!files?.length) {
      return
    }

    const selected = Array.from(files)
      .filter((file) => file.type.startsWith("image/"))
      .slice(0, Math.max(0, 10 - totalImageCount))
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

  function moveSelectedImage(id: string, direction: -1 | 1) {
    setImages((current) => {
      const index = current.findIndex((image) => image.id === id)
      const targetIndex = index + direction

      if (index < 0 || targetIndex < 0 || targetIndex >= current.length) {
        return current
      }

      const next = [...current]
      const [item] = next.splice(index, 1)
      next.splice(targetIndex, 0, item)
      return next
    })
  }

  function removeExistingImage(id: string) {
    setExistingImages((current) => current.filter((image) => image.id !== id))
  }

  function moveExistingImage(id: string, direction: -1 | 1) {
    setExistingImages((current) => {
      const index = current.findIndex((image) => image.id === id)
      const targetIndex = index + direction

      if (index < 0 || targetIndex < 0 || targetIndex >= current.length) {
        return current
      }

      const next = [...current]
      const [item] = next.splice(index, 1)
      next.splice(targetIndex, 0, item)
      return next
    })
  }

  async function onSubmit(values: CreateListingFormValues) {
    setErrorMessage(null)

    if (mode === "guest" && !values.contactName?.trim()) {
      const message = "Qonaq elanında ad və soyad vacibdir."
      form.setError("contactName", { message })
      setErrorMessage(message)
      return
    }

    if (mode === "seller" && (!profile?.id || sellerStatus !== "approved")) {
      setErrorMessage("Bu əməliyyat üçün satıcı hesabınız təsdiqlənməlidir.")
      return
    }

    try {
      const uploadedImages =
        images.length > 0 ? await uploadImages.mutateAsync(images.map((image) => image.file)) : []
      const imageUrls = uploadedImages.map((image) => image.url).filter(Boolean)
      const finalImageUrls = [
        ...existingImages.map((image) => image.imageUrl),
        ...imageUrls,
      ]
      const payload = toCreatePayload(
        values,
        mode === "seller" ? profile?.id : undefined,
        finalImageUrls
      )
      const result = isEditMode
        ? await updateListing.mutateAsync({
            id: initialListing?.id ?? 0,
            payload,
          })
        : mode === "guest"
          ? await createGuestListing(payload)
          : await createListing.mutateAsync(payload)

      await queryClient.invalidateQueries({
        queryKey: sellerDashboardKeys.listings({ take: 100 }),
      })
      await queryClient.invalidateQueries({
        queryKey: ["seller-dashboard"],
      })
      if (initialListing?.id) {
        await queryClient.invalidateQueries({
          queryKey: listingManagementKeys.detail(initialListing.id),
        })
      }

      const successTitle = isEditMode
        ? t("listings.updateSuccess", language)
        : mode === "guest"
          ? t("listings.guestSubmitSuccess", language)
          : t("listings.submitSuccess", language)
      const successDescription = mode === "guest"
        ? t("listings.guestSubmitSuccessDescription", language)
        : result?.slug
          ? t("listings.submitSuccessDescription", language)
          : undefined

      toast.success(successTitle, {
        description: successDescription,
      })
      router.replace(config.successRedirect)
    } catch (error) {
      const message = isEditMode
        ? getFriendlyUpdateError(error)
        : getFriendlyCreateError(error)
      setErrorMessage(message)
      toast.error(message)
    }
  }

  async function handleResubmit() {
    if (!initialListing?.id) {
      return
    }

    setErrorMessage(null)

    try {
      await resubmitListing.mutateAsync(initialListing.id)
      await queryClient.invalidateQueries({
        queryKey: listingManagementKeys.detail(initialListing.id),
      })
      await queryClient.invalidateQueries({
        queryKey: sellerDashboardKeys.listings({ take: 100 }),
      })
      toast.success("Elan yenidən admin yoxlamasına göndərildi.")
    } catch (error) {
      const message = getApiErrorMessage(error) || "Elan yenidən göndərilmədi."
      setErrorMessage(message)
      toast.error(message)
    }
  }

  if ((mode === "seller" && profileQuery.isLoading) || isCatalogLoading) {
    return <CreateListingSkeleton />
  }

  return (
    <div className="mx-auto max-w-5xl space-y-5">
      <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <p className="text-xs font-bold uppercase text-blue-700">
              {config.eyebrow}
            </p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950 sm:text-3xl">
              {isEditMode ? config.editTitle : config.createTitle}
            </h1>
            <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-600">
              {isEditMode ? config.editSubtitle : config.subtitle}
            </p>
          </div>
          <Button asChild variant="outline" className="h-10">
            <Link href={config.backHref}>
              <ArrowLeft className="size-4" />
              {config.backLabel}
            </Link>
          </Button>
        </div>
      </section>

      {errorMessage ? (
        <Alert variant="destructive">
          <AlertTitle>
            {isEditMode ? "Elan yenilənmədi" : "Elan yaradılmadı"}
          </AlertTitle>
          <AlertDescription>{errorMessage}</AlertDescription>
        </Alert>
      ) : null}

      {isEditMode && initialListing ? (
        <ListingModerationBanner
          listing={initialListing}
          isPending={resubmitListing.isPending}
          onResubmit={handleResubmit}
        />
      ) : null}

      <Alert className="border-blue-200 bg-blue-50 text-blue-950">
        <ImageIcon className="size-4" />
        <AlertTitle>Şəkil tövsiyəsi</AlertTitle>
        <AlertDescription>
          Ən azı 1 şəkil əlavə etmək tövsiyə olunur. Şəkilsiz elan da göndərilə bilər.
        </AlertDescription>
      </Alert>

      <Form {...form}>
        <form className="space-y-5" onSubmit={form.handleSubmit(onSubmit)}>
          <FormSection
            icon={PackageCheck}
            title="Əsas məlumatlar"
            description="Elanın axtarışda düzgün görünməsi üçün hissənin adını və kateqoriyasını dəqiq seçin."
          >
            <div className="grid gap-4 md:grid-cols-2">
              <TextField
                control={form.control}
                name="title"
                label="Elan başlığı"
                placeholder="Məsələn: Toyota Camry üçün ön fara"
              />
              <TextField
                control={form.control}
                name="partName"
                label="Hissə adı"
                placeholder="Ön fara"
              />
              <SelectField
                control={form.control}
                name="partCategoryId"
                label="Kateqoriya"
                placeholder="Kateqoriya seçin"
                options={(categoriesQuery.data ?? []).map((item) => ({
                  value: String(item.id),
                  label: getLocalizedName(item, language),
                }))}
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
                      placeholder="Hissənin vəziyyəti, uyğunluğu və çatdırılma barədə məlumat yazın."
                      {...field}
                    />
                  </FormControl>
                  <FormMessage />
                </FormItem>
              )}
            />
          </FormSection>

          <FormSection
            icon={MapPin}
            title="Qiymət və yerləşmə"
            description="Qiymət və şəhər məlumatları alıcının qərar verməsini sürətləndirir."
          >
            <div className="grid gap-4 md:grid-cols-3">
              <TextField
                control={form.control}
                name="price"
                label="Qiymət"
                placeholder="120"
                type="number"
                inputMode="decimal"
              />
              <SelectField
                control={form.control}
                name="currencyId"
                label="Valyuta"
                placeholder="Valyuta seçin"
                options={(currenciesQuery.data ?? []).map((item) => ({
                  value: String(item.id),
                  label: `${item.code}${item.symbol ? ` (${item.symbol})` : ""}`,
                }))}
              />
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
            </div>
          </FormSection>

          <FormSection
            icon={CarFront}
            title="Uyğun avtomobil"
            description="Bu məlumat alıcıya hissənin hansı avtomobilə uyğun olduğunu göstərir."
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
                label="Kuzov"
                placeholder="Kuzov kodu seçin"
                options={[
                  { value: noneValue, label: "Seçilməyib" },
                  ...(bodyCodesQuery.data ?? []).map((item) => ({
                    value: String(item.id),
                    label: item.bodyTypeName ? `${item.code} - ${item.bodyTypeName}` : item.code,
                  })),
                ]}
                disabled={!modelId || bodyCodesQuery.isLoading}
              />
              <SelectField
                control={form.control}
                name="engineCodeId"
                label="Motor"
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
                name="yearFrom"
                label="İldən"
                placeholder="2012"
                inputMode="numeric"
                type="number"
              />
              <TextField
                control={form.control}
                name="yearTo"
                label="İlə qədər"
                placeholder="2018"
                inputMode="numeric"
                type="number"
              />
            </div>

            <div className="border-t border-slate-200 pt-5">
              <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                <div>
                  <h3 className="font-semibold text-slate-900">Əlavə uyğun avtomobillər</h3>
                  <p className="mt-1 text-sm text-slate-500">
                    Hissə başqa avtomobillərə də uyğundursa, onları ayrıca əlavə edin.
                  </p>
                </div>
                <Button
                  type="button"
                  variant="outline"
                  className="w-full sm:w-auto"
                  onClick={() => fitmentFields.append(createEmptyFitment())}
                >
                  <PlusCircle className="size-4" />
                  Uyğun avtomobil əlavə et
                </Button>
              </div>

              {fitmentFields.fields.length > 0 ? (
                <div className="mt-4 space-y-4">
                  {fitmentFields.fields.map((field, index) => (
                    <AdditionalFitmentRow
                      key={field.id}
                      index={index}
                      form={form}
                      brands={brandsQuery.data ?? []}
                      onRemove={() => fitmentFields.remove(index)}
                    />
                  ))}
                </div>
              ) : (
                <p className="mt-4 rounded-lg border border-dashed border-slate-200 bg-slate-50 px-4 py-3 text-sm text-slate-500">
                  Əlavə uyğun avtomobil qeyd olunmayıb.
                </p>
              )}
            </div>
          </FormSection>

          <FormSection
            icon={Hash}
            title="Hissə kodları"
            description="Kodlar alıcının düzgün ehtiyat hissəsini dəqiq tapmasına kömək edir."
          >
            <div className="grid gap-4 md:grid-cols-2">
              <TextField
                control={form.control}
                name="oemCode"
                label="OEM nömrəsi"
                placeholder="8K0941003, 8K0941004"
                description="OEM nömrəsi orijinal ehtiyat hissə kodudur. Bir neçə kod varsa vergüllə ayıra bilərsiniz."
              />
              <TextField
                control={form.control}
                name="alternativeCode"
                label="Alternativ / istehsalçı kodları"
                placeholder="1K0..., 5Q0..."
                description="Alternativ, istehsalçı və ya əvəzləyici kodları burada qeyd edin."
              />
            </div>
          </FormSection>

          <FormSection
            icon={Phone}
            title="Əlaqə"
            description={config.contactDescription}
          >
            <div className="grid gap-4 md:grid-cols-2">
              <TextField
                control={form.control}
                name="contactName"
                label="Əlaqə adı"
                placeholder={mode === "seller" ? sellerName : "Ad Soyad"}
              />
              <TextField
                control={form.control}
                name="contactPhone"
                label="Telefon"
                placeholder="+994..."
                inputMode="tel"
              />
              <TextField
                control={form.control}
                name="contactWhatsApp"
                label="WhatsApp"
                placeholder="+994..."
                inputMode="tel"
              />
              <TextField
                control={form.control}
                name="contactEmail"
                label="Email"
                placeholder="seller@example.com"
                type="email"
              />
            </div>
          </FormSection>

          <FormSection
            icon={ImageIcon}
            title="Şəkillər"
            description="Əsas şəkil siyahıdakı ilk şəkildir. Mövcud şəkilləri silə, sıralaya və yeni şəkillər əlavə edə bilərsiniz."
          >
            <div className="rounded-lg border border-dashed border-slate-300 bg-slate-50 p-4">
              <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                <div>
                  <p className="font-semibold text-slate-900">Əsas şəkil və əlavə şəkillər</p>
                  <p className="mt-1 text-sm text-slate-500">
                  PNG, JPG, WEBP və GIF formatları. Maksimum 10 şəkil.
                  </p>
                </div>
                <Button
                  type="button"
                  variant="outline"
                  disabled={totalImageCount >= 10 || submitting}
                  onClick={() => document.getElementById("listing-images")?.click()}
                >
                  <UploadCloud className="size-4" />
                  Şəkil seç
                </Button>
                <input
                  id="listing-images"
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

              {existingImages.length > 0 ? (
                <div className="mt-4 grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
                  {existingImages.map((image, index) => (
                    <div
                      key={image.id}
                      className="overflow-hidden rounded-lg border border-slate-200 bg-white"
                    >
                      <div className="relative aspect-[4/3] bg-slate-100">
                        <Image
                          src={image.imageUrl}
                          alt={image.altText || `Elan şəkli ${index + 1}`}
                          fill
                          sizes="(max-width: 640px) 50vw, 220px"
                          className="object-cover"
                        />
                      </div>
                      <div className="space-y-2 p-2">
                        <span className="block min-w-0 truncate text-xs font-medium text-slate-600">
                          {index === 0 ? "Əsas şəkil" : `Şəkil ${index + 1}`}
                        </span>
                        <div className="flex items-center justify-between gap-1">
                          <Button
                            type="button"
                            size="icon"
                            variant="ghost"
                            className="size-8 shrink-0 text-slate-500"
                            disabled={index === 0 || submitting}
                            onClick={() => moveExistingImage(image.id, -1)}
                            title="Yuxarı daşı"
                          >
                            <ArrowUp className="size-4" />
                          </Button>
                          <Button
                            type="button"
                            size="icon"
                            variant="ghost"
                            className="size-8 shrink-0 text-slate-500"
                            disabled={index === existingImages.length - 1 || submitting}
                            onClick={() => moveExistingImage(image.id, 1)}
                            title="Aşağı daşı"
                          >
                            <ArrowDown className="size-4" />
                          </Button>
                          <Button
                            type="button"
                            size="icon"
                            variant="ghost"
                            className="size-8 shrink-0 text-slate-500 hover:text-red-600"
                            disabled={submitting}
                            onClick={() => removeExistingImage(image.id)}
                            title="Şəkli sil"
                          >
                            <Trash2 className="size-4" />
                          </Button>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              ) : null}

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
                      <div className="space-y-2 p-2">
                        <span className="block min-w-0 truncate text-xs font-medium text-slate-600">
                          {existingImages.length === 0 && index === 0
                            ? "Əsas şəkil"
                            : image.file.name}
                        </span>
                        <div className="flex items-center justify-between gap-1">
                          <Button
                            type="button"
                            size="icon"
                            variant="ghost"
                            className="size-8 shrink-0 text-slate-500"
                            disabled={index === 0 || submitting}
                            onClick={() => moveSelectedImage(image.id, -1)}
                            title="Yuxarı daşı"
                          >
                            <ArrowUp className="size-4" />
                          </Button>
                          <Button
                            type="button"
                            size="icon"
                            variant="ghost"
                            className="size-8 shrink-0 text-slate-500"
                            disabled={index === images.length - 1 || submitting}
                            onClick={() => moveSelectedImage(image.id, 1)}
                            title="Aşağı daşı"
                          >
                            <ArrowDown className="size-4" />
                          </Button>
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
                    </div>
                  ))}
                </div>
              ) : null}
            </div>
          </FormSection>

          <div className="flex flex-col gap-3 rounded-lg border border-slate-200 bg-white p-4 shadow-sm sm:flex-row sm:items-center sm:justify-between">
            <Button asChild variant="outline" className="h-11">
              <Link href={config.backHref}>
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
                <PlusCircle className="size-4" />
              )}
              {submitting
                ? isEditMode
                  ? "Yadda saxlanılır"
                  : "Elan göndərilir"
                : isEditMode
                  ? "Dəyişiklikləri saxla"
                  : "Elanı göndər"}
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
  icon: typeof PackageCheck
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

function ListingModerationBanner({
  listing,
  isPending,
  onResubmit,
}: {
  listing: MyListingDetail
  isPending: boolean
  onResubmit: () => void
}) {
  const status = listing.status
  const canResubmit = listing.canResubmit ?? canResubmitListing(status)

  return (
    <Alert className={getListingStatusBannerClass(status)}>
      <PackageCheck className="size-4" />
      <AlertTitle>{getListingStatusLabel(status)}</AlertTitle>
      <AlertDescription className="space-y-3">
        <p>{getListingStatusDescription(status)}</p>
        {listing.rejectionReason ? (
          <p className="rounded-md border border-current/10 bg-white/60 px-3 py-2">
            Səbəb: {listing.rejectionReason}
          </p>
        ) : null}
        {canResubmit ? (
          <Button
            type="button"
            variant="outline"
            className="h-9 border-current/20 bg-white/70"
            disabled={isPending}
            onClick={onResubmit}
          >
            {isPending ? <Loader2 className="size-4 animate-spin" /> : null}
            Yenidən yoxlamaya göndər
          </Button>
        ) : null}
      </AlertDescription>
    </Alert>
  )
}

function AdditionalFitmentRow({
  index,
  form,
  brands,
  onRemove,
}: {
  index: number
  form: ReturnType<typeof useForm<CreateListingFormValues>>
  brands: Array<{ id: number; name: string }>
  onRemove: () => void
}) {
  const brandPath = `fitments.${index}.brandId` as Path<CreateListingFormValues>
  const modelPath = `fitments.${index}.carModelId` as Path<CreateListingFormValues>
  const brandValue = useWatch({ control: form.control, name: brandPath }) as string
  const modelValue = useWatch({ control: form.control, name: modelPath }) as string
  const brandId = toOptionalNumber(brandValue)
  const modelId = toOptionalNumber(modelValue)
  const modelsQuery = useModelsByBrand(brandId)
  const generationsQuery = useGenerationsByModel(modelId)
  const bodyCodesQuery = useBodyCodesByModel(modelId)
  const engineCodesQuery = useEngineCodesByModel(modelId)

  const path = (field: keyof z.infer<typeof fitmentSchema>) =>
    `fitments.${index}.${field}` as Path<CreateListingFormValues>

  return (
    <div className="rounded-lg border border-slate-200 bg-slate-50/70 p-4">
      <div className="mb-4 flex items-center justify-between gap-3">
        <p className="font-medium text-slate-900">Uyğun avtomobil {index + 2}</p>
        <Button
          type="button"
          variant="ghost"
          size="sm"
          className="shrink-0 text-red-600 hover:bg-red-50 hover:text-red-700"
          onClick={onRemove}
        >
          <Trash2 className="size-4" />
          Sil
        </Button>
      </div>
      <div className="grid gap-3 md:grid-cols-2 xl:grid-cols-3">
        <SelectField
          control={form.control}
          name={brandPath}
          label="Marka"
          placeholder="Marka seçin"
          options={[{ value: noneValue, label: "Seçilməyib" }, ...brands.map((item) => ({ value: String(item.id), label: item.name }))]}
          onChangeExtra={() => {
            form.setValue(modelPath, noneValue)
            form.setValue(path("carGenerationId"), noneValue)
            form.setValue(path("bodyCodeId"), noneValue)
            form.setValue(path("engineCodeId"), noneValue)
          }}
        />
        <SelectField
          control={form.control}
          name={modelPath}
          label="Model"
          placeholder="Model seçin"
          options={[{ value: noneValue, label: "Seçilməyib" }, ...(modelsQuery.data ?? []).map((item) => ({ value: String(item.id), label: item.displayName || item.name }))]}
          disabled={!brandId || modelsQuery.isLoading}
          onChangeExtra={() => {
            form.setValue(path("carGenerationId"), noneValue)
            form.setValue(path("bodyCodeId"), noneValue)
            form.setValue(path("engineCodeId"), noneValue)
          }}
        />
        <SelectField
          control={form.control}
          name={path("carGenerationId")}
          label="Nəsil"
          placeholder="Nəsil seçin"
          options={[{ value: noneValue, label: "Seçilməyib" }, ...(generationsQuery.data ?? []).map((item) => ({ value: String(item.id), label: formatGenerationLabel(item) }))]}
          disabled={!modelId || generationsQuery.isLoading}
        />
        <SelectField
          control={form.control}
          name={path("bodyCodeId")}
          label="Kuzov"
          placeholder="Kuzov seçin"
          options={[{ value: noneValue, label: "Seçilməyib" }, ...(bodyCodesQuery.data ?? []).map((item) => ({ value: String(item.id), label: item.bodyTypeName ? `${item.code} - ${item.bodyTypeName}` : item.code }))]}
          disabled={!modelId || bodyCodesQuery.isLoading}
        />
        <SelectField
          control={form.control}
          name={path("engineCodeId")}
          label="Motor"
          placeholder="Motor seçin"
          options={[{ value: noneValue, label: "Seçilməyib" }, ...(engineCodesQuery.data ?? []).map((item) => ({ value: String(item.id), label: item.name ? `${item.code} - ${item.name}` : item.code }))]}
          disabled={!modelId || engineCodesQuery.isLoading}
        />
        <TextField control={form.control} name={path("yearFrom")} label="İldən" placeholder="2012" type="number" inputMode="numeric" />
        <TextField control={form.control} name={path("yearTo")} label="İlə qədər" placeholder="2018" type="number" inputMode="numeric" />
      </div>
    </div>
  )
}

function TextField({
  control,
  name,
  label,
  placeholder,
  type = "text",
  inputMode,
  description,
}: {
  control: ReturnType<typeof useForm<CreateListingFormValues>>["control"]
  name: Path<CreateListingFormValues>
  label: string
  placeholder?: string
  type?: string
  inputMode?: React.HTMLAttributes<HTMLInputElement>["inputMode"]
  description?: string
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
              name={field.name}
              ref={field.ref}
              onBlur={field.onBlur}
              onChange={field.onChange}
              value={typeof field.value === "string" ? field.value : ""}
            />
          </FormControl>
          {description ? <FormDescription>{description}</FormDescription> : null}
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
  control: ReturnType<typeof useForm<CreateListingFormValues>>["control"]
  name: Path<CreateListingFormValues>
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
            value={typeof field.value === "string" ? field.value : noneValue}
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

function toCreatePayload(
  values: CreateListingFormValues,
  sellerProfileId: number | undefined,
  imageUrls: string[]
): ListingMutationPayload {
  return {
    sellerProfileId,
    title: values.title,
    partName: values.partName,
    description: values.description,
    price: Number(values.price),
    currencyId: Number(values.currencyId),
    cityId: Number(values.cityId),
    partCategoryId: Number(values.partCategoryId),
    partSubCategoryId: toOptionalNumber(values.partSubCategoryId),
    brandId: toOptionalNumber(values.brandId),
    carModelId: toOptionalNumber(values.carModelId),
    carGenerationId: toOptionalNumber(values.carGenerationId),
    bodyCodeId: toOptionalNumber(values.bodyCodeId),
    engineCodeId: toOptionalNumber(values.engineCodeId),
    yearFrom: toOptionalNumber(values.yearFrom),
    yearTo: toOptionalNumber(values.yearTo),
    fitments: values.fitments.map((fitment) => ({
      brandId: toOptionalNumber(fitment.brandId),
      carModelId: toOptionalNumber(fitment.carModelId),
      carGenerationId: toOptionalNumber(fitment.carGenerationId),
      bodyCodeId: toOptionalNumber(fitment.bodyCodeId),
      engineCodeId: toOptionalNumber(fitment.engineCodeId),
      yearFrom: toOptionalNumber(fitment.yearFrom),
      yearTo: toOptionalNumber(fitment.yearTo),
    })),
    oemCode: values.oemCode,
    alternativeCode: values.alternativeCode,
    contactName: values.contactName,
    contactPhone: values.contactPhone,
    contactWhatsApp: values.contactWhatsApp,
    contactEmail: values.contactEmail,
    imageUrls,
    mainImageUrl: imageUrls[0],
  }
}

function createEmptyFitment(): z.infer<typeof fitmentSchema> {
  return {
    brandId: noneValue,
    carModelId: noneValue,
    carGenerationId: noneValue,
    bodyCodeId: noneValue,
    engineCodeId: noneValue,
    yearFrom: "",
    yearTo: "",
  }
}

function toRequiredString(value?: number | null) {
  return value ? String(value) : ""
}

function toOptionalString(value?: number | null) {
  return value ? String(value) : noneValue
}

function toExistingImages(listing?: MyListingDetail | null): ExistingImage[] {
  return (listing?.images ?? [])
    .slice()
    .sort((first, second) => {
      if (first.isMain && !second.isMain) return -1
      if (!first.isMain && second.isMain) return 1
      return (first.displayOrder ?? 0) - (second.displayOrder ?? 0)
    })
    .filter((image) => image.imageUrl)
    .map((image, index) => ({
      id: String(image.id ?? `${image.imageUrl}-${index}`),
      imageUrl: image.imageUrl,
      altText: image.altText,
    }))
}

function toOptionalNumber(value?: string | null) {
  if (!value || value === noneValue) {
    return undefined
  }

  const numeric = Number(value)
  return Number.isFinite(numeric) && numeric > 0 ? numeric : undefined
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

  if (/blocked keyword|qadağan|запрещ/i.test(message)) {
    return message
  }

  if (/network|server|əlaq/i.test(message)) {
    return "Serverlə əlaqə alınmadı."
  }

  if (/upload|şəkil|image/i.test(message)) {
    return "Şəkil yüklənmədi. Yenidən cəhd edin."
  }

  return "Elan yaradılmadı. Məlumatları yoxlayın."
}

function getFriendlyUpdateError(error: unknown) {
  const message = getApiErrorMessage(error)

  if (/blocked keyword|qadağan|запрещ/i.test(message)) {
    return message
  }

  if (/network|server|əlaq/i.test(message)) {
    return "Serverlə əlaqə alınmadı."
  }

  if (/owner|permission|icaz|not found|tap/i.test(message)) {
    return "Bu elanı redaktə etmək icazəniz yoxdur."
  }

  if (/upload|şəkil|image/i.test(message)) {
    return "Şəkil yüklənmədi."
  }

  return "Dəyişikliklər yadda saxlanılmadı."
}

function CreateListingSkeleton() {
  return (
    <div className="mx-auto max-w-5xl space-y-5">
      <Skeleton className="h-32 rounded-lg" />
      <Skeleton className="h-72 rounded-lg" />
      <Skeleton className="h-48 rounded-lg" />
      <Skeleton className="h-64 rounded-lg" />
    </div>
  )
}
