"use client"

import { useParams } from "next/navigation"

import { MessagingDetailPage } from "@/components/messaging/message-detail-page"

export default function AccountMessageDetailPage() {
  const params = useParams<{ id: string }>()
  const conversationId = Number(params?.id)

  return (
    <MessagingDetailPage
      conversationId={conversationId}
      basePath="/account/messages"
      backHref="/account/messages"
    />
  )
}
