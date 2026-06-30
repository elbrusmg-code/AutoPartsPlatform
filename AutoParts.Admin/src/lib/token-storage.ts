const accessTokenChangedEvent = "autoparts.admin.accessTokenChanged"

const legacyKeys = [
  "autoparts.admin.accessToken",
  "autoparts_auth",
  "accessToken",
  "refreshToken",
  "token",
  "jwt",
]

const legacyCookies = [
  "autoparts_admin_access_token",
]

function canUseStorage() {
  return typeof window !== "undefined" && typeof window.localStorage !== "undefined"
}

export function getAccessToken() {
  return null
}

export function setAccessToken() {
  clearLegacyTokenStorage()
  dispatchAuthChanged()
}

export function clearAccessToken() {
  clearLegacyTokenStorage()
  dispatchAuthChanged()
}

export function clearLegacyTokenStorage() {
  if (canUseStorage()) {
    for (const key of legacyKeys) {
      window.localStorage.removeItem(key)
      window.sessionStorage?.removeItem(key)
    }
  }

  if (typeof document !== "undefined") {
    for (const cookie of legacyCookies) {
      document.cookie = `${cookie}=; path=/; max-age=0; SameSite=Lax`
    }
  }
}

export function subscribeToAccessTokenChanges(callback: () => void) {
  if (!canUseStorage()) {
    return () => {}
  }

  const handleStorage = (event: StorageEvent) => {
    if (!event.key || legacyKeys.includes(event.key)) {
      callback()
    }
  }

  window.addEventListener("storage", handleStorage)
  window.addEventListener(accessTokenChangedEvent, callback)

  return () => {
    window.removeEventListener("storage", handleStorage)
    window.removeEventListener(accessTokenChangedEvent, callback)
  }
}

function dispatchAuthChanged() {
  if (typeof window !== "undefined") {
    window.dispatchEvent(new Event(accessTokenChangedEvent))
  }
}
