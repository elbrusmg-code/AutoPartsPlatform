"use client"

import { useMemo, useState } from "react"
import Link from "next/link"
import {
  ArrowLeft,
  CarFront,
  HandCoins,
  ImageIcon,
  Loader2,
  MapPin,
  MessageSquare,
  PackageSearch,
  Store,
  Timer,
  CheckCircle2,
  XCircle,
} from "lucide-react"
import { useParams } from "next/navigation"
import { toast } from "sonner"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import {
  Dialog,
  DialogClose,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog"
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select"
import { Skeleton } from "@/components/ui/skeleton"
import {
  useAcceptPartRequestOffer,
  useMyPartRequestDetail,
  useRejectPartRequestOffer,
} from "@/features/customer-part-requests/hooks"
import type {
  CustomerPartRequestDetail,
  CustomerPartRequestOffer,
} from "@/features/customer-part-requests/types"
import { formatDate, formatMoney } from "@/lib/format"
import { getApiErrorMessage } from "@/lib/api-client"
import { getApiBaseUrl } from "@/lib/runtime-config"

type OfferSort = "newest" | "price-asc" | "price-desc"

export default function AccountRequestDetailPage() {
  const params = useParams<{ id: string }>()
  const requestId = Number(params?.id)
  const detailQuery = useMyPartRequestDetail(requestId)
  const acceptOffer = useAcceptPartRequestOffer(requestId)
  const rejectOffer = useRejectPartRequestOffer(requestId)
  const [sort, setSort] = useState<OfferSort>("newest")

  const request = detailQuery.data
  const offers = useMemo(
    () => sortOffers(request?.offers ?? [], sort),
    [request?.offers, sort]
  )
  const acceptedOffer = useMemo(
    () => (request?.offers ?? []).find((offer) => isOfferAccepted(offer)),
    [request?.offers]
  )

  if (detailQuery.isLoading) {
    return <DetailSkeleton />
  }

  if (detailQuery.isError || !request) {
    return <NotFoundState />
  }

  const lowestPrice = getLowestPrice(request.offers ?? [])
  const latestOfferDate = getLatestOfferDate(request.offers ?? [])
  const currencyForLowest = (request.offers ?? []).find(
    (offer) => typeof offer.price === "number"
  )?.currencyCode
  const requestClosed = isRequestClosed(request)

  async function handleAcceptOffer(offerId: number) {
    try {
      await acceptOffer.mutateAsync(offerId)
      toast.success("Təklif qəbul edildi.")
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  async function handleRejectOffer(offerId: number) {
    try {
      await rejectOffer.mutateAsync(offerId)
      toast.success("Təklif rədd edildi.")
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <div className="mx-auto max-w-5xl space-y-5">
      <Breadcrumb />

      <RequestSummary request={request} />

      {acceptedOffer ? <AcceptedOfferSummary offer={acceptedOffer} /> : null}

      <section className="space-y-4">
        <div className="flex flex-col gap-3 rounded-lg border border-slate-200 bg-white p-4 shadow-sm sm:flex-row sm:items-center sm:justify-between sm:p-5">
          <div className="min-w-0">
            <h2 className="text-lg font-bold text-slate-950">Təkliflər</h2>
            <div className="mt-1 flex flex-wrap items-center gap-x-4 gap-y-1 text-sm text-slate-600">
              <span>
                Ümumi: <span className="font-semibold text-slate-900">{(request.offers ?? []).length}</span>
              </span>
              {typeof lowestPrice === "number" ? (
                <span>
                  Ən aşağı qiymət:{" "}
                  <span className="font-semibold text-slate-900">
                    {formatMoney(lowestPrice, currencyForLowest)}
                  </span>
                </span>
              ) : null}
              {latestOfferDate ? (
                <span>
                  Son təklif:{" "}
                  <span className="font-semibold text-slate-900">
                    {formatDate(latestOfferDate)}
                  </span>
                </span>
              ) : null}
            </div>
          </div>

          {offers.length > 1 ? (
            <div className="w-full sm:w-56">
              <Select value={sort} onValueChange={(value) => setSort(value as OfferSort)}>
                <SelectTrigger className="h-10 w-full border-slate-200 bg-slate-50">
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="newest">Ən yeni</SelectItem>
                  <SelectItem value="price-asc">Qiymət: ucuzdan bahaya</SelectItem>
                  <SelectItem value="price-desc">Qiymət: bahadan ucuza</SelectItem>
                </SelectContent>
              </Select>
            </div>
          ) : null}
        </div>

        {offers.length === 0 ? (
          <OffersEmptyState />
        ) : (
          <div className="grid gap-4">
            {offers.map((offer) => (
              <DecisionOfferCard
                key={offer.id}
                offer={offer}
                canDecide={!requestClosed && !acceptedOffer}
                isBusy={
                  (acceptOffer.isPending || rejectOffer.isPending) &&
                  (acceptOffer.variables === offer.id || rejectOffer.variables === offer.id)
                }
                onAccept={handleAcceptOffer}
                onReject={handleRejectOffer}
              />
            ))}
          </div>
        )}
      </section>
    </div>
  )
}

function Breadcrumb() {
  return (
    <nav className="flex flex-wrap items-center gap-1 text-sm text-slate-500">
      <Link href="/account" className="hover:text-blue-700">
        Hesabım
      </Link>
      <span>/</span>
      <Link href="/account/requests" className="hover:text-blue-700">
        Sorğularım
      </Link>
      <span>/</span>
      <span className="font-semibold text-slate-900">Sorğu detalları</span>
    </nav>
  )
}

function RequestSummary({ request }: { request: CustomerPartRequestDetail }) {
  const title =
    request.title || request.partName || `Sorğu #${request.id}`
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
  const images = resolveImages(request.images)

  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardContent className="space-y-5 p-5">
        <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
          <div className="min-w-0">
            <p className="text-xs font-bold uppercase text-blue-700">Hissə sorğusu</p>
            <div className="mt-1 flex flex-wrap items-center gap-2">
              <h1 className="min-w-0 text-2xl font-bold text-slate-950 sm:text-3xl">
                {title}
              </h1>
              <RequestStatusBadge value={request.status} />
            </div>
          </div>
          <Button asChild variant="outline" className="h-10 shrink-0">
            <Link href="/account/requests">
              <ArrowLeft className="size-4" />
              Sorğulara qayıt
            </Link>
          </Button>
        </div>

        <p className="text-sm leading-6 text-slate-600">
          {request.description || "Əlavə təsvir yazılmayıb."}
        </p>

        <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
          <Info icon={CarFront} label="Avtomobil" value={vehicle || "Seçilməyib"} />
          <Info icon={PackageSearch} label="Kateqoriya" value={category || "Seçilməyib"} />
          <Info icon={MapPin} label="Şəhər" value={request.cityName || "Şəhər yoxdur"} />
          <Info icon={HandCoins} label="Büdcə" value={formatMoney(budget, request.currencyCode)} />
          <Info icon={Timer} label="Yaradılma tarixi" value={formatDate(request.createdAt)} />
          <Info
            icon={HandCoins}
            label="Təklif sayı"
            value={String((request.offers ?? []).length)}
          />
        </div>

        {images.length > 0 ? (
          <div className="space-y-3">
            <div className="flex items-center gap-2">
              <ImageIcon className="size-4 text-blue-700" />
              <p className="text-sm font-semibold text-slate-900">Şəkillər</p>
            </div>
            <div className="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-4">
              {images.map((url, index) => (
                <div
                  key={`${url}-${index}`}
                  className="aspect-[4/3] overflow-hidden rounded-lg border border-slate-200 bg-slate-50"
                >
                  <div
                    className="h-full w-full bg-cover bg-center"
                    style={{ backgroundImage: `url("${url}")` }}
                    aria-label="Sorğu şəkli"
                  />
                </div>
              ))}
            </div>
          </div>
        ) : null}
      </CardContent>
    </Card>
  )
}

function AcceptedOfferSummary({ offer }: { offer: CustomerPartRequestOffer }) {
  const sellerName =
    offer.storeName || offer.sellerName || offer.companyName || "Satıcı"

  return (
    <section className="rounded-lg border border-emerald-200 bg-emerald-50 p-4 shadow-sm sm:p-5">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <div className="min-w-0">
          <p className="text-xs font-bold uppercase text-emerald-700">
            Seçilmiş təklif
          </p>
          <h2 className="mt-1 text-lg font-bold text-emerald-950">
            {sellerName}
          </h2>
          <p className="mt-1 text-sm leading-6 text-emerald-900">
            Sorğu bağlandı və digər gözləyən təkliflər avtomatik rədd edildi.
          </p>
        </div>
        <div className="shrink-0 text-left sm:text-right">
          <p className="text-xs text-emerald-800">Qəbul edilən qiymət</p>
          <p className="text-xl font-bold text-emerald-950">
            {formatMoney(offer.price, offer.currencyCode)}
          </p>
        </div>
      </div>
    </section>
  )
}

function DecisionOfferCard({
  offer,
  canDecide,
  isBusy,
  onAccept,
  onReject,
}: {
  offer: CustomerPartRequestOffer
  canDecide: boolean
  isBusy: boolean
  onAccept: (offerId: number) => Promise<void>
  onReject: (offerId: number) => Promise<void>
}) {
  const [acceptOpen, setAcceptOpen] = useState(false)
  const [rejectOpen, setRejectOpen] = useState(false)
  const sellerName =
    offer.storeName || offer.sellerName || offer.companyName || "Satıcı"
  const note = offer.message || offer.note
  const delivery = offer.deliveryNote || offer.deliveryTime
  const images = resolveImages(offer.images)
  const initial = sellerName.trim().charAt(0).toUpperCase() || "S"
  const logo = resolveImageUrl(offer.sellerLogoUrl)
  const accepted = isOfferAccepted(offer)
  const pending = isOfferPending(offer)
  const rejected = isOfferRejected(offer)
  const actionsEnabled = canDecide && pending && !isBusy

  async function confirmAccept() {
    await onAccept(offer.id)
    setAcceptOpen(false)
  }

  async function confirmReject() {
    await onReject(offer.id)
    setRejectOpen(false)
  }

  return (
    <Card
      className={
        accepted
          ? "rounded-lg border-emerald-300 bg-emerald-50 shadow-sm"
          : rejected
            ? "rounded-lg border-slate-200 bg-slate-50 shadow-sm"
            : "rounded-lg border-slate-200 bg-white shadow-sm"
      }
    >
      <CardContent className="space-y-4 p-4 sm:p-5">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
          <div className="flex min-w-0 items-center gap-3">
            <span className="flex size-11 shrink-0 items-center justify-center overflow-hidden rounded-lg bg-blue-50 text-base font-bold text-blue-700">
              {logo ? (
                <span
                  className="size-full bg-cover bg-center"
                  style={{ backgroundImage: `url("${logo}")` }}
                  aria-label={sellerName}
                />
              ) : (
                initial
              )}
            </span>
            <div className="min-w-0">
              <div className="flex flex-wrap items-center gap-2">
                <p className="truncate font-bold text-slate-950">{sellerName}</p>
                <OfferStatusBadge value={offer.status} />
              </div>
              <div className="mt-0.5 flex flex-wrap items-center gap-x-3 gap-y-0.5 text-xs text-slate-500">
                {offer.sellerCityName ? (
                  <span className="inline-flex items-center gap-1">
                    <MapPin className="size-3" />
                    {offer.sellerCityName}
                  </span>
                ) : null}
                <span className="inline-flex items-center gap-1">
                  <Timer className="size-3" />
                  {formatDate(offer.createdAt)}
                </span>
              </div>
            </div>
          </div>
          <div className="shrink-0 text-left sm:text-right">
            <p className="text-xs text-slate-500">Təklif qiyməti</p>
            <p className="text-xl font-bold text-slate-950">
              {formatMoney(offer.price, offer.currencyCode)}
            </p>
          </div>
        </div>

        {note ? (
          <p className="rounded-lg bg-white/70 p-3 text-sm leading-6 text-slate-700">
            {note}
          </p>
        ) : null}

        {delivery ? (
          <div className="flex items-start gap-2 text-sm text-slate-600">
            <HandCoins className="mt-0.5 size-4 shrink-0 text-blue-700" />
            <span>
              <span className="font-semibold text-slate-900">Çatdırılma:</span>{" "}
              {delivery}
            </span>
          </div>
        ) : null}

        {images.length > 0 ? (
          <div className="grid grid-cols-3 gap-2 sm:grid-cols-4 lg:grid-cols-5">
            {images.map((url, index) => (
              <div
                key={`${url}-${index}`}
                className="aspect-square overflow-hidden rounded-md border border-slate-200 bg-slate-50"
              >
                <div
                  className="h-full w-full bg-cover bg-center"
                  style={{ backgroundImage: `url("${url}")` }}
                  aria-label="Təklif şəkli"
                />
              </div>
            ))}
          </div>
        ) : null}

        <div className="flex flex-col gap-2 border-t border-slate-100 pt-4 sm:flex-row sm:items-center sm:justify-end">
          {offer.sellerSlug ? (
            <Button asChild variant="outline" className="h-10">
              <Link href={`/sellers/${offer.sellerSlug}`}>
                <Store className="size-4" />
                Satıcıya bax
              </Link>
            </Button>
          ) : null}
          <Button
            variant="outline"
            className="h-10"
            disabled
            title="Mesajlaşma növbəti mərhələdə aktiv olacaq."
          >
            <MessageSquare className="size-4" />
            Mesaj yaz
          </Button>
          {pending && canDecide ? (
            <>
              <Dialog open={rejectOpen} onOpenChange={setRejectOpen}>
                <Button
                  variant="outline"
                  className="h-10 border-rose-200 text-rose-700 hover:bg-rose-50 hover:text-rose-800"
                  disabled={isBusy}
                  onClick={() => setRejectOpen(true)}
                >
                  {isBusy ? (
                    <Loader2 className="size-4 animate-spin" />
                  ) : (
                    <XCircle className="size-4" />
                  )}
                  Rədd et
                </Button>
                <DialogContent>
                  <DialogHeader>
                    <DialogTitle>Təklifi rədd edirsiniz?</DialogTitle>
                    <DialogDescription>
                      Bu satıcının təklifi rədd ediləcək. Sorğu açıq qalacaq və
                      digər satıcıların təklifləri görünməyə davam edəcək.
                    </DialogDescription>
                  </DialogHeader>
                  <DialogFooter>
                    <DialogClose asChild>
                      <Button variant="outline" disabled={isBusy}>
                        İmtina
                      </Button>
                    </DialogClose>
                    <Button
                      className="bg-rose-600 text-white hover:bg-rose-700"
                      disabled={isBusy}
                      onClick={confirmReject}
                    >
                      {isBusy ? <Loader2 className="size-4 animate-spin" /> : null}
                      Rədd et
                    </Button>
                  </DialogFooter>
                </DialogContent>
              </Dialog>

              <Dialog open={acceptOpen} onOpenChange={setAcceptOpen}>
                <Button
                  className="h-10 bg-blue-700 text-white hover:bg-blue-800"
                  disabled={!actionsEnabled}
                  onClick={() => setAcceptOpen(true)}
                >
                  {isBusy ? (
                    <Loader2 className="size-4 animate-spin" />
                  ) : (
                    <CheckCircle2 className="size-4" />
                  )}
                  Qəbul et
                </Button>
                <DialogContent>
                  <DialogHeader>
                    <DialogTitle>Təklifi qəbul edirsiniz?</DialogTitle>
                    <DialogDescription>
                      Bu təklif seçiləcək, sorğu bağlanacaq və digər gözləyən
                      təkliflər avtomatik rədd ediləcək.
                    </DialogDescription>
                  </DialogHeader>
                  <DialogFooter>
                    <DialogClose asChild>
                      <Button variant="outline" disabled={isBusy}>
                        İmtina
                      </Button>
                    </DialogClose>
                    <Button
                      className="bg-blue-700 text-white hover:bg-blue-800"
                      disabled={isBusy}
                      onClick={confirmAccept}
                    >
                      {isBusy ? <Loader2 className="size-4 animate-spin" /> : null}
                      Qəbul et
                    </Button>
                  </DialogFooter>
                </DialogContent>
              </Dialog>
            </>
          ) : accepted ? (
            <Badge className="h-10 rounded-md bg-emerald-100 px-3 text-emerald-800">
              Seçilmiş təklif
            </Badge>
          ) : rejected ? (
            <Badge className="h-10 rounded-md bg-rose-100 px-3 text-rose-800">
              Rədd edilib
            </Badge>
          ) : null}
        </div>
      </CardContent>
    </Card>
  )
}

// eslint-disable-next-line @typescript-eslint/no-unused-vars
function OfferCard({ offer }: { offer: CustomerPartRequestOffer }) {
  const sellerName =
    offer.storeName || offer.sellerName || offer.companyName || "Satıcı"
  const note = offer.message || offer.note
  const delivery = offer.deliveryNote || offer.deliveryTime
  const images = resolveImages(offer.images)
  const initial = sellerName.trim().charAt(0).toUpperCase() || "S"
  const logo = resolveImageUrl(offer.sellerLogoUrl)

  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardContent className="space-y-4 p-4 sm:p-5">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
          <div className="flex min-w-0 items-center gap-3">
            <span className="flex size-11 shrink-0 items-center justify-center overflow-hidden rounded-lg bg-blue-50 text-base font-bold text-blue-700">
              {logo ? (
                <span
                  className="size-full bg-cover bg-center"
                  style={{ backgroundImage: `url("${logo}")` }}
                  aria-label={sellerName}
                />
              ) : (
                initial
              )}
            </span>
            <div className="min-w-0">
              <div className="flex flex-wrap items-center gap-2">
                <p className="truncate font-bold text-slate-950">{sellerName}</p>
                <OfferStatusBadge value={offer.status} />
              </div>
              <div className="mt-0.5 flex flex-wrap items-center gap-x-3 gap-y-0.5 text-xs text-slate-500">
                {offer.sellerCityName ? (
                  <span className="inline-flex items-center gap-1">
                    <MapPin className="size-3" />
                    {offer.sellerCityName}
                  </span>
                ) : null}
                <span className="inline-flex items-center gap-1">
                  <Timer className="size-3" />
                  {formatDate(offer.createdAt)}
                </span>
              </div>
            </div>
          </div>
          <div className="shrink-0 text-left sm:text-right">
            <p className="text-xs text-slate-500">Təklif qiyməti</p>
            <p className="text-xl font-bold text-slate-950">
              {formatMoney(offer.price, offer.currencyCode)}
            </p>
          </div>
        </div>

        {note ? (
          <p className="rounded-lg bg-slate-50 p-3 text-sm leading-6 text-slate-700">
            {note}
          </p>
        ) : null}

        {delivery ? (
          <div className="flex items-start gap-2 text-sm text-slate-600">
            <HandCoins className="mt-0.5 size-4 shrink-0 text-blue-700" />
            <span>
              <span className="font-semibold text-slate-900">Çatdırılma:</span>{" "}
              {delivery}
            </span>
          </div>
        ) : null}

        {images.length > 0 ? (
          <div className="grid grid-cols-3 gap-2 sm:grid-cols-4 lg:grid-cols-5">
            {images.map((url, index) => (
              <div
                key={`${url}-${index}`}
                className="aspect-square overflow-hidden rounded-md border border-slate-200 bg-slate-50"
              >
                <div
                  className="h-full w-full bg-cover bg-center"
                  style={{ backgroundImage: `url("${url}")` }}
                  aria-label="Təklif şəkli"
                />
              </div>
            ))}
          </div>
        ) : null}

        <div className="flex flex-col gap-2 border-t border-slate-100 pt-4 sm:flex-row sm:items-center sm:justify-end">
          {offer.sellerSlug ? (
            <Button asChild variant="outline" className="h-10">
              <Link href={`/sellers/${offer.sellerSlug}`}>
                <Store className="size-4" />
                Satıcıya bax
              </Link>
            </Button>
          ) : null}
          <Button
            variant="outline"
            className="h-10"
            disabled
            title="Mesajlaşma növbəti mərhələdə aktiv olacaq."
          >
            <MessageSquare className="size-4" />
            Mesaj yaz
          </Button>
          <Button
            className="h-10 bg-blue-700 text-white hover:bg-blue-800"
            disabled
            title="Təklif qəbulu növbəti mərhələdə aktiv olacaq."
          >
            Qəbul et
          </Button>
        </div>
      </CardContent>
    </Card>
  )
}

function OffersEmptyState() {
  return (
    <div className="rounded-lg border border-dashed border-slate-300 bg-slate-50 p-8 text-center">
      <span className="mx-auto flex size-12 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
        <HandCoins className="size-6" />
      </span>
      <h3 className="mt-4 text-lg font-bold text-slate-950">Hələ təklif yoxdur.</h3>
      <p className="mx-auto mt-2 max-w-md text-sm leading-6 text-slate-600">
        Satıcılar sorğunu gördükdə təklif göndərə biləcəklər.
      </p>
      <Button asChild variant="outline" className="mt-5 bg-white">
        <Link href="/account/requests">
          <ArrowLeft className="size-4" />
          Sorğulara qayıt
        </Link>
      </Button>
    </div>
  )
}

function NotFoundState() {
  return (
    <div className="mx-auto max-w-3xl space-y-5">
      <Breadcrumb />
      <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
        <CardContent className="p-8 text-center">
          <span className="mx-auto flex size-12 items-center justify-center rounded-lg bg-rose-50 text-rose-600">
            <PackageSearch className="size-6" />
          </span>
          <h1 className="mt-4 text-lg font-bold text-slate-950">
            Sorğu tapılmadı
          </h1>
          <p className="mx-auto mt-2 max-w-md text-sm leading-6 text-slate-600">
            Bu sorğu mövcud deyil və ya ona baxmaq üçün icazəniz yoxdur.
          </p>
          <div className="mt-5 flex flex-col justify-center gap-2 sm:flex-row">
            <Button asChild className="bg-blue-700 text-white hover:bg-blue-800">
              <Link href="/account/requests">
                <ArrowLeft className="size-4" />
                Sorğulara qayıt
              </Link>
            </Button>
          </div>
        </CardContent>
      </Card>
    </div>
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

function RequestStatusBadge({ value }: { value?: string | null }) {
  const normalized = (value ?? "").trim().toLowerCase()
  const badge =
    normalized === "open"
      ? { label: "Açıq", className: "bg-emerald-100 text-emerald-800" }
      : normalized === "offerreceived"
        ? { label: "Təklif var", className: "bg-blue-100 text-blue-800" }
        : normalized === "closed"
          ? { label: "Bağlanıb", className: "bg-slate-100 text-slate-700" }
          : normalized === "cancelled" || normalized === "canceled"
            ? { label: "Ləğv edilib", className: "bg-rose-100 text-rose-800" }
            : normalized === "expired"
              ? { label: "Vaxtı bitib", className: "bg-amber-100 text-amber-800" }
              : { label: value || "Status yoxdur", className: "bg-slate-100 text-slate-700" }

  return <Badge className={badge.className}>{badge.label}</Badge>
}

function OfferStatusBadge({ value }: { value?: string | null }) {
  const normalized = (value ?? "").trim().toLowerCase()
  const badge =
    normalized === "pending"
      ? { label: "Gözləmədə", className: "bg-amber-100 text-amber-800" }
      : normalized === "accepted"
        ? { label: "Qəbul edilib", className: "bg-emerald-100 text-emerald-800" }
        : normalized === "rejected"
          ? { label: "Rədd edilib", className: "bg-rose-100 text-rose-800" }
          : normalized === "withdrawn"
            ? { label: "Geri çəkilib", className: "bg-slate-100 text-slate-700" }
            : { label: value || "Status yoxdur", className: "bg-slate-100 text-slate-700" }

  return <Badge className={badge.className}>{badge.label}</Badge>
}

function DetailSkeleton() {
  return (
    <div className="mx-auto max-w-5xl space-y-5">
      <Skeleton className="h-5 w-56" />
      <Skeleton className="h-64 rounded-lg" />
      <Skeleton className="h-16 rounded-lg" />
      <Skeleton className="h-44 rounded-lg" />
      <Skeleton className="h-44 rounded-lg" />
    </div>
  )
}

function sortOffers(
  offers: CustomerPartRequestOffer[],
  sort: OfferSort
): CustomerPartRequestOffer[] {
  const copy = [...offers]

  if (sort === "price-asc" || sort === "price-desc") {
    return copy.sort((a, b) => {
      const priceA = typeof a.price === "number" ? a.price : Number.POSITIVE_INFINITY
      const priceB = typeof b.price === "number" ? b.price : Number.POSITIVE_INFINITY
      return sort === "price-asc" ? priceA - priceB : priceB - priceA
    })
  }

  return copy.sort(
    (a, b) => toTime(b.createdAt) - toTime(a.createdAt)
  )
}

function getLowestPrice(offers: CustomerPartRequestOffer[]) {
  const prices = offers
    .map((offer) => offer.price)
    .filter((price): price is number => typeof price === "number")

  return prices.length > 0 ? Math.min(...prices) : null
}

function getLatestOfferDate(offers: CustomerPartRequestOffer[]) {
  const sorted = offers
    .map((offer) => offer.createdAt)
    .filter((value): value is string => Boolean(value))
    .sort((a, b) => toTime(b) - toTime(a))

  return sorted[0] ?? null
}

function isRequestClosed(request?: CustomerPartRequestDetail | null) {
  return normalizeStatus(request?.status) === "closed"
}

function isOfferPending(offer?: CustomerPartRequestOffer | null) {
  return normalizeStatus(offer?.status) === "pending"
}

function isOfferAccepted(offer?: CustomerPartRequestOffer | null) {
  return normalizeStatus(offer?.status) === "accepted"
}

function isOfferRejected(offer?: CustomerPartRequestOffer | null) {
  return normalizeStatus(offer?.status) === "rejected"
}

function normalizeStatus(value?: string | null) {
  return (value ?? "").trim().toLowerCase()
}

function toTime(value?: string | null) {
  if (!value) {
    return 0
  }

  const time = new Date(value).getTime()
  return Number.isNaN(time) ? 0 : time
}

function resolveImages(
  images?: Array<{ imageUrl?: string | null; url?: string | null }> | null
) {
  return (images ?? [])
    .map((image) => resolveImageUrl(image.imageUrl || image.url))
    .filter((url): url is string => Boolean(url))
}

function resolveImageUrl(value?: string | null) {
  if (!value) {
    return null
  }

  if (value.startsWith("http://") || value.startsWith("https://")) {
    return value
  }

  const baseUrl = getApiBaseUrl()
  return `${baseUrl.replace(/\/$/, "")}/${value.replace(/^\//, "")}`
}
