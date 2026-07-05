"use client"

import { useEffect, useSyncExternalStore } from "react"

import { defaultLanguage } from "./constants"
import { t } from "./dictionary"
import {
  getLanguageSnapshot,
  initializeLanguageFromUrl,
  setCurrentLanguage,
  subscribeToLanguage,
} from "./store"

export function useCurrentLanguage() {
  const language = useSyncExternalStore(
    subscribeToLanguage,
    getLanguageSnapshot,
    () => defaultLanguage
  )

  useEffect(() => {
    initializeLanguageFromUrl()
  }, [])

  return language
}

export function useSetLanguage() {
  return setCurrentLanguage
}

export function useTranslation() {
  const language = useCurrentLanguage()

  return {
    language,
    t: (key: string, values?: Record<string, string | number>) =>
      t(key, language, values),
  }
}
