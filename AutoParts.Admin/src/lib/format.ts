export function formatDate(value?: string | null): string {
  if (!value) {
    return "-"
  }

  return new Intl.DateTimeFormat("az-AZ", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(value))
}

export function formatMoney(
  amount?: number | null,
  currencyCode?: string | null
): string {
  if (typeof amount !== "number") {
    return "-"
  }

  return new Intl.NumberFormat("az-AZ", {
    style: "currency",
    currency: currencyCode || "AZN",
    maximumFractionDigits: 2,
  }).format(amount)
}
