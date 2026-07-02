"use client"

import Link from "next/link"
import { useEffect, useState } from "react"
import { zodResolver } from "@hookform/resolvers/zod"
import {
  ArrowLeft,
  CarFront,
  HandCoins,
  ImageIcon,
  Loader2,
  MapPin,
  PackageSearch,
  RefreshCcw,
  Send,
  Timer,
  Upload,
  X,
} from "lucide-react"
import { useParams } from "next/navigation"
import { useForm } from "react-hook-form"
import { toast } from "sonner"
import { z } from "zod"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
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
import { useCurrencies } from "@/features/public-catalog/hooks"
import {
  useCreateSellerOffer,
  useRequestOffers,
  useSellerPartRequestDetail,
  useUploadSellerOfferImages,
} from "@/features/seller-requests/hooks"
import type {
  SellerOffer,
  SellerOpenPartRequest,
} from "@/features/seller-requests/types"
import {
  getSellerDashboardName,
  resolveSellerDashboardStatus,
} from "@/features/seller-dashboard/api"
import { useSellerDashboardProfile } from "@/features/seller-dashboard/hooks"
import { getApiErrorMessage } from "@/lib/api-client"
import { formatDate, formatMoney, truncateText } from "@/lib/format"

type LocalOfferImage = {
  id: string
  file: File
  previewUrl: string
}

const offerSchema = z.object({
  price: z
    .string()
    .min(1, "Qiymət 0-dan böyük olmalıdır.")
    .refine((value) => Number(value) > 0, "Qiymət 0-dan böyük olmalıdır."),
  currencyId: z.string().min(1, "Valyuta seçilməlidir."),
  message: z.string().trim().min(10, "Qeyd ən azı 10 simvol olmalıdır."),
  deliveryNote: z.string().trim().optional(),
})

type OfferFormValues = z.infer<typeof offerSchema>

