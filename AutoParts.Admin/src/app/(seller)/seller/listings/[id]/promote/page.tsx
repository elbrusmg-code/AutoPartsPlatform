"use client"

import { useParams } from "next/navigation"

import { ListingPromotePanel } from "@/components/listings/listing-promote-panel"

export default function SellerListingPromotePage() {
  const params = useParams<{ id: string }>()
  const listingId = Number(params.id)

  return (
    <ListingPromotePanel
      listingId={listingId}
      backHref="/seller/listings"
      successHref="/seller/listings"
    />
  )
}
