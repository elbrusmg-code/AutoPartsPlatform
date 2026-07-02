"use client"

import { useEffect, useRef } from "react"

import { MessageBubble } from "@/components/messaging/message-bubble"
import { Skeleton } from "@/components/ui/skeleton"
import type { MessageItem } from "@/features/messaging/types"

export function MessageThread({
  messages,
  currentUserId,
  isLoading,
}: {
  messages?: MessageItem[]
  currentUserId?: number
  isLoading?: boolean
}) {
  const endRef = useRef<HTMLDivElement | null>(null)

  useEffect(() => {
    endRef.current?.scrollIntoView({ block: "end" })
  }, [messages?.length])

  if (isLoading) {
    return (
      <div className="grid gap-3">
        <Skeleton className="h-16 w-4/5 rounded-lg" />
        <Skeleton className="ml-auto h-20 w-3/4 rounded-lg" />
        <Skeleton className="h-14 w-2/3 rounded-lg" />
      </div>
    )
  }

  if (!messages?.length) {
    return (
      <div className="flex min-h-48 items-center justify-center rounded-lg border border-dashed border-slate-300 bg-slate-50 p-6 text-center text-sm text-slate-600">
        Ilk mesaji yazaraq sohbeti basladin.
      </div>
    )
  }

  return (
    <div className="grid gap-3">
      {messages.map((message) => (
        <MessageBubble
          key={message.id}
          message={message}
          isMine={Boolean(currentUserId && message.senderUserId === currentUserId)}
        />
      ))}
      <div ref={endRef} />
    </div>
  )
}
