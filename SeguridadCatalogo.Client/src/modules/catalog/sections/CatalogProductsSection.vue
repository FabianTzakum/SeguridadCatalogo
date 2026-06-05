<template>
  <section class="catalog-products">
    <div class="container catalog-products__layout">
      <CatalogSidebar
        :categories="safeCategories"
        :search="localFilters.q"
        :active-category-slug="localFilters.categoria"
        @update:search="updateSearch"
        @select-category="selectCategory"
        @clear="clearFilters"
      />

      <div class="catalog-products__results">
        <div class="catalog-products__mobile-search">
          <div class="catalog-products__mobile-search-control">
            <UiIcon name="search" :size="22" />

            <input
              :value="localFilters.q"
              type="search"
              placeholder="Buscar productos..."
              @input="updateSearch($event.target.value)"
            />
          </div>
        </div>

        <nav class="catalog-products__mobile-breadcrumb" aria-label="Breadcrumb móvil">
          <RouterLink to="/">Inicio</RouterLink>
          <span>›</span>
          <strong>Productos</strong>
        </nav>

        <CatalogToolbar
          :shown-count="safeProducts.length"
          :total-label="safePagination.total"
          :current-page="safePagination.page"
          :per-page="safePagination.perPage"
          :sort="localFilters.orden"
          :view-mode="viewMode"
          @update:sort="updateSort"
          @update:view-mode="updateViewMode"
          @open-filters="mobileFiltersOpen = true"
        />

        <div v-if="safeProducts.length === 0" class="catalog-products__state">
          <UiIcon name="search" :size="28" />

          <strong>No encontramos productos</strong>
          <span>Prueba con otra búsqueda o limpia los filtros.</span>

          <button type="button" @click="clearFilters">
            Limpiar filtros
          </button>
        </div>

        <div
          v-else
          class="catalog-products__grid"
          :class="`catalog-products__grid--${viewMode}`"
        >
          <ProductCard
            v-for="product in safeProducts"
            :key="product.id"
            :product="product"
            :view="viewMode === 'list' ? 'list' : 'grid'"
          />
        </div>

        <CatalogPagination
          :current-page="safePagination.page"
          :total-pages="safePagination.totalPages"
          @change="changePage"
        />
      </div>
    </div>

    <CatalogMobileDrawer
      :open="mobileFiltersOpen"
      :categories="safeCategories"
      :active-category-slug="localFilters.categoria"
      :search="localFilters.q"
      @close="mobileFiltersOpen = false"
      @select-category="selectCategoryFromDrawer"
      @update:search="updateSearch"
      @clear="clearFiltersFromDrawer"
    />
  </section>
</template>

<script setup>
import { computed, reactive, ref, watch } from "vue"
import { useRouter } from "vue-router"

import UiIcon from "@/ui/primitives/UiIcon.vue"

import ProductCard from "@/modules/catalog/components/ProductCard.vue"
import CatalogSidebar from "@/modules/catalog/components/CatalogSidebar.vue"
import CatalogToolbar from "@/modules/catalog/components/CatalogToolbar.vue"
import CatalogMobileDrawer from "@/modules/catalog/components/CatalogMobileDrawer.vue"
import CatalogPagination from "@/modules/catalog/components/CatalogPagination.vue"

const router = useRouter()

const props = defineProps({
  products: {
    type: Object,
    required: true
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
    default: () => ({
      total: 0,
      page: 1,
      perPage: 8,
      totalPages: 1
    })
  }
})

const mobileFiltersOpen = ref(false)
const viewMode = ref("compact")

const localFilters = reactive({
  q: props.filters.q || "",
  categoria: props.filters.categoria || "",
  orden: props.filters.orden || "recommended",
  page: Number(props.filters.page || props.pagination.page || 1),
  perPage: Number(props.filters.perPage || props.pagination.perPage || 8)
})

