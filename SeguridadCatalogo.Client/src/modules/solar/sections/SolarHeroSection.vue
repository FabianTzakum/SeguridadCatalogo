<template>
  <section ref="scope" class="solar-hero">
    <div class="container solar-hero__grid">
      <div class="solar-hero__content">
        <!-- <span class="solar-hero__eyebrow">
          Energía solar
        </span> -->

        <h1 data-solar-reveal>
          Paneles solares: energía inteligente para un
          <span>futuro mejor</span>
        </h1>

        <p data-solar-reveal>
          La energía solar es una de las soluciones más eficientes y sostenibles
          para reducir costos, ganar independencia energética y cuidar el planeta.
        </p>

        <div class="solar-hero__stats" data-solar-reveal>
          <SolarStatItem
            v-for="item in heroStats"
            :key="item.title"
            :icon="item.icon"
            :title="item.title"
            :text="item.text"
          />
        </div>
      </div>

      <figure class="solar-hero__media-wrap" data-solar-reveal>
        <div class="solar-hero__media">
          <img
            src="https://images.unsplash.com/photo-1509391366360-2e959784a276?auto=format&fit=crop&w=1500&q=86"
            alt="Paneles solares instalados en techo residencial"
          />
        </div>
      </figure>
    </div>
  </section>
</template>

<script setup>
import { useSolarReveal } from "@/modules/solar/composables/useSolarReveal"

import SolarStatItem from "@/modules/solar/components/SolarStatItem.vue"
import { heroStats } from "@/modules/solar/data/solar.static"

const { scope } = useSolarReveal({
  stagger: 105,
  rootMargin: "0px 0px -8% 0px"
})
</script>

<style scoped>
.solar-hero {
  position: relative;
  padding: 6rem 0 5.4rem;
  background: #ffffff;
}

.solar-hero [data-solar-reveal] {
  opacity: 0;
  transform: translateY(22px);
  transition:
    opacity 680ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 680ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.solar-hero [data-solar-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.solar-hero__grid {
  display: grid;
  grid-template-columns: minmax(0, 0.92fr) minmax(420px, 0.82fr);
  gap: 3rem;
  align-items: center;
}

.solar-hero__content {
  min-width: 0;
}

.solar-hero__eyebrow {
  display: inline-flex;
  margin-bottom: 0.9rem;
  color: #10a957;
  font-size: 0.78rem;
  font-weight: 950;
  letter-spacing: 0.08em;
  text-transform: uppercase;
}

.solar-hero h1 {
  max-width: 780px;
  margin: 0;
  color: #071a3d;
  font-size: clamp(2.6rem, 5.4vw, 5.2rem);
  line-height: 0.98;
  letter-spacing: -0.075em;
}

.solar-hero h1 span {
  color: #10a957;
}

.solar-hero p {
  max-width: 620px;
  margin: 1.2rem 0 0;
  color: #5f6f92;
  font-size: 1.04rem;
  line-height: 1.72;
}

.solar-hero__stats {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 1rem;
  margin-top: 2rem;
}

.solar-hero__media-wrap {
  margin: 0;
}

.solar-hero__media {
  position: relative;
  min-height: 460px;
  overflow: hidden;
  border-radius: 30px;
  background: #f7fbff;
  box-shadow: 0 28px 80px rgba(15, 23, 42, 0.1);
  isolation: isolate;
}

.solar-hero__media::before {
  content: "";
  position: absolute;
  inset: 0;
  z-index: 2;
  background:
    linear-gradient(
      180deg,
      rgba(3, 17, 31, 0.02) 0%,
      rgba(3, 17, 31, 0.01) 42%,
      rgba(3, 17, 31, 0.18) 100%
    );
  pointer-events: none;
}

.solar-hero__media::after {
  content: "";
  position: absolute;
  left: 50%;
  bottom: 1.25rem;
  z-index: 3;
  width: 58%;
  height: 18px;
  border-radius: 50%;
  background: rgba(15, 23, 42, 0.14);
  filter: blur(14px);
  transform: translateX(-50%);
  pointer-events: none;
}

.solar-hero__media img {
  width: 100%;
  height: 100%;
  min-height: 460px;
  display: block;
  object-fit: cover;
  object-position: center center;
  transform: scale(1);
  filter: saturate(1.04) contrast(1.02);
  transition:
    transform 900ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    filter 900ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.solar-hero__media:hover img {
  transform: scale(1.035);
  filter: saturate(1.08) contrast(1.04);
}

@media (min-width: 768px) and (max-width: 1180px) {
  .solar-hero__grid {
    grid-template-columns: 1fr;
  }

  .solar-hero__media,
  .solar-hero__media img {
    min-height: 390px;
  }
}

@media (max-width: 639px) {
  .solar-hero {
    padding: 4rem 0 3.4rem;
  }

  .solar-hero__grid {
    grid-template-columns: 1fr;
    gap: 2rem;
  }

  .solar-hero h1 {
    font-size: clamp(2.25rem, 12vw, 3.35rem);
  }

  .solar-hero p {
    font-size: 0.96rem;
  }

  .solar-hero__stats {
    grid-template-columns: 1fr;
  }

  .solar-hero__media {
    min-height: 300px;
    border-radius: 22px;
  }

  .solar-hero__media img {
    min-height: 300px;
    object-position: center center;
  }

  .solar-hero__media:hover img {
    transform: none;
  }
}

@media (max-width: 390px) {
  .solar-hero__media,
  .solar-hero__media img {
    min-height: 260px;
  }
}

@media (prefers-reduced-motion: reduce) {
  .solar-hero [data-solar-reveal],
  .solar-hero__media img {
    opacity: 1;
    transform: none;
    transition: none;
    filter: none;
  }

  .solar-hero__media:hover img {
    transform: none;
  }
}
</style>