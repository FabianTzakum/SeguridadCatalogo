<template>
  <aside class="catalog-sidebar" aria-label="Filtros del catálogo">
    <div class="catalog-sidebar__card">
      <header class="catalog-sidebar__header">
        <div>
          <span>Filtros</span>
          <h2>Explorar catálogo</h2>
        </div>

        <button
          v-if="hasActiveFilters"
          class="catalog-sidebar__clear"
          type="button"
          @click="$emit('clear')"
        >
          Limpiar
        </button>
      </header>

      <div class="catalog-sidebar__search">
        <UiIcon name="search" :size="19" />

        <input
          :value="search"
          type="search"
          placeholder="Buscar producto..."
          @input="$emit('update:search', $event.target.value)"
        />
      </div>

      <section class="catalog-sidebar__section">
        <div class="catalog-sidebar__section-head">
          <span>Categorías</span>
          <small>{{ categories.length }}</small>
        </div>

        <div class="catalog-sidebar__categories">
          <button
            class="catalog-sidebar__category"
            :class="{ 'catalog-sidebar__category--active': !activeCategorySlug }"
            type="button"
            @click="$emit('select-category', '')"
          >
            <span class="catalog-sidebar__category-icon">
              <UiIcon name="grid" :size="18" />
            </span>

            <span class="catalog-sidebar__category-content">
              <strong>Todo el catálogo</strong>
              <small>Ver todos los productos</small>
            </span>

            <span class="catalog-sidebar__category-indicator">
              <UiIcon name="chevronRight" :size="17" />
            </span>
          </button>

          <button
            v-for="category in categories"
            :key="getCategorySlug(category)"
            class="catalog-sidebar__category"
            :class="{
              'catalog-sidebar__category--active': activeCategorySlug === getCategorySlug(category)
            }"
            type="button"
            @click="$emit('select-category', getCategorySlug(category))"
          >
            <span class="catalog-sidebar__category-icon">
              <UiIcon :name="getCategoryIcon(category)" :size="18" />
            </span>

            <span class="catalog-sidebar__category-content">
              <strong>{{ getCategoryTitle(category) }}</strong>
              <small>{{ getCategoryDescription(category) }}</small>
            </span>

            <span class="catalog-sidebar__category-indicator">
              <UiIcon name="chevronRight" :size="17" />
            </span>
          </button>
        </div>
      </section>

      <section class="catalog-sidebar__help">
        <span class="catalog-sidebar__help-icon">
          <UiIcon name="headphones" :size="22" />
        </span>

        <div>
          <strong>¿No sabes qué elegir?</strong>
          <p>
            Cuéntanos tu necesidad y te ayudamos a seleccionar el equipo adecuado.
          </p>
        </div>

        <a href="/contacto">
          Solicitar asesoría
          <UiIcon name="arrowRight" :size="16" />
        </a>
      </section>
    </div>
  </aside>
</template>

<script setup>
import { computed } from "vue"

import UiIcon from "@/ui/primitives/UiIcon.vue"

const props = defineProps({
  categories: {
    type: Array,
    default: () => []
  },
  search: {
    type: String,
    default: ""
  },
  activeCategorySlug: {
    type: String,
    default: ""
  }
})

defineEmits([
  "update:search",
  "select-category",
  "clear"
])

const hasActiveFilters = computed(() => {
  return Boolean(props.search || props.activeCategorySlug)
})

function getCategorySlug(category = {}) {
  return category.slug || category.value || category.id || ""
}

function getCategoryTitle(category = {}) {
  return category.name || category.title || category.label || "Categoría"
}

function getCategoryDescription(category = {}) {
  return (
    category.description ||
    category.shortDescription ||
    category.summary ||
    "Productos y soluciones disponibles"
  )
}

function getCategoryIcon(category = {}) {
  const icon = category.icon || category.iconName || ""

  if (icon) return icon

  const slug = getCategorySlug(category)

  const icons = {
    videovigilancia: "camera",
    redes: "network",
    alarmas: "alarm",
    "barreras-vehiculares": "barrier",
    energia: "zap",
    solar: "zap"
  }

  return icons[slug] || "package"
}
</script>

<style scoped>
.catalog-sidebar {
  position: sticky;
  top: 1rem;
  min-width: 0;
}

.catalog-sidebar__card {
  overflow: hidden;
  margin-bottom: 3rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 18px;
  background: var(--color-card);
  box-shadow: var(--shadow-sm);
}

.catalog-sidebar__header {
  padding: 1.05rem;
  display: grid;
  grid-template-columns: minmax(0, 1fr) auto;
  gap: 1rem;
  align-items: start;
  border-bottom: 1px solid var(--color-border-soft);
  background:
    radial-gradient(circle at top right, var(--color-primary-subtle), transparent 36%),
    #ffffff;
}

.catalog-sidebar__header span {
  display: block;
  color: var(--color-primary);
  font-size: 0.7rem;
  font-weight: 950;
  letter-spacing: 0.08em;
  text-transform: uppercase;
}

.catalog-sidebar__header h2 {
  margin: 0.28rem 0 0;
  color: var(--color-dark);
  font-size: 1.18rem;
  line-height: 1.12;
  letter-spacing: -0.045em;
}

