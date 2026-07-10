"use client"

import Link from "next/link"
import { Archive, ArchiveRestore, MessageCircle } from "lucide-react"

import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import type { ConversationSummary } from "@/features/messaging/types"
import { formatDate, truncateText } from "@/lib/format"
import { cn } from "@/lib/utils"

export function ConversationCard({
  conversation,
  href,
  active = false,
  archiveMode = false,
  isMutating = false,
  onArchiveToggle,
}: {
  conversation: ConversationSummary
  href: string
  active?: boolean
  archiveMode?: boolean
  isMutating?: boolean
  onArchiveToggle?: (conversation: ConversationSummary) => void
}) {
  const title = conversation.listingTitle || `Sohbet #${conversation.id}`
  const lastMessage = conversation.lastMessage?.body || "Hele mesaj yoxdur."
  const unreadCount = conversation.unreadCount ?? 0

  return (
    <div
      className={cn(
        "block rounded-lg border bg-white p-4 shadow-sm transition hover:border-blue-200 hover:bg-blue-50/40",
        active ? "border-blue-300 ring-2 ring-blue-100" : "border-slate-200"
      )}
    >
      <div className="flex min-w-0 items-start gap-3">
        <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-blue-50 text-blue-700">
          <MessageCircle className="size-5" />
        </span>
        <div className="min-w-0 flex-1">
          <div className="flex min-w-0 items-start justify-between gap-3">
            <div className="min-w-0">
              <Link href={href} className="block min-w-0">
                <p className="truncate font-bold text-slate-950">{title}</p>
                <p className="mt-1 truncate text-sm text-slate-600">
                  {truncateText(lastMessage, 90)}
                </p>
              </Link>
            </div>
            {unreadCount > 0 ? (
              <Badge className="shrink-0 bg-blue-700 text-white">
                {unreadCount}
              </Badge>
            ) : null}
          </div>
          <div className="mt-3 flex flex-wrap items-center gap-2 text-xs text-slate-500">
            <span>{conversation.listingId ? "Elan sohbeti" : "Sohbet"}</span>
            <span>-</span>
            <span>{formatDate(conversation.updatedAt || conversation.createdAt)}</span>
          </div>
          {onArchiveToggle ? (
            <div className="mt-3">
              <Button
                type="button"
                variant="outline"
                size="sm"
                className="bg-white"
                disabled={isMutating}
                onClick={() => onArchiveToggle(conversation)}
              >
                {archiveMode ? (
                  <ArchiveRestore className="size-4" />
                ) : (
                  <Archive className="size-4" />
                )}
                {archiveMode ? "Arxivdən çıxar" : "Arxivlə"}
              </Button>
            </div>
          ) : null}
        </div>
      </div>
    </div>
  )
}
