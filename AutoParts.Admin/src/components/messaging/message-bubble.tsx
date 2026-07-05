"use client"

import { Paperclip } from "lucide-react"

import type { MessageItem } from "@/features/messaging/types"
import { formatDate } from "@/lib/format"
import { cn } from "@/lib/utils"
import { getApiBaseUrl } from "@/lib/runtime-config"

export function MessageBubble({
  message,
  isMine,
}: {
  message: MessageItem
  isMine?: boolean
}) {
  const attachments = message.attachments ?? []

  return (
    <div className={cn("flex", isMine ? "justify-end" : "justify-start")}>
      <div
        className={cn(
          "max-w-[min(82%,42rem)] rounded-lg px-3 py-2 shadow-sm",
          isMine
            ? "bg-blue-700 text-white"
            : "border border-slate-200 bg-white text-slate-900"
        )}
      >
        {message.body ? (
          <p className="whitespace-pre-wrap break-words text-sm leading-6">
            {message.body}
          </p>
        ) : null}
        {attachments.length > 0 ? (
          <div className="mt-2 grid gap-2">
            {attachments.map((attachment, index) => (
              <a
                key={attachment.id ?? `${attachment.fileUrl}-${index}`}
                href={resolveFileUrl(attachment.fileUrl)}
                target="_blank"
                rel="noreferrer"
                className={cn(
                  "flex min-w-0 items-center gap-2 rounded-md px-2 py-1.5 text-xs",
                  isMine ? "bg-white/15 text-white" : "bg-slate-50 text-slate-700"
                )}
              >
                <Paperclip className="size-3.5 shrink-0" />
                <span className="truncate">
                  {attachment.fileName || attachment.fileUrl || "Fayl"}
                </span>
              </a>
            ))}
          </div>
        ) : null}
        <p
          className={cn(
            "mt-1 text-[11px]",
            isMine ? "text-blue-100" : "text-slate-400"
          )}
        >
          {formatDate(message.createdAt)}
        </p>
      </div>
    </div>
  )
}

function resolveFileUrl(value?: string | null) {
  if (!value) {
    return "#"
  }

  if (/^https?:\/\//i.test(value)) {
    return value
  }

  const baseUrl = getApiBaseUrl()
  return `${baseUrl.replace(/\/$/, "")}/${value.replace(/^\//, "")}`
}
