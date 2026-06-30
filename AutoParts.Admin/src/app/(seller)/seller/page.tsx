"use client"

import Link from "next/link"
import {
  BarChart3,
  CheckCircle2,
  Eye,
  Heart,
  PlusCircle,
  Store,
  Tags,
  Timer,
} from "lucide-react"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import {
  getSellerDashboardName,
  resolveSellerDashboardStatus,
} from "@/features/seller-dashboard/api"
import {
  useMySellerListings,
  useSellerDashboardProfile,
} from "@/features/seller-dashboard/hooks"
import type { SellerListingItem } from "@/features/seller-dashboard/types"

export default function SellerDashboardPage() {
  const profileQuery = useSellerDashboardProfile(true)
  const listingsQuery = useMySellerListings({ take: 100 }, true)
  const profile = profileQuery.data
  const listings = listingsQuery.data?.items ?? []
  const sellerName = getSellerDashboardName(profile)
  const status = resolveSellerDashboardStatus(profile)
  const stats = getListingStats(listings)

  if (profileQuery.isLoading || listingsQuery.isLoading) {
    return <DashboardSkeleton />
  }

  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
          <div>
            <p className="text-xs font-bold uppercase text-blue-700">
              Satıcı paneli
            </p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950 sm:text-3xl">
              Salam, {sellerName}
            </h1>
            <p className="mt-2 max-w-2xl text-sm leading-6 text-slate-600">
              Satıcı panelinizdən elanlarınızı və gələcək təkliflərinizi idarə edə bilərsiniz.
            </p>
          </div>
          <Button disabled className="h-10 bg-slate-300 text-slate-600">
            <PlusCircle className="size-4" />
            Yeni elan
          </Button>
        </div>
      </section>

      <div className="grid gap-4 lg:grid-cols-[0.85fr_1.15fr]">
        <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-lg">
              <CheckCircle2 className="size-5 text-emerald-600" />
              Satıcı statusu
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <Badge className="bg-emerald-100 text-emerald-800">
              {status === "approved" ? "Təsdiqlənib" : profile?.status || "-"}
            </Badge>
            <p className="text-sm leading-6 text-slate-600">
              Profil təsdiqləndiyi üçün satıcı panelinə giriş aktivdir. Mağaza məlumatlarını status səhifəsindən izləyə bilərsiniz.
            </p>
            <Button asChild variant="outline" className="w-full justify-center">
              <Link href="/account/seller/status">
                <Store className="size-4" />
                Mağaza statusu
              </Link>
            </Button>
          </CardContent>
        </Card>

        <div className="grid gap-4 sm:grid-cols-2">
          <StatCard label="Elanlarım" value={stats.total} icon={Tags} />
          <StatCard label="Aktiv elanlar" value={stats.active} icon={BarChart3} />
          <StatCard label="Yoxlamada olanlar" value={stats.pending} icon={Timer} />
          <StatCard
            label="Baxışlar / seçilmişlər"
            value={`${stats.views} / ${stats.favorites}`}
            icon={Eye}
          />
        </div>
      </div>

      <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
        <CardHeader>
          <CardTitle className="text-lg">Sürətli əməliyyatlar</CardTitle>
        </CardHeader>
        <CardContent className="grid gap-3 md:grid-cols-2 xl:grid-cols-4">
          <Button disabled variant="outline" className="h-auto justify-start py-3">
            <PlusCircle className="size-4" />
            <span className="text-left">
              <span className="block font-semibold">Yeni elan yerləşdir</span>
              <span className="block text-xs font-normal text-slate-500">
                Yeni elan formu növbəti mərhələdə aktiv olacaq.
              </span>
            </span>
          </Button>
          <Button asChild variant="outline" className="h-auto justify-start py-3">
            <Link href="/seller/listings">
              <Tags className="size-4" />
              <span className="text-left">
                <span className="block font-semibold">Elanlarımı gör</span>
                <span className="block text-xs font-normal text-slate-500">
                  Mövcud elanların statusuna bax.
                </span>
              </span>
            </Link>
          </Button>
          <Button asChild variant="outline" className="h-auto justify-start py-3">
            <Link href="/account/seller/status">
              <Store className="size-4" />
              <span className="text-left">
                <span className="block font-semibold">Mağaza statusu</span>
                <span className="block text-xs font-normal text-slate-500">
                  Profil və müraciət statusu.
                </span>
              </span>
            </Link>
          </Button>
          <Button asChild variant="outline" className="h-auto justify-start py-3">
            <Link href={profile?.slug ? `/sellers/${profile.slug}` : `/sellers/${profile?.id ?? ""}`}>
              <Heart className="size-4" />
              <span className="text-left">
                <span className="block font-semibold">Public profilə bax</span>
                <span className="block text-xs font-normal text-slate-500">
                  Alıcıların gördüyü səhifə.
                </span>
              </span>
            </Link>
          </Button>
        </CardContent>
      </Card>
    </div>
  )
}

function StatCard({
  label,
  value,
  icon: Icon,
}: {
  label: string
  value: number | string
  icon: typeof Tags
}) {
  return (
    <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
      <CardContent className="flex items-center gap-4 p-5">
        <span className="flex size-11 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
          <Icon className="size-5" />
        </span>
        <div className="min-w-0">
          <p className="text-sm text-slate-500">{label}</p>
          <p className="mt-1 text-2xl font-bold text-slate-950">{value}</p>
        </div>
      </CardContent>
    </Card>
  )
}

function getListingStats(listings: SellerListingItem[]) {
  return listings.reduce(
    (acc, listing) => {
      const status = (listing.status ?? listing.moderationStatus ?? "")
        .trim()
        .toLowerCase()

      acc.total += 1
      acc.views += listing.viewCount ?? 0
      acc.favorites += listing.favoriteCount ?? 0

      if (status === "approved" || status === "active") {
        acc.active += 1
      }

      if (status === "pending" || status === "pendingapproval") {
        acc.pending += 1
      }

      return acc
    },
    { total: 0, active: 0, pending: 0, views: 0, favorites: 0 }
  )
}

function DashboardSkeleton() {
  return (
    <div className="mx-auto max-w-6xl space-y-5">
      <Skeleton className="h-32 rounded-lg" />
      <div className="grid gap-4 lg:grid-cols-[0.85fr_1.15fr]">
        <Skeleton className="h-64 rounded-lg" />
        <div className="grid gap-4 sm:grid-cols-2">
          <Skeleton className="h-32 rounded-lg" />
          <Skeleton className="h-32 rounded-lg" />
          <Skeleton className="h-32 rounded-lg" />
          <Skeleton className="h-32 rounded-lg" />
        </div>
      </div>
      <Skeleton className="h-36 rounded-lg" />
    </div>
  )
}