const safeProducts = computed(() => {
  if (Array.isArray(props.products)) {
    return props.products
  }

  if (Array.isArray(props.products?.data)) {
    return props.products.data
  }

  if (Array.isArray(props.products?.items)) {
    return props.products.items
  }

  return []
})

const safeCategories = computed(() => {
  if (Array.isArray(props.categories)) {
    return props.categories
  }

  if (Array.isArray(props.categories?.data)) {
    return props.categories.data
  }

  if (Array.isArray(props.categories?.items)) {
    return props.categories.items
  }

  return []
})

const safePagination = computed(() => {
  return {
    total: Number(
      props.pagination?.total ||
        props.pagination?.totalItems ||
        props.products?.total ||
        props.products?.totalItems ||
        props.products?.meta?.total ||
        0
    ),
    page: Number(
      props.pagination?.page ||
        props.products?.page ||
        props.products?.meta?.current_page ||
        1
    ),
    perPage: Number(
      props.pagination?.perPage ||
        props.pagination?.pageSize ||
        props.products?.perPage ||
        props.products?.pageSize ||
        props.products?.meta?.per_page ||
        8
    ),
    totalPages: Number(
      props.pagination?.totalPages ||
        props.products?.totalPages ||
        props.products?.meta?.last_page ||
        1
    )
  }
})

function visitCatalog(extra = {}) {
  const nextFilters = {
    ...localFilters,
    ...extra
  }

  const query = {
    ...(nextFilters.q ? { q: nextFilters.q } : {}),
    ...(nextFilters.categoria ? { categoria: nextFilters.categoria } : {}),
    ...(nextFilters.orden !== "recommended" ? { orden: nextFilters.orden } : {}),
    ...(Number(nextFilters.page) > 1 ? { page: nextFilters.page } : {}),
    ...(Number(nextFilters.perPage) !== 8 ? { perPage: nextFilters.perPage } : {})
  }

  router.push({
    name: "catalog.index",
    query
  })
}

function updateSearch(value) {
  localFilters.q = value
  localFilters.page = 1
  visitCatalog()
}

function updateSort(value) {
  localFilters.orden = value
  localFilters.page = 1
  visitCatalog()
}

function updateViewMode(value) {
  viewMode.value = value
}

function selectCategory(slug) {
  localFilters.categoria = localFilters.categoria === slug ? "" : slug
  localFilters.page = 1
  visitCatalog()
}

function selectCategoryFromDrawer(slug) {
  localFilters.categoria = slug
  localFilters.page = 1
  mobileFiltersOpen.value = false
  visitCatalog()
}

function clearFilters() {
  localFilters.q = ""
  localFilters.categoria = ""
  localFilters.orden = "recommended"
  localFilters.page = 1
  visitCatalog()
}

function clearFiltersFromDrawer() {
  clearFilters()
  mobileFiltersOpen.value = false
}

function changePage(page) {
  const nextPage = Math.max(1, Number(page) || 1)

  localFilters.page = nextPage

  visitCatalog()

  const section = document.querySelector(".catalog-products")

  if (section) {
    section.scrollIntoView({
      behavior: "smooth",
      block: "start"
    })
  }
}

watch(
  () => props.filters,
  (nextFilters) => {
    localFilters.q = nextFilters.q || ""
    localFilters.categoria = nextFilters.categoria || ""
    localFilters.orden = nextFilters.orden || "recommended"
    localFilters.page = Number(nextFilters.page || 1)
    localFilters.perPage = Number(nextFilters.perPage || 8)
  },
  {
    deep: true
  }
)
</script>

<style scoped>
.catalog-products {
  padding: 2rem 0 0;
  background:
    radial-gradient(circle at center top, var(--color-primary-subtle), transparent 35%),
    var(--color-body);
}

.catalog-products__layout {
  display: grid;
  grid-template-columns: 310px minmax(0, 1fr);
  gap: 2rem;
  align-items: start;
}

