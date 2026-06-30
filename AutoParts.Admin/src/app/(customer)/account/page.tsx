"use client"

import Link from "next/link"
import { useQueryClient } from "@tanstack/react-query"
import {
  Heart,
  LogOut,
  MessageCircle,
  PackageSearch,
  Search,
  Store,
  UserRound,
} from "lucide-react"
import { useRouter } from "next/navigation"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { resolveApplicationStatus } from "@/features/customer-seller-application/api"
import { useMySellerProfile } from "@/features/customer-seller-application/hooks"
import { getUserRole, isAdminRole } from "@/features/public-auth/api"
import {
  useCurrentUser,
  useLogoutCustomer,
} from "@/features/public-auth/hooks"
import { publicText } from "@/lib/public-texts"

const placeholderCards = [
  {
    title: publicText.account.requests,
    description:
      "Ehtiyat hissə sorğuları üçün ayrıca səhifə sonra əlavə ediləcək.",
    icon: PackageSearch,
  },
  {
    title: publicText.account.messages,
    description:
      "Satıcılarla yazışma interfeysi növbəti mərhələlərdə gələcək.",
    icon: MessageCircle,
  },
]

export default function AccountOverviewPage() {
  const router = useRouter()
  const queryClient = useQueryClient()
  const currentUserQuery = useCurrentUser(true)
  const logoutMutation = useLogoutCustomer()
  const user = currentUserQuery.data
  const role = getUserRole(user)

  async function handleLogout() {
    await logoutMutation.mutateAsync("")
    queryClient.removeQueries({ queryKey: ["public-auth"] })
    queryClient.removeQueries({ queryKey: ["customer-favorites"] })
    router.replace("/")
  }

  if (currentUserQuery.isLoading || !user) {
    return <AccountSkeleton />
  }

  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <div className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <p className="text-xs font-bold uppercase text-blue-700">Müştəri paneli</p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950 sm:text-3xl">
              {publicText.account.title}
            </h1>
            <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-600">
              {publicText.account.subtitle}
            </p>
          </div>
          {isAdminRole(role) ? (
            <Button asChild variant="outline">
              <Link href="/admin">Admin panelə keç</Link>
            </Button>
          ) : null}
        </div>
      </div>

      <div className="grid gap-4 lg:grid-cols-[1.15fr_0.85fr]">
        <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-lg font-bold">
              <UserRound className="size-5 text-blue-700" />
              {publicText.account.profile}
            </CardTitle>
          </CardHeader>
          <CardContent>
            <dl className="grid gap-4 sm:grid-cols-2">
              <ProfileItem label="Ad/Soyad" value={user.fullName} />
              <ProfileItem label="Email" value={user.email} />
              <ProfileItem label="Telefon" value={user.phoneNumber} />
              <ProfileItem label="Rol" value={role} />
              <div>
                <dt className="text-sm text-slate-500">Status</dt>
                <dd className="mt-1">
                  <Badge
                    className={
                      user.isActive
                        ? "bg-emerald-100 text-emerald-800"
                        : "bg-slate-100 text-slate-700"
                    }
                  >
                    {user.isActive ? publicText.account.active : publicText.account.inactive}
                  </Badge>
                </dd>
              </div>
            </dl>
          </CardContent>
        </Card>

        <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="text-lg font-bold">
              {publicText.account.quickLinks}
            </CardTitle>
          </CardHeader>
          <CardContent className="grid gap-2">
            <Button asChild className="h-10 justify-start bg-blue-700 text-white hover:bg-blue-800">
              <Link href="/listings">
                <Search className="size-4" />
                {publicText.account.viewListings}
              </Link>
            </Button>
            <Button asChild variant="outline" className="h-10 justify-start">
              <Link href="/account/favorites">
                <Heart className="size-4" />
                {publicText.account.goToFavorites}
              </Link>
            </Button>
            <Button disabled variant="outline" className="h-10 justify-start">
              <PackageSearch className="size-4" />
              {publicText.account.createRequest}
            </Button>
            <Button
              variant="outline"
              className="h-10 justify-start"
              onClick={handleLogout}
              disabled={logoutMutation.isPending}
            >
              <LogOut className="size-4" />
              {publicText.auth.logout}
            </Button>
          </CardContent>
        </Card>
      </div>

      <div className="grid gap-4 md:grid-cols-3">
        <SellerApplicationCard />

        <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
          <CardContent className="p-5">
            <span className="flex size-11 items-center justify-center rounded-lg bg-rose-50 text-rose-700">
              <Heart className="size-5" />
            </span>
            <h2 className="mt-4 font-bold text-slate-950">
              {publicText.favorites.title}
            </h2>
            <p className="mt-2 text-sm leading-6 text-slate-600">
              {publicText.favorites.description}
            </p>
            <Button asChild variant="outline" className="mt-4 w-full">
              <Link href="/account/favorites">{publicText.account.goToFavorites}</Link>
            </Button>
          </CardContent>
        </Card>

        {placeholderCards.map((item) => {
          const Icon = item.icon

          return (
            <Card key={item.title} className="rounded-lg border-slate-200 bg-white shadow-sm">
              <CardContent className="p-5">
                <span className="flex size-11 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
                  <Icon className="size-5" />
                </span>
                <h2 className="mt-4 font-bold text-slate-950">{item.title}</h2>
                <p className="mt-2 text-sm leading-6 text-slate-600">
                  {item.description}
                </p>
                <Button disabled variant="outline" className="mt-4 w-full">
                  {publicText.account.future}
                </Button>
              </CardContent>
            </Card>
          )
        })}
      </div>
    </div>
  )
}

