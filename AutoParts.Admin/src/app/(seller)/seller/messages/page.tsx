"use client"

import { useMemo } from "react"
import { MessageCircle, RefreshCcw } from "lucide-react"
import { useQueryClient } from "@tanstack/react-query"

import { ConversationList } from "@/components/messaging/conversation-list"
import { Button } from "@/components/ui/button"
import { t } from "@/features/language/dictionary"
import { useCurrentLanguage } from "@/features/language/hooks"
import { useConversations, useMessagingRealtime, messagingKeys } from "@/features/messaging/hooks"
import { useCurrentUser } from "@/features/public-auth/hooks"

export default function SellerMessagesPage() {
  const queryClient = useQueryClient()
  const language = useCurrentLanguage()
  const currentUserQuery = useCurrentUser(true)
  const conversationsQuery = useConversations(50, Boolean(currentUserQuery.data))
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
  const realtime = useMessagingRealtime(Boolean(currentUserQuery.data), realtimeHandlers)

  return (
    <div className="mx-auto max-w-5xl space-y-5">
      <div className="flex flex-col gap-3 rounded-lg border border-slate-200 bg-white p-5 shadow-sm sm:flex-row sm:items-center sm:justify-between">
        <div>
          <p className="text-xs font-bold uppercase text-blue-700">Satici paneli</p>
          <h1 className="mt-1 text-2xl font-bold text-slate-950">{t("messages.title", language)}</h1>
          <p className="mt-1 text-sm text-slate-600">
            Alicilarla olan elan sohbetlerinizi buradan cavablandirin.
          </p>
        </div>
        <div className="flex items-center gap-2 text-sm text-slate-500">
          <MessageCircle className="size-4 text-blue-700" />
          {realtime.isConnected ? "Canli baglanti aktivdir" : "REST yenileme aktivdir"}
        </div>
      </div>

      {realtime.isLimited ? (
        <div className="rounded-lg border border-amber-200 bg-amber-50 p-3 text-sm text-amber-800">
          Canli mesajlasma qosulmadi. Mesajlar sehife yenilenmesi ve REST sorugulari ile isleyecek.
        </div>
      ) : null}

      <ConversationList
        conversations={conversationsQuery.data}
        basePath="/seller/messages"
        isLoading={conversationsQuery.isLoading}
        isError={conversationsQuery.isError}
        onRetry={() => conversationsQuery.refetch()}
      />

      <Button
        variant="outline"
        className="bg-white"
        onClick={() => conversationsQuery.refetch()}
      >
        <RefreshCcw className="size-4" />{t("common.retry", language)}</Button>
    </div>
  )
}
