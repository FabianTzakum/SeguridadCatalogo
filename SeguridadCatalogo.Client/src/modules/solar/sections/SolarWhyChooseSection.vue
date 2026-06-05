<template>
  <section ref="scope" class="solar-why">
    <div class="container solar-why__grid">
      <div data-solar-reveal>
        <SolarSectionHeader
          eyebrow="¿Por qué elegir energía solar?"
          :center="false"
          text="Elegir energía solar es tomar el control de tu energía y asegurar un futuro más limpio y sostenible."
        >
          Más que ahorro, es calidad de vida
        </SolarSectionHeader>
      </div>

      <div class="solar-why__items">
        <article
          v-for="item in whyItems"
          :key="item.title"
          class="solar-why__item"
          data-solar-reveal
        >
          <span>
            <UiIcon :name="item.icon" :size="32" />
          </span>

          <div>
            <h3>{{ item.title }}</h3>
            <p>{{ item.text }}</p>
          </div>
        </article>
      </div>

      <aside class="solar-why__cta" data-solar-reveal>
        <h2>¿Listo para dar el paso hacia la energía solar?</h2>

        <p>
          Nuestro equipo de expertos está listo para asesorarte y diseñar la
          solución perfecta para ti.
        </p>

        <a class="solar-why__primary" href="/contacto">
          Cotizar mi sistema solar
          <UiIcon name="arrowRight" :size="18" />
        </a>

        <a class="solar-why__secondary" :href="resolvedWhatsappHref">
          Hablar por WhatsApp
          <UiIcon name="whatsapp" :size="18" />
        </a>
      </aside>
    </div>
  </section>
</template>

<script setup>
import { computed } from "vue"

import { useSolarReveal } from "@/modules/solar/composables/useSolarReveal"
import { useSiteSettings } from "@/composables/useSiteSettings"

import UiIcon from "@/ui/primitives/UiIcon.vue"
import SolarSectionHeader from "@/modules/solar/components/SolarSectionHeader.vue"
import { whyItems } from "@/modules/solar/data/solar.static"

const { whatsappHref } = useSiteSettings()

const resolvedWhatsappHref = computed(() => {
  return cleanValue(whatsappHref.value) || "https://wa.me/529995015873"
})

const { scope } = useSolarReveal({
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
</script>

<style scoped>
.solar-why {
  padding: 5rem 0;
  background: #ffffff;
}

.solar-why [data-solar-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.solar-why [data-solar-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.solar-why__grid {
  display: grid;
  grid-template-columns: 0.8fr 1fr;
  gap: 3.5rem;
  align-items: start;
}

.solar-why__items {
  display: grid;
  gap: 1.35rem;
}

.solar-why__item {
  display: grid;
  grid-template-columns: auto 1fr;
  gap: 1.25rem;
  padding: 1.15rem 0;
  border-bottom: 1px solid rgba(226, 233, 244, 0.95);
  transition:
    transform var(--transition-base),
    border-color var(--transition-base);
}

.solar-why__item:hover {
  transform: translateX(4px);
  border-color: rgba(7, 26, 61, 0.16);
}

.solar-why__item span {
  width: 64px;
  height: 64px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 50%;
  background: #f7fbff;
  color: #10a957;
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    color var(--transition-base);
}

.solar-why__item:hover span {
  transform: scale(1.05);
  background: #10a957;
  color: #ffffff;
}

.solar-why__item h3 {
  margin: 0;
  color: #071a3d;
  font-size: 1rem;
  font-weight: 950;
}

.solar-why__item p {
  margin: 0.55rem 0 0;
  color: #5f6f92;
  font-size: 0.9rem;
  line-height: 1.65;
}

.solar-why__cta {
  grid-column: 1 / -1;
  max-width: 760px;
  margin: 1rem auto 0;
  padding: 2.2rem;
  border-radius: 24px;
  background: #ffffff;
  text-align: center;
  box-shadow: 0 24px 54px rgba(15, 23, 42, 0.06);
  transition:
    transform var(--transition-base),
    box-shadow var(--transition-base);
}

.solar-why__cta:hover {
  transform: translateY(-3px);
  box-shadow: 0 30px 68px rgba(15, 23, 42, 0.08);
}

.solar-why__cta h2 {
  max-width: 560px;
  margin: 0 auto;
  color: #071a3d;
  font-size: clamp(1.6rem, 3vw, 2.35rem);
  line-height: 1.15;
  letter-spacing: -0.04em;
}

.solar-why__cta p {
  max-width: 560px;
  margin: 1rem auto 0;
  color: #5f6f92;
  line-height: 1.7;
}

.solar-why__primary,
.solar-why__secondary {
  min-height: 48px;
  margin-top: 1.35rem;
  padding: 0 1rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.55rem;
  border-radius: 12px;
  font-size: 0.88rem;
  font-weight: 950;
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    color var(--transition-base),
    border-color var(--transition-base);
}

.solar-why__primary:hover,
.solar-why__secondary:hover {
  transform: translateY(-2px);
}

.solar-why__primary svg,
.solar-why__secondary svg {
  flex: 0 0 auto;
  transition: transform var(--transition-base);
}

.solar-why__primary:hover svg,
.solar-why__secondary:hover svg {
  transform: translateX(3px);
}

.solar-why__primary {
  margin-right: 0.55rem;
  background: #10a957;
  color: #ffffff;
}

.solar-why__secondary {
  border: 1px solid rgba(16, 169, 87, 0.2);
  background: #ffffff;
  color: #10a957;
}

@media (min-width: 768px) and (max-width: 1180px) {
  .solar-why__grid {
    grid-template-columns: 1fr;
    gap: 2.4rem;
  }
}

@media (max-width: 639px) {
  .solar-why {
    padding: 3.8rem 0;
  }

  .solar-why__grid {
    grid-template-columns: 1fr;
    gap: 2rem;
  }

  .solar-why__item {
    gap: 0.9rem;
  }

  .solar-why__item:hover {
    transform: none;
  }

  .solar-why__item span {
    width: 52px;
    height: 52px;
  }

  .solar-why__item:hover span {
    transform: none;
  }

  .solar-why__cta {
    padding: 1.35rem;
    border-radius: 20px;
  }

  .solar-why__cta:hover {
    transform: none;
  }

  .solar-why__primary,
  .solar-why__secondary {
    width: 100%;
    margin-right: 0;
  }
}

@media (prefers-reduced-motion: reduce) {
  .solar-why [data-solar-reveal],
  .solar-why__item,
  .solar-why__item span,
  .solar-why__cta,
  .solar-why__primary,
  .solar-why__secondary,
  .solar-why__primary svg,
  .solar-why__secondary svg {
    opacity: 1;
    transform: none;
    transition: none;
  }

  .solar-why__item:hover,
  .solar-why__item:hover span,
  .solar-why__cta:hover,
  .solar-why__primary:hover,
  .solar-why__secondary:hover,
  .solar-why__primary:hover svg,
  .solar-why__secondary:hover svg {
    transform: none;
  }
}
</style>
