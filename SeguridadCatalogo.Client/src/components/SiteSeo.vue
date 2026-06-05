<template>
  <span class="sr-only" aria-hidden="true">{{ computedTitle }}</span>
</template>

<script setup>
import { computed, watchEffect } from "vue"
import { useRoute } from "vue-router"

import { appEnv } from "@/app/config/app.env"
import { useSiteSettings } from "@/composables/useSiteSettings"

const route = useRoute()
const { seo, brandName, loadSiteSettings } = useSiteSettings()

loadSiteSettings().catch(() => {})

const routeTitles = {
  home: "Inicio",
  "catalog.index": "Catálogo",
  "catalog.show": "Producto",
  "projects.index": "Proyectos",
  "solar.index": "Paneles solares",
  contact: "Contacto",
  "quote.checkout": "Cotización",
  "admin.login": "Acceso administrador",
  "admin.dashboard": "Panel administrativo",
  "admin.products.index": "Productos",
  "admin.products.create": "Nuevo producto",
  "admin.products.edit": "Editar producto",
  "admin.projects.index": "Proyectos",
  "admin.requests.index": "Solicitudes",
  "admin.testimonials.index": "Testimonios",
  "admin.settings": "Configuración",
  "not-found": "Página no encontrada"
}

const computedTitle = computed(() => {
  const routeTitle = route.meta?.title || routeTitles[route.name] || ""
  const siteName = brandName.value || appEnv.name

  return routeTitle ? `${routeTitle} | ${siteName}` : siteName
})

const computedDescription = computed(() => {
  return (
    route.meta?.description ||
    seo.value.description ||
    seo.value.metaDescription ||
    "Catálogo profesional de soluciones de seguridad, videovigilancia, control de acceso y energía inteligente."
  )
})

function setMetaTag(name, content, attribute = "name") {
  if (!content) {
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

watchEffect(() => {
  document.title = computedTitle.value

  setMetaTag("description", computedDescription.value)
  setMetaTag("og:title", computedTitle.value, "property")
  setMetaTag("og:description", computedDescription.value, "property")
  setMetaTag("og:type", "website", "property")
  setMetaTag("twitter:card", "summary_large_image")
  setMetaTag("twitter:title", computedTitle.value)
  setMetaTag("twitter:description", computedDescription.value)

  if (seo.value.image || seo.value.ogImage) {
    const image = seo.value.image || seo.value.ogImage

    setMetaTag("og:image", image, "property")
    setMetaTag("twitter:image", image)
  }
})
</script>
