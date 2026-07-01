"use client"

import { useEffect } from "react"
import { useRouter } from "next/navigation"
import { PackageSearch } from "lucide-react"

import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { useCurrentUser } from "@/features/public-auth/hooks"

export default function PublicRequestCreateShortcutPage() {
  const router = useRouter()
  const currentUserQuery = useCurrentUser(true)

  useEffect(() => {
    if (currentUserQuery.isLoading) {
      return
    }

    if (currentUserQuery.data) {
      router.replace("/account/requests/create")
      return
    }

    if (currentUserQuery.isError) {
      router.replace(
        `/login?returnUrl=${encodeURIComponent("/account/requests/create")}`
      )
    }
  }, [
    currentUserQuery.data,
    currentUserQuery.isError,
    currentUserQuery.isLoading,
    router,
  ])

  return (
    <div className="mx-auto max-w-3xl space-y-5 px-4 py-8">
      <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
        <CardContent className="p-5">
          <div className="flex items-start gap-3">
            <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
              <PackageSearch className="size-5" />
            </span>
            <div>
              <p className="text-sm font-semibold text-blue-700">
                Hissə sorğusu
              </p>
              <h1 className="mt-1 text-2xl font-bold text-slate-950">
                Sorğu forması açılır
              </h1>
              <p className="mt-2 text-sm leading-6 text-slate-600">
                Sorğu yaratmaq üçün hesabınıza daxil olmalısınız.
              </p>
            </div>
          </div>
        </CardContent>
      </Card>
      <Skeleton className="h-72 rounded-lg" />
    </div>
  )
}
