<template>
  <section ref="scope" class="solar-systems">
    <div class="container">
      <div data-solar-reveal>
        <SolarSectionHeader
          text="Tenemos el sistema ideal para tu hogar, negocio o industria."
        >
          Soluciones para cada necesidad
        </SolarSectionHeader>
      </div>

      <div class="solar-systems__grid">
        <SolarSystemCard
          v-for="item in systems"
          :key="item.title"
          :icon="item.icon"
          :image="item.image"
          :title="item.title"
          :text="item.text"
          :bullets="item.bullets"
          data-solar-reveal
        />
      </div>
    </div>
  </section>
</template>

<script setup>
import { useSolarReveal } from "@/modules/solar/composables/useSolarReveal"

import SolarSectionHeader from "@/modules/solar/components/SolarSectionHeader.vue"
import SolarSystemCard from "@/modules/solar/components/SolarSystemCard.vue"
import { systems } from "@/modules/solar/data/solar.static"

const { scope } = useSolarReveal({
  stagger: 90,
  rootMargin: "0px 0px -12% 0px"
})
</script>

<style scoped>
.solar-systems {
  padding: 5.4rem 0;
  background: #ffffff;
}

.solar-systems [data-solar-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.solar-systems [data-solar-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.solar-systems__grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 2rem;
  margin-top: 2.4rem;
}

.solar-systems__grid > * {
  transition:
    transform var(--transition-base),
    filter var(--transition-base);
}

.solar-systems__grid > *:hover {
  transform: translateY(-5px);
}

@media (min-width: 768px) and (max-width: 1180px) {
  .solar-systems__grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  .solar-systems__grid > :last-child {
    grid-column: 1 / -1;
    max-width: 520px;
    margin-inline: auto;
  }
}

@media (max-width: 639px) {
  .solar-systems {
    padding: 3.8rem 0;
  }

  .solar-systems__grid {
    grid-template-columns: 1fr;
    gap: 1.3rem;
  }

  .solar-systems__grid > *:hover {
    transform: none;
  }
}

@media (prefers-reduced-motion: reduce) {
  .solar-systems [data-solar-reveal],
  .solar-systems__grid > * {
    opacity: 1;
    transform: none;
    transition: none;
  }

  .solar-systems__grid > *:hover {
    transform: none;
  }
}
</style>