export default function SellerRequestDetailPage() {
  const params = useParams<{ id: string }>()
  const requestId = Number(params.id)
  const detailQuery = useSellerPartRequestDetail(requestId)
  const offersQuery = useRequestOffers(requestId, detailQuery.isSuccess)
  const profileQuery = useSellerDashboardProfile(true)
  const currenciesQuery = useCurrencies()
  const createOffer = useCreateSellerOffer(requestId)
  const uploadImages = useUploadSellerOfferImages()
  const [localImages, setLocalImages] = useState<LocalOfferImage[]>([])
  const request = detailQuery.data
  const profile = profileQuery.data
  const sellerProfileId = profile?.sellerProfileId ?? profile?.id
  const sellerStatus = resolveSellerDashboardStatus(profile)
  const offers = offersQuery.data ?? []
  const hasOwnOffer = Boolean(
    sellerProfileId &&
      offers.some((offer) => offer.sellerProfileId === sellerProfileId)
  )
  const canSubmit =
    Boolean(sellerProfileId) &&
    sellerStatus === "approved" &&
    isRequestOfferable(request) &&
    !hasOwnOffer

  const form = useForm<OfferFormValues>({
    resolver: zodResolver(offerSchema),
    defaultValues: {
      price: "",
      currencyId: "",
      message: "",
      deliveryNote: "",
    },
  })

  useEffect(() => {
    const defaultCurrency = currenciesQuery.data?.find((item) => item.isDefault)
    if (defaultCurrency && !form.getValues("currencyId")) {
      form.setValue("currencyId", String(defaultCurrency.id))
    }
  }, [currenciesQuery.data, form])

  useEffect(() => {
    return () => {
      localImages.forEach((image) => URL.revokeObjectURL(image.previewUrl))
    }
  }, [localImages])

  async function onSubmit(values: OfferFormValues) {
    if (!sellerProfileId) {
      toast.error("Satıcı profili tapılmadı.")
      return
    }

    if (!canSubmit) {
      toast.error(
        hasOwnOffer
          ? "Bu sorğuya artıq təklif göndərmisiniz."
          : "Bu sorğuya təklif göndərmək mümkün deyil."
      )
      return
    }

    try {
      const uploadedImages =
        localImages.length > 0
          ? await uploadImages.mutateAsync(localImages.map((image) => image.file))
          : []

      await createOffer.mutateAsync({
        sellerProfileId,
        price: Number(values.price),
        currencyId: Number(values.currencyId),
        message: values.message,
        deliveryNote: values.deliveryNote,
        imageUrls: uploadedImages.map((image) => image.url).filter(Boolean),
      })

      toast.success("Təklifiniz göndərildi.")
      clearImages()
      form.reset({
        price: "",
        currencyId: values.currencyId,
        message: "",
        deliveryNote: "",
      })
    } catch (error) {
      const message = getApiErrorMessage(error)
      toast.error(getFriendlyOfferError(message))
    }
  }

  function handleImageSelect(files: FileList | null) {
    const nextFiles = Array.from(files ?? []).filter((file) =>
      file.type.startsWith("image/")
    )

    if (nextFiles.length === 0) {
      return
    }

    setLocalImages((current) => {
      const next = [
        ...current,
        ...nextFiles.map((file) => ({
          id: `${file.name}-${file.size}-${crypto.randomUUID()}`,
          file,
          previewUrl: URL.createObjectURL(file),
        })),
      ].slice(0, 6)

      current
        .filter((image) => !next.some((item) => item.id === image.id))
        .forEach((image) => URL.revokeObjectURL(image.previewUrl))

      return next
    })
  }

  function removeImage(id: string) {
    setLocalImages((current) => {
      const removed = current.find((image) => image.id === id)
      if (removed) {
        URL.revokeObjectURL(removed.previewUrl)
      }

      return current.filter((image) => image.id !== id)
    })
  }

  function clearImages() {
    setLocalImages((current) => {
      current.forEach((image) => URL.revokeObjectURL(image.previewUrl))
      return []
    })
  }

  if (detailQuery.isLoading || profileQuery.isLoading) {
    return <DetailSkeleton />
  }

  if (detailQuery.isError || !request) {
    return (
      <div className="mx-auto max-w-4xl">
        <Card className="rounded-lg border-rose-200 bg-rose-50 shadow-sm">
          <CardContent className="p-5 text-rose-800">
            <p className="font-semibold">Sorğu yüklənmədi</p>
            <p className="mt-1 text-sm">Bir az sonra yenidən cəhd edin.</p>
            <Button
              variant="outline"
              className="mt-4 bg-white"
              onClick={() => detailQuery.refetch()}
            >
              <RefreshCcw className="size-4" />
              Yenidən yüklə
            </Button>
          </CardContent>
        </Card>
      </div>
    )
  }

  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
          <div className="min-w-0">
            <p className="text-xs font-bold uppercase text-blue-700">
              Hissə sorğusu
            </p>
            <div className="mt-1 flex flex-wrap items-center gap-2">
              <h1 className="min-w-0 text-2xl font-bold text-slate-950 sm:text-3xl">
                {request.title || request.partName || `Sorğu #${request.id}`}
              </h1>
              <StatusBadge value={request.status} />
            </div>
            <p className="mt-2 max-w-3xl text-sm leading-6 text-slate-600">
              Qiymət, hissənin vəziyyəti və çatdırılma məlumatını dəqiq yazın.
            </p>
          </div>
          <Button asChild variant="outline" className="h-11">
            <Link href="/seller/requests">
              <ArrowLeft className="size-4" />
              Sorğulara qayıt
            </Link>
          </Button>
        </div>
      </section>

      <div className="grid gap-5 xl:grid-cols-[minmax(0,1fr)_420px]">
        <div className="space-y-5">
          <RequestSummary request={request} />
          <RequestImages request={request} />
          <OffersPreview offers={offers} isLoading={offersQuery.isLoading} />
        </div>

        <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
          <CardContent className="space-y-5 p-5">
            <div>
              <p className="text-xs font-bold uppercase text-blue-700">
                Təklif göndər
              </p>
              <h2 className="mt-1 text-xl font-bold text-slate-950">
                Təklif göndər
              </h2>
              <p className="mt-2 text-sm leading-6 text-slate-600">
                {getSellerDashboardName(profile)} adından qiymət və çatdırılma
                qeydini müştəri sorğusuna göndərin.
              </p>
            </div>

            {hasOwnOffer ? (
              <div className="rounded-lg border border-blue-200 bg-blue-50 p-4 text-sm text-blue-900">
                Bu sorğuya artıq təklif göndərmisiniz.
              </div>
            ) : null}

            {!isRequestOfferable(request) ? (
              <div className="rounded-lg border border-amber-200 bg-amber-50 p-4 text-sm text-amber-900">
                Bu sorğu artıq təklif qəbul etmir.
              </div>
            ) : null}

            <Form {...form}>
              <form className="space-y-4" onSubmit={form.handleSubmit(onSubmit)}>
                <div className="grid gap-3 sm:grid-cols-[1fr_150px] xl:grid-cols-[1fr_140px]">
                  <FormField
                    control={form.control}
                    name="price"
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>Qiymət</FormLabel>
                        <FormControl>
                          <Input
                            className="h-11 border-slate-200 bg-slate-50"
                            min="0"
                            step="0.01"
                            type="number"
                            {...field}
                          />
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                  <FormField
                    control={form.control}
                    name="currencyId"
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>Valyuta</FormLabel>
                        <Select value={field.value} onValueChange={field.onChange}>
                          <FormControl>
                            <SelectTrigger className="h-11 w-full border-slate-200 bg-slate-50">
                              <SelectValue placeholder="Seçin" />
                            </SelectTrigger>
                          </FormControl>
                          <SelectContent>
                            {(currenciesQuery.data ?? []).map((currency) => (
                              <SelectItem key={currency.id} value={String(currency.id)}>
                                {currency.code}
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
                  name="message"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>Qeyd / mesaj</FormLabel>
                      <FormControl>
                        <Textarea
                          className="min-h-32 border-slate-200 bg-slate-50"
                          placeholder="Hissənin vəziyyəti, original/alternativ olması və zəmanət barədə yazın."
                          {...field}
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />

                <FormField
                  control={form.control}
                  name="deliveryNote"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>Çatdırılma müddəti</FormLabel>
                      <FormControl>
                        <Input
                          className="h-11 border-slate-200 bg-slate-50"
                          placeholder="Məsələn: Bakı üzrə bu gün, rayonlara 2-3 gün"
                          {...field}
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />

                <div className="space-y-3">
                  <div>
                    <p className="text-sm font-semibold text-slate-950">Şəkillər</p>
                    <p className="mt-1 text-xs leading-5 text-slate-500">
                      Hissənin real şəkillərini əlavə edin. Maksimum 6 şəkil.
                    </p>
                  </div>
                  <label className="flex cursor-pointer items-center justify-center gap-2 rounded-lg border border-dashed border-slate-300 bg-slate-50 px-4 py-4 text-sm font-semibold text-slate-700 hover:border-blue-200 hover:bg-blue-50">
                    <Upload className="size-4" />
                    Şəkil seç
                    <input
                      className="sr-only"
                      type="file"
                      accept="image/*"
                      multiple
                      onChange={(event) => {
                        handleImageSelect(event.target.files)
                        event.target.value = ""
                      }}
                    />
                  </label>
                  {localImages.length > 0 ? (
                    <div className="grid grid-cols-2 gap-3 sm:grid-cols-3 xl:grid-cols-2">
                      {localImages.map((image) => (
                        <div
                          key={image.id}
                          className="group relative aspect-square overflow-hidden rounded-lg border border-slate-200 bg-slate-50"
                        >
                          <div
                            className="h-full w-full bg-cover bg-center"
                            style={{ backgroundImage: `url("${image.previewUrl}")` }}
                          />
                          <button
                            type="button"
                            className="absolute top-2 right-2 flex size-8 items-center justify-center rounded-full bg-white/90 text-slate-700 shadow-sm"
                            onClick={() => removeImage(image.id)}
                            aria-label="Şəkli sil"
                          >
                            <X className="size-4" />
                          </button>
                        </div>
                      ))}
                    </div>
                  ) : null}
                </div>

                <Button
                  className="h-11 w-full bg-blue-700 text-white hover:bg-blue-800"
                  disabled={!canSubmit || createOffer.isPending || uploadImages.isPending}
                  type="submit"
                >
                  {createOffer.isPending || uploadImages.isPending ? (
                    <Loader2 className="size-4 animate-spin" />
                  ) : (
                    <Send className="size-4" />
                  )}
                  Təklif göndər
                </Button>
              </form>
            </Form>
          </CardContent>
        </Card>
      </div>
    </div>
  )
}

function RequestSummary({ request }: { request: SellerOpenPartRequest }) {
  const vehicle = [
    request.brandName,
    request.carModelName,
    request.carGenerationName,
    request.bodyCode,
    request.engineCode,
  ]
    .filter(Boolean)
    .join(" · ")
  const category = [
    request.partCategoryName || request.categoryName,
    request.partSubCategoryName,
  ]
    .filter(Boolean)
    .join(" · ")
  const budget = request.budgetMax ?? request.maxBudget

  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardContent className="space-y-5 p-5">
        <div>
          <h2 className="text-xl font-bold text-slate-950">Sorğu məlumatları</h2>
          <p className="mt-2 text-sm leading-6 text-slate-600">
            {request.description || "Müştəri əlavə təsvir yazmayıb."}
          </p>
        </div>
        <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-3">
          <Info icon={CarFront} label="Avtomobil" value={vehicle || "Seçilməyib"} />
          <Info icon={PackageSearch} label="Kateqoriya" value={category || "Seçilməyib"} />
          <Info icon={MapPin} label="Şəhər" value={request.cityName || "Şəhər yoxdur"} />
          <Info icon={HandCoins} label="Büdcə" value={formatMoney(budget, request.currencyCode)} />
          <Info icon={Timer} label="Yaradılma tarixi" value={formatDate(request.createdAt)} />
          <Info
            icon={HandCoins}
            label="Təklif sayı"
            value={String(request.offersCount ?? request.offerCount ?? 0)}
          />
        </div>
        <div className="rounded-lg border border-slate-200 bg-slate-50 p-4 text-sm leading-6 text-slate-600">
          Müştəri əlaqə məlumatları bu mərhələdə satıcı ekranında göstərilmir.
          Təklifinizi qiymət, qeyd və çatdırılma məlumatı ilə göndərin.
        </div>
      </CardContent>
    </Card>
  )
}

function RequestImages({ request }: { request: SellerOpenPartRequest }) {
  const images = (request.images ?? [])
    .map((image) => ({
      ...image,
      resolvedUrl: resolveImageUrl(image.imageUrl || image.url),
    }))
    .filter((image) => image.resolvedUrl)

  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardContent className="space-y-4 p-5">
        <div className="flex items-center gap-2">
          <ImageIcon className="size-5 text-blue-700" />
          <h2 className="text-xl font-bold text-slate-950">Şəkillər</h2>
        </div>
        {images.length === 0 ? (
          <div className="flex min-h-48 items-center justify-center rounded-lg border border-dashed border-slate-300 bg-slate-50 text-center text-sm text-slate-500">
            Sorğu üçün şəkil əlavə edilməyib.
          </div>
        ) : (
          <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
            {images.map((image, index) => (
              <div
                key={image.id ?? `${image.resolvedUrl}-${index}`}
                className="aspect-[4/3] overflow-hidden rounded-lg border border-slate-200 bg-slate-50"
              >
                <div
                  className="h-full w-full bg-cover bg-center"
                  style={{ backgroundImage: `url("${image.resolvedUrl}")` }}
                  aria-label={image.altText || "Sorğu şəkli"}
                />
              </div>
            ))}
          </div>
        )}
      </CardContent>
    </Card>
  )
}

