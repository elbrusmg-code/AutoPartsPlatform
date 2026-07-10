"use client"

import { RefreshCcw } from "lucide-react"

import { ConversationCard } from "@/components/messaging/conversation-card"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Skeleton } from "@/components/ui/skeleton"
import type { ConversationSummary } from "@/features/messaging/types"

export function ConversationList({
  conversations,
  basePath,
  activeId,
  isLoading,
  isError,
  onRetry,
  archiveMode = false,
  isMutatingId,
  onArchiveToggle,
}: {
  conversations?: ConversationSummary[]
  basePath: string
  activeId?: number
  isLoading?: boolean
  isError?: boolean
  onRetry?: () => void
  archiveMode?: boolean
  isMutatingId?: number
  onArchiveToggle?: (conversation: ConversationSummary) => void
}) {
  if (isLoading) {
    return (
      <div className="grid gap-3">
        {Array.from({ length: 4 }).map((_, index) => (
          <Skeleton key={index} className="h-28 rounded-lg" />
        ))}
      </div>
    )
  }

  if (isError) {
    return (
      <Alert variant="destructive" className="bg-white">
        <AlertTitle>Mesajlar yuklenmedi.</AlertTitle>
        <AlertDescription className="mt-2">
          Sohbetleri yeniden yuklemeyi yoxlayin.
        </AlertDescription>
        {onRetry ? (
          <Button variant="outline" className="mt-4 bg-white" onClick={onRetry}>
            <RefreshCcw className="size-4" />
            Yeniden cehd et
          </Button>
        ) : null}
      </Alert>
    )
  }

  if (!conversations?.length) {
    return (
      <div className="rounded-lg border border-dashed border-slate-300 bg-slate-50 p-8 text-center">
        <h2 className="text-lg font-bold text-slate-950">Hele sohbet yoxdur.</h2>
        <p className="mx-auto mt-2 max-w-md text-sm leading-6 text-slate-600">
          Elan sehifesinden mesaj yazanda sohbet burada gorunecek.
        </p>
      </div>
    )
  }

  return (
    <div className="grid gap-3">
      {conversations.map((conversation) => (
        <ConversationCard
          key={conversation.id}
          conversation={conversation}
          href={`${basePath}/${conversation.id}`}
          active={conversation.id === activeId}
          archiveMode={archiveMode}
          isMutating={isMutatingId === conversation.id}
          onArchiveToggle={onArchiveToggle}
        />
      ))}
    </div>
  )
}
