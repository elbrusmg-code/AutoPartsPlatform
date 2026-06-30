"use client"

import { useEffect, useMemo, useRef, useState } from "react"
import Link from "next/link"
import { zodResolver } from "@hookform/resolvers/zod"
import { useQueryClient } from "@tanstack/react-query"
import axios from "axios"
import {
  ArrowLeft,
  ImageIcon,
  Store,
  UploadCloud,
  UserRound,
  X,
} from "lucide-react"
import { useRouter } from "next/navigation"
import { useForm } from "react-hook-form"
import { z } from "zod"

import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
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
import { useCities } from "@/features/public-catalog/hooks"
import {
  getProfileDisplayName,
  resolveApplicationStatus,
} from "@/features/customer-seller-application/api"
import {
  sellerApplicationKeys,
  useCreateSellerApplication,
  useMySellerProfile,
  useSellerProfileTypes,
  useUpdateSellerApplication,
  useUploadSellerImage,
} from "@/features/customer-seller-application/hooks"
import type { SellerProfileTypeOption } from "@/features/customer-seller-application/types"
import { cn } from "@/lib/utils"
import { publicText } from "@/lib/public-texts"

const text = publicText.sellerApplication

const applySchema = z.object({
  accountType: z.enum(["individual", "store"]),
  storeName: z.string().trim().min(1, text.nameRequired),
  cityId: z
    .string()
    .min(1, text.cityRequired)
    .refine((value) => Number(value) > 0, text.cityRequired),
  phoneNumber: z.string().trim().min(1, text.phoneRequired),
  whatsappNumber: z.string().trim().optional(),
  email: z
    .string()
    .trim()
    .optional()
    .refine(
      (value) => !value || /.+@.+\..+/.test(value),
      publicText.auth.invalidEmail
    ),
  address: z.string().trim().optional(),
  description: z.string().trim().min(20, text.descriptionMin),
})

type ApplyFormValues = z.infer<typeof applySchema>

