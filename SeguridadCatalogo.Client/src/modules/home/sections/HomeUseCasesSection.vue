<template>
  <section id="soluciones" ref="scope" class="home-use-cases">
    <div class="container">
      <div data-home-reveal>
        <HomeSectionHeader>
          Tenemos la solución perfecta para ti
        </HomeSectionHeader>
      </div>

      <div class="home-use-cases__grid">
        <article
          v-for="item in useCases"
          :key="item.id"
          class="home-use-cases__card"
          data-home-reveal
        >
          <div class="home-use-cases__media">
            <img :src="item.image" :alt="item.title" loading="lazy" />

            <span class="home-use-cases__media-glow"></span>
          </div>

          <div class="home-use-cases__body">
            <span class="home-use-cases__icon">
              <UiIcon :name="item.icon" :size="26" />
            </span>

            <h3>{{ item.title }}</h3>
            <p>{{ item.text }}</p>

            <!-- <a :href="item.link">
              Ver soluciones
              <span>→</span>
            </a> -->
          </div>
        </article>
      </div>
    </div>
  </section>
</template>

<script setup>
import { useHomeReveal } from "@/modules/home/composables/useHomeReveal"

import UiIcon from "@/ui/primitives/UiIcon.vue"
import HomeSectionHeader from "@/modules/home/components/HomeSectionHeader.vue"
import { useCases } from "@/modules/home/data/home.static"

const { scope } = useHomeReveal({
  stagger: 85,
  rootMargin: "0px 0px -12% 0px"
})
</script>

<style scoped>
.home-use-cases {
  padding: 4.2rem 0 3.5rem;
  background: var(--color-body);
}

.home-use-cases [data-home-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 600ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 600ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.home-use-cases [data-home-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.home-use-cases__grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 1.25rem;
}

.home-use-cases__card {
  overflow: hidden;
  border: 1px solid var(--color-border-soft);
  border-radius: 14px;
  background: var(--color-card);
  box-shadow: var(--shadow-sm);
  transition:
    transform var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.home-use-cases__card:hover {
  transform: translateY(-4px);
  border-color: var(--color-primary-border);
  box-shadow: var(--shadow-md);
}

.home-use-cases__media {
  position: relative;
  height: 150px;
  overflow: hidden;
  background: var(--color-surface-soft);
}

.home-use-cases__media::after {
  content: "";
  position: absolute;
  inset: 0;
  background:
    linear-gradient(180deg, transparent 30%, rgba(7, 18, 34, 0.28)),
    radial-gradient(circle at top right, rgba(47, 128, 237, 0.22), transparent 36%);
  pointer-events: none;
}

.home-use-cases__media img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition:
    transform 720ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    filter 720ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.home-use-cases__card:hover .home-use-cases__media img {
  transform: scale(1.055);
  filter: saturate(1.08) contrast(1.04);
}

.home-use-cases__media-glow {
  position: absolute;
  inset: auto 1rem 0.8rem 1rem;
  z-index: 2;
  height: 22px;
  border-radius: 999px;
  background: rgba(47, 128, 237, 0.18);
  filter: blur(18px);
  opacity: 0;
  transform: translateY(10px);
  transition:
    opacity var(--transition-base),
    transform var(--transition-base);
}

.home-use-cases__card:hover .home-use-cases__media-glow {
  opacity: 1;
  transform: translateY(0);
}

.home-use-cases__body {
  position: relative;
  padding: 1.25rem;
}

.home-use-cases__icon {
  width: 48px;
  height: 48px;
  margin-bottom: 0.85rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 15px;
  background: var(--color-primary-soft);
  color: var(--color-primary);
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    color var(--transition-base);
}

.home-use-cases__card:hover .home-use-cases__icon {
  transform: translateY(-2px) scale(1.04);
  background: var(--color-primary);
  color: #ffffff;
}

.home-use-cases__body h3 {
  margin: 0;
  color: var(--color-dark);
  font-size: 1.12rem;
  line-height: 1.15;
  letter-spacing: -0.035em;
}

.home-use-cases__body p {
  margin: 0.55rem 0 0;
  color: var(--color-text-muted);
  font-size: 0.9rem;
  line-height: 1.55;
}

.home-use-cases__body a {
  margin-top: 0.75rem;
  display: inline-flex;
  align-items: center;
  gap: 0.4rem;
  color: var(--color-primary);
  font-size: 0.86rem;
  font-weight: 950;
}

.home-use-cases__body a:hover {
  color: var(--color-primary-hover);
}

.home-use-cases__body a span {
  transition: transform var(--transition-base);
}

.home-use-cases__body a:hover span {
  transform: translateX(3px);
}

@media (min-width: 640px) and (max-width: 1023px) {
  .home-use-cases__grid {
    grid-template-columns: 1fr;
  }

  .home-use-cases__card {
    display: grid;
    grid-template-columns: 280px 1fr;
  }

  .home-use-cases__media {
    height: 100%;
    min-height: 180px;
  }

  .home-use-cases__body {
    display: grid;
    align-content: center;
  }
}

@media (max-width: 639px) {
  .home-use-cases {
    padding: 3.4rem 0 2.8rem;
  }

  .home-use-cases__grid {
    grid-template-columns: 1fr;
  }

  .home-use-cases__card {
    border-radius: 18px;
  }

  .home-use-cases__card:hover {
    transform: none;
    box-shadow: var(--shadow-sm);
  }

  .home-use-cases__media {
    height: 138px;
  }

  .home-use-cases__card:hover .home-use-cases__media img,
  .home-use-cases__card:hover .home-use-cases__icon {
    transform: none;
  }
}

@media (prefers-reduced-motion: reduce) {
  .home-use-cases [data-home-reveal],
  .home-use-cases__card,
  .home-use-cases__media img,
  .home-use-cases__media-glow,
  .home-use-cases__icon,
  .home-use-cases__body a span {
    opacity: 1;
    transform: none;
    transition: none;
    filter: none;
  }

  .home-use-cases__card:hover,
  .home-use-cases__card:hover .home-use-cases__media img,
  .home-use-cases__card:hover .home-use-cases__icon,
  .home-use-cases__body a:hover span {
    transform: none;
  }
}
</style>