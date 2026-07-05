"use client"

import Link from "next/link"
import {
  Bell,
  Heart,
  MessageCircle,
  PackageSearch,
  PlusCircle,
  ShieldCheck,
  Store,
  Tags,
  UserRound,
} from "lucide-react"

import { LatestNotificationsCard } from "@/components/notifications/latest-notifications-card"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { resolveApplicationStatus } from "@/features/customer-seller-application/api"
import { useMySellerProfile } from "@/features/customer-seller-application/hooks"
import { getUserRole, isAdminRole } from "@/features/public-auth/api"
import { useCurrentUser } from "@/features/public-auth/hooks"
import type { PublicAuthUser } from "@/features/public-auth/types"

export default function AccountOverviewPage() {
  const currentUserQuery = useCurrentUser(true)
  const sellerProfileQuery = useMySellerProfile(Boolean(currentUserQuery.data))
  const user = currentUserQuery.data
  const role = getUserRole(user)
  const sellerStatus = resolveApplicationStatus(sellerProfileQuery.data)

  if (currentUserQuery.isLoading || !user) {
    return <AccountSkeleton />
  }

  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <section className="rounded-lg border border-blue-100 bg-[linear-gradient(135deg,#ffffff_0%,#eff6ff_100%)] p-4 shadow-sm sm:p-5">
        <div className="flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
          <div className="min-w-0">
            <p className="text-xs font-bold uppercase text-blue-700">Hesabım</p>
            <h1 className="mt-1 text-xl font-bold text-slate-950 sm:text-3xl">
              Salam, {getDisplayName(user)}
            </h1>
            <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-600">
              Elan yerləşdirin, öz elanlarınızı izləyin və seçilmiş hissələri
              bir yerdə saxlayın.
            </p>
          </div>
          <div className="flex flex-col gap-2 sm:flex-row">
            {isAdminRole(role) ? (
              <Button asChild variant="outline" className="h-11">
                <Link href="/admin">
                  <ShieldCheck className="size-4" />
                  Admin panel
                </Link>
              </Button>
            ) : null}
            <Button asChild className="h-11 bg-blue-600 text-white hover:bg-blue-700">
              <Link href="/account/listings/create">
                <PlusCircle className="size-4" />
                Elan yerləşdir
              </Link>
            </Button>
          </div>
        </div>
      </section>

      <section className="grid gap-3 sm:grid-cols-2 xl:grid-cols-3">
        <ActionCard
          title="Elan yerləşdir"
          description="Mağaza profili olmadan şəxsi ehtiyat hissəsi elanı yaradın."
          href="/account/listings/create"
          icon={PlusCircle}
          primary
        />
        <ActionCard
          title="Elanlarım"
          description="Göndərdiyiniz elanların moderasiya və aktivlik statusuna baxın."
          href="/account/listings"
          icon={Tags}
        />
        <ActionCard
          title="Seçilmişlər"
          description="Bəyəndiyiniz elanları daha sonra baxmaq üçün saxlayın."
          href="/account/favorites"
          icon={Heart}
        />
        <ActionCard
          title={getSellerActionTitle(sellerStatus)}
          description={getSellerActionDescription(sellerStatus)}
          href={getSellerApplicationHref(sellerStatus)}
          icon={Store}
        />
        <ActionCard
          title="Hissə sorğusu"
          description="Axtardığınız hissəni tapa bilmirsinizsə, satıcılar üçün sorğu yaradın."
          href="/account/requests/create"
          icon={PackageSearch}
        />
        <ActionCard
          title="Sorğularım"
          description="Sorğularınıza gələn təklifləri burada müqayisə edin."
          href="/account/requests"
          icon={PackageSearch}
        />
        <ActionCard
          title="Mesajlar"
          description="Elanlar uzre saticilarla sohbetlerinizi oxuyun ve cavablandirin."
          href="/account/messages"
          icon={MessageCircle}
        />
        <ActionCard
          title="Bildirişlər"
          description="Təklif, mesaj və status yeniliklərini bir yerdə izləyin."
          href="/account/notifications"
          icon={Bell}
        />
      </section>

      <section className="grid gap-4 lg:grid-cols-[1fr_0.9fr]">
        <LatestNotificationsCard area="customer" href="/account/notifications" />
        <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
          <CardContent className="space-y-3 p-5">
            <h2 className="font-bold text-slate-950">Aktivlik</h2>
            <ActivityLink
              title="Sorğularınıza gələn təkliflər"
              description="Satıcı təkliflərini müqayisə edin və uyğun olanı seçin."
              href="/account/requests"
              icon={PackageSearch}
            />
            <ActivityLink
              title="Mesajlar"
              description="Satıcılarla söhbətlərinizi davam etdirin."
              href="/account/messages"
              icon={MessageCircle}
            />
          </CardContent>
        </Card>
      </section>

      <div className="grid gap-4 lg:grid-cols-[1fr_0.9fr]">
        <ProfileSummary user={user} role={role} />
        <SellerSummary
          status={sellerStatus}
          isLoading={sellerProfileQuery.isLoading}
        />
      </div>
    </div>
  )
}

