export type ConversationParticipant = {
  userId: number
  lastReadAt?: string | null
}

export type MessageAttachment = {
  id?: number
  fileUrl?: string | null
  fileName?: string | null
  contentType?: string | null
  sizeBytes?: number | null
}

export type MessageItem = {
  id: number
  conversationId: number
  senderUserId?: number | null
  body?: string | null
  messageType?: string | null
  deliveredAt?: string | null
  readAt?: string | null
  createdAt?: string | null
  attachments?: MessageAttachment[]
}

export type ConversationSummary = {
  id: number
  listingId?: number | null
  listingTitle?: string | null
  listingSlug?: string | null
  listingImageUrl?: string | null
  statusCode?: string | null
  lastMessage?: MessageItem | null
  unreadCount?: number | null
  isArchived?: boolean
  createdAt?: string | null
  updatedAt?: string | null
  participants?: ConversationParticipant[]
}

export type ConversationDetail = ConversationSummary & {
  messages?: MessageItem[]
}

export type SendMessagePayload = {
  body?: string
  attachments?: MessageAttachmentInput[]
}

export type MessageAttachmentInput = {
  fileUrl: string
  fileName?: string | null
  contentType?: string | null
  sizeBytes?: number | null
}

export type StartListingConversationPayload = {
  listingId: number
  initialMessage: string
  attachments?: MessageAttachmentInput[]
}

export type UnreadCount = {
  userId?: number
  count?: number
  unreadCount?: number
}

export type MessageAttachmentUploadResult = {
  url?: string | null
  fileUrl?: string | null
  fileName?: string | null
  originalFileName?: string | null
  contentType?: string | null
  sizeBytes?: number | null
}

export type MessagingRealtimeMessagePayload = {
  conversationId?: number
  senderUserId?: number
  receiverUserId?: number | null
  message?: MessageItem
}

export type MessagingRealtimeReadPayload = {
  conversationId?: number
  userId?: number
  readAtUtc?: string
}

export type MessagingRealtimeUnreadPayload = {
  userId?: number
  unreadCount?: number
}
