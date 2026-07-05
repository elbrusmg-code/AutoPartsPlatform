const developmentApiBaseUrl = "http://localhost:5000"

function trimTrailingSlash(value: string) {
  return value.replace(/\/$/, "")
}

export function getApiBaseUrl() {
  const configured = process.env.NEXT_PUBLIC_API_BASE_URL?.trim()

  if (configured) {
    return trimTrailingSlash(configured)
  }

  return process.env.NODE_ENV === "production" ? "" : developmentApiBaseUrl
}

export function getSignalRBaseUrl() {
  const configured = process.env.NEXT_PUBLIC_SIGNALR_BASE_URL?.trim()

  if (configured) {
    return trimTrailingSlash(configured)
  }

  return getApiBaseUrl()
}

export function resolveApiAssetUrl(value?: string | null) {
  if (!value) {
    return null
  }

  if (value.startsWith("http://") || value.startsWith("https://")) {
    return value
  }

  const normalizedPath = value.startsWith("/") ? value : `/${value}`
  const baseUrl = getApiBaseUrl()

  return baseUrl ? `${baseUrl}${normalizedPath}` : normalizedPath
}
