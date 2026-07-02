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

export type DictionaryKey =
  | "nav.listings"
  | "nav.requests"
  | "nav.sellers"
  | "nav.createListing"
  | "nav.createRequest"
  | "nav.login"
  | "nav.register"
  | "nav.account"
  | "nav.storeDashboard"
  | "search.placeholder"
  | "search.filters"
  | "common.viewDetails"
  | "common.sendOffer"
  | "common.create"
  | "common.cancel"
  | "common.loading"
  | "common.empty"

