<template>
  <section ref="scope" class="product-hero">
    <div class="container">
      <nav
        v-if="safeBreadcrumbs.length"
        class="product-hero__breadcrumb"
        aria-label="Breadcrumb"
        data-reveal
      >
        <template
          v-for="(item, index) in safeBreadcrumbs"
          :key="`${item.label}-${index}`"
        >
          <span
            v-if="index > 0"
            class="product-hero__breadcrumb-separator"
            aria-hidden="true"
          >
            ›
          </span>

          <strong
            v-if="item.current || index === safeBreadcrumbs.length - 1"
            class="product-hero__breadcrumb-current"
            aria-current="page"
          >
            {{ item.label }}
          </strong>

          <Link
            v-else
            :href="item.href"
            class="product-hero__breadcrumb-link"
            :preserve-scroll="false"
            :preserve-state="false"
          >
            {{ item.label }}
          </Link>
        </template>
      </nav>

      <div class="product-hero__grid">
        <article class="product-hero__gallery-card" data-reveal>
          <ProductGallery
            :images="product.gallery"
            :alt="product.name"
            :label="product.label"
          />
        </article>

        <article class="product-hero__summary-card" data-reveal>
          <!-- <div class="product-hero__badges">
            <UiBadge
              v-if="discountLabel"
              variant="accent"
            >
              {{ discountLabel }}
            </UiBadge>

            <UiBadge
              v-if="stockLabel"
              :variant="stockVariant"
            >
              {{ stockLabel }}
            </UiBadge>
          </div> -->

          <h1>{{ product.name }}</h1>

          <p v-if="product.description">
            {{ product.description }}
          </p>

          <div class="product-hero__commerce">
            <span
              class="product-hero__stock-pill"
              :class="{ 'product-hero__stock-pill--backorder': isBackorder }"
            >
              {{ stockLabel || stockText }}
            </span>

            <div class="product-hero__price">
              <span>{{ hasPrice ? "Precio" : "Cotización" }}</span>
              <strong>{{ formattedPrice }}</strong>
              <small>{{ hasPrice ? "MXN · IVA incluido" : "Precio sujeto a confirmación" }}</small>
            </div>
          </div>

          <div class="product-hero__divider"></div>

          <div
            v-if="summarySpecs.length"
            class="product-hero__spec-grid"
          >
            <article
              v-for="item in summarySpecs"
              :key="item.label"
              class="product-hero__spec"
            >
              <span class="product-hero__spec-icon">
                <UiIcon :name="item.icon" :size="24" />
              </span>

              <div>
                <strong>{{ item.label }}</strong>
                <small>{{ item.value }}</small>
              </div>
            </article>
          </div>

          <div
            v-if="hasStockBranches"
            class="product-hero__stock"
          >
            <h2>Existencia por almacén</h2>

            <div class="product-hero__stock-list">
              <span
                v-for="item in product.stock.branches"
                :key="item.name"
              >
                <strong>{{ item.name }}</strong>
                <small>{{ item.quantity }}</small>
              </span>
            </div>
          </div>

          <div class="product-hero__actions">
            <UiButton
              type="button"
              variant="primary"
              size="lg"
              @click="addCurrentProduct"
            >
              {{ actionLabel }}
              <UiIcon name="cart" :size="18" />
            </UiButton>

            <UiButton
              href="/catalogo"
              variant="ghost"
              size="lg"
            >
              Volver al catálogo
            </UiButton>
          </div>
        </article>
      </div>
    </div>
  </section>
</template>

<script setup>
import { computed } from "vue"
import { Link } from "@inertiajs/vue3"
import { useCatalogReveal } from "@/modules/catalog/composables/useCatalogReveal"
import { useQuoteCart } from "@/modules/quote/composables/useQuoteCart"

import UiBadge from "@/ui/primitives/UiBadge.vue"
import UiButton from "@/ui/primitives/UiButton.vue"
import UiIcon from "@/ui/primitives/UiIcon.vue"
import ProductGallery from "@/modules/catalog/components/ProductGallery.vue"

