export type AdminPlatformSetting = { key: string; value?: string | null; valueType: string; group: string; isPublic: boolean; description?: string | null; updatedAt?: string | null }
export type AdminPlatformSettingGroup = { group: string; settings: AdminPlatformSetting[] }
export type AdminPlatformSettings = { groups: AdminPlatformSettingGroup[] }
export type UpdatePlatformSettingsRequest = { settings: { key: string; value: string | null }[] }
