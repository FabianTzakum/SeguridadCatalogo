<template>
  <section ref="scope" class="home-featured-products">
    <div class="container">
      <div class="home-featured-products__header" data-home-reveal>
        <HomeSectionHeader
          :center="false"
          text="Equipos seleccionados para proyectos residenciales, comerciales y profesionales."
        >
          Productos para iniciar tu solución de
          <span>seguridad inteligente</span>
        </HomeSectionHeader>

        <a class="home-featured-products__view-all" href="/catalogo">
          Ver catálogo
          <span>→</span>
        </a>
      </div>

      <div class="home-featured-products__grid">
        <article
          v-for="product in featuredProducts"
          :key="product.id"
          class="home-featured-products__card"
          data-home-reveal
        >
          <div class="home-featured-products__media">
            <img :src="product.image" :alt="product.name" loading="lazy" />

            <span class="home-featured-products__badge">
              {{ product.category }}
            </span>
          </div>

          <div class="home-featured-products__body">
            <h3>{{ product.name }}</h3>

            <p>{{ product.description }}</p>

            <a :href="product.href">
              Ver producto
              <span>→</span>
            </a>
          </div>
        </article>
      </div>
    </div>
  </section>
</template>

<script setup>
import { useHomeReveal } from "@/modules/home/composables/useHomeReveal"

import HomeSectionHeader from "@/modules/home/components/HomeSectionHeader.vue"
import { featuredProducts } from "@/modules/home/data/home.static"

const { scope } = useHomeReveal({
  stagger: 85
})
</script>

<style scoped>
.home-featured-products {
  padding: 4rem 0;
  background: var(--color-body);
}

.home-featured-products [data-home-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 600ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 600ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.home-featured-products [data-home-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.home-featured-products__header {
  display: grid;
  grid-template-columns: minmax(0, 1fr) auto;
  gap: 1rem;
  align-items: end;
  margin-bottom: 1.6rem;
}

.home-featured-products__view-all {
  min-height: 44px;
  padding: 0 1rem;
  display: inline-flex;
  align-items: center;
  gap: 0.45rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 13px;
  background: #ffffff;
  color: var(--color-primary);
  font-size: 0.86rem;
  font-weight: 950;
  box-shadow: var(--shadow-xs);
  transition:
    transform var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.home-featured-products__view-all:hover {
  transform: translateY(-2px);
  border-color: var(--color-primary-border);
  box-shadow: var(--shadow-sm);
}

.home-featured-products__view-all span {
  transition: transform var(--transition-base);
}

.home-featured-products__view-all:hover span {
  transform: translateX(3px);
}

.home-featured-products__grid {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 1rem;
}

.home-featured-products__card {
  overflow: hidden;
  border: 1px solid var(--color-border-soft);
  border-radius: 18px;
  background: var(--color-card);
  box-shadow: var(--shadow-xs);
  transition:
    transform var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.home-featured-products__card:hover {
  transform: translateY(-5px);
  border-color: var(--color-primary-border);
  box-shadow: var(--shadow-md);
}

.home-featured-products__media {
  position: relative;
  height: 170px;
  overflow: hidden;
  background: var(--color-surface);
}

.home-featured-products__media::after {
  content: "";
  position: absolute;
  inset: 0;
  background:
    linear-gradient(180deg, rgba(7, 18, 34, 0), rgba(7, 18, 34, 0.18)),
    radial-gradient(circle at 80% 10%, var(--color-primary-subtle), transparent 34%);
  pointer-events: none;
}

.home-featured-products__media img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition:
    transform 720ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    filter 720ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.home-featured-products__card:hover .home-featured-products__media img {
  transform: scale(1.055);
  filter: saturate(1.06) contrast(1.03);
}

.home-featured-products__badge {
  position: absolute;
  left: 0.85rem;
  top: 0.85rem;
  z-index: 3;
  min-height: 28px;
  padding: 0 0.7rem;
  display: inline-flex;
  align-items: center;
  border-radius: var(--radius-pill);
  background: rgba(255, 255, 255, 0.9);
  color: var(--color-primary);
  font-size: 0.7rem;
  font-weight: 950;
  box-shadow: var(--shadow-xs);
  backdrop-filter: blur(10px);
}

.home-featured-products__body {
  padding: 1rem;
}

.home-featured-products__body h3 {
  display: -webkit-box;
  min-height: 2.4em;
  margin: 0;
  overflow: hidden;
  color: var(--color-dark);
  font-size: 1rem;
  line-height: 1.2;
  letter-spacing: -0.03em;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
}

.home-featured-products__body p {
  display: -webkit-box;
  min-height: 3.9em;
  margin: 0.55rem 0 0;
  overflow: hidden;
  color: var(--color-text-muted);
  font-size: 0.82rem;
  line-height: 1.45;
  -webkit-line-clamp: 3;
  -webkit-box-orient: vertical;
}

.home-featured-products__body a {
  width: fit-content;
  margin-top: 0.85rem;
  display: inline-flex;
  align-items: center;
  gap: 0.4rem;
  color: var(--color-primary);
  font-size: 0.82rem;
  font-weight: 950;
}

.home-featured-products__body a span {
  transition: transform var(--transition-base);
}

.home-featured-products__body a:hover span {
  transform: translateX(3px);
}

@media (max-width: 1180px) {
  .home-featured-products__grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 767px) {
  .home-featured-products {
    padding: 3.2rem 0;
  }

  .home-featured-products__header {
    grid-template-columns: 1fr;
    align-items: start;
  }

  .home-featured-products__view-all {
    width: fit-content;
  }

  .home-featured-products__grid {
    grid-template-columns: 1fr;
  }

  .home-featured-products__card:hover {
    transform: none;
    box-shadow: var(--shadow-xs);
  }

  .home-featured-products__card:hover .home-featured-products__media img {
    transform: none;
  }
}

@media (prefers-reduced-motion: reduce) {
  .home-featured-products [data-home-reveal],
  .home-featured-products__view-all,
  .home-featured-products__view-all span,
  .home-featured-products__card,
  .home-featured-products__media img,
  .home-featured-products__body a span {
    opacity: 1;
    transform: none;
    transition: none;
  }

  .home-featured-products__view-all:hover,
  .home-featured-products__card:hover,
  .home-featured-products__card:hover .home-featured-products__media img,
  .home-featured-products__body a:hover span {
    transform: none;
  }
}
</style>