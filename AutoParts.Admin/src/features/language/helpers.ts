import { defaultLanguage, isSupportedLanguage } from "./constants"
import type { TranslatableName, TranslationMap, UiLanguage } from "./types"

export function getLocalizedName(
  item: TranslatableName | null | undefined,
  language: UiLanguage
) {
  if (!item) {
    return ""
  }

  const translations = normalizeTranslations(item.nameTranslations)
  return (
    translations[language]?.trim() ||
    translations[defaultLanguage]?.trim() ||
    item.displayName?.trim() ||
    item.name?.trim() ||
    ""
  )
}

function normalizeTranslations(
  value: TranslatableName["nameTranslations"]
): TranslationMap {
  if (!value) {
    return {}
  }

  if (Array.isArray(value)) {
    return value.reduce<TranslationMap>((result, item) => {
      const code = item.languageCode || item.code
      const translated = item.value || item.name
      if (isSupportedLanguage(code) && translated) {
        result[code.toLowerCase() as UiLanguage] = translated
      }
      return result
    }, {})
  }

  return value
}