function ActionCard({
  title,
  description,
  href,
  icon: Icon,
  primary = false,
  disabled = false,
}: {
  title: string
  description: string
  href?: string
  icon: typeof PlusCircle
  primary?: boolean
  disabled?: boolean
}) {
  const content = (
    <Card
      className={
        primary
          ? "h-full rounded-lg border-blue-200 bg-blue-700 text-white shadow-sm transition hover:bg-blue-800"
          : disabled
            ? "h-full rounded-lg border-slate-200 bg-slate-50 shadow-none"
            : "h-full rounded-lg border-slate-200 bg-white shadow-sm transition hover:border-blue-200 hover:shadow-md"
      }
    >
      <CardContent className="flex h-full gap-3 p-4 sm:gap-4 sm:p-5">
        <span
          className={
            primary
              ? "flex size-10 shrink-0 items-center justify-center rounded-lg bg-white/15 text-white sm:size-11"
              : disabled
                ? "flex size-10 shrink-0 items-center justify-center rounded-lg bg-slate-100 text-slate-400 sm:size-11"
                : "flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700 sm:size-11"
          }
        >
          <Icon className="size-5" />
        </span>
        <span className="min-w-0">
          <span className={disabled ? "block font-bold text-slate-500" : "block font-bold"}>
            {title}
          </span>
          <span
            className={
              primary
                ? "mt-1 block text-sm leading-6 text-blue-50"
                : disabled
                  ? "mt-1 block text-sm leading-6 text-slate-400"
                  : "mt-1 block text-sm leading-6 text-slate-600"
            }
          >
            {description}
          </span>
          {disabled ? (
            <Badge className="mt-3 bg-slate-200 text-slate-600">Gələcək</Badge>
          ) : null}
        </span>
      </CardContent>
    </Card>
  )

  if (disabled || !href) {
    return <div aria-disabled="true">{content}</div>
  }

  return (
    <Link href={href} className="block h-full">
      {content}
    </Link>
  )
}

function ActivityLink({
  title,
  description,
  href,
  icon: Icon,
}: {
  title: string
  description: string
  href: string
  icon: typeof PackageSearch
}) {
  return (
    <Link
      href={href}
      className="flex gap-3 rounded-lg border border-slate-200 p-4 transition hover:border-blue-200 hover:bg-blue-50/40"
    >
      <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
        <Icon className="size-5" />
      </span>
      <span className="min-w-0">
        <span className="block font-bold text-slate-950">{title}</span>
        <span className="mt-1 block text-sm leading-6 text-slate-600">
          {description}
        </span>
      </span>
    </Link>
  )
}

function ProfileSummary({
  user,
  role,
}: {
  user: PublicAuthUser
  role?: string | null
}) {
  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardContent className="p-5">
        <div className="flex items-start gap-3">
          <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-slate-100 text-slate-700">
            <UserRound className="size-5" />
          </span>
          <div className="min-w-0">
            <h2 className="font-bold text-slate-950">Profil məlumatları</h2>
            <p className="mt-1 text-sm leading-6 text-slate-600">
              Bu məlumatlar hesabınızın əsas əlaqə məlumatlarıdır.
            </p>
          </div>
        </div>
        <dl className="mt-4 grid gap-3 sm:grid-cols-2">
          <ProfileItem label="Ad/Soyad" value={user.fullName} />
          <ProfileItem label="Email" value={user.email} />
          <ProfileItem label="Telefon" value={user.phoneNumber} />
          <ProfileItem label="Rol" value={role} />
        </dl>
      </CardContent>
    </Card>
  )
}

