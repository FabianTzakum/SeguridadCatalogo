<template>
  <section
    v-if="safeProducts.length"
    ref="scope"
    class="product-related"
  >
    <div class="container">
      <div class="product-related__header" data-reveal>
        <h2>
          Productos <span>relacionados</span>
        </h2>

        <Link
          class="product-related__view-all"
          href="/catalogo"
          :preserve-state="false"
          :preserve-scroll="false"
        >
          Ver todos
          <UiIcon name="arrowRight" :size="18" />
        </Link>
      </div>

      <div class="product-related__grid">
        <article
          v-for="item in safeProducts"
          :key="item.slug || item.id"
          class="product-related__card"
          data-reveal
        >
          <!-- <div class="product-related__top">
            <UiBadge
              v-if="getStatusLabel(item)"
              :variant="getStatusVariant(item)"
            >
              {{ getStatusLabel(item) }}
            </UiBadge>

            <span v-if="item.brand" class="product-related__brand">
              {{ item.brand }}
            </span>
          </div> -->

          <Link
            class="product-related__media"
            :href="getProductHref(item)"
            :aria-label="`Ver ${item.name}`"
            :preserve-state="false"
            :preserve-scroll="false"
          >
            <img
              v-if="item.image"
              :src="item.image"
              :alt="item.name"
            />

            <span v-else class="product-related__placeholder">
              <UiIcon name="package" :size="34" />
              Sin imagen
            </span>
          </Link>

          <div class="product-related__body">
            <Link
              class="product-related__title-link"
              :href="getProductHref(item)"
              :preserve-state="false"
              :preserve-scroll="false"
            >
              <h3>{{ item.name }}</h3>
            </Link>

            <p>
              {{ item.shortDescription || item.description || item.name }}
            </p>
          </div>

          <Link
            class="product-related__button"
            :href="getProductHref(item)"
            :aria-label="`Ver detalles de ${item.name}`"
            :preserve-state="false"
            :preserve-scroll="false"
          >
            <UiIcon name="arrowRight" :size="18" />
          </Link>
        </article>
      </div>
    </div>
  </section>
</template>

<script setup>
import { computed } from "vue"
import { Link } from "@inertiajs/vue3"

import { useCatalogReveal } from "@/modules/catalog/composables/useCatalogReveal"

import UiBadge from "@/ui/primitives/UiBadge.vue"
import UiIcon from "@/ui/primitives/UiIcon.vue"

const props = defineProps({
  products: {
    type: [Array, Object],
    default: () => []
  },
  currentProduct: {
    type: Object,
    default: null
  }
})

const { scope } = useCatalogReveal({
  stagger: 95
})

const safeProducts = computed(() => {
  const items = Array.isArray(props.products)
    ? props.products
    : props.products?.data || []

  const currentSlug = props.currentProduct?.slug || ""

  return items.filter((item) => {
    return item?.slug && item.slug !== currentSlug
  })
})

function getProductHref(product = {}) {
  if (!product.slug) {
    return "/catalogo"
  }

  return `/catalogo/${product.slug}`
}

function getStatusLabel(product = {}) {
  if (product.badge) return product.badge

  const total = Number(product.stock?.total ?? product.stockTotal ?? 0)

  if (total > 0) return "Disponible"

  return ""
}

function getStatusVariant(product = {}) {
  const total = Number(product.stock?.total ?? product.stockTotal ?? 0)

  if (total > 0) return "success"

  return "soft"
}
</script>

<style scoped>
.product-related {
  padding: 0.5rem 0 2rem;
}

