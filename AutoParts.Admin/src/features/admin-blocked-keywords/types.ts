export type BlockedKeyword = {
  id: number
  keyword: string
  scopeCode?: string | null
  isActive: boolean
  createdAt: string
}

export type SaveBlockedKeywordRequest = {
  keyword: string
  scopeCode?: string | null
  isActive: boolean
}
