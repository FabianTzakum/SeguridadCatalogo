<template>
  <article
    class="product-card"
    :class="{ 'product-card--list': view === 'list' }"
  >
    <RouterLink
      :to="`/catalogo/${product.slug}`"
      class="product-card__media-wrap"
    >
      <img
        v-if="product.image"
        :src="product.image"
        :alt="product.shortName || product.name"
        class="product-card__image"
        loading="lazy"
      />

      <span v-else class="product-card__empty">
        <UiIcon name="package" :size="34" />
        Sin imagen
      </span>
    </RouterLink>

    <div class="product-card__body">
      <div class="product-card__meta">
        <span v-if="product.brand">{{ product.brand }}</span>
        <span v-if="product.model">{{ product.model }}</span>
      </div>

      <RouterLink
        :to="`/catalogo/${product.slug}`"
        class="product-card__title-link"
      >
        <h3 class="product-card__title">
          {{ product.shortName || product.name }}
        </h3>
      </RouterLink>

      <p class="product-card__description">
        {{ product.shortDescription || product.name }}
      </p>

      <div class="product-card__specs">
        <span v-if="product.code">
          <UiIcon name="barcode" :size="15" />
          {{ product.code }}
        </span>

        <span v-if="product.warrantyMonths">
          <UiIcon name="shield" :size="15" />
          {{ product.warrantyMonths }} meses
        </span>
      </div>

      <div class="product-card__commerce">
        <span
          class="product-card__stock-pill"
          :class="{ 'product-card__stock-pill--backorder': isBackorder }"
        >
          {{ stockLabel }}
        </span>

        <div class="product-card__price">
          <strong>{{ formattedPrice }}</strong>
          <small>{{ hasValidPrice ? "IVA incluido" : "Confirmar precio" }}</small>
        </div>
      </div>

      <div class="product-card__footer">
        <button
          class="product-card__cart-button"
          :class="{ 'product-card__cart-button--backorder': isBackorder }"
          type="button"
          @click.stop.prevent="addToCart"
        >
          <UiIcon name="shoppingCart" :size="17" />
          <span>{{ actionLabel }}</span>
        </button>

        <RouterLink
          :to="`/catalogo/${product.slug}`"
          class="product-card__button-icon"
          aria-label="Ver producto"
        >
          <UiIcon name="arrowRight" :size="18" />
        </RouterLink>
      </div>
    </div>
  </article>
</template>

<script setup>
import { computed } from "vue"

import UiIcon from "@/ui/primitives/UiIcon.vue"
import { useQuoteCart } from "@/modules/quote/composables/useQuoteCart"

const props = defineProps({
  product: {
    type: Object,
    required: true
  },
  view: {
    type: String,
    default: "grid"
  }
})

const { addItem } = useQuoteCart()

const stockStatus = computed(() => {
  return (
    props.product?.stockStatus ||
    props.product?.stock_status ||
    props.product?.stock?.status ||
    "in_stock"
  )
})

const isBackorder = computed(() => {
  return ["out_of_stock", "backorder", "under_request"].includes(stockStatus.value)
})

const stockLabel = computed(() => {
  return isBackorder.value ? "Bajo pedido" : "En stock"
})

const actionLabel = computed(() => {
  return isBackorder.value ? "Agregar bajo pedido" : "Agregar al carrito"
})

const normalizedPrice = computed(() => {
  return extractPrice(props.product)
})

const hasValidPrice = computed(() => {
  return normalizedPrice.value !== null && normalizedPrice.value > 0
})

const formattedPrice = computed(() => {
  if (!hasValidPrice.value) {
    return "A cotizar"
  }

  return new Intl.NumberFormat("es-MX", {
    style: "currency",
    currency: extractCurrency(props.product)
  }).format(normalizedPrice.value)
})

function extractPrice(product = {}) {
  const rawValue =
    product?.price?.value ??
    product?.priceValue ??
    product?.price?.amount ??
    product?.price?.raw ??
    product?.price

  if (rawValue === null || rawValue === undefined || rawValue === "") {
    return null
  }

  if (typeof rawValue === "object") {
    return null
  }

  const number = Number(rawValue)

  return Number.isFinite(number) ? number : null
}

function extractCurrency(product = {}) {
  return product?.price?.currency || product?.currency || "MXN"
}

function addToCart() {
  addItem({
    ...props.product,
    priceValue: normalizedPrice.value || 0,
    price: normalizedPrice.value || 0,
    stockStatus: stockStatus.value
  })
}
</script>

<style scoped>
.product-card {
  position: relative;
  min-width: 0;
  height: 100%;
  overflow: hidden;
  display: grid;
  grid-template-rows: auto 1fr;
  border: 1px solid var(--color-border-soft);
  border-radius: 18px;
  background:
    radial-gradient(circle at 86% 0%, var(--color-primary-subtle), transparent 32%),
    var(--color-card);
  color: var(--color-dark);
  box-shadow: var(--shadow-sm);
  transition:
    transform var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base),
    background var(--transition-base);
}

