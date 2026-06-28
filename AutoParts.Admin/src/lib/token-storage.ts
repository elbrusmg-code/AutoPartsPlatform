const accessTokenKey = "autoparts.admin.accessToken"
const accessTokenChangedEvent = "autoparts.admin.accessTokenChanged"

function canUseStorage() {
  return typeof window !== "undefined" && typeof window.localStorage !== "undefined"
}

export function getAccessToken() {
  if (!canUseStorage()) {
    return null
  }

  return window.localStorage.getItem(accessTokenKey)
}

export function setAccessToken(token: string) {
  if (!canUseStorage()) {
    return
  }

  window.localStorage.setItem(accessTokenKey, token)
  window.dispatchEvent(new Event(accessTokenChangedEvent))
}

export function clearAccessToken() {
  if (!canUseStorage()) {
    return
  }

  window.localStorage.removeItem(accessTokenKey)
  window.dispatchEvent(new Event(accessTokenChangedEvent))
}

export function subscribeToAccessTokenChanges(callback: () => void) {
  if (!canUseStorage()) {
    return () => {}
  }

  const handleStorage = (event: StorageEvent) => {
    if (event.key === accessTokenKey) {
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
