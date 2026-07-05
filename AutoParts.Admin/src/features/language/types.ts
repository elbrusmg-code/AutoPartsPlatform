export type UiLanguage = "az" | "ru" | "en"

export type TranslationMap = Partial<Record<UiLanguage, string>> &
  Record<string, string | undefined>

export type TranslatableName = {
  name?: string | null
  displayName?: string | null
  nameTranslations?: TranslationMap | Array<{
    languageCode?: string | null
    code?: string | null
    value?: string | null
    name?: string | null
  }> | null
}

export type DictionaryKey = string
