<template>
  <section ref="scope" class="contact-whatsapp">
    <div class="container">
      <article class="contact-whatsapp__card" data-contact-reveal>
        <span class="contact-whatsapp__icon" data-contact-reveal>
          <UiIcon name="headphones" :size="42" />
        </span>

        <div class="contact-whatsapp__content" data-contact-reveal>
          <h2>{{ resolvedWhatsappCta.title }}</h2>
          <p>{{ resolvedWhatsappCta.text }}</p>
        </div>

        <a
          :href="resolvedWhatsappCta.href"
          target="_blank"
          rel="noopener noreferrer"
          data-contact-reveal
        >
          <UiIcon name="whatsapp" :size="21" />
          {{ resolvedWhatsappCta.label }}
        </a>

        <div class="contact-whatsapp__visual" data-contact-reveal>
          <img :src="resolvedWhatsappCta.image" alt="Cámara de seguridad" />
        </div>
      </article>
    </div>
  </section>
</template>

<script setup>
import { computed } from "vue"

import { useContactReveal } from "@/modules/contact/composables/useContactReveal"
import { useSiteSettings } from "@/composables/useSiteSettings"

import UiIcon from "@/ui/primitives/UiIcon.vue"
import { whatsappCta } from "@/modules/contact/data/contact.static"

const { whatsappHref } = useSiteSettings()

const whatsappMessage = encodeURIComponent(
  "Hola, vi su página de productos TVC y me gustaría recibir asesoría para elegir una solución de seguridad, videovigilancia o energía solar."
)

const resolvedWhatsappCta = computed(() => {
  const configuredHref = cleanValue(whatsappHref.value)
  const baseHref = configuredHref || whatsappCta.href

  return {
    ...whatsappCta,
    href: appendWhatsappMessage(baseHref, whatsappMessage)
  }
})
const { scope } = useContactReveal({
  stagger: 85,
  rootMargin: "0px 0px -12% 0px"
})

function cleanValue(value) {
  const text = String(value ?? "").trim()

  if (!text || text === "#") {
    return ""
  }

  return text
}
function appendWhatsappMessage(href, encodedMessage) {
  const cleanHref = cleanValue(href)

  if (!cleanHref) {
    return ""
  }

  if (cleanHref.includes("text=")) {
    return cleanHref
  }

  const separator = cleanHref.includes("?") ? "&" : "?"

  return `${cleanHref}${separator}text=${encodedMessage}`
}
</script>

<style scoped>
.contact-whatsapp {
  padding: 0 0 2.4rem;
  background: var(--color-body);
}

.contact-whatsapp [data-contact-reveal] {
  opacity: 0;
  transform: translateY(16px);
  transition:
    opacity 580ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 580ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.contact-whatsapp [data-contact-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.contact-whatsapp__card {
  position: relative;
  overflow: hidden;
  min-height: 126px;
  padding: 1.45rem 2rem;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr) minmax(220px, auto);
  gap: 1.25rem;
  align-items: center;
  border: 1px solid var(--color-border-soft);
  border-radius: 18px;
  background:
    radial-gradient(circle at 92% 50%, var(--color-primary-soft), transparent 22%),
    linear-gradient(135deg, var(--color-card), var(--color-surface));
  box-shadow: var(--shadow-sm);
}

.contact-whatsapp__icon {
  width: 72px;
  height: 72px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 16px;
  background: #ffffff;
  color: var(--color-primary);
  box-shadow: var(--shadow-xs);
}

.contact-whatsapp h2 {
  margin: 0;
  color: var(--color-dark);
  font-size: 1.35rem;
  line-height: 1.15;
  letter-spacing: -0.035em;
}

.contact-whatsapp p {
  margin: 0.35rem 0 0;
  color: var(--color-text-muted);
  font-size: 0.92rem;
  line-height: 1.55;
}

.contact-whatsapp a {
  position: relative;
  z-index: 3;
  min-height: 48px;
  padding: 0 1rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.55rem;
  border-radius: 13px;
  background: var(--color-primary);
  color: #ffffff;
  font-size: 0.9rem;
  font-weight: 950;
  box-shadow: var(--shadow-blue);
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    box-shadow var(--transition-base);
}

.contact-whatsapp a:hover {
  transform: translateY(-2px);
  background: var(--color-primary-hover);
  box-shadow: 0 22px 42px rgba(18, 78, 120, 0.3);
}

.contact-whatsapp__visual {
  position: absolute;
  right: 0;
  bottom: 0;
  width: 210px;
  height: 126px;
  opacity: 0.35;
  pointer-events: none;
}

.contact-whatsapp__visual img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  border-radius: 50% 0 0 0;
  filter: saturate(0.95);
}

@media (max-width: 767px) {
  .contact-whatsapp {
    padding: 0 0 2rem;
  }

  .contact-whatsapp .container {
    width: min(100% - 2rem, var(--container-max-width));
  }

  .contact-whatsapp__card {
    min-height: 230px;
    padding: 1.25rem;
    grid-template-columns: auto 1fr;
    align-items: start;
    border-radius: 18px;
    background:
      radial-gradient(circle at 88% 82%, rgba(47, 128, 237, 0.18), transparent 32%),
      linear-gradient(135deg, var(--color-brand-900), var(--color-brand-950));
    color: #ffffff;
  }

  .contact-whatsapp__icon {
    width: 58px;
    height: 58px;
  }

  .contact-whatsapp h2 {
    color: #ffffff;
    font-size: 1.12rem;
  }

  .contact-whatsapp p {
    color: var(--color-white-soft);
  }

  .contact-whatsapp a {
    grid-column: 1 / -1;
    width: min(100%, 340px);
    background: #ffffff;
  }

  .contact-whatsapp__visual {
    width: 160px;
    height: 130px;
    right: -10px;
    bottom: -20px;
    opacity: 0.62;
  }
}

@media (prefers-reduced-motion: reduce) {
  .contact-whatsapp [data-contact-reveal],
  .contact-whatsapp a {
    opacity: 1;
    transform: none;
    transition: none;
  }

  .contact-whatsapp a:hover {
    transform: none;
  }
}
</style>
