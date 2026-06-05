<template>
  <main class="product-detail-page">
    <template v-if="safeProduct">
      <ProductHeroSection :product="safeProduct" />

      <ProductDetailsSection :product="safeProduct" />

      <ProductRelatedSection
        v-if="safeRelatedProducts.length"
        :products="safeRelatedProducts"
        :current-product="safeProduct"
      />

      <ProductSupportSection :product="safeProduct" />
    </template>

    <template v-else>
      <section class="product-detail-page__state">
        <div class="container product-detail-page__state-card">
          <UiIcon name="search" :size="36" />

          <h1>Producto no encontrado</h1>

          <p>
            El producto solicitado no está disponible o cambió de ubicación.
          </p>

          <RouterLink to="/catalogo">
            Ver catálogo
          </RouterLink>
        </div>
      </section>
    </template>
  </main>
</template>

<script setup>
import { computed, onMounted, watch } from "vue"
import { useRoute } from "vue-router"

import UiIcon from "@/ui/primitives/UiIcon.vue"

import ProductHeroSection from "@/modules/catalog/sections/ProductHeroSection.vue"
import ProductDetailsSection from "@/modules/catalog/sections/ProductDetailsSection.vue"
import ProductRelatedSection from "@/modules/catalog/sections/ProductRelatedSection.vue"
import ProductSupportSection from "@/modules/catalog/sections/ProductSupportSection.vue"

import { useCatalogStore } from "@/stores/public/catalogStore"

const props = defineProps({
  product: {
    type: Object,
    default: null
  },
  relatedProducts: {
    type: [Array, Object],
    default: () => []
  }
})

const route = useRoute()
const catalogStore = useCatalogStore()

const safeProduct = computed(() => {
  return props.product?.data || props.product || catalogStore.product || null
})

const safeRelatedProducts = computed(() => {
  if (Array.isArray(props.relatedProducts)) {
    return props.relatedProducts
  }

  if (Array.isArray(props.relatedProducts?.data)) {
    return props.relatedProducts.data
  }

  return catalogStore.relatedProducts || []
})

function loadProduct() {
  const slug = route.params.slug

  if (!slug || props.product) {
    return
  }

  catalogStore.loadProductBySlug(slug)
}

onMounted(loadProduct)

watch(
  () => route.params.slug,
  () => {
    loadProduct()
  }
)
</script>

<style scoped>
.product-detail-page {
  min-height: 100vh;
  overflow: hidden;
  background: var(--color-body);
}

.product-detail-page__state {
  min-height: 70vh;
  display: grid;
  place-items: center;
  padding: 4rem 0;
}

.product-detail-page__state-card {
  max-width: 520px;
  padding: 2rem;
  display: grid;
  justify-items: center;
  gap: 1rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 22px;
  background: #ffffff;
  text-align: center;
  box-shadow: var(--shadow-md);
}

.product-detail-page__state-card svg {
  color: var(--color-primary);
}

.product-detail-page__state-card h1 {
  margin: 0;
  color: var(--color-text);
  font-size: clamp(1.8rem, 4vw, 2.5rem);
}

.product-detail-page__state-card p {
  margin: 0;
  color: var(--color-text-muted);
  line-height: 1.7;
}

.product-detail-page__state-card a {
  min-height: 44px;
  padding: 0 1.2rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 999px;
  color: #ffffff;
  background: var(--color-primary);
  font-weight: 800;
}
</style>
