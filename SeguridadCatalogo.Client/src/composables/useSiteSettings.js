import { computed, readonly, ref } from "vue"

import { getSiteSettings } from "@/services/siteService"
import { buildWhatsappUrl, cleanUrl, resolveStorageUrl } from "@/app/utils/url"

const defaultSite = {
  company: {
    name: "SeguridadCatalogo",
    tagline: "Soluciones profesionales de seguridad",
    description:
      "Catálogo profesional de soluciones de seguridad, videovigilancia, control de acceso y energía inteligente.",
    phone: "+52 999 000 0000",
    email: "contacto@seguridadcatalogo.com",
    address: "Mérida, Yucatán, México"
  },
  branding: {
    logoUrl: "",
    darkLogoUrl: "",
    faviconUrl: "",
    primaryColor: "",
    accentColor: ""
  },
  contact: {
    phone: "+52 999 000 0000",
    email: "contacto@seguridadcatalogo.com",
    address: "Mérida, Yucatán, México",
    whatsappNumber: "529990000000",
    whatsappMessage: "Hola, quiero solicitar información sobre sus soluciones de seguridad.",
    whatsappUrl: ""
  },
  social: {
    facebook: "",
    instagram: "",
    linkedin: "",
    youtube: "",
    tiktok: ""
  },
  seo: {
    title: "SeguridadCatalogo",
    description:
      "Catálogo profesional de soluciones de seguridad, videovigilancia, control de acceso y energía inteligente.",
    image: ""
  },
  navigation: {},
  settings: {}
}

const site = ref(structuredClone(defaultSite))
const isLoading = ref(false)
const error = ref(null)

let hasLoaded = false

function normalizeSiteSettings(payload) {
  const data = payload || {}

  return {
    ...defaultSite,
    ...data,
    company: {
      ...defaultSite.company,
      ...(data.company || {})
    },
    branding: {
      ...defaultSite.branding,
      ...(data.branding || {})
    },
    contact: {
      ...defaultSite.contact,
      ...(data.contact || {})
    },
    social: {
      ...defaultSite.social,
      ...(data.social || {})
    },
    seo: {
      ...defaultSite.seo,
      ...(data.seo || {})
    },
    navigation: {
      ...defaultSite.navigation,
      ...(data.navigation || {})
    },
    settings: {
      ...defaultSite.settings,
      ...(data.settings || {})
    }
  }
}

export function useSiteSettings() {
  const company = computed(() => site.value.company || {})
  const branding = computed(() => site.value.branding || {})
  const contact = computed(() => site.value.contact || {})
  const social = computed(() => site.value.social || {})
  const seo = computed(() => site.value.seo || {})
  const navigation = computed(() => site.value.navigation || {})
  const settings = computed(() => site.value.settings || {})

  const brandName = computed(() => {
    return cleanUrl(company.value.name || seo.value.title || "SeguridadCatalogo")
  })

  const brandTagline = computed(() => {
    return cleanUrl(company.value.tagline || "Soluciones profesionales de seguridad")
  })

  const brandLogo = computed(() => {
    return resolveStorageUrl(branding.value.logoUrl || branding.value.logo || "")
  })

  const brandInitials = computed(() => {
    return brandName.value
      .split(/\s+/)
      .filter(Boolean)
      .slice(0, 2)
      .map((word) => word[0])
      .join("")
      .toUpperCase()
  })

  const footerDescription = computed(() => {
    return cleanUrl(company.value.description || seo.value.description || defaultSite.company.description)
  })

  const phoneLabel = computed(() => {
    return cleanUrl(contact.value.phone || company.value.phone || settings.value["contact.phone"])
  })

  const phoneHref = computed(() => {
    const phone = phoneLabel.value.replace(/[^\d+]/g, "")

    return phone ? `tel:${phone}` : ""
  })

  const emailLabel = computed(() => {
    return cleanUrl(contact.value.email || company.value.email || settings.value["contact.email"])
  })

  const emailHref = computed(() => {
    return emailLabel.value ? `mailto:${emailLabel.value}` : ""
  })

  const addressLabel = computed(() => {
    return cleanUrl(contact.value.address || company.value.address || settings.value["contact.address"])
  })

  const whatsappHref = computed(() => {
    const directUrl = cleanUrl(contact.value.whatsappUrl || settings.value["contact.whatsapp_url"])

    if (directUrl) {
      return directUrl
    }

    const number = cleanUrl(
      contact.value.whatsappNumber ||
        contact.value.whatsapp ||
        settings.value["contact.whatsapp_number"]
    )

    const message = cleanUrl(
      contact.value.whatsappMessage ||
        contact.value.whatsapp_message ||
        settings.value["contact.whatsapp_message"] ||
        defaultSite.contact.whatsappMessage
    )

    return buildWhatsappUrl(number, message)
  })

  const publicSocialLinks = computed(() => {
    return [
      {
        key: "facebook",
        label: "Facebook",
        icon: "facebook",
        url: social.value.facebook || settings.value["social.facebook"]
      },
      {
        key: "instagram",
        label: "Instagram",
        icon: "instagram",
        url: social.value.instagram || settings.value["social.instagram"]
      },
      {
        key: "linkedin",
        label: "LinkedIn",
        icon: "linkedin",
        url: social.value.linkedin || settings.value["social.linkedin"]
      },
      {
        key: "youtube",
        label: "YouTube",
        icon: "youtube",
        url: social.value.youtube || settings.value["social.youtube"]
      },
      {
        key: "tiktok",
        label: "TikTok",
        icon: "tiktok",
        url: social.value.tiktok || settings.value["social.tiktok"]
      }
    ].filter((item) => Boolean(cleanUrl(item.url)))
  })

  async function loadSiteSettings(force = false) {
    if (hasLoaded && !force) {
      return site.value
    }

    isLoading.value = true
    error.value = null

    try {
      const response = await getSiteSettings()

      site.value = normalizeSiteSettings(response)
      hasLoaded = true

      return site.value
    } catch (exception) {
      error.value = exception

      if (!hasLoaded) {
        site.value = normalizeSiteSettings(defaultSite)
        hasLoaded = true
      }

      return site.value
    } finally {
      isLoading.value = false
    }
  }

  function refreshSiteSettings() {
    return loadSiteSettings(true)
  }

  return {
    site: readonly(site),
    company,
    branding,
    contact,
    social,
    seo,
    navigation,
    settings,
    brandName,
    brandTagline,
    brandLogo,
    brandInitials,
    footerDescription,
    phoneLabel,
    phoneHref,
    emailLabel,
    emailHref,
    addressLabel,
    whatsappHref,
    publicSocialLinks,
    isLoading: readonly(isLoading),
    error: readonly(error),
    loadSiteSettings,
    refreshSiteSettings
  }
}
