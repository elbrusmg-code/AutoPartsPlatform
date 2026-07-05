"use client"

import Link from "next/link"
import { ExternalLink, PackageSearch } from "lucide-react"

import { Button } from "@/components/ui/button"
import type { ConversationSummary } from "@/features/messaging/types"
import { cn } from "@/lib/utils"
import { getApiBaseUrl } from "@/lib/runtime-config"

export function ConversationContextCard({
  conversation,
  compact = false,
}: {
  conversation?: ConversationSummary | null
  compact?: boolean
}) {
  if (!conversation?.listingId) {
    return (
      <div className="rounded-lg border border-slate-200 bg-slate-50 p-3 text-sm text-slate-600">
        Bu sohbet ucun elave kontekst yoxdur.
      </div>
    )
  }

  const title = conversation.listingTitle || `Elan #${conversation.listingId}`
  const href = conversation.listingSlug
    ? `/listings/${conversation.listingSlug}`
    : `/listings/${conversation.listingId}`

  return (
    <div
      className={cn(
        "flex min-w-0 items-center gap-3 rounded-lg border border-slate-200 bg-slate-50 p-3",
        compact && "p-2"
      )}
    >
      <div className="flex size-10 shrink-0 items-center justify-center overflow-hidden rounded-lg bg-white text-blue-700 ring-1 ring-slate-200">
        {conversation.listingImageUrl ? (
          <span
            className="size-full bg-cover bg-center"
            style={{
              backgroundImage: `url("${resolveImageUrl(conversation.listingImageUrl)}")`,
            }}
            aria-label={title}
          />
        ) : (
          <PackageSearch className="size-5" />
        )}
      </div>
      <div className="min-w-0 flex-1">
        <p className="text-xs font-bold uppercase text-blue-700">Elan</p>
        <p className="truncate text-sm font-semibold text-slate-950">{title}</p>
      </div>
      <Button asChild variant="outline" size="sm" className="shrink-0 bg-white">
        <Link href={href}>
          <ExternalLink className="size-3.5" />
          Bax
        </Link>
      </Button>
    </div>
  )
}

function resolveImageUrl(value?: string | null) {
  if (!value) {
    return ""
  }

  if (/^https?:\/\//i.test(value)) {
    return value
  }

  const baseUrl = getApiBaseUrl()
  return `${baseUrl.replace(/\/$/, "")}/${value.replace(/^\//, "")}`
}
