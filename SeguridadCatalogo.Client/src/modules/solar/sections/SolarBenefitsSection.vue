<template>
  <section ref="scope" class="solar-benefits">
    <div class="container solar-benefits__grid">
      <div class="solar-benefits__intro" data-solar-reveal>
        <SolarSectionHeader
          eyebrow="Beneficios"
          :center="false"
        >
          Ventajas que se reflejan
          <span>todos los días</span>
        </SolarSectionHeader>

        <p>
          Invertir en paneles solares es tomar el control de tu energía y
          transformar tu hogar o negocio en un espacio más eficiente y sustentable.
        </p>

        <span class="solar-benefits__line"></span>
      </div>

      <div class="solar-benefits__cards">
        <SolarBenefitCard
          v-for="item in benefits"
          :key="item.title"
          :icon="item.icon"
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
import SolarBenefitCard from "@/modules/solar/components/SolarBenefitCard.vue"
import { benefits } from "@/modules/solar/data/solar.static"

const { scope } = useSolarReveal({
  stagger: 80,
  rootMargin: "0px 0px -12% 0px"
})
</script>

<style scoped>
.solar-benefits {
  padding: 5rem 0;
  background: linear-gradient(180deg, #f7fbff 0%, #ffffff 100%);
}

.solar-benefits [data-solar-reveal] {
  opacity: 0;
  transform: translateY(16px);
  transition:
    opacity 580ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 580ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.solar-benefits [data-solar-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.solar-benefits__grid {
  display: grid;
  grid-template-columns: 320px minmax(0, 1fr);
  gap: 4rem;
  align-items: start;
}

.solar-benefits__intro p {
  margin: 1.4rem 0 0;
  color: #5f6f92;
  font-size: 1rem;
  line-height: 1.75;
}

.solar-benefits__line {
  width: 58px;
  height: 3px;
  display: block;
  margin-top: 2rem;
  border-radius: 999px;
  background: #10a957;
  transform-origin: left;
  animation: solar-benefits-line-in 780ms ease both;
}

.solar-benefits__cards {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 1.35rem;
}

.solar-benefits__cards > * {
  transition:
    transform var(--transition-base),
    box-shadow var(--transition-base);
}

.solar-benefits__cards > *:hover {
  transform: translateY(-3px);
}

@keyframes solar-benefits-line-in {
  from {
    opacity: 0;
    transform: scaleX(0);
  }

  to {
    opacity: 1;
    transform: scaleX(1);
  }
}

@media (min-width: 768px) and (max-width: 1180px) {
  .solar-benefits__grid {
    grid-template-columns: 1fr;
    gap: 2rem;
  }

  .solar-benefits__intro {
    max-width: 680px;
  }

  .solar-benefits__cards {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 639px) {
  .solar-benefits {
    padding: 3.5rem 0;
  }

  .solar-benefits__grid {
    grid-template-columns: 1fr;
    gap: 1.8rem;
  }

  .solar-benefits__cards {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 0.95rem;
  }

  .solar-benefits__cards > *:hover {
    transform: none;
  }
}

@media (prefers-reduced-motion: reduce) {
  .solar-benefits [data-solar-reveal],
  .solar-benefits__line,
  .solar-benefits__cards > * {
    opacity: 1;
    transform: none;
    transition: none;
    animation: none;
  }

  .solar-benefits__cards > *:hover {
    transform: none;
  }
}
</style>