const props = defineProps({
  product: {
    type: Object,
    required: true
  }
})

const { scope } = useCatalogReveal({
  stagger: 110,
  rootMargin: "0px 0px -8% 0px"
})

const { addItem } = useQuoteCart()

const iconMap = {
  marca: "tag",
  modelo: "box",
  código: "barcode",
  codigo: "barcode",
  clave: "file",
  sat: "file",
  garantía: "shield",
  garantia: "shield"
}

const safeBreadcrumbs = computed(() => {
  if (Array.isArray(props.product?.breadcrumbs) && props.product.breadcrumbs.length) {
    const productTypeLabel = String(props.product?.productTypeName || "").toLowerCase()

    return props.product.breadcrumbs
      .filter((item) => item?.label)
      .filter((item) => {
        if (!productTypeLabel) return true

        return String(item.label || "").toLowerCase() !== productTypeLabel
      })
      .map((item, index, items) => ({
        label: item.label,
        href: item.href || "/catalogo",
        current: Boolean(item.current || index === items.length - 1)
      }))
  }

  return [
    {
      label: "Inicio",
      href: "/",
      current: false
    },
    {
      label: "Productos",
      href: "/catalogo",
      current: false
    },
    props.product?.categoryName ? {
      label: props.product.categoryName,
      href: `/catalogo?categoria=${props.product.categorySlug}`,
      current: false
    } : null,
    {
      label: props.product?.shortName || props.product?.name || "Producto",
      href: props.product?.slug ? `/catalogo/${props.product.slug}` : "/catalogo",
      current: true
    }
  ].filter(Boolean)
})

const summarySpecs = computed(() => {
  const specs = Array.isArray(props.product.specs)
    ? props.product.specs
    : []

  return specs.slice(0, 5).map((row) => {
    const label = String(row[0] || "")
    const normalized = label.toLowerCase()

    const iconKey = Object.keys(iconMap).find((key) => {
      return normalized.includes(key)
    })

    return {
      label,
      value: row[1],
      icon: iconKey ? iconMap[iconKey] : "file"
    }
  })
})

const discountLabel = computed(() => {
  const discount = props.product.discounts?.[0]

  if (!discount) {
    return ""
  }

  return discount.nombre || discount.title || discount.name || ""
})

const stockTotal = computed(() => {
  const total = props.product.stock?.total

  if (total === undefined || total === null || total === "") {
    return null
  }

  return Number(total)
})

const stockStatus = computed(() => {
  if (props.product?.stockStatus) {
    return props.product.stockStatus
  }

  if (props.product?.stock_status) {
    return props.product.stock_status
  }

  if (props.product?.stock?.status) {
    return props.product.stock.status
  }

  if (stockTotal.value === null || Number.isNaN(stockTotal.value)) {
    return "in_stock"
  }

  return stockTotal.value > 0 ? "in_stock" : "backorder"
})

const isBackorder = computed(() => {
  return ["out_of_stock", "backorder", "under_request"].includes(stockStatus.value)
})

const stockText = computed(() => {
  return isBackorder.value ? "Bajo pedido" : "En stock"
})

const stockLabel = computed(() => {
  if (isBackorder.value) {
    return "Bajo pedido"
  }

  if (stockTotal.value === null || Number.isNaN(stockTotal.value)) {
    return "En stock"
  }

  return stockTotal.value > 0 ? "En stock" : "Bajo pedido"
})

const stockVariant = computed(() => {
  return isBackorder.value ? "soft" : "success"
})

const actionLabel = computed(() => {
  return isBackorder.value ? "Agregar bajo pedido" : "Agregar al carrito"
})

const hasStockBranches = computed(() => {
  return Array.isArray(props.product.stock?.branches) &&
    props.product.stock.branches.length > 0
})

const normalizedPrice = computed(() => {
  return extractPrice(props.product)
})

const hasPrice = computed(() => {
  return normalizedPrice.value !== null && normalizedPrice.value > 0
})

const formattedPrice = computed(() => {
  if (!hasPrice.value) {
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

function addCurrentProduct() {
  addItem({
    ...props.product,
    priceValue: normalizedPrice.value || 0,
    price: normalizedPrice.value || 0,
    stockStatus: stockStatus.value
  })
}
</script>

<style scoped>
.product-hero {
  padding: 1.55rem 0 1rem;
}

.product-hero [data-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.product-hero [data-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.product-hero__breadcrumb {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 0.65rem;
  margin-bottom: 1.2rem;
  color: var(--color-text-muted);
  font-size: 0.86rem;
  font-weight: 850;
}

.product-hero__breadcrumb a {
  color: var(--color-primary);
}

.product-hero__breadcrumb a:hover {
  color: var(--color-primary-hover);
}

.product-hero__breadcrumb strong {
  min-width: 0;
  max-width: 420px;
  overflow: hidden;
  color: var(--color-dark);
  font-weight: 950;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.product-hero__grid {
  display: grid;
  grid-template-columns: minmax(0, 1.05fr) minmax(420px, 0.95fr);
  gap: 1.4rem;
  align-items: stretch;
}

.product-hero__gallery-card,
.product-hero__summary-card {
  border: 1px solid var(--color-border-soft);
  border-radius: 22px;
  background: var(--color-card);
  box-shadow: var(--shadow-sm);
}

.product-hero__gallery-card {
  overflow: hidden;
}

.product-hero__summary-card {
  padding: 1.75rem;
  display: grid;
  align-content: center;
}

.product-hero__badges {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem;
}

.product-hero h1 {
  margin: 0.85rem 0 0;
  color: var(--color-dark);
  font-size: clamp(2rem, 3.2vw, 3.25rem);
  line-height: 1.02;
  letter-spacing: -0.055em;
}

.product-hero__summary-card > p {
  max-width: 620px;
  margin: 0.75rem 0 0;
  color: var(--color-text-muted);
  font-size: 1rem;
  line-height: 1.65;
}

.product-hero__commerce {
  width: min(100%, 440px);
  margin-top: 1.25rem;
  padding-top: 0.95rem;
  display: flex;
  justify-content: space-between;
  gap: 1rem;
  align-items: center;
  border-top: 1px solid var(--color-border-soft);
}

.product-hero__stock-pill {
  min-height: 30px;
  padding: 0 0.78rem;
  display: inline-flex;
  align-items: center;
  flex: 0 0 auto;
  border-radius: 999px;
  background: #ecfdf3;
  color: #079455;
  font-size: 0.78rem;
  font-weight: 950;
  white-space: nowrap;
}

.product-hero__stock-pill--backorder {
  background: #fff7ed;
  color: #c56b00;
}

.product-hero__price {
  min-width: 0;
  display: grid;
  justify-items: end;
  gap: 0.1rem;
  text-align: right;
}

.product-hero__price span {
  color: var(--color-text-muted);
  font-size: 0.72rem;
  font-weight: 950;
  text-transform: uppercase;
  letter-spacing: 0.08em;
}

.product-hero__price strong {
  max-width: 100%;
  overflow: hidden;
  color: var(--color-dark);
  font-size: clamp(1.55rem, 2.3vw, 2.05rem);
  line-height: 1;
  font-weight: 950;
  letter-spacing: -0.055em;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.product-hero__price small {
  color: var(--color-text-muted);
  font-size: 0.78rem;
  font-weight: 750;
  white-space: nowrap;
}

.product-hero__divider {
  height: 1px;
  margin: 1.45rem 0;
  background: var(--color-border-soft);
}

.product-hero__spec-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 1rem 1.2rem;
}

.product-hero__spec {
  display: grid;
  grid-template-columns: auto 1fr;
  gap: 0.72rem;
  align-items: center;
  transition:
    transform var(--transition-base),
    background var(--transition-base);
}

.product-hero__spec:hover {
  transform: translateY(-2px);
}

.product-hero__spec-icon {
  width: 48px;
  height: 48px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 12px;
  background: var(--color-primary-soft);
  color: var(--color-primary);
}

.product-hero__spec strong {
  display: block;
  color: var(--color-dark);
  font-size: 0.9rem;
  font-weight: 950;
  line-height: 1.2;
}

.product-hero__spec small {
  display: block;
  margin-top: 0.15rem;
  color: var(--color-text);
  font-size: 0.84rem;
  line-height: 1.2;
}

.product-hero__stock {
  margin-top: 1.35rem;
  padding: 1rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 16px;
  background: var(--color-surface);
}

.product-hero__stock h2 {
  margin: 0;
  color: var(--color-dark);
  font-size: 0.95rem;
  font-weight: 950;
}

.product-hero__stock-list {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 0.65rem;
  margin-top: 0.8rem;
}

.product-hero__stock-list span {
  padding: 0.7rem;
  display: grid;
  border: 1px solid var(--color-border-soft);
  border-radius: 12px;
  background: var(--color-card);
}

.product-hero__stock-list strong {
  color: var(--color-dark);
  font-size: 0.82rem;
}

.product-hero__stock-list small {
  margin-top: 0.15rem;
  color: var(--color-primary);
  font-size: 0.82rem;
  font-weight: 950;
}

.product-hero__actions {
  display: flex;
  flex-wrap: wrap;
  gap: 0.75rem;
  margin-top: 1.45rem;
}

@media (min-width: 768px) and (max-width: 1180px) {
  .product-hero__grid {
    grid-template-columns: 1fr;
  }

  .product-hero__spec-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 767px) {
  .product-hero {
    padding: 1rem 0 0.8rem;
  }

  .product-hero .container {
    width: min(100% - 2rem, var(--container-max-width));
  }

  .product-hero__breadcrumb {
    gap: 0.45rem;
    margin-bottom: 0.9rem;
    font-size: 0.78rem;
  }

  .product-hero__breadcrumb strong {
    max-width: 170px;
  }

  .product-hero__grid {
    grid-template-columns: 1fr;
    gap: 0;
    overflow: hidden;
    border: 1px solid var(--color-border-soft);
    border-radius: 20px;
    background: var(--color-card);
    box-shadow: var(--shadow-sm);
  }

  .product-hero__gallery-card,
  .product-hero__summary-card {
    border: 0;
    border-radius: 0;
    box-shadow: none;
  }

  .product-hero__summary-card {
    padding: 1.15rem;
  }

  .product-hero h1 {
    font-size: clamp(1.8rem, 8vw, 2.35rem);
  }

  .product-hero__summary-card > p {
    font-size: 0.94rem;
  }

  .product-hero__commerce {
    width: 100%;
    margin-top: 1rem;
    padding-top: 0.85rem;
  }

  .product-hero__stock-pill {
    min-height: 27px;
    padding: 0 0.65rem;
    font-size: 0.7rem;
  }

  .product-hero__price strong {
    font-size: 1.28rem;
  }

  .product-hero__price span {
    font-size: 0.66rem;
  }

  .product-hero__price small {
    font-size: 0.7rem;
  }

  .product-hero__divider {
    margin: 1.15rem 0;
  }

  .product-hero__spec-grid {
    grid-template-columns: 1fr;
    gap: 0.65rem;
  }

  .product-hero__spec {
    padding: 0.75rem;
    border: 1px solid var(--color-border-soft);
    border-radius: 12px;
    background: #ffffff;
  }

  .product-hero__spec:hover {
    transform: none;
  }

  .product-hero__spec-icon {
    width: 44px;
    height: 44px;
  }

  .product-hero__stock-list {
    grid-template-columns: 1fr;
  }

  .product-hero__actions {
    display: grid;
  }
}

@media (max-width: 420px) {
  .product-hero__commerce {
    display: grid;
    justify-items: start;
  }

  .product-hero__price {
    justify-items: start;
    text-align: left;
  }
}

@media (prefers-reduced-motion: reduce) {
  .product-hero [data-reveal],
  .product-hero__spec {
    opacity: 1;
    transform: none;
    transition: none;
  }
}
</style>