.catalog-sidebar__clear {
  min-height: 32px;
  padding: 0 0.65rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 999px;
  background: #ffffff;
  color: var(--color-primary);
  font-size: 0.72rem;
  font-weight: 950;
  cursor: pointer;
  transition:
    background var(--transition-base),
    border-color var(--transition-base),
    color var(--transition-base);
}

.catalog-sidebar__clear:hover {
  border-color: var(--color-primary-border);
  background: var(--color-primary-soft);
}

.catalog-sidebar__search {
  min-height: 48px;
  margin: 1rem;
  padding: 0 0.85rem;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr);
  gap: 0.62rem;
  align-items: center;
  border: 1px solid var(--color-border-soft);
  border-radius: 14px;
  background: #ffffff;
  color: var(--color-primary);
  box-shadow: var(--shadow-xs);
}

.catalog-sidebar__search input {
  width: 100%;
  min-width: 0;
  border: 0;
  outline: 0;
  background: transparent;
  color: var(--color-dark);
  font: inherit;
  font-size: 0.9rem;
  font-weight: 800;
}

.catalog-sidebar__search input::placeholder {
  color: var(--color-text-soft);
}

.catalog-sidebar__section {
  padding: 0 1rem 1rem;
}

.catalog-sidebar__section-head {
  margin-bottom: 0.7rem;
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.catalog-sidebar__section-head span {
  color: var(--color-dark);
  font-size: 0.82rem;
  font-weight: 950;
}

.catalog-sidebar__section-head small {
  min-width: 26px;
  min-height: 24px;
  padding: 0 0.45rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 999px;
  background: var(--color-primary-soft);
  color: var(--color-primary);
  font-size: 0.72rem;
  font-weight: 950;
}

.catalog-sidebar__categories {
  display: grid;
  gap: 0.55rem;
}

.catalog-sidebar__category {
  width: 100%;
  min-width: 0;
  padding: 0.72rem;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr) auto;
  gap: 0.7rem;
  align-items: center;
  border: 1px solid var(--color-border-soft);
  border-radius: 14px;
  background: #ffffff;
  color: var(--color-dark);
  text-align: left;
  cursor: pointer;
  box-shadow: var(--shadow-xs);
  transition:
    background var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base),
    transform var(--transition-base);
}

.catalog-sidebar__category:hover {
  transform: translateY(-1px);
  border-color: var(--color-primary-border);
  box-shadow: var(--shadow-sm);
}

.catalog-sidebar__category-icon {
  width: 38px;
  height: 38px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 13px;
  background: var(--color-primary-soft);
  color: var(--color-primary);
}

.catalog-sidebar__category-content {
  min-width: 0;
  display: grid;
  gap: 0.18rem;
}

.catalog-sidebar__category-content strong {
  overflow: hidden;
  color: var(--color-dark);
  font-size: 0.86rem;
  font-weight: 950;
  line-height: 1.18;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.catalog-sidebar__category-content small {
  overflow: hidden;
  color: var(--color-text-muted);
  font-size: 0.72rem;
  font-weight: 750;
  line-height: 1.25;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.catalog-sidebar__category-indicator {
  display: inline-flex;
  color: var(--color-text-soft);
  transition:
    color var(--transition-base),
    transform var(--transition-base);
}

.catalog-sidebar__category--active {
  border-color: var(--color-primary);
  background:
    linear-gradient(135deg, var(--color-primary-soft), #ffffff 74%);
}

.catalog-sidebar__category--active .catalog-sidebar__category-icon {
  background: var(--color-primary);
  color: #ffffff;
}

.catalog-sidebar__category--active .catalog-sidebar__category-indicator {
  color: var(--color-primary);
  transform: translateX(2px);
}

.catalog-sidebar__help {
  margin: 0 1rem 1rem;
  padding: 1rem;
  display: grid;
  gap: 0.75rem;
  border-radius: 16px;
  background:
    radial-gradient(circle at top right, rgba(255, 255, 255, 0.16), transparent 34%),
    var(--gradient-dark);
  color: #ffffff;
}

.catalog-sidebar__help-icon {
  width: 44px;
  height: 44px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 14px;
  background: rgba(255, 255, 255, 0.12);
  color: #ffffff;
}

.catalog-sidebar__help strong {
  display: block;
  font-size: 0.94rem;
  font-weight: 950;
}

.catalog-sidebar__help p {
  margin: 0.35rem 0 0;
  color: rgba(255, 255, 255, 0.72);
  font-size: 0.8rem;
  line-height: 1.5;
}

.catalog-sidebar__help a {
  min-height: 38px;
  padding: 0 0.85rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.42rem;
  border-radius: 12px;
  background: #ffffff;
  color: var(--color-primary);
  font-size: 0.78rem;
  font-weight: 950;
}

@media (max-width: 1180px) {
  .catalog-sidebar {
    display: none;
  }
}

@media (prefers-reduced-motion: reduce) {
  .catalog-sidebar__category,
  .catalog-sidebar__category-indicator,
  .catalog-sidebar__clear {
    transition: none;
  }

  .catalog-sidebar__category:hover,
  .catalog-sidebar__category--active .catalog-sidebar__category-indicator {
    transform: none;
  }
}
</style>