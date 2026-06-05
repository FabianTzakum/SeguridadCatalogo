<template>
  <main class="catalog-page">
    <CatalogHeroSection />

    <CatalogProductsSection
      :products="resolvedProducts"
      :categories="resolvedCategories"
      :filters="resolvedFilters"
      :pagination="resolvedPagination"
    />

    <!-- <CatalogBenefitsSection /> -->
  </main>
</template>

<script setup>
import { computed, onMounted, ref, watch } from "vue"
import { useRoute } from "vue-router"

import CatalogHeroSection from "@/modules/catalog/sections/CatalogHeroSection.vue"
import CatalogProductsSection from "@/modules/catalog/sections/CatalogProductsSection.vue"
// import CatalogBenefitsSection from "@/modules/catalog/sections/CatalogBenefitsSection.vue"

import { getPublicCatalogProducts } from "@/services/public/publicCatalogService"

const props = defineProps({
  products: {
    type: Object,
    default: null
  },
  categories: {
    type: Array,
    default: () => []
  },
  filters: {
    type: Object,
    default: () => ({})
  },
  pagination: {
    type: Object,
    default: null
  }
})

const route = useRoute()

const loadedProducts = ref({
  data: [],
  total: 0,
  page: 1,
  perPage: 8,
  totalPages: 1
})

const loadedCategories = ref([])

const resolvedProducts = computed(() => {
  return props.products || loadedProducts.value || {
    data: []
  }
})

const resolvedCategories = computed(() => {
  return props.categories.length ? props.categories : loadedCategories.value
})

const resolvedFilters = computed(() => {
  return {
    ...props.filters,
    ...route.query
  }
})

const resolvedPagination = computed(() => {
  return props.pagination || {
    total: resolvedProducts.value?.total || resolvedProducts.value?.totalItems || 0,
    page: resolvedProducts.value?.page || 1,
    perPage: resolvedProducts.value?.perPage || resolvedProducts.value?.pageSize || 8,
    totalPages: resolvedProducts.value?.totalPages || 1
  }
})

async function loadCatalog() {
  const response = await getPublicCatalogProducts({
    search: route.query.q || "",
    category: route.query.categoria || "",
    sort: route.query.orden || "recommended",
    page: Number(route.query.page || 1),
    perPage: Number(route.query.perPage || 8)
  })

  loadedProducts.value = response.products || response

  loadedCategories.value =
    response.categories ||
    response.filters?.categories ||
    []
}

onMounted(loadCatalog)

watch(
  () => route.query,
  () => {
    loadCatalog()
  },
  {
    deep: true
  }
)
</script>

<style scoped>
.catalog-page {
  min-height: 100vh;
  overflow: hidden;
  background: var(--color-body);
}
</style>