.product-card:hover {
  transform: translateY(-4px);
  border-color: var(--color-primary-border);
  box-shadow: var(--shadow-md);
}

.product-card__media-wrap {
  position: relative;
  min-height: 188px;
  padding: 1.05rem;
  display: grid;
  place-items: center;
  background:
    radial-gradient(circle at center, rgba(255, 255, 255, 0.98), transparent 42%),
    linear-gradient(180deg, #ffffff 0%, var(--color-card-soft) 100%);
}

.product-card__media-wrap::after {
  content: "";
  position: absolute;
  left: 50%;
  bottom: 1.05rem;
  width: 54%;
  height: 14px;
  border-radius: 50%;
  background: rgba(7, 27, 47, 0.08);
  filter: blur(8px);
  transform: translateX(-50%);
}

.product-card__image {
  position: relative;
  z-index: 2;
  width: min(88%, 250px);
  height: 148px;
  object-fit: contain;
  filter: drop-shadow(0 16px 18px rgba(7, 27, 47, 0.13));
  transition:
    transform var(--transition-slow),
    filter var(--transition-base);
}

.product-card:hover .product-card__image {
  transform: scale(1.045) translateY(-2px);
  filter: drop-shadow(0 22px 24px rgba(7, 27, 47, 0.16));
}

.product-card__empty {
  position: relative;
  z-index: 2;
  display: grid;
  justify-items: center;
  gap: 0.45rem;
  color: var(--color-text-soft);
  font-size: 0.82rem;
  font-weight: 850;
}

.product-card__body {
  min-width: 0;
  min-height: 0;
  padding: 1rem;
  display: grid;
  grid-template-rows: auto auto auto auto 1fr auto;
  align-content: start;
}

.product-card__meta {
  min-width: 0;
  display: flex;
  flex-wrap: wrap;
  gap: 0.4rem;
}

.product-card__meta span {
  min-width: 0;
  max-width: 100%;
  min-height: 24px;
  padding: 0 0.55rem;
  display: inline-flex;
  align-items: center;
  border-radius: var(--radius-pill);
  background: var(--color-surface);
  color: var(--color-text-muted);
  font-size: 0.7rem;
  font-weight: 900;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.product-card__title-link {
  color: inherit;
}

.product-card__title {
  display: -webkit-box;
  margin: 0.72rem 0 0;
  min-height: 2.38em;
  overflow: hidden;
  color: var(--color-dark);
  font-size: 1.02rem;
  line-height: 1.18;
  letter-spacing: -0.03em;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
}

.product-card__description {
  display: -webkit-box;
  min-height: 2.78em;
  margin: 0.46rem 0 0;
  overflow: hidden;
  color: var(--color-text-muted);
  font-size: 0.82rem;
  line-height: 1.38;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
}

.product-card__specs {
  display: flex;
  flex-wrap: wrap;
  gap: 0.45rem;
  margin-top: 0.78rem;
}

.product-card__specs span {
  min-width: 0;
  min-height: 27px;
  max-width: 100%;
  padding: 0 0.58rem;
  display: inline-flex;
  align-items: center;
  gap: 0.35rem;
  border-radius: var(--radius-pill);
  background: var(--color-primary-soft);
  color: var(--color-primary);
  font-size: 0.7rem;
  font-weight: 900;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.product-card__commerce {
  align-self: end;
  margin-top: 0.85rem;
  padding-top: 0.75rem;
  display: flex;
  justify-content: space-between;
  gap: 0.85rem;
  align-items: center;
  border-top: 1px solid var(--color-border-soft);
}

.product-card__stock-pill {
  min-height: 26px;
  padding: 0 0.65rem;
  display: inline-flex;
  align-items: center;
  flex: 0 0 auto;
  border-radius: 999px;
  background: #ecfdf3;
  color: #079455;
  font-size: 0.72rem;
  font-weight: 900;
  white-space: nowrap;
}

.product-card__stock-pill--backorder {
  background: #fff7ed;
  color: #c56b00;
}

.product-card__price {
  min-width: 0;
  display: grid;
  justify-items: end;
  gap: 0.08rem;
  text-align: right;
}

.product-card__price strong {
  max-width: 100%;
  overflow: hidden;
  color: var(--color-dark);
  font-size: 1.08rem;
  line-height: 1;
  font-weight: 950;
  letter-spacing: -0.045em;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.product-card__price small {
  color: var(--color-text-muted);
  font-size: 0.68rem;
  font-weight: 750;
  white-space: nowrap;
}

.product-card__footer {
  margin-top: 0.85rem;
  display: grid;
  grid-template-columns: minmax(0, 1fr) auto;
  gap: 0.75rem;
  align-items: center;
}

.product-card__cart-button {
  min-height: 40px;
  min-width: 0;
  padding: 0 0.85rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.45rem;
  border: 0;
  border-radius: 13px;
  background: var(--color-primary);
  color: #ffffff;
  font-size: 0.82rem;
  font-weight: 950;
  cursor: pointer;
  box-shadow: var(--shadow-blue);
}

.product-card__cart-button--backorder {
  background: linear-gradient(135deg, #c56b00, #e58b00);
  box-shadow: 0 12px 24px rgba(197, 107, 0, 0.22);
}

.product-card__button-icon {
  width: 40px;
  height: 40px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border: 1px solid var(--color-border-soft);
  border-radius: 50%;
  background: #ffffff;
  color: var(--color-primary);
  box-shadow: var(--shadow-xs);
  transition:
    background var(--transition-base),
    color var(--transition-base),
    border-color var(--transition-base),
    transform var(--transition-base);
}

.product-card:hover .product-card__button-icon {
  transform: translateX(2px);
  border-color: var(--color-primary);
  background: var(--color-primary);
  color: #ffffff;
}

.product-card--list {
  grid-template-columns: 230px minmax(0, 1fr);
  grid-template-rows: auto;
}

.product-card--list .product-card__media-wrap {
  min-height: 216px;
  height: 100%;
}

.product-card--list .product-card__body {
  align-content: center;
}

.product-card--list .product-card__title,
.product-card--list .product-card__description {
  min-height: auto;
  -webkit-line-clamp: 2;
}

.product-card--list .product-card__commerce {
  align-self: auto;
}

@media (max-width: 767px) {
  .product-card,
  .product-card--list {
    grid-template-columns: 128px minmax(0, 1fr);
    grid-template-rows: auto;
    min-height: 190px;
    border-radius: 18px;
  }

  .product-card:hover {
    transform: none;
    box-shadow: var(--shadow-sm);
  }

  .product-card__media-wrap,
  .product-card--list .product-card__media-wrap {
    min-height: 100%;
    padding: 0.75rem;
    align-content: center;
  }

  .product-card__image {
    width: min(96%, 118px);
    height: 110px;
    filter: drop-shadow(0 12px 14px rgba(7, 27, 47, 0.12));
  }

  .product-card:hover .product-card__image {
    transform: none;
    filter: drop-shadow(0 12px 14px rgba(7, 27, 47, 0.12));
  }

  .product-card__body {
    padding: 0.82rem 0.82rem 0.82rem 0.78rem;
    grid-template-rows: auto auto auto 1fr auto;
  }

  .product-card__meta span {
    min-height: 21px;
    padding: 0 0.45rem;
    font-size: 0.62rem;
  }

  .product-card__title {
    min-height: auto;
    margin-top: 0.48rem;
    font-size: 0.94rem;
    line-height: 1.16;
    -webkit-line-clamp: 2;
  }

  .product-card__description {
    min-height: auto;
    margin-top: 0.35rem;
    font-size: 0.76rem;
    line-height: 1.34;
    -webkit-line-clamp: 2;
  }

  .product-card__specs {
    display: none;
  }

  .product-card__commerce {
    margin-top: 0.55rem;
    padding-top: 0.55rem;
    gap: 0.5rem;
  }

  .product-card__stock-pill {
    min-height: 23px;
    padding: 0 0.5rem;
    font-size: 0.64rem;
  }

  .product-card__price strong {
    font-size: 0.96rem;
  }

  .product-card__price small {
    display: none;
  }

  .product-card__footer {
    margin-top: 0.65rem;
    gap: 0.5rem;
  }

  .product-card__cart-button {
    min-height: 36px;
    padding: 0 0.65rem;
    font-size: 0.74rem;
  }

  .product-card__button-icon {
    width: 34px;
    height: 34px;
  }
}

@media (max-width: 380px) {
  .product-card,
  .product-card--list {
    grid-template-columns: 112px minmax(0, 1fr);
  }

  .product-card__image {
    width: min(96%, 102px);
    height: 98px;
  }

  .product-card__body {
    padding: 0.72rem;
  }

  .product-card__title {
    font-size: 0.88rem;
  }

  .product-card__description {
    font-size: 0.72rem;
  }

  .product-card__cart-button span {
    display: none;
  }
}

@media (prefers-reduced-motion: reduce) {
  .product-card,
  .product-card__image,
  .product-card__button-icon {
    transition: none;
  }

  .product-card:hover,
  .product-card:hover .product-card__image,
  .product-card:hover .product-card__button-icon {
    transform: none;
  }
}
</style>