function OffersPreview({
  offers,
  isLoading,
}: {
  offers: SellerOffer[]
  isLoading: boolean
}) {
  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardContent className="space-y-4 p-5">
        <div>
          <h2 className="text-xl font-bold text-slate-950">Göndərilən təkliflər</h2>
          <p className="mt-1 text-sm leading-6 text-slate-600">
            Bu sorğuya göndərilən təkliflərin qısa siyahısı.
          </p>
        </div>
        {isLoading ? (
          <Skeleton className="h-24 rounded-lg" />
        ) : offers.length === 0 ? (
          <div className="rounded-lg border border-dashed border-slate-300 bg-slate-50 p-5 text-center text-sm text-slate-500">
            Hələ təklif yoxdur.
          </div>
        ) : (
          <div className="grid gap-3">
            {offers.slice(0, 5).map((offer) => (
              <div
                key={offer.id}
                className="rounded-lg border border-slate-200 bg-slate-50 p-4"
              >
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <p className="font-semibold text-slate-950">
                    {offer.sellerName || "Satıcı"}
                  </p>
                  <div className="flex flex-wrap items-center gap-2">
                    <OfferStatusBadge value={offer.status} />
                    <Badge className="bg-blue-100 text-blue-800">
                      {formatMoney(offer.price, offer.currencyCode)}
                    </Badge>
                  </div>
                </div>
                <p className="mt-2 text-sm leading-6 text-slate-600">
                  {truncateText(offer.message || offer.note, 120)}
                </p>
                <p className="mt-2 text-xs font-medium text-slate-500">
                  {formatDate(offer.createdAt)}
                </p>
              </div>
            ))}
          </div>
        )}
      </CardContent>
    </Card>
  )
}

function Info({
  icon: Icon,
  label,
  value,
}: {
  icon: typeof CarFront
  label: string
  value: string
}) {
  return (
    <div className="flex min-w-0 items-start gap-2 rounded-md bg-slate-50 px-3 py-2">
      <Icon className="mt-0.5 size-4 shrink-0 text-blue-700" />
      <div className="min-w-0">
        <p className="text-xs text-slate-500">{label}</p>
        <p className="mt-0.5 truncate font-semibold text-slate-900">{value}</p>
      </div>
    </div>
  )
}

function StatusBadge({ value }: { value?: string | null }) {
  const normalized = (value ?? "").trim().toLowerCase()
  const badge =
    normalized === "open"
      ? { label: "Açıq", className: "bg-emerald-100 text-emerald-800" }
      : normalized === "offerreceived"
        ? { label: "Təklif var", className: "bg-blue-100 text-blue-800" }
        : { label: value || "Status yoxdur", className: "bg-amber-100 text-amber-800" }

  return <Badge className={badge.className}>{badge.label}</Badge>
}

function OfferStatusBadge({ value }: { value?: string | null }) {
  const normalized = (value ?? "").trim().toLowerCase()
  const badge =
    normalized === "pending"
      ? { label: "GÃ¶zlÉ™mÉ™dÉ™", className: "bg-amber-100 text-amber-800" }
      : normalized === "accepted"
        ? { label: "QÉ™bul edilib", className: "bg-emerald-100 text-emerald-800" }
        : normalized === "rejected"
          ? { label: "RÉ™dd edilib", className: "bg-rose-100 text-rose-800" }
          : normalized === "withdrawn"
            ? { label: "Geri Ã§É™kilib", className: "bg-slate-100 text-slate-700" }
            : { label: value || "Status yoxdur", className: "bg-slate-100 text-slate-700" }

  return <Badge className={badge.className}>{badge.label}</Badge>
}

function DetailSkeleton() {
  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <Skeleton className="h-32 rounded-lg" />
      <div className="grid gap-5 xl:grid-cols-[minmax(0,1fr)_420px]">
        <div className="space-y-5">
          <Skeleton className="h-64 rounded-lg" />
          <Skeleton className="h-60 rounded-lg" />
        </div>
        <Skeleton className="h-[560px] rounded-lg" />
      </div>
    </div>
  )
}

function isRequestOfferable(request?: SellerOpenPartRequest | null) {
  const status = (request?.status ?? "").trim().toLowerCase()
  return status === "open" || status === "offerreceived"
}

function getFriendlyOfferError(message: string) {
  const normalized = message.toLowerCase()

  if (
    normalized.includes("already") ||
    normalized.includes("artıq") ||
    normalized.includes("exists")
  ) {
    return "Bu sorğuya artıq təklif göndərmisiniz."
  }

  return message
}

function resolveImageUrl(value?: string | null) {
  if (!value) {
    return null
  }

  if (value.startsWith("http://") || value.startsWith("https://")) {
    return value
  }

  const baseUrl = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5000"
  return `${baseUrl.replace(/\/$/, "")}/${value.replace(/^\//, "")}`
}
