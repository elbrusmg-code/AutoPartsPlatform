const accessTokenKey = "autoparts.admin.accessToken"
const accessTokenChangedEvent = "autoparts.admin.accessTokenChanged"
const accessTokenCookie = "autoparts_admin_access_token"

function canUseStorage() {
  return typeof window !== "undefined" && typeof window.localStorage !== "undefined"
}

export function getAccessToken() {
  if (!canUseStorage()) {
    return null
  }

  return window.localStorage.getItem(accessTokenKey) ?? getAccessTokenCookie()
}

export function setAccessToken(token: string) {
  if (!canUseStorage()) {
    return
  }

  window.localStorage.setItem(accessTokenKey, token)
  document.cookie = `${accessTokenCookie}=${encodeURIComponent(token)}; path=/; SameSite=Lax`
  window.dispatchEvent(new Event(accessTokenChangedEvent))
}

export function clearAccessToken() {
  if (!canUseStorage()) {
    return
  }

  window.localStorage.removeItem(accessTokenKey)
  document.cookie = `${accessTokenCookie}=; path=/; max-age=0; SameSite=Lax`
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

function getAccessTokenCookie() {
  if (typeof document === "undefined") {
    return null
  }

  const cookie = document.cookie
    .split("; ")
    .find((item) => item.startsWith(`${accessTokenCookie}=`))

  return cookie ? decodeURIComponent(cookie.split("=").slice(1).join("=")) : null
}
