import { computed, watchEffect } from "vue"
import { appEnv } from "@/app/config/app.env"

function setMetaTag(name, content, attribute = "name") {
  if (!content || typeof document === "undefined") {
    return
  }

  let element = document.head.querySelector(`meta[${attribute}="${name}"]`)

  if (!element) {
    element = document.createElement("meta")
    element.setAttribute(attribute, name)
    document.head.appendChild(element)
  }

  element.setAttribute("content", content)
}

function setLinkTag(rel, href) {
  if (!href || typeof document === "undefined") {
    return
  }

  let element = document.head.querySelector(`link[rel="${rel}"]`)

  if (!element) {
    element = document.createElement("link")
    element.setAttribute("rel", rel)
    document.head.appendChild(element)
  }

  element.setAttribute("href", href)
}

export function usePageSeo(options = {}) {
  const title = computed(() => {
    const pageTitle = options.title?.value || options.title || ""

    if (!pageTitle) {
      return appEnv.name
    }

    return `${pageTitle} | ${appEnv.name}`
  })

  const description = computed(() => {
    return (
      options.description?.value ||
      options.description ||
      "Catálogo profesional de soluciones de seguridad, videovigilancia, control de acceso y energía inteligente."
    )
  })

  const image = computed(() => options.image?.value || options.image || "")
  const canonical = computed(() => options.canonical?.value || options.canonical || window.location.href)

  watchEffect(() => {
    document.title = title.value

    setMetaTag("description", description.value)
    setMetaTag("og:title", title.value, "property")
    setMetaTag("og:description", description.value, "property")
    setMetaTag("og:type", "website", "property")
    setMetaTag("og:url", canonical.value, "property")
    setMetaTag("twitter:card", image.value ? "summary_large_image" : "summary")
    setMetaTag("twitter:title", title.value)
    setMetaTag("twitter:description", description.value)

    if (image.value) {
      setMetaTag("og:image", image.value, "property")
      setMetaTag("twitter:image", image.value)
    }

    setLinkTag("canonical", canonical.value)
  })

  return {
    title,
    description,
    image,
    canonical
  }
}
