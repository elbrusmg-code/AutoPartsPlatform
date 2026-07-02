"use client"

import { useParams } from "next/navigation"

import { MessagingDetailPage } from "@/components/messaging/message-detail-page"

export default function SellerMessageDetailPage() {
  const params = useParams<{ id: string }>()
  const conversationId = Number(params?.id)

  return (
    <MessagingDetailPage
      conversationId={conversationId}
      basePath="/seller/messages"
      backHref="/seller/messages"
    />
  )
}
