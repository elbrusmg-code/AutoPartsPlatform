"use client"

import { useEffect } from "react"
import { RefreshCcw, ShieldAlert } from "lucide-react"
import Link from "next/link"
import { usePathname, useRouter } from "next/navigation"

import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { resolveSellerDashboardStatus } from "@/features/seller-dashboard/api"
import { useSellerDashboardProfile } from "@/features/seller-dashboard/hooks"
import { useCurrentUser } from "@/features/public-auth/hooks"

export function SellerStatusGuard({ children }: { children: React.ReactNode }) {
  const router = useRouter()
  const pathname = usePathname()
  const currentUserQuery = useCurrentUser(true)
  const isAuthenticated = Boolean(currentUserQuery.data)
  const profileQuery = useSellerDashboardProfile(isAuthenticated)
  const profile = profileQuery.data
  const status = resolveSellerDashboardStatus(profile)

  useEffect(() => {
    if (currentUserQuery.isLoading) {
      return
    }

    if (!isAuthenticated) {
      router.replace(`/login?returnUrl=${encodeURIComponent(pathname || "/seller")}`)
      return
    }

    if (profileQuery.isError) {
      return
    }

    if (profileQuery.isSuccess && !profile) {
      router.replace("/account/seller/apply")
      return
    }

    if (status === "pending" || status === "rejected" || status === "blocked") {
      router.replace("/account/seller/status")
    }
  }, [
    currentUserQuery.isLoading,
    isAuthenticated,
    profile,
    profileQuery.isError,
    profileQuery.isSuccess,
    pathname,
    router,
    status,
  ])

  if (currentUserQuery.isLoading || profileQuery.isLoading) {
    return <SellerGuardSkeleton />
  }

  if (!isAuthenticated) {
    return <SellerGuardSkeleton />
  }

  if (profileQuery.isError || (profile && status !== "approved")) {
    return (
      <div className="mx-auto flex min-h-[calc(100vh-3.5rem)] max-w-2xl items-center px-4 py-8">
        <Alert variant="destructive" className="bg-white">
          <ShieldAlert className="size-4" />
          <AlertTitle>Satıcı statusu yoxlanmadı</AlertTitle>
          <AlertDescription className="mt-2">
            Satıcı profilinizin statusu panel üçün tanınmadı. Yenidən yoxlayın və ya müraciət statusu səhifəsinə qayıdın.
          </AlertDescription>
          <div className="mt-4 flex flex-wrap gap-2">
            <Button variant="outline" onClick={() => profileQuery.refetch()}>
              <RefreshCcw className="size-4" />
              Yenidən yoxla
            </Button>
            <Button asChild variant="outline">
              <Link href="/account/seller/status">Müraciət statusu</Link>
            </Button>
          </div>
        </Alert>
      </div>
    )
  }

  if (!profile || status !== "approved") {
    return <SellerGuardSkeleton />
  }

  return <>{children}</>
}

function SellerGuardSkeleton() {
  return (
    <div className="min-h-screen bg-slate-100">
      <div className="border-b border-slate-200 bg-white px-4 py-3 sm:px-6 lg:px-8">
        <Skeleton className="h-10 w-56" />
      </div>
      <div className="mx-auto max-w-6xl p-4 sm:p-6 lg:p-8">
        <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
          <CardContent className="space-y-4 p-6">
            <Skeleton className="h-8 w-64" />
            <Skeleton className="h-24 w-full" />
            <Skeleton className="h-32 w-full" />
          </CardContent>
        </Card>
      </div>
    </div>
  )
}