function SellerSummary({
  status,
  isLoading,
}: {
  status: ReturnType<typeof resolveApplicationStatus>
  isLoading: boolean
}) {
  const href = getSellerApplicationHref(status)
  const badge = getSellerBadge(status)

  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardContent className="p-5">
        <div className="flex items-start gap-3">
          <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
            <Store className="size-5" />
          </span>
          <div className="min-w-0">
            <h2 className="font-bold text-slate-950">
              {status === "approved" ? "Mağaza panelinə keç" : "Mağaza müraciəti"}
            </h2>
            <p className="mt-1 text-sm leading-6 text-slate-600">
              {status === "approved"
                ? "Mağazanızı idarə edin, elanları və sorğuları izləyin."
                : "Mağaza müraciəti yalnız professional satıcı profili üçündür. Adi elan yerləşdirmək üçün “Elan yerləşdir” düyməsindən istifadə edin."}
            </p>
          </div>
        </div>
        <div className="mt-4 flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          {isLoading ? (
            <Skeleton className="h-7 w-32 rounded-full" />
          ) : (
            <Badge className={badge.className}>{badge.label}</Badge>
          )}
          <Button asChild variant="outline" className="h-10">
            <Link href={href}>{status === "approved" ? "Mağaza paneli" : "Statusa bax"}</Link>
          </Button>
        </div>
      </CardContent>
    </Card>
  )
}

function ProfileItem({
  label,
  value,
}: {
  label: string
  value?: string | null
}) {
  return (
    <div className="rounded-lg bg-slate-50 p-3">
      <dt className="text-xs font-medium text-slate-500">{label}</dt>
      <dd className="mt-1 truncate text-sm font-semibold text-slate-900">
        {value || "-"}
      </dd>
    </div>
  )
}

function getDisplayName(user: PublicAuthUser) {
  return user.fullName || user.email || "istifadəçi"
}

function getSellerActionTitle(status: ReturnType<typeof resolveApplicationStatus>) {
  if (status === "approved") {
    return "Mağaza panelinə keç"
  }

  if (status === "pending" || status === "rejected" || status === "blocked") {
    return "Seller müraciəti statusu"
  }

  return "Mağaza aç"
}

function getSellerActionDescription(status: ReturnType<typeof resolveApplicationStatus>) {
  if (status === "approved") {
    return "Mağazanızı idarə edin, elanları və sorğuları izləyin."
  }

  if (status === "pending" || status === "rejected" || status === "blocked") {
    return "Müraciətinizin yoxlama nəticəsini və növbəti addımları izləyin."
  }

  return "Professional satıcı profili üçün ayrıca müraciət edin."
}

function getSellerApplicationHref(status: ReturnType<typeof resolveApplicationStatus>) {
  if (status === "none") {
    return "/account/seller/apply"
  }

  if (status === "approved") {
    return "/seller"
  }

  return "/account/seller/status"
}

function getSellerBadge(status: ReturnType<typeof resolveApplicationStatus>) {
  switch (status) {
    case "approved":
      return {
        label: "Təsdiqlənib",
        className: "bg-emerald-100 text-emerald-800",
      }
    case "pending":
      return { label: "Yoxlamada", className: "bg-amber-100 text-amber-800" }
    case "rejected":
      return { label: "Rədd edilib", className: "bg-rose-100 text-rose-800" }
    case "blocked":
      return { label: "Bloklanıb", className: "bg-rose-100 text-rose-800" }
    default:
      return { label: "Müraciət yoxdur", className: "bg-slate-100 text-slate-700" }
  }
}

function AccountSkeleton() {
  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <Skeleton className="h-36 rounded-lg" />
      <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-3">
        <Skeleton className="h-36 rounded-lg" />
        <Skeleton className="h-36 rounded-lg" />
        <Skeleton className="h-36 rounded-lg" />
      </div>
      <div className="grid gap-4 lg:grid-cols-2">
        <Skeleton className="h-52 rounded-lg" />
        <Skeleton className="h-52 rounded-lg" />
      </div>
    </div>
  )
}
