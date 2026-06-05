import { appEnv } from "@/app/config/app.env"

export function cleanUrl(value) {
  return String(value || "").trim()
}

export function isExternalUrl(value) {
  return /^https?:\/\//i.test(cleanUrl(value))
}

export function normalizeUrl(value) {
  const url = cleanUrl(value)

  if (!url) {
    return ""
  }

  if (isExternalUrl(url) || url.startsWith("mailto:") || url.startsWith("tel:")) {
    return url
  }

  return url.startsWith("/") ? url : `/${url}`
}

export function resolveStorageUrl(value) {
  const url = cleanUrl(value)

  if (!url) {
    return ""
  }

  if (isExternalUrl(url) || url.startsWith("data:") || url.startsWith("blob:")) {
    return url
  }

  const baseUrl = cleanUrl(appEnv.storageBaseUrl).replace(/\/$/, "")
  const path = url.startsWith("/") ? url : `/${url}`

  return `${baseUrl}${path}`
}

export function buildWhatsappUrl(number, message = "") {
  const cleanNumber = cleanUrl(number).replace(/\D/g, "")
  const cleanMessage = cleanUrl(message)

  if (!cleanNumber) {
    return ""
  }

  return `https://wa.me/${cleanNumber}${cleanMessage ? `?text=${encodeURIComponent(cleanMessage)}` : ""}`
}

export function buildMailtoUrl(email, subject = "", body = "") {
  const cleanEmail = cleanUrl(email)

  if (!cleanEmail) {
    return ""
  }

  const params = new URLSearchParams()

  if (subject) {
    params.set("subject", subject)
  }

  if (body) {
    params.set("body", body)
  }

  const query = params.toString()

  return `mailto:${cleanEmail}${query ? `?${query}` : ""}`
}
