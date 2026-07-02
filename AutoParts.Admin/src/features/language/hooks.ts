"use client"

import { useEffect, useSyncExternalStore } from "react"

import { defaultLanguage } from "./constants"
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

