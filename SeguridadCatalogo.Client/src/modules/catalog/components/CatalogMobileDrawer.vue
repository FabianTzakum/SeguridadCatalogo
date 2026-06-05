<template>
  <Teleport to="body">
    <Transition name="catalog-drawer">
      <aside
        v-if="open"
        class="catalog-mobile-drawer"
        role="dialog"
        aria-modal="true"
        aria-label="Filtros del catálogo"
      >
        <button
          class="catalog-mobile-drawer__overlay"
          type="button"
          aria-label="Cerrar filtros"
          @click="$emit('close')"
        ></button>

        <section class="catalog-mobile-drawer__panel">
          <header class="catalog-mobile-drawer__header">
            <div>
              <span>Filtros</span>
              <h2>Explorar catálogo</h2>
            </div>

            <button
              class="catalog-mobile-drawer__close"
              type="button"
              aria-label="Cerrar filtros"
              @click="$emit('close')"
            >
              <UiIcon name="close" :size="21" />
            </button>
          </header>

          <div class="catalog-mobile-drawer__body">
            <div class="catalog-mobile-drawer__search">
              <UiIcon name="search" :size="20" />

              <input
                :value="search"
                type="search"
                placeholder="Buscar producto..."
                @input="$emit('update:search', $event.target.value)"
              />
            </div>

            <section class="catalog-mobile-drawer__section">
              <div class="catalog-mobile-drawer__section-head">
                <strong>Categorías</strong>
                <small>{{ categories.length }}</small>
              </div>

              <div class="catalog-mobile-drawer__categories">
                <button
                  class="catalog-mobile-drawer__category"
                  :class="{ 'catalog-mobile-drawer__category--active': !activeCategorySlug }"
                  type="button"
                  @click="$emit('select-category', '')"
                >
                  <span class="catalog-mobile-drawer__category-icon">
                    <UiIcon name="grid" :size="18" />
                  </span>

                  <span class="catalog-mobile-drawer__category-content">
                    <strong>Todo el catálogo</strong>
                    <small>Ver todos los productos</small>
                  </span>

                  <UiIcon name="chevronRight" :size="17" />
                </button>

                <button
                  v-for="category in categories"
                  :key="getCategorySlug(category)"
                  class="catalog-mobile-drawer__category"
                  :class="{
                    'catalog-mobile-drawer__category--active': activeCategorySlug === getCategorySlug(category)
                  }"
                  type="button"
                  @click="$emit('select-category', getCategorySlug(category))"
                >
                  <span class="catalog-mobile-drawer__category-icon">
                    <UiIcon :name="getCategoryIcon(category)" :size="18" />
                  </span>

                  <span class="catalog-mobile-drawer__category-content">
                    <strong>{{ getCategoryTitle(category) }}</strong>
                    <small>{{ getCategoryDescription(category) }}</small>
                  </span>

                  <UiIcon name="chevronRight" :size="17" />
                </button>
              </div>
            </section>
          </div>

          <footer class="catalog-mobile-drawer__footer">
            <button
              class="catalog-mobile-drawer__secondary"
              type="button"
              @click="$emit('clear')"
            >
              Limpiar filtros
            </button>

            <button
              class="catalog-mobile-drawer__primary"
              type="button"
              @click="$emit('close')"
            >
              Ver resultados
            </button>
          </footer>
        </section>
      </aside>
    </Transition>
  </Teleport>
</template>

<script setup>
import { watch } from "vue"

import UiIcon from "@/ui/primitives/UiIcon.vue"

const props = defineProps({
  open: {
    type: Boolean,
    default: false
  },
  categories: {
    type: Array,
    default: () => []
  },
  activeCategorySlug: {
    type: String,
    default: ""
  },
  search: {
    type: String,
    default: ""
  }
})

defineEmits([
  "close",
  "select-category",
  "update:search",
  "clear"
])

watch(
  () => props.open,
  (isOpen) => {
    if (typeof document === "undefined") return

    document.body.style.overflow = isOpen ? "hidden" : ""
  },
  {
    immediate: true
  }
)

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
    "Productos disponibles"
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
.catalog-mobile-drawer {
  position: fixed;
  inset: 0;
  z-index: 1000;
  display: grid;
  align-items: end;
}

.catalog-mobile-drawer__overlay {
  position: absolute;
  inset: 0;
  border: 0;
  background: rgba(7, 18, 34, 0.58);
  backdrop-filter: blur(8px);
}

.catalog-mobile-drawer__panel {
  position: relative;
  z-index: 2;
  width: 100%;
  max-height: 88vh;
  overflow: hidden;
  display: grid;
  grid-template-rows: auto minmax(0, 1fr) auto;
  border-radius: 24px 24px 0 0;
  background: var(--color-card);
  box-shadow: 0 -24px 70px rgba(7, 18, 34, 0.22);
}

.catalog-mobile-drawer__header {
  padding: 1rem;
  display: grid;
  grid-template-columns: minmax(0, 1fr) auto;
  gap: 1rem;
  align-items: start;
  border-bottom: 1px solid var(--color-border-soft);
  background:
    radial-gradient(circle at top right, var(--color-primary-subtle), transparent 36%),
    #ffffff;
}

.catalog-mobile-drawer__header span {
  display: block;
  color: var(--color-primary);
  font-size: 0.68rem;
  font-weight: 950;
  letter-spacing: 0.08em;
  text-transform: uppercase;
}

