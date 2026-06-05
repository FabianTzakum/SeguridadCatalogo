export function formatDate(value, locale = "es-MX") {
  if (!value) {
    return ""
  }

  const date = new Date(value)

  if (Number.isNaN(date.getTime())) {
    return ""
  }

  return new Intl.DateTimeFormat(locale, {
    day: "2-digit",
    month: "long",
    year: "numeric"
  }).format(date)
}

export function formatShortDate(value, locale = "es-MX") {
  if (!value) {
    return ""
  }

  const date = new Date(value)

  if (Number.isNaN(date.getTime())) {
    return ""
  }

  return new Intl.DateTimeFormat(locale, {
    day: "2-digit",
    month: "2-digit",
    year: "numeric"
  }).format(date)
}

export function formatNumber(value, locale = "es-MX") {
  const number = Number(value || 0)

  return new Intl.NumberFormat(locale).format(number)
}

export function formatCurrency(value, locale = "es-MX", currency = "MXN") {
  const number = Number(value || 0)

  return new Intl.NumberFormat(locale, {
    style: "currency",
    currency
  }).format(number)
}

export function formatPercent(value, locale = "es-MX") {
  const number = Number(value || 0)

  return new Intl.NumberFormat(locale, {
    style: "percent",
    maximumFractionDigits: 2
  }).format(number)
}

export function normalizeText(value) {
  return String(value || "").trim()
}

export function truncateText(value, maxLength = 120) {
  const text = normalizeText(value)

  if (text.length <= maxLength) {
    return text
  }

  return `${text.slice(0, maxLength).trim()}...`
}
