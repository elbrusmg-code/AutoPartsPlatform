export function formatDate(value?: string | null): string {
  if (!value) {
    return "-"
  }

  const date = new Date(value)

  if (Number.isNaN(date.getTime())) {
    return "-"
  }

  return new Intl.DateTimeFormat("az-AZ", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(date)
}

// Compact date (no time) for dense marketplace cards.
export function formatShortDate(value?: string | null): string {
  if (!value) {
    return "-"
  }

  const date = new Date(value)

  if (Number.isNaN(date.getTime())) {
    return "-"
  }

  return new Intl.DateTimeFormat("az-AZ", { dateStyle: "medium" }).format(date)
}

export function formatMoney(
  amount?: number | null,
  currencyCode?: string | null
): string {
  if (typeof amount !== "number" || Number.isNaN(amount)) {
    return "-"
  }

  try {
    return new Intl.NumberFormat("az-AZ", {
      style: "currency",
      currency: currencyCode || "AZN",
      maximumFractionDigits: 2,
    }).format(amount)
  } catch {
    return `${amount.toFixed(2)} ${currencyCode || "AZN"}`
  }
}

export function formatBoolean(value?: boolean | null): string {
  if (typeof value !== "boolean") {
    return "-"
  }

  return value ? "Bəli" : "Xeyr"
}

export function truncateText(value?: string | null, maxLength = 80): string {
  if (!value) {
    return "-"
  }

  const trimmed = value.trim()

  if (trimmed.length <= maxLength) {
    return trimmed
  }

  return `${trimmed.slice(0, Math.max(0, maxLength - 1)).trimEnd()}…`
}