export default function SellerApplyPage() {
  const router = useRouter()
  const queryClient = useQueryClient()

  const profileQuery = useMySellerProfile(true)
  const citiesQuery = useCities()
  const typesQuery = useSellerProfileTypes(true)

  const createMutation = useCreateSellerApplication()
  const updateMutation = useUpdateSellerApplication()
  const logoUpload = useUploadSellerImage()
  const coverUpload = useUploadSellerImage()

  const [logoUrl, setLogoUrl] = useState<string | null>(null)
  const [coverUrl, setCoverUrl] = useState<string | null>(null)
  const [errorMessage, setErrorMessage] = useState<string | null>(null)

  const profile = profileQuery.data
  const status = resolveApplicationStatus(profile)
  // Only `none` and `rejected` profiles may use the form. Other states are
  // routed to the status page so we never overwrite a profile under review.
  const isResubmission = status === "rejected"
  const formEnabled = status === "none" || status === "rejected"

  const form = useForm<ApplyFormValues>({
    resolver: zodResolver(applySchema),
    defaultValues: {
      accountType: "store",
      storeName: "",
      cityId: "",
      phoneNumber: "",
      whatsappNumber: "",
      email: "",
      address: "",
      description: "",
    },
  })

  const prefilledRef = useRef(false)
  useEffect(() => {
    if (!profile || !isResubmission || prefilledRef.current) {
      return
    }

    prefilledRef.current = true
    form.reset({
      accountType: profile.sellerTypeName?.toLowerCase().includes("individual")
        ? "individual"
        : "store",
      storeName: getProfileDisplayName(profile) ?? "",
      cityId: profile.cityId ? String(profile.cityId) : "",
      phoneNumber: profile.phoneNumber ?? "",
      whatsappNumber: profile.whatsappNumber ?? profile.whatsAppNumber ?? "",
      email: profile.email ?? "",
      address: profile.address ?? "",
      description: profile.description ?? "",
    })
    setLogoUrl(profile.logoUrl ?? null)
    setCoverUrl(profile.coverUrl ?? profile.bannerUrl ?? null)
  }, [profile, isResubmission, form])

  // Redirect pending/approved/blocked profiles to the status page.
  useEffect(() => {
    if (profileQuery.isLoading) {
      return
    }

    if (
      status === "pending" ||
      status === "approved" ||
      status === "blocked"
    ) {
      router.replace("/account/seller/status")
    }
  }, [profileQuery.isLoading, status, router])

  const typeOptions = useMemo(
    () => buildTypeOptions(typesQuery.data),
    [typesQuery.data]
  )

  async function handleUpload(
    kind: "logo" | "cover",
    file: File | undefined
  ) {
    if (!file) {
      return
    }

    setErrorMessage(null)
    const scope = kind === "logo" ? "seller-logos" : "seller-covers"
    const mutation = kind === "logo" ? logoUpload : coverUpload

    try {
      const result = await mutation.mutateAsync({ scope, file })
      const url = result?.url ?? null
      if (kind === "logo") {
        setLogoUrl(url)
      } else {
        setCoverUrl(url)
      }
    } catch {
      setErrorMessage(text.uploadError)
    }
  }

  async function onSubmit(values: ApplyFormValues) {
    setErrorMessage(null)

    const typeId = resolveTypeId(typeOptions, values.accountType)
    const payload = {
      storeName: values.storeName,
      profileType: values.accountType,
      sellerProfileTypeId: typeId,
      cityId: Number(values.cityId),
      phoneNumber: values.phoneNumber,
      whatsappNumber: values.whatsappNumber,
      email: values.email,
      address: values.address,
      description: values.description,
      logoUrl: logoUrl ?? undefined,
      coverUrl: coverUrl ?? undefined,
    }

    try {
      if (isResubmission && profile?.id) {
        await updateMutation.mutateAsync({ id: profile.id, payload })
      } else {
        await createMutation.mutateAsync(payload)
      }

      await queryClient.invalidateQueries({
        queryKey: sellerApplicationKeys.myProfile,
      })
      router.replace("/account/seller/status")
    } catch (error) {
      if (axios.isAxiosError(error) && error.response?.status === 403) {
        setErrorMessage(text.forbidden)
        return
      }
      setErrorMessage(text.submitFailed)
    }
  }

  if (profileQuery.isLoading) {
    return <ApplySkeleton />
  }

  if (profileQuery.isError) {
    return (
      <StateCard
        title={text.loadError}
        description={text.retryLater}
        action={
          <Button variant="outline" onClick={() => profileQuery.refetch()}>
            {text.retry}
          </Button>
        }
      />
    )
  }

  if (!formEnabled) {
    // While the redirect effect runs, render a lightweight placeholder.
    return <ApplySkeleton />
  }

  const submitting =
    createMutation.isPending || updateMutation.isPending
  const uploading = logoUpload.isPending || coverUpload.isPending

  return (
    <div className="mx-auto max-w-3xl space-y-5">
      <div className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <p className="text-xs font-bold uppercase text-blue-700">
          {text.sectionEyebrow}
        </p>
        <h1 className="mt-1 text-2xl font-bold text-slate-950 sm:text-3xl">
          {text.applyTitle}
        </h1>
        <p className="mt-2 text-sm leading-6 text-slate-600">
          {text.applySubtitle}
        </p>
      </div>

      {isResubmission ? (
        <Alert className="border-amber-200 bg-amber-50 text-amber-900">
          <AlertTitle>{text.rejectedTitle}</AlertTitle>
          <AlertDescription>
            {profile?.rejectionReason
              ? `${text.rejectionReasonLabel}: ${profile.rejectionReason}`
              : text.rejectedDescription}
          </AlertDescription>
        </Alert>
      ) : null}

      {errorMessage ? (
        <Alert variant="destructive">
          <AlertTitle>{text.submitFailed}</AlertTitle>
          <AlertDescription>{errorMessage}</AlertDescription>
        </Alert>
      ) : null}

      <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
        <CardHeader className="border-b border-slate-100 pb-4">
          <CardTitle className="flex items-center gap-2 text-lg font-bold">
            <Store className="size-5 text-blue-700" />
            {text.cardTitle}
          </CardTitle>
        </CardHeader>
        <CardContent className="p-5">
          <Form {...form}>
            <form className="space-y-5" onSubmit={form.handleSubmit(onSubmit)}>
              <FormField
                control={form.control}
                name="accountType"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>{text.accountType}</FormLabel>
                    <FormControl>
                      <div className="grid grid-cols-2 gap-2">
                        <AccountTypeOption
                          active={field.value === "individual"}
                          icon={UserRound}
                          label={text.accountTypeIndividual}
                          onClick={() => field.onChange("individual")}
                        />
                        <AccountTypeOption
                          active={field.value === "store"}
                          icon={Store}
                          label={text.accountTypeStore}
                          onClick={() => field.onChange("store")}
                        />
                      </div>
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="storeName"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>{text.storeName}</FormLabel>
                    <FormControl>
                      <Input
                        className="h-11 border-slate-200 bg-slate-50 focus-visible:ring-blue-200"
                        placeholder={text.storeNamePlaceholder}
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="cityId"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>{text.city}</FormLabel>
                    <Select
                      value={field.value}
                      onValueChange={field.onChange}
                    >
                      <FormControl>
                        <SelectTrigger className="h-11 w-full border-slate-200 bg-slate-50">
                          <SelectValue placeholder={text.cityPlaceholder} />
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

              <div className="grid gap-5 sm:grid-cols-2">
                <FormField
                  control={form.control}
                  name="phoneNumber"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>{text.phone}</FormLabel>
                      <FormControl>
                        <Input
                          className="h-11 border-slate-200 bg-slate-50 focus-visible:ring-blue-200"
                          placeholder={text.phonePlaceholder}
                          inputMode="tel"
                          {...field}
                        />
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
                      <FormLabel>{text.whatsapp}</FormLabel>
                      <FormControl>
                        <Input
                          className="h-11 border-slate-200 bg-slate-50 focus-visible:ring-blue-200"
                          placeholder={text.whatsappPlaceholder}
                          inputMode="tel"
                          {...field}
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
              </div>

              <FormField
                control={form.control}
                name="email"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>{text.email}</FormLabel>
                    <FormControl>
                      <Input
                        className="h-11 border-slate-200 bg-slate-50 focus-visible:ring-blue-200"
                        placeholder={text.emailPlaceholder}
                        type="email"
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="address"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>{text.address}</FormLabel>
                    <FormControl>
                      <Input
                        className="h-11 border-slate-200 bg-slate-50 focus-visible:ring-blue-200"
                        placeholder={text.addressPlaceholder}
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="description"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>{text.description}</FormLabel>
                    <FormControl>
                      <Textarea
                        className="min-h-28 border-slate-200 bg-slate-50 focus-visible:ring-blue-200"
                        placeholder={text.descriptionPlaceholder}
                        {...field}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <div className="grid gap-5 sm:grid-cols-2">
                <ImageUploadField
                  label={text.logo}
                  icon={ImageIcon}
                  url={logoUrl}
                  uploading={logoUpload.isPending}
                  onSelect={(file) => handleUpload("logo", file)}
                  onClear={() => setLogoUrl(null)}
                />
                <ImageUploadField
                  label={text.cover}
                  icon={ImageIcon}
                  url={coverUrl}
                  uploading={coverUpload.isPending}
                  onSelect={(file) => handleUpload("cover", file)}
                  onClear={() => setCoverUrl(null)}
                />
              </div>

              <div className="flex flex-col gap-3 border-t border-slate-100 pt-5 sm:flex-row sm:items-center sm:justify-between">
                <Button asChild variant="outline" className="h-11 sm:w-auto">
                  <Link href="/account">
                    <ArrowLeft className="size-4" />
                    {text.backToAccount}
                  </Link>
                </Button>
                <Button
                  className="h-11 bg-blue-700 text-white hover:bg-blue-800 sm:w-auto"
                  type="submit"
                  disabled={submitting || uploading}
                >
                  <UploadCloud className="size-4" />
                  {submitting
                    ? text.submitting
                    : isResubmission
                      ? text.resubmit
                      : text.submit}
                </Button>
              </div>
            </form>
          </Form>
        </CardContent>
      </Card>
    </div>
  )
}