function SellerApplicationCard() {
  const text = publicText.sellerApplication
  const profileQuery = useMySellerProfile(true)
  const status = resolveApplicationStatus(profileQuery.data)

  let href = "/account/seller/apply"
  let cta: string = text.openStore
  let ctaVariant: "primary" | "outline" = "primary"

  if (profileQuery.isLoading) {
    cta = publicText.auth.checking
  } else if (status === "pending") {
    href = "/account/seller/status"
    cta = text.pendingShort
    ctaVariant = "outline"
  } else if (status === "approved") {
    href = "/seller"
    cta = text.sellerPanel
    ctaVariant = "outline"
  } else if (status === "rejected") {
    href = "/account/seller/status"
    cta = text.viewStatus
    ctaVariant = "outline"
  } else if (status === "blocked" || status === "unknown") {
    href = "/account/seller/status"
    cta = text.viewStatus
    ctaVariant = "outline"
  }

  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardContent className="p-5">
        <span className="flex size-11 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
          <Store className="size-5" />
        </span>
        <h2 className="mt-4 font-bold text-slate-950">{text.cardTitle}</h2>
        <p className="mt-2 text-sm leading-6 text-slate-600">
          {text.cardDescription}
        </p>
        <Button
          asChild
          variant={ctaVariant === "primary" ? "default" : "outline"}
          className={
            ctaVariant === "primary"
              ? "mt-4 w-full bg-blue-700 text-white hover:bg-blue-800"
              : "mt-4 w-full"
          }
        >
          <Link href={href}>{cta}</Link>
        </Button>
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
    <div>
      <dt className="text-sm text-slate-500">{label}</dt>
      <dd className="mt-1 font-semibold text-slate-900">{value || "-"}</dd>
    </div>
  )
}

function AccountSkeleton() {
  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <Skeleton className="h-32 rounded-lg" />
      <div className="grid gap-4 lg:grid-cols-[1.15fr_0.85fr]">
        <Skeleton className="h-60 rounded-lg" />
        <Skeleton className="h-60 rounded-lg" />
      </div>
      <Skeleton className="h-44 rounded-lg" />
    </div>
  )
}
