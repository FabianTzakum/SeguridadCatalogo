<template>
  <section ref="scope" class="solar-process">
    <div class="container">
      <div data-solar-reveal>
        <SolarSectionHeader
          eyebrow="¿Cómo funciona?"
          text="Los paneles solares capturan la luz del sol y la transforman en electricidad para alimentar tu hogar o negocio de forma limpia y eficiente."
        >
          Así es como la energía solar trabaja para ti
        </SolarSectionHeader>
      </div>

      <div class="solar-process__timeline">
        <SolarProcessStep
          v-for="(item, index) in processSteps"
          :key="item.title"
          :icon="item.icon"
          :number="index + 1"
          :title="item.title"
          :text="item.text"
          data-solar-reveal
        />
      </div>
    </div>
  </section>
</template>

<script setup>
import { useSolarReveal } from "@/modules/solar/composables/useSolarReveal"

import SolarSectionHeader from "@/modules/solar/components/SolarSectionHeader.vue"
import SolarProcessStep from "@/modules/solar/components/SolarProcessStep.vue"
import { processSteps } from "@/modules/solar/data/solar.static"

const { scope } = useSolarReveal({
  stagger: 90,
  rootMargin: "0px 0px -12% 0px"
})
</script>

<style scoped>
.solar-process {
  padding: 5.4rem 0 5.8rem;
  background: #ffffff;
}

.solar-process [data-solar-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.solar-process [data-solar-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.solar-process__timeline {
  position: relative;
  display: grid;
  grid-template-columns: repeat(5, minmax(0, 1fr));
  gap: 1.4rem;
  margin-top: 3.6rem;
}

.solar-process__timeline::before {
  content: "";
  position: absolute;
  left: 8%;
  right: 8%;
  top: 125px;
  height: 2px;
  background: linear-gradient(90deg, transparent, rgba(7, 26, 61, 0.18), transparent);
  transform-origin: left;
  animation: solar-process-line 1.2s ease both;
}

.solar-process__timeline > * {
  transition:
    transform var(--transition-base),
    filter var(--transition-base);
}

.solar-process__timeline > *:hover {
  transform: translateY(-4px);
}

@keyframes solar-process-line {
  from {
    transform: scaleX(0);
    opacity: 0;
  }

  to {
    transform: scaleX(1);
    opacity: 1;
  }
}

@media (min-width: 768px) and (max-width: 1180px) {
  .solar-process__timeline {
    grid-template-columns: repeat(3, minmax(0, 1fr));
    gap: 2rem 1.2rem;
  }

  .solar-process__timeline::before {
    display: none;
  }
}

@media (max-width: 639px) {
  .solar-process {
    padding: 3.6rem 0;
  }

  .solar-process__timeline {
    grid-template-columns: 1fr;
    gap: 1.8rem;
    margin-top: 2.2rem;
  }

  .solar-process__timeline::before {
    left: 26px;
    right: auto;
    top: 52px;
    bottom: 26px;
    width: 2px;
    height: auto;
    background: rgba(7, 26, 61, 0.12);
    animation: none;
  }

  .solar-process__timeline > *:hover {
    transform: none;
  }
}

@media (prefers-reduced-motion: reduce) {
  .solar-process [data-solar-reveal],
  .solar-process__timeline::before,
  .solar-process__timeline > * {
    opacity: 1;
    transform: none;
    transition: none;
    animation: none;
  }

  .solar-process__timeline > *:hover {
    transform: none;
  }
}
</style>