.catalog-mobile-drawer__header h2 {
  margin: 0.28rem 0 0;
  color: var(--color-dark);
  font-size: 1.22rem;
  line-height: 1.08;
  letter-spacing: -0.045em;
}

.catalog-mobile-drawer__close {
  width: 42px;
  height: 42px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border: 1px solid var(--color-border-soft);
  border-radius: 14px;
  background: #ffffff;
  color: var(--color-dark);
  cursor: pointer;
  box-shadow: var(--shadow-xs);
}

.catalog-mobile-drawer__body {
  min-height: 0;
  overflow: auto;
  padding: 1rem;
}

.catalog-mobile-drawer__search {
  min-height: 50px;
  padding: 0 0.9rem;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr);
  gap: 0.65rem;
  align-items: center;
  border: 1px solid var(--color-border-soft);
  border-radius: 16px;
  background: #ffffff;
  color: var(--color-primary);
  box-shadow: var(--shadow-xs);
}

.catalog-mobile-drawer__search input {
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

.catalog-mobile-drawer__search input::placeholder {
  color: var(--color-text-soft);
}

.catalog-mobile-drawer__section {
  margin-top: 1rem;
}

.catalog-mobile-drawer__section-head {
  margin-bottom: 0.7rem;
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.catalog-mobile-drawer__section-head strong {
  color: var(--color-dark);
  font-size: 0.9rem;
  font-weight: 950;
}

.catalog-mobile-drawer__section-head small {
  min-width: 28px;
  min-height: 24px;
  padding: 0 0.48rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 999px;
  background: var(--color-primary-soft);
  color: var(--color-primary);
  font-size: 0.72rem;
  font-weight: 950;
}

.catalog-mobile-drawer__categories {
  display: grid;
  gap: 0.6rem;
}

.catalog-mobile-drawer__category {
  width: 100%;
  min-width: 0;
  padding: 0.75rem;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr) auto;
  gap: 0.7rem;
  align-items: center;
  border: 1px solid var(--color-border-soft);
  border-radius: 15px;
  background: #ffffff;
  color: var(--color-dark);
  text-align: left;
  box-shadow: var(--shadow-xs);
}

.catalog-mobile-drawer__category-icon {
  width: 40px;
  height: 40px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 14px;
  background: var(--color-primary-soft);
  color: var(--color-primary);
}

.catalog-mobile-drawer__category-content {
  min-width: 0;
  display: grid;
  gap: 0.16rem;
}

.catalog-mobile-drawer__category-content strong {
  overflow: hidden;
  color: var(--color-dark);
  font-size: 0.88rem;
  font-weight: 950;
  line-height: 1.18;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.catalog-mobile-drawer__category-content small {
  overflow: hidden;
  color: var(--color-text-muted);
  font-size: 0.74rem;
  font-weight: 750;
  line-height: 1.25;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.catalog-mobile-drawer__category > svg {
  color: var(--color-text-soft);
}

.catalog-mobile-drawer__category--active {
  border-color: var(--color-primary);
  background:
    linear-gradient(135deg, var(--color-primary-soft), #ffffff 74%);
}

.catalog-mobile-drawer__category--active .catalog-mobile-drawer__category-icon {
  background: var(--color-primary);
  color: #ffffff;
}

.catalog-mobile-drawer__category--active > svg {
  color: var(--color-primary);
}

.catalog-mobile-drawer__footer {
  padding: 0.9rem 1rem 1rem;
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 0.7rem;
  border-top: 1px solid var(--color-border-soft);
  background: #ffffff;
}

.catalog-mobile-drawer__secondary,
.catalog-mobile-drawer__primary {
  min-height: 48px;
  border-radius: 14px;
  font-size: 0.88rem;
  font-weight: 950;
  cursor: pointer;
}

.catalog-mobile-drawer__secondary {
  border: 1px solid var(--color-border-soft);
  background: #ffffff;
  color: var(--color-dark);
}

.catalog-mobile-drawer__primary {
  border: 1px solid var(--color-primary);
  background: var(--color-primary);
  color: #ffffff;
  box-shadow: var(--shadow-blue);
}

.catalog-drawer-enter-active,
.catalog-drawer-leave-active {
  transition: opacity var(--transition-base);
}

.catalog-drawer-enter-active .catalog-mobile-drawer__panel,
.catalog-drawer-leave-active .catalog-mobile-drawer__panel {
  transition: transform var(--transition-base);
}

.catalog-drawer-enter-from,
.catalog-drawer-leave-to {
  opacity: 0;
}

.catalog-drawer-enter-from .catalog-mobile-drawer__panel,
.catalog-drawer-leave-to .catalog-mobile-drawer__panel {
  transform: translateY(100%);
}

@media (min-width: 1181px) {
  .catalog-mobile-drawer {
    display: none;
  }
}

@media (max-width: 380px) {
  .catalog-mobile-drawer__footer {
    grid-template-columns: 1fr;
  }
}

@media (prefers-reduced-motion: reduce) {
  .catalog-drawer-enter-active,
  .catalog-drawer-leave-active,
  .catalog-drawer-enter-active .catalog-mobile-drawer__panel,
  .catalog-drawer-leave-active .catalog-mobile-drawer__panel {
    transition: none;
  }
}
</style>