import type { UiLanguage } from "./types"

export const defaultLanguage: UiLanguage = "az"
export const supportedLanguages = ["az", "ru", "en"] as const
export const languageStorageKey = "autoparts.ui.language"

export const languageLabels: Record<UiLanguage, string> = {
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