function AccountTypeOption({
  active,
  icon: Icon,
  label,
  onClick,
}: {
  active: boolean
  icon: typeof Store
  label: string
  onClick: () => void
}) {
  return (
    <button
      type="button"
      onClick={onClick}
      className={cn(
        "flex h-11 items-center justify-center gap-2 rounded-lg border text-sm font-semibold transition",
        active
          ? "border-blue-300 bg-blue-50 text-blue-700 ring-1 ring-blue-100"
          : "border-slate-200 bg-white text-slate-600 hover:border-slate-300"
      )}
    >
      <Icon className="size-4" />
      {label}
    </button>
  )
}

function ImageUploadField({
  label,
  icon: Icon,
  url,
  uploading,
  onSelect,
  onClear,
}: {
  label: string
  icon: typeof ImageIcon
  url: string | null
  uploading: boolean
  onSelect: (file: File | undefined) => void
  onClear: () => void
}) {
  const inputRef = useRef<HTMLInputElement>(null)

  return (
    <div className="space-y-2">
      <p className="text-sm font-medium text-slate-900">{label}</p>
      <div className="rounded-lg border border-dashed border-slate-300 bg-slate-50 p-3">
        {url ? (
          <div className="flex items-center gap-3">
            {/* eslint-disable-next-line @next/next/no-img-element */}
            <img
              src={url}
              alt={label}
              className="size-14 rounded-md border border-slate-200 object-cover"
            />
            <span className="flex-1 truncate text-xs font-medium text-emerald-700">
              {publicText.sellerApplication.uploaded}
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
              <Icon className="size-5" />
            </span>
            <Button
              type="button"
              variant="outline"
              size="sm"
              disabled={uploading}
              onClick={() => inputRef.current?.click()}
            >
              {uploading
                ? publicText.sellerApplication.uploading
                : publicText.sellerApplication.uploadButton}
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
        {publicText.sellerApplication.uploadHint}
      </p>
    </div>
  )
}

function StateCard({
  title,
  description,
  action,
}: {
  title: string
  description: string
  action?: React.ReactNode
}) {
  return (
    <div className="mx-auto max-w-3xl rounded-lg border border-dashed border-slate-300 bg-white px-5 py-12 text-center shadow-sm">
      <h2 className="text-lg font-bold text-slate-950">{title}</h2>
      <p className="mx-auto mt-2 max-w-md text-sm leading-6 text-slate-500">
        {description}
      </p>
      {action ? <div className="mt-5">{action}</div> : null}
    </div>
  )
}

function ApplySkeleton() {
  return (
    <div className="mx-auto max-w-3xl space-y-5">
      <Skeleton className="h-28 rounded-lg" />
      <Skeleton className="h-[36rem] rounded-lg" />
    </div>
  )
}

function buildTypeOptions(types?: SellerProfileTypeOption[]) {
  return types ?? []
}

/**
 * Resolves the backend SellerProfileTypeId for the chosen account type.
 * Falls back to the first available type so the form never blocks submission
 * if seeding used different ids.
 */
function resolveTypeId(
  types: SellerProfileTypeOption[],
  accountType: "individual" | "store"
): number | undefined {
  const byCode = types.find((type) => type.code === accountType)
  if (byCode) {
    return byCode.id
  }

  const fallbackCode = accountType === "individual" ? "store" : "individual"
  const fallback = types.find((type) => type.code === fallbackCode)
  return fallback?.id ?? types[0]?.id
}