.catalog-products__results {
  min-width: 0;
  width: 100%;
  margin-bottom: 3rem;
}

.catalog-products__mobile-search,
.catalog-products__mobile-breadcrumb {
  display: none;
}

.catalog-products__grid {
  min-width: 0;
  width: 100%;
}

.catalog-products__grid--compact {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 1.15rem;
  align-items: stretch;
}

.catalog-products__grid--list {
  display: grid;
  grid-template-columns: 1fr;
  gap: 1rem;
}

.catalog-products__state {
  min-height: 230px;
  padding: 2rem;
  display: grid;
  place-items: center;
  align-content: center;
  gap: 0.65rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 14px;
  background: var(--color-card);
  color: var(--color-text-muted);
  text-align: center;
  box-shadow: var(--shadow-xs);
}

.catalog-products__state svg {
  color: var(--color-primary);
}

.catalog-products__state strong {
  color: var(--color-dark);
  font-size: 1rem;
  font-weight: 950;
}

.catalog-products__state span {
  max-width: 340px;
  font-size: 0.9rem;
  line-height: 1.55;
}

.catalog-products__state button {
  min-height: 42px;
  margin-top: 0.35rem;
  padding: 0 1rem;
  border: 0;
  border-radius: 13px;
  background: var(--color-primary);
  color: #ffffff;
  font-weight: 950;
  cursor: pointer;
  box-shadow: var(--shadow-blue);
}

@media (min-width: 1440px) {
  .catalog-products__layout {
    grid-template-columns: 320px minmax(0, 1fr);
    gap: 2.2rem;
  }

  .catalog-products__grid--compact {
    gap: 1.25rem;
  }
}

@media (max-width: 1180px) {
  .catalog-products__layout {
    grid-template-columns: 1fr;
  }

  .catalog-products__grid--compact {
    grid-template-columns: repeat(3, minmax(0, 1fr));
  }
}

@media (max-width: 920px) {
  .catalog-products__grid--compact {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 767px) {
  .catalog-products {
    padding: 1rem 0 2.4rem;
  }

  .catalog-products__layout {
    width: min(100% - 1.25rem, var(--container-max-width));
    grid-template-columns: 1fr;
    gap: 0.85rem;
  }

  .catalog-products__mobile-search {
    display: block;
  }

  .catalog-products__mobile-search-control {
    min-height: 52px;
    padding: 0 0.95rem;
    display: grid;
    grid-template-columns: auto minmax(0, 1fr);
    gap: 0.65rem;
    align-items: center;
    border: 1px solid var(--color-border-soft);
    border-radius: 17px;
    background: #ffffff;
    color: var(--color-primary);
    box-shadow: var(--shadow-xs);
  }

  .catalog-products__mobile-search-control input {
    width: 100%;
    min-width: 0;
    border: 0;
    outline: 0;
    background: transparent;
    color: var(--color-dark);
    font: inherit;
    font-size: 0.95rem;
    font-weight: 800;
  }

  .catalog-products__mobile-search-control input::placeholder {
    color: var(--color-text-soft);
  }

  .catalog-products__mobile-breadcrumb {
    display: flex;
    gap: 0.45rem;
    align-items: center;
    color: var(--color-text-muted);
    font-size: 0.78rem;
    font-weight: 850;
  }

  .catalog-products__mobile-breadcrumb a {
    color: var(--color-text-muted);
  }

  .catalog-products__mobile-breadcrumb strong {
    color: var(--color-dark);
  }

  .catalog-products__grid--compact,
  .catalog-products__grid--list {
    grid-template-columns: 1fr;
    gap: 0.9rem;
  }

  .catalog-products__state {
    min-height: 220px;
    padding: 1.35rem;
    border-radius: 18px;
  }
}

@media (prefers-reduced-motion: reduce) {
  .catalog-products__state button {
    transition: none;
  }
}
</style>
