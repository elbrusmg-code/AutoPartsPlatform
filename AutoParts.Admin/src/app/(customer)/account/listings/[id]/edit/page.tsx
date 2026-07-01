"use client"

import Link from "next/link"
import { useParams } from "next/navigation"
import { ArrowLeft, RefreshCcw, ShieldAlert } from "lucide-react"

import { ListingCreateForm } from "@/components/listings/listing-create-form"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Skeleton } from "@/components/ui/skeleton"
import { useMyListingDetail } from "@/features/listing-management/hooks"
import { getApiErrorMessage } from "@/lib/api-client"

export default function AccountListingEditPage() {
  const params = useParams<{ id: string }>()
  const listingId = Number(params.id)
  const listingQuery = useMyListingDetail(listingId, Number.isFinite(listingId))

  if (!Number.isFinite(listingId) || listingId <= 0) {
    return <EditError message="Elan tapılmadı." />
  }

  if (listingQuery.isLoading) {
    return <EditSkeleton />
  }

  if (listingQuery.isError || !listingQuery.data) {
    return (
      <EditError
        message={toFriendlyEditLoadError(listingQuery.error)}
        onRetry={() => listingQuery.refetch()}
      />
    )
  }

  return (
    <ListingCreateForm
      mode="user"
      formMode="edit"
      initialListing={listingQuery.data}
    />
  )
}

function EditError({
  message,
  onRetry,
}: {
  message: string
  onRetry?: () => void
}) {
  return (
    <div className="mx-auto max-w-3xl">
      <Alert variant="destructive" className="bg-white">
        <ShieldAlert className="size-4" />
        <AlertTitle>Elan redaktəsi açılmadı</AlertTitle>
        <AlertDescription className="mt-2">{message}</AlertDescription>
        <div className="mt-4 flex flex-wrap gap-2">
          {onRetry ? (
            <Button variant="outline" className="bg-white" onClick={onRetry}>
              <RefreshCcw className="size-4" />
              Yenidən yoxla
            </Button>
          ) : null}
          <Button asChild variant="outline" className="bg-white">
            <Link href="/account/listings">
              <ArrowLeft className="size-4" />
              Elanlarıma qayıt
            </Link>
          </Button>
        </div>
      </Alert>
    </div>
  )
}

function EditSkeleton() {
  return (
    <div className="mx-auto max-w-5xl space-y-5">
      <Skeleton className="h-32 rounded-lg" />
      <Skeleton className="h-72 rounded-lg" />
      <Skeleton className="h-48 rounded-lg" />
      <Skeleton className="h-64 rounded-lg" />
    </div>
  )
}

function toFriendlyEditLoadError(error: unknown) {
  const message = getApiErrorMessage(error)

  if (/owner|permission|icaz/i.test(message)) {
    return "Bu elanı redaktə etmək icazəniz yoxdur."
  }

  if (/not found|tap/i.test(message)) {
    return "Elan tapılmadı."
  }

  if (/network|server|əlaq/i.test(message)) {
    return "Serverlə əlaqə alınmadı."
  }

  return "Elan tapılmadı."
}
