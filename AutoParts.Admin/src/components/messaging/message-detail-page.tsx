"use client"

import { useEffect, useMemo, useState } from "react"
import Link from "next/link"
import { ArrowLeft, RefreshCcw } from "lucide-react"
import { useQueryClient } from "@tanstack/react-query"

import { ConversationContextCard } from "@/components/messaging/conversation-context-card"
import { ConversationList } from "@/components/messaging/conversation-list"
import { MessageComposer } from "@/components/messaging/message-composer"
import { MessageThread } from "@/components/messaging/message-thread"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { getConversationMessages } from "@/features/messaging/api"
import {
  messagingKeys,
  useConversationDetail,
  useConversationMessages,
  useConversations,
  useMarkConversationRead,
  useMessagingRealtime,
  useSendMessage,
  useShareSellerLocation,
  useUploadMessageAttachments,
} from "@/features/messaging/hooks"
import type {
  MessageAttachmentInput,
  MessageItem,
} from "@/features/messaging/types"
import { getApiErrorMessage } from "@/lib/api-client"
import { useCurrentUser } from "@/features/public-auth/hooks"

export function MessagingDetailPage({
  conversationId,
  basePath,
  backHref,
}: {
  conversationId: number
  basePath: string
  backHref: string
}) {
  const queryClient = useQueryClient()
  const currentUserQuery = useCurrentUser(true)
  const conversationsQuery = useConversations(50, Boolean(currentUserQuery.data))
  const detailQuery = useConversationDetail(conversationId, Boolean(currentUserQuery.data))
  const messagesQuery = useConversationMessages(conversationId, Boolean(currentUserQuery.data))
  const sendMutation = useSendMessage(conversationId)
  const shareLocationMutation = useShareSellerLocation(conversationId)
  const readMutation = useMarkConversationRead(conversationId)
  const uploadMutation = useUploadMessageAttachments()
  const [sendError, setSendError] = useState<string | null>(null)
  const [olderState, setOlderState] = useState<OlderMessagesState>({
    conversationId,
    messages: [],
    hasMore: true,
    error: null,
  })
  const [isLoadingOlder, setIsLoadingOlder] = useState(false)

  const realtimeHandlers = useMemo(
    () => ({
      onMessageSent: () => {
        void queryClient.invalidateQueries({ queryKey: messagingKeys.all })
      },
      onConversationRead: () => {
        void queryClient.invalidateQueries({ queryKey: messagingKeys.all })
      },
      onUnreadCountChanged: () => {
        void queryClient.invalidateQueries({ queryKey: messagingKeys.unread })
      },
    }),
    [queryClient]
  )

  const realtime = useMessagingRealtime(
    Boolean(currentUserQuery.data),
    realtimeHandlers,
    conversationId
  )

  useEffect(() => {
    if (conversationId > 0 && detailQuery.isSuccess) {
      readMutation.mutate()
    }
    // Mark-read is an open-once side effect for this route.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [conversationId, detailQuery.isSuccess])

  const conversation = detailQuery.data
  const currentOlderState =
    olderState.conversationId === conversationId
      ? olderState
      : { conversationId, messages: [], hasMore: true, error: null }
  const messages = useMemo(() => {
    const latestMessages = messagesQuery.data ?? conversation?.messages ?? []
    return mergeMessages([...currentOlderState.messages, ...latestMessages])
  }, [conversation?.messages, currentOlderState.messages, messagesQuery.data])

  async function handleLoadOlder() {
    const firstMessage = messages[0]
    if (!firstMessage?.id || isLoadingOlder || !currentOlderState.hasMore) {
      return
    }

    setIsLoadingOlder(true)
    setOlderState((current) => ({
      conversationId,
      messages: current.conversationId === conversationId ? current.messages : [],
      hasMore: current.conversationId === conversationId ? current.hasMore : true,
      error: null,
    }))

    try {
      const older = await getConversationMessages(conversationId, {
        take: 30,
        beforeMessageId: firstMessage.id,
      })

      setOlderState((current) => ({
        conversationId,
        messages: mergeMessages([
          ...older,
          ...(current.conversationId === conversationId ? current.messages : []),
        ]),
        hasMore: older.length >= 30,
        error: null,
      }))
    } catch {
      setOlderState((current) => ({
        conversationId,
        messages: current.conversationId === conversationId ? current.messages : [],
        hasMore: current.conversationId === conversationId ? current.hasMore : true,
        error: "Kohne mesajlar yuklenmedi. Yeniden cehd edin.",
      }))
    } finally {
      setIsLoadingOlder(false)
    }
  }

  async function handleSend(
    body: string,
    attachments: MessageAttachmentInput[]
  ) {
    setSendError(null)
    try {
      await sendMutation.mutateAsync({ body, attachments })
    } catch (error) {
      setSendError(getApiErrorMessage(error) || "Mesaj göndərilmədi. Yenidən cəhd edin.")
      throw error
    }
  }

  async function handleUpload(files: File[]) {
    try {
      return await uploadMutation.mutateAsync(files)
    } catch {
      setSendError("Fayl yuklenmedi. Yeniden cehd edin.")
      return []
    }
  }

  async function handleShareLocation() {
    setSendError(null)
    try {
      await shareLocationMutation.mutateAsync()
    } catch (error) {
      setSendError(getApiErrorMessage(error) || "Məkan göndərilmədi. Yenidən cəhd edin.")
    }
  }

  if (detailQuery.isError || !Number.isFinite(conversationId) || conversationId <= 0) {
    return <ConversationError backHref={backHref} />
  }

  return (
    <div className="grid min-h-[calc(100vh-7rem)] gap-4 xl:grid-cols-[360px_minmax(0,1fr)]">
      <aside className="hidden min-w-0 xl:block">
        <ConversationList
          conversations={conversationsQuery.data}
          basePath={basePath}
          activeId={conversationId}
          isLoading={conversationsQuery.isLoading}
          isError={conversationsQuery.isError}
          onRetry={() => conversationsQuery.refetch()}
        />
      </aside>

      <section className="flex min-w-0 flex-col gap-3 rounded-lg border border-slate-200 bg-white p-3 shadow-sm sm:p-4">
        <div className="flex flex-col gap-3 border-b border-slate-100 pb-3 sm:flex-row sm:items-start sm:justify-between">
          <div className="min-w-0">
            <Button asChild variant="ghost" className="mb-2 px-0 text-slate-600">
              <Link href={backHref}>
                <ArrowLeft className="size-4" />
                Mesajlara qayit
              </Link>
            </Button>
            <h1 className="truncate text-xl font-bold text-slate-950">
              {conversation?.listingTitle || `Sohbet #${conversationId}`}
            </h1>
            <p className="mt-1 text-sm text-slate-500">
              {realtime.isConnected ? "Canli mesajlasma aktivdir" : "REST yenileme aktivdir"}
            </p>
          </div>
          <Button
            variant="outline"
            className="bg-white"
            onClick={() => {
              void detailQuery.refetch()
              void messagesQuery.refetch()
            }}
          >
            <RefreshCcw className="size-4" />
            Yenile
          </Button>
        </div>

        <ConversationContextCard conversation={conversation} />

        {realtime.isLimited ? (
          <div className="rounded-lg border border-amber-200 bg-amber-50 p-3 text-sm text-amber-800">
            Canli baglanti alinmadi; mesajlar REST sorugulari ile yenilenecek.
          </div>
        ) : null}

        <div className="min-h-0 flex-1 overflow-y-auto rounded-lg bg-slate-50 p-3">
          {messages.length > 0 ? (
            <div className="mb-3 flex flex-col items-center gap-2">
              <Button
                variant="outline"
                size="sm"
                className="bg-white"
                disabled={!currentOlderState.hasMore || isLoadingOlder}
                onClick={handleLoadOlder}
              >
                {isLoadingOlder
                  ? "Yuklenir..."
                  : currentOlderState.hasMore
                    ? "Kohne mesajlari yukle"
                    : "Daha kohne mesaj yoxdur"}
              </Button>
              {currentOlderState.error ? (
                <p className="text-xs text-red-600">{currentOlderState.error}</p>
              ) : null}
            </div>
          ) : null}
          <MessageThread
            messages={messages}
            currentUserId={currentUserQuery.data?.id}
            isLoading={messagesQuery.isLoading || detailQuery.isLoading}
          />
        </div>

        <MessageComposer
          isSending={sendMutation.isPending}
          isUploading={uploadMutation.isPending}
          isSharingLocation={shareLocationMutation.isPending}
          error={sendError}
          onSend={handleSend}
          onUpload={handleUpload}
          onShareLocation={
            basePath === "/seller/messages" ? handleShareLocation : undefined
          }
        />
      </section>
    </div>
  )
}

type OlderMessagesState = {
  conversationId: number
  messages: MessageItem[]
  hasMore: boolean
  error: string | null
}

function mergeMessages(messages: MessageItem[]) {
  const byId = new Map<number, MessageItem>()
  for (const message of messages) {
    if (typeof message.id === "number") {
      byId.set(message.id, message)
    }
  }

  return Array.from(byId.values()).sort((left, right) => {
    const leftTime = Date.parse(left.createdAt ?? "")
    const rightTime = Date.parse(right.createdAt ?? "")

    if (Number.isFinite(leftTime) && Number.isFinite(rightTime) && leftTime !== rightTime) {
      return leftTime - rightTime
    }

    return (left.id ?? 0) - (right.id ?? 0)
  })
}

function ConversationError({ backHref }: { backHref: string }) {
  return (
    <div className="mx-auto max-w-3xl">
      <Alert variant="destructive" className="bg-white">
        <AlertTitle>Sohbet tapilmadi.</AlertTitle>
        <AlertDescription className="mt-2">
          Bu sohbete giris icazeniz yoxdur ve ya sohbet movcud deyil.
        </AlertDescription>
        <Button asChild className="mt-4 bg-blue-700 text-white hover:bg-blue-800">
          <Link href={backHref}>
            <ArrowLeft className="size-4" />
            Mesajlara qayit
          </Link>
        </Button>
      </Alert>
    </div>
  )
}
