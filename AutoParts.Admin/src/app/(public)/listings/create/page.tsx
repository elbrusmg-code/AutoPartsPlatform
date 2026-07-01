"use client"

import { useEffect } from "react"
import { useRouter } from "next/navigation"

import { ListingCreateForm } from "@/components/listings/listing-create-form"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { useCurrentUser } from "@/features/public-auth/hooks"

export default function PublicListingCreatePage() {
  const router = useRouter()
  const currentUserQuery = useCurrentUser(true)

  useEffect(() => {
    if (currentUserQuery.data) {
      router.replace("/account/listings/create")
    }
  }, [currentUserQuery.data, router])

  if (currentUserQuery.data) {
    return (
      <div className="mx-auto max-w-5xl space-y-5">
        <Card className="rounded-lg border-slate-200 bg-white shadow-sm">
          <CardContent className="p-5">
            <p className="text-sm font-semibold text-blue-700">
              Hesabınızla davam edirsiniz
            </p>
            <h1 className="mt-1 text-2xl font-bold text-slate-950">
              Elan forması açılır
            </h1>
            <p className="mt-2 text-sm leading-6 text-slate-600">
              Daxil olduğunuz üçün sizi şəxsi elan yaratma səhifəsinə yönləndiririk.
            </p>
          </CardContent>
        </Card>
        <Skeleton className="h-72 rounded-lg" />
      </div>
    )
  }

  return <ListingCreateForm mode="guest" />
}
