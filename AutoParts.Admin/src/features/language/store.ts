"use client"

import {
  defaultLanguage,
  isSupportedLanguage,
  languageStorageKey,
} from "./constants"
import type { UiLanguage } from "./types"

const listeners = new Set<() => void>()
let currentLanguage: UiLanguage = defaultLanguage
let initialized = false

export function getLanguageSnapshot() {
  initializeLanguage()
  return currentLanguage
}

export function subscribeToLanguage(listener: () => void) {
  listeners.add(listener)
  return () => listeners.delete(listener)
}

export function setCurrentLanguage(language: UiLanguage) {
  if (currentLanguage === language) {
    return
  }

  currentLanguage = language

  if (typeof window !== "undefined") {
    window.localStorage.setItem(languageStorageKey, language)
  }

  listeners.forEach((listener) => listener())
}

export function initializeLanguageFromUrl() {
  if (typeof window === "undefined") {
    return
  }

  initializeLanguage()

  const requested = new URLSearchParams(window.location.search).get("lang")
  if (isSupportedLanguage(requested)) {
    setCurrentLanguage(requested.toLowerCase() as UiLanguage)
  }
}

function initializeLanguage() {
  if (initialized || typeof window === "undefined") {
    return
  }

  initialized = true
  const stored = window.localStorage.getItem(languageStorageKey)
  if (isSupportedLanguage(stored)) {
    currentLanguage = stored.toLowerCase() as UiLanguage
  }
}

