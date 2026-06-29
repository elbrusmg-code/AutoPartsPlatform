export type AdminSetting = {
  id?: number
  key: string
  value?: string | null
  type?: string | null
  valueType?: string | null
  group?: string | null
  groupName?: string | null
  description?: string | null
  isPublic?: boolean
  updatedAt?: string | null
}

export type UpdateSettingRequest = {
  value: string
}
