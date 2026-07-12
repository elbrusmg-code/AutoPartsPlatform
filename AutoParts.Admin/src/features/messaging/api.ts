import { apiClient, unwrapApiResponse } from "@/lib/api-client"

import type {
  ConversationDetail,
  ConversationSummary,
  MessageAttachmentInput,
  MessageAttachmentUploadResult,
  MessageItem,
  SendMessagePayload,
  StartListingConversationPayload,
  UnreadCount,
} from "./types"

export async function getConversations(
  params: { take?: number; archived?: boolean } = {}
) {
  const response = await apiClient.get<
    ConversationSummary[] | { data: ConversationSummary[] }
  >("/api/messaging/conversations", {
    params: { take: params.take ?? 50, archived: params.archived ?? false },
  })

  return unwrapApiResponse<ConversationSummary[]>(response.data) ?? []
}

export async function getConversationDetail(id: number) {
  const response = await apiClient.get<
    ConversationDetail | { data: ConversationDetail }
  >(`/api/messaging/conversations/${id}`)

  return unwrapApiResponse<ConversationDetail>(response.data)
}

export type ConversationMessagesParams = {
  take?: number
  beforeMessageId?: number
}

export async function getConversationMessages(
  id: number,
  params: ConversationMessagesParams = {}
) {
  const response = await apiClient.get<MessageItem[] | { data: MessageItem[] }>(
    `/api/messaging/conversations/${id}/messages`,
    {
      params: {
        take: params.take ?? 30,
        beforeMessageId: params.beforeMessageId,
      },
    }
  )

  return unwrapApiResponse<MessageItem[]>(response.data) ?? []
}

export async function sendMessage(
  conversationId: number,
  payload: SendMessagePayload
) {
  const response = await apiClient.post<MessageItem | { data: MessageItem }>(
    "/api/messaging/messages",
    {
      conversationId,
      body: payload.body?.trim(),
      attachments: payload.attachments ?? [],
    }
  )

  return unwrapApiResponse<MessageItem>(response.data)
}

export async function shareSellerLocation(conversationId: number) {
  const response = await apiClient.post<MessageItem | { data: MessageItem }>(
    `/api/messaging/conversations/${conversationId}/share-seller-location`,
    {}
  )

  return unwrapApiResponse<MessageItem>(response.data)
}

export async function markConversationRead(id: number) {
  const response = await apiClient.post<boolean | { data: boolean }>(
    `/api/messaging/conversations/${id}/read`,
    {}
  )

  return unwrapApiResponse<boolean>(response.data)
}

export async function archiveConversation(id: number) {
  const response = await apiClient.post<boolean | { data: boolean }>(
    `/api/messaging/conversations/${id}/archive`,
    {}
  )

  return unwrapApiResponse<boolean>(response.data)
}

export async function unarchiveConversation(id: number) {
  const response = await apiClient.post<boolean | { data: boolean }>(
    `/api/messaging/conversations/${id}/unarchive`,
    {}
  )

  return unwrapApiResponse<boolean>(response.data)
}

export async function getUnreadCount() {
  const response = await apiClient.get<UnreadCount | { data: UnreadCount }>(
    "/api/messaging/unread-count"
  )

  return unwrapApiResponse<UnreadCount>(response.data)
}

export async function startListingConversation(
  payload: StartListingConversationPayload
) {
  const response = await apiClient.post<
    ConversationDetail | { data: ConversationDetail }
  >("/api/messaging/conversations/listing", {
    listingId: payload.listingId,
    initialMessage: payload.initialMessage.trim(),
    attachments: payload.attachments ?? [],
  })

  return unwrapApiResponse<ConversationDetail>(response.data)
}

export async function uploadMessageAttachments(files: File[]) {
  const formData = new FormData()
  files.forEach((file) => formData.append("files", file))

  const response = await apiClient.post<
    MessageAttachmentUploadResult[] | { data: MessageAttachmentUploadResult[] }
  >("/api/uploads/message-attachments/many", formData, {
    headers: { "Content-Type": "multipart/form-data" },
  })

  return normalizeAttachmentUploads(
    unwrapApiResponse<MessageAttachmentUploadResult[]>(response.data) ?? []
  )
}

function normalizeAttachmentUploads(
  uploads: MessageAttachmentUploadResult[]
): MessageAttachmentInput[] {
  const normalized: MessageAttachmentInput[] = []

  for (const item of uploads) {
    const fileUrl = item.fileUrl || item.url

    if (fileUrl) {
      normalized.push({
        fileUrl,
        fileName: item.fileName || item.originalFileName,
        contentType: item.contentType,
        sizeBytes: item.sizeBytes,
      })
    }
  }

  return normalized
}