.product-related [data-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.product-related [data-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.product-related__header {
  margin-bottom: 1rem;
  display: flex;
  justify-content: space-between;
  gap: 1rem;
  align-items: center;
}

.product-related__header h2 {
  margin: 0;
  color: var(--color-dark);
  font-size: clamp(1.55rem, 3vw, 2.15rem);
  line-height: 1.02;
  letter-spacing: -0.05em;
}

.product-related__header h2 span {
  color: var(--color-primary);
}

.product-related__view-all {
  min-height: 42px;
  padding: 0 0.95rem;
  display: inline-flex;
  align-items: center;
  gap: 0.42rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 12px;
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

.product-related__view-all:hover {
  transform: translateY(-2px);
  border-color: var(--color-primary-border);
  box-shadow: var(--shadow-sm);
}

.product-related__grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 1rem;
}

.product-related__card {
  position: relative;
  min-width: 0;
  min-height: 100%;
  overflow: hidden;
  display: grid;
  grid-template-rows: auto auto 1fr;
  border: 1px solid var(--color-border-soft);
  border-radius: 18px;
  background:
    radial-gradient(circle at 84% 0%, var(--color-primary-subtle), transparent 30%),
    var(--color-card);
  color: var(--color-dark);
  box-shadow: var(--shadow-sm);
  transition:
    transform var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.product-related__card:hover {
  transform: translateY(-4px);
  border-color: var(--color-primary-border);
  box-shadow: var(--shadow-md);
}

.product-related__top {
  min-height: 38px;
  padding: 0.85rem 0.9rem 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 0.55rem;
}

.product-related__brand {
  max-width: 130px;
  overflow: hidden;
  color: var(--color-text-muted);
  font-size: 0.75rem;
  font-weight: 950;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.product-related__media {
  height: 172px;
  margin-top: 0.4rem;
  padding: 0.75rem 1rem;
  display: grid;
  place-items: center;
  background:
    radial-gradient(circle at center, rgba(255, 255, 255, 0.98), transparent 40%),
    linear-gradient(180deg, #ffffff 0%, var(--color-card-soft) 100%);
}

.product-related__media img {
  width: min(90%, 220px);
  height: 142px;
  object-fit: contain;
  filter: drop-shadow(0 14px 16px rgba(7, 27, 47, 0.12));
  transition: transform var(--transition-slow);
}

.product-related__card:hover .product-related__media img {
  transform: scale(1.045) translateY(-2px);
}

.product-related__placeholder {
  display: grid;
  justify-items: center;
  gap: 0.4rem;
  color: var(--color-text-soft);
  font-size: 0.78rem;
  font-weight: 850;
}

.product-related__body {
  min-width: 0;
  padding: 0.95rem;
  padding-right: 3.1rem;
}

.product-related__title-link {
  color: var(--color-dark);
}

.product-related__body h3 {
  display: -webkit-box;
  min-height: 2.35em;
  margin: 0;
  overflow: hidden;
  color: var(--color-dark);
  font-size: 1rem;
  line-height: 1.17;
  letter-spacing: -0.03em;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
}

.product-related__body p {
  display: -webkit-box;
  min-height: 3.75em;
  margin: 0.48rem 0 0;
  overflow: hidden;
  color: var(--color-text-muted);
  font-size: 0.84rem;
  line-height: 1.45;
  -webkit-line-clamp: 3;
  -webkit-box-orient: vertical;
}

.product-related__button {
  position: absolute;
  right: 0.95rem;
  bottom: 0.95rem;
  width: 38px;
  height: 38px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border: 1px solid var(--color-border-soft);
  border-radius: 50%;
  background: #ffffff;
  color: var(--color-primary);
  box-shadow: var(--shadow-xs);
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    color var(--transition-base),
    border-color var(--transition-base);
}

.product-related__button:hover {
  transform: translateX(2px);
  border-color: var(--color-primary);
  background: var(--color-primary);
  color: #ffffff;
}

@media (min-width: 768px) and (max-width: 1180px) {
  .product-related__grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  .product-related__media {
    height: 145px;
  }
}

@media (max-width: 767px) {
  .product-related {
    padding: 0.4rem 0 1.2rem;
  }

  .product-related .container {
    width: min(100% - 2rem, var(--container-max-width));
  }

  .product-related__header {
    margin-bottom: 0.9rem;
  }

  .product-related__view-all {
    white-space: nowrap;
  }

  .product-related__grid {
    grid-template-columns: 1fr;
    gap: 0.9rem;
  }

  .product-related__card {
    min-height: 0;
    border-radius: 18px;
  }

  .product-related__card:hover {
    transform: none;
    box-shadow: var(--shadow-sm);
  }

  .product-related__media {
    height: 150px;
    margin-top: 0.7rem;
  }

  .product-related__media img {
    height: 126px;
  }

  .product-related__card:hover .product-related__media img {
    transform: none;
  }

  .product-related__body {
    padding-right: 3rem;
  }
}

@media (max-width: 420px) {
  .product-related__media {
    height: 135px;
  }

  .product-related__media img {
    height: 112px;
  }

  .product-related__body h3 {
    font-size: 0.95rem;
  }

  .product-related__body p {
    font-size: 0.82rem;
  }
}

@media (prefers-reduced-motion: reduce) {
  .product-related [data-reveal],
  .product-related__card,
  .product-related__view-all,
  .product-related__button,
  .product-related__media img {
    opacity: 1;
    transform: none;
    transition: none;
  }

  .product-related__card:hover,
  .product-related__view-all:hover,
  .product-related__button:hover,
  .product-related__card:hover .product-related__media img {
    transform: none;
  }
}
</style>