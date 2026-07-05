import type { UiLanguage } from "./types"

export const supportedLanguages = ["az", "ru", "en"] as const
export const languageStorageKey = "autoparts.ui.language"

const configuredDefaultLanguage = process.env.NEXT_PUBLIC_DEFAULT_LANGUAGE
export const defaultLanguage: UiLanguage = isSupportedLanguage(configuredDefaultLanguage)
  ? configuredDefaultLanguage
  : "az"

export const languageLabels: Record<UiLanguage, string> = {
  az: "Az\u0259rbaycan",
  ru: "\u0420\u0443\u0441\u0441\u043a\u0438\u0439",
  en: "English",
}

export const compactLanguageLabels: Record<UiLanguage, string> = {
  az: "AZ",
  ru: "RU",
  en: "EN",
}

export function isSupportedLanguage(value: unknown): value is UiLanguage {
  return (
    typeof value === "string" &&
    supportedLanguages.includes(value.toLowerCase() as UiLanguage)
  )
}
