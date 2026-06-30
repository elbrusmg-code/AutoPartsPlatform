"use client"

import Link from "next/link"
import {
  ArrowLeft,
  CheckCircle2,
  Clock,
  LayoutDashboard,
  Search,
  ShieldX,
  Store,
  XCircle,
} from "lucide-react"

import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { resolveApplicationStatus } from "@/features/customer-seller-application/api"
import { useMySellerProfile } from "@/features/customer-seller-application/hooks"
import type { SellerApplicationStatus } from "@/features/customer-seller-application/types"
import { publicText } from "@/lib/public-texts"

const text = publicText.sellerApplication

type StatusVisual = {
  title: string
  description: string
  icon: typeof Clock
  iconClass: string
}

export default function SellerStatusPage() {
  const profileQuery = useMySellerProfile(true)

  if (profileQuery.isLoading) {
    return <StatusSkeleton />
  }

  if (profileQuery.isError) {
    return (
      <div className="mx-auto max-w-2xl space-y-5">
        <StatusHeader />
        <Alert variant="destructive">
          <AlertTitle>{text.loadError}</AlertTitle>
          <AlertDescription>{text.retryLater}</AlertDescription>
        </Alert>
        <div className="flex justify-center">
          <Button variant="outline" onClick={() => profileQuery.refetch()}>
            {text.retry}
          </Button>
        </div>
      </div>
    )
  }

  const profile = profileQuery.data
  const status = resolveApplicationStatus(profile)
  const visual = getStatusVisual(status)
  const Icon = visual.icon

  return (
    <div className="mx-auto max-w-2xl space-y-5">
      <StatusHeader />

      <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
        <CardContent className="p-6">
          <div className="flex flex-col items-center text-center">
            <span
              className={`flex size-14 items-center justify-center rounded-full ${visual.iconClass}`}
            >
              <Icon className="size-7" />
            </span>
            <h2 className="mt-4 text-xl font-bold text-slate-950">
              {visual.title}
            </h2>
            <p className="mt-2 max-w-md text-sm leading-6 text-slate-600">
              {visual.description}
            </p>

            {status === "rejected" && profile?.rejectionReason ? (
              <div className="mt-4 w-full rounded-lg border border-amber-200 bg-amber-50 px-4 py-3 text-left text-sm text-amber-900">
                <span className="font-semibold">
                  {text.rejectionReasonLabel}:
                </span>{" "}
                {profile.rejectionReason}
              </div>
            ) : null}

            {status === "approved" ? (
              <Button
                asChild
                className="mt-5 h-11 w-full bg-blue-700 text-white hover:bg-blue-800 sm:w-auto"
              >
                <Link href="/seller">
                  <LayoutDashboard className="size-4" />
                  {text.sellerPanel}
                </Link>
              </Button>
            ) : null}
          </div>
        </CardContent>
      </Card>

      <div className="grid gap-3 sm:grid-cols-2">
        {status === "none" || status === "rejected" ? (
          <Button
            asChild
            className="h-11 justify-center bg-blue-700 text-white hover:bg-blue-800"
          >
            <Link href="/account/seller/apply">
              <Store className="size-4" />
              {status === "rejected" ? text.resubmit : text.goToApply}
            </Link>
          </Button>
        ) : null}

        <Button asChild variant="outline" className="h-11 justify-center">
          <Link href="/account">
            <ArrowLeft className="size-4" />
            {text.backToAccount}
          </Link>
        </Button>

        <Button asChild variant="outline" className="h-11 justify-center">
          <Link href="/listings">
            <Search className="size-4" />
            {text.viewListings}
          </Link>
        </Button>
      </div>
    </div>
  )
}

function StatusHeader() {
  return (
    <div className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
      <p className="text-xs font-bold uppercase text-blue-700">
        {text.sectionEyebrow}
      </p>
      <h1 className="mt-1 text-2xl font-bold text-slate-950 sm:text-3xl">
        {text.statusTitle}
      </h1>
      <p className="mt-2 text-sm leading-6 text-slate-600">
        {text.statusSubtitle}
      </p>
    </div>
  )
}

function getStatusVisual(status: SellerApplicationStatus): StatusVisual {
  switch (status) {
    case "pending":
      return {
        title: text.pendingTitle,
        description: text.pendingDescription,
        icon: Clock,
        iconClass: "bg-amber-50 text-amber-600",
      }
    case "approved":
      return {
        title: text.approvedTitle,
        description: text.approvedDescription,
        icon: CheckCircle2,
        iconClass: "bg-emerald-50 text-emerald-600",
      }
    case "rejected":
      return {
        title: text.rejectedTitle,
        description: text.rejectedDescription,
        icon: XCircle,
        iconClass: "bg-rose-50 text-rose-600",
      }
    case "blocked":
      return {
        title: text.blockedTitle,
        description: text.blockedDescription,
        icon: ShieldX,
        iconClass: "bg-slate-200 text-slate-700",
      }
    case "none":
      return {
        title: text.noneTitle,
        description: text.noneDescription,
        icon: Store,
        iconClass: "bg-blue-50 text-blue-600",
      }
    default:
      return {
        title: text.unknownTitle,
        description: text.unknownDescription,
        icon: Clock,
        iconClass: "bg-slate-100 text-slate-500",
      }
  }
}

function StatusSkeleton() {
  return (
    <div className="mx-auto max-w-2xl space-y-5">
      <Skeleton className="h-28 rounded-lg" />
      <Skeleton className="h-60 rounded-lg" />
      <div className="grid gap-3 sm:grid-cols-2">
        <Skeleton className="h-11 rounded-lg" />
        <Skeleton className="h-11 rounded-lg" />
      </div>
    </div>
  )
}
