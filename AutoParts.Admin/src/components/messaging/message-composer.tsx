"use client"

import { useRef, useState } from "react"
import { MapPin, Paperclip, Send, X } from "lucide-react"

import { Button } from "@/components/ui/button"
import { Textarea } from "@/components/ui/textarea"
import type { MessageAttachmentInput } from "@/features/messaging/types"

export function MessageComposer({
  disabled,
  isSending,
  isUploading,
  isSharingLocation,
  error,
  onSend,
  onUpload,
  onShareLocation,
}: {
  disabled?: boolean
  isSending?: boolean
  isUploading?: boolean
  isSharingLocation?: boolean
  error?: string | null
  onSend: (body: string, attachments: MessageAttachmentInput[]) => Promise<void>
  onUpload?: (files: File[]) => Promise<MessageAttachmentInput[]>
  onShareLocation?: () => Promise<void>
}) {
  const inputRef = useRef<HTMLInputElement | null>(null)
  const [body, setBody] = useState("")
  const [attachments, setAttachments] = useState<MessageAttachmentInput[]>([])

  const busy = disabled || isSending || isUploading || isSharingLocation

  async function handleSubmit() {
    const trimmed = body.trim()
    if (!trimmed && attachments.length === 0) {
      return
    }

    try {
      await onSend(trimmed, attachments)
    } catch {
      return
    }

    setBody("")
    setAttachments([])
  }

  async function handleFiles(files: FileList | null) {
    if (!files?.length || !onUpload) {
      return
    }

    const uploaded = await onUpload(Array.from(files))
    setAttachments((current) => [...current, ...uploaded])
    if (inputRef.current) {
      inputRef.current.value = ""
    }
  }

  return (
    <div className="rounded-lg border border-slate-200 bg-white p-3 shadow-sm">
      {attachments.length > 0 ? (
        <div className="mb-2 flex flex-wrap gap-2">
          {attachments.map((attachment, index) => (
            <span
              key={`${attachment.fileUrl}-${index}`}
              className="inline-flex max-w-full items-center gap-2 rounded-md bg-slate-100 px-2 py-1 text-xs font-medium text-slate-700"
            >
              <Paperclip className="size-3.5 shrink-0" />
              <span className="max-w-52 truncate">
                {attachment.fileName || attachment.fileUrl}
              </span>
              <button
                type="button"
                onClick={() =>
                  setAttachments((current) =>
                    current.filter((_, itemIndex) => itemIndex !== index)
                  )
                }
                className="text-slate-400 hover:text-slate-700"
                aria-label="Fayli sil"
              >
                <X className="size-3.5" />
              </button>
            </span>
          ))}
        </div>
      ) : null}
      <div className="flex items-end gap-2">
        <Textarea
          value={body}
          onChange={(event) => setBody(event.target.value)}
          onKeyDown={(event) => {
            if (event.key === "Enter" && !event.shiftKey) {
              event.preventDefault()
              void handleSubmit()
            }
          }}
          placeholder="Mesajinizi yazin..."
          className="max-h-40 min-h-12 resize-none border-slate-200 bg-slate-50"
          disabled={busy}
        />
        {onUpload ? (
          <>
            <input
              ref={inputRef}
              type="file"
              multiple
              className="hidden"
              onChange={(event) => void handleFiles(event.target.files)}
            />
            <Button
              type="button"
              variant="outline"
              size="icon-lg"
              className="h-12 w-12"
              onClick={() => inputRef.current?.click()}
              disabled={busy}
              title="Fayl elave et"
            >
              <Paperclip className="size-4" />
            </Button>
          </>
        ) : null}
        {onShareLocation ? (
          <Button
            type="button"
            variant="outline"
            className="hidden h-12 shrink-0 px-3 sm:inline-flex"
            onClick={() => void onShareLocation()}
            disabled={busy}
            title="Məkan paylaş"
          >
            <MapPin className="size-4" />
            Məkan paylaş
          </Button>
        ) : null}
        <Button
          type="button"
          className="h-12 w-12 bg-blue-700 text-white hover:bg-blue-800"
          size="icon-lg"
          onClick={() => void handleSubmit()}
          disabled={busy || (!body.trim() && attachments.length === 0)}
          title="Gonder"
        >
          <Send className="size-4" />
        </Button>
      </div>
      {onShareLocation ? (
        <Button
          type="button"
          variant="outline"
          className="mt-2 h-11 w-full sm:hidden"
          onClick={() => void onShareLocation()}
          disabled={busy}
        >
          <MapPin className="size-4" />
          Məkan paylaş
        </Button>
      ) : null}
      {error ? (
        <p className="mt-2 text-sm font-medium text-rose-600">{error}</p>
      ) : null}
    </div>
  )
}
