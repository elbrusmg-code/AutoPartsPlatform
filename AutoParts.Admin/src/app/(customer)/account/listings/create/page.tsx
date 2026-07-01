"use client"

import { ListingCreateForm } from "@/components/listings/listing-create-form"
import { Skeleton } from "@/components/ui/skeleton"
import { useCurrentUser } from "@/features/public-auth/hooks"

export default function AccountListingCreatePage() {
  const currentUserQuery = useCurrentUser(true)

  if (currentUserQuery.isLoading || !currentUserQuery.data) {
    return (
      <div className="mx-auto max-w-5xl space-y-5">
        <Skeleton className="h-32 rounded-lg" />
        <Skeleton className="h-72 rounded-lg" />
      </div>
    )
  }

  return <ListingCreateForm mode="user" currentUser={currentUserQuery.data} />
}
