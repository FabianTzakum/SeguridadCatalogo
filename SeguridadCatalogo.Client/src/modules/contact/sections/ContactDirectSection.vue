<template>
  <section ref="scope" class="contact-direct">
    <div class="container">
      <header class="contact-direct__header" data-contact-reveal>
        <span></span>
        <h2>O contáctanos directamente</h2>
      </header>

      <div class="contact-direct__card">
        <ContactInfoItem
          v-for="item in directContactItems"
          :key="item.title"
          :item="item"
          data-contact-reveal
        />
      </div>
    </div>
  </section>
</template>

<script setup>
import { computed } from "vue"

import { useContactReveal } from "@/modules/contact/composables/useContactReveal"
import { useSiteSettings } from "@/composables/useSiteSettings"

import ContactInfoItem from "@/modules/contact/components/ContactInfoItem.vue"
import { directContactItems as staticDirectContactItems } from "@/modules/contact/data/contact.static"

const {
  contact,
  settings,
  whatsappHref,
  phoneHref,
  emailHref
} = useSiteSettings()

const directContactItems = computed(() => {
  return staticDirectContactItems.map((item) => {
    const key = normalizeKey(`${item.title} ${item.icon || ""}`)

    if (key.includes("telefono") || key.includes("phone")) {
      const phone = cleanValue(contact.value.phone || settings.value["contact.phone"])

      return phone
        ? {
            ...item,
            text: phone,
            href: phoneHref.value || makePhoneHref(phone)
          }
        : item
    }

    if (key.includes("correo") || key.includes("email") || key.includes("mail")) {
      const email = cleanValue(contact.value.email || settings.value["contact.email"])

      return email
        ? {
            ...item,
            text: email,
            href: emailHref.value || makeEmailHref(email)
          }
        : item
    }

    if (key.includes("whatsapp")) {
      const whatsappNumber = cleanValue(
        contact.value.whatsappNumber ||
        contact.value.whatsapp_number ||
        settings.value["contact.whatsapp_number"]
      )

      const whatsappUrl = cleanValue(whatsappHref.value)

      return whatsappUrl || whatsappNumber
        ? {
            ...item,
            text: whatsappNumber || item.text,
            href: whatsappUrl || item.href
          }
        : item
    }

    if (key.includes("ubicacion") || key.includes("direccion") || key.includes("map")) {
      const address = cleanValue(contact.value.address || settings.value["contact.address"])
      const mapUrl = cleanValue(contact.value.mapUrl || contact.value.map_url || settings.value["contact.map_url"])

      return address || mapUrl
        ? {
            ...item,
            text: address || item.text,
            href: mapUrl || item.href
          }
        : item
    }

    if (key.includes("horario") || key.includes("clock")) {
      const schedule = cleanValue(contact.value.schedule || settings.value["contact.schedule"])

      return schedule
        ? {
            ...item,
            text: schedule
          }
        : item
    }

    return item
  })
})

const { scope } = useContactReveal({
  stagger: 70,
  rootMargin: "0px 0px -12% 0px"
})

function cleanValue(value) {
  const text = String(value ?? "").trim()

  if (!text || text === "#") {
    return ""
  }

  return text
}

function makePhoneHref(value) {
  const phone = cleanValue(value).replace(/[^\d+]/g, "")

  return phone ? `tel:${phone}` : ""
}

function makeEmailHref(value) {
  const email = cleanValue(value)

  return email ? `mailto:${email}` : ""
}

function normalizeKey(value) {
  return String(value || "")
    .toLowerCase()
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
}
</script>

<style scoped>
.contact-direct {
  padding: 0 0 1rem;
  background: var(--color-body);
}

.contact-direct [data-contact-reveal] {
  opacity: 0;
  transform: translateY(16px);
  transition:
    opacity 560ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 560ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.contact-direct [data-contact-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.contact-direct__header {
  display: flex;
  align-items: center;
  gap: 0.65rem;
  margin-bottom: 0.95rem;
}

.contact-direct__header span {
  width: 2px;
  height: 24px;
  border-radius: var(--radius-pill);
  background: var(--color-primary);
}

.contact-direct__header h2 {
  margin: 0;
  color: var(--color-dark);
  font-size: 1.05rem;
  line-height: 1.2;
  letter-spacing: -0.025em;
}

.contact-direct__card {
  overflow: hidden;
  display: grid;
  grid-template-columns:
    minmax(160px, 0.78fr)
    minmax(160px, 0.78fr)
    minmax(260px, 1.28fr)
    minmax(285px, 1.35fr)
    minmax(210px, 1fr);
  border: 1px solid var(--color-border-soft);
  border-radius: 18px;
  background: var(--color-card);
  box-shadow: var(--shadow-sm);
}

@media (max-width: 1280px) {
  .contact-direct__card {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  .contact-direct__card :deep(.contact-info-item) {
    border-right: 0;
    border-bottom: 1px solid var(--color-border-soft);
  }

  .contact-direct__card :deep(.contact-info-item:nth-child(odd)) {
    border-right: 1px solid var(--color-border-soft);
  }

  .contact-direct__card :deep(.contact-info-item:nth-last-child(-n + 1)) {
    border-bottom: 0;
  }
}

@media (max-width: 767px) {
  .contact-direct {
    padding: 0.4rem 0 1rem;
  }

  .contact-direct .container {
    width: min(100% - 2rem, var(--container-max-width));
  }

  .contact-direct__header h2 {
    font-size: 1rem;
  }

  .contact-direct__card {
    grid-template-columns: 1fr;
    border-radius: 18px;
  }

  .contact-direct__card :deep(.contact-info-item),
  .contact-direct__card :deep(.contact-info-item:nth-child(odd)) {
    border-right: 0;
  }

  .contact-direct__card :deep(.contact-info-item:last-child) {
    border-bottom: 0;
  }
}

@media (prefers-reduced-motion: reduce) {
  .contact-direct [data-contact-reveal] {
    opacity: 1;
    transform: none;
    transition: none;
  }
}
</style>
