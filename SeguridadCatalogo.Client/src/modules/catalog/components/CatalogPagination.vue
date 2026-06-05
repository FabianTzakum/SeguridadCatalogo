<template>
  <nav
    v-if="totalPages > 1"
    class="catalog-pagination"
    aria-label="Paginación del catálogo"
  >
    <div class="catalog-pagination__summary">
      <span>
        Página <strong>{{ currentPage }}</strong> de <strong>{{ totalPages }}</strong>
      </span>
    </div>

    <div class="catalog-pagination__controls">
      <button
        class="catalog-pagination__button"
        type="button"
        :disabled="currentPage <= 1"
        aria-label="Página anterior"
        @click="emitPage(currentPage - 1)"
      >
        ‹
      </button>

      <button
        v-for="(item, index) in paginationItems"
        :key="`${item}-${index}`"
        class="catalog-pagination__page"
        :class="{ 'catalog-pagination__page--active': item === currentPage }"
        type="button"
        :disabled="item === '...'"
        @click="emitPage(item)"
      >
        {{ item }}
      </button>

      <button
        class="catalog-pagination__button"
        type="button"
        :disabled="currentPage >= totalPages"
        aria-label="Página siguiente"
        @click="emitPage(currentPage + 1)"
      >
        ›
      </button>
    </div>
  </nav>
</template>

<script setup>
import { computed } from "vue"

const props = defineProps({
  currentPage: {
    type: Number,
    default: 1
  },
  totalPages: {
    type: Number,
    default: 1
  }
})

const emit = defineEmits(["change"])

const paginationItems = computed(() => {
  const current = Number(props.currentPage) || 1
  const totalPageCount = Number(props.totalPages) || 1

  if (totalPageCount <= 1) {
    return []
  }

  if (totalPageCount <= 6) {
    return Array.from({ length: totalPageCount }, (_, index) => index + 1)
  }

  const items = [1]

  if (current > 3) {
    items.push("...")
  }

  const start = Math.max(2, current - 1)
  const end = Math.min(totalPageCount - 1, current + 1)

  for (let page = start; page <= end; page += 1) {
    items.push(page)
  }

  if (current < totalPageCount - 2) {
    items.push("...")
  }

  items.push(totalPageCount)

  return items
})

function emitPage(page) {
  if (page === "...") return

  const nextPage = Number(page)

  if (!Number.isFinite(nextPage)) return
  if (nextPage < 1) return
  if (nextPage > props.totalPages) return
  if (nextPage === props.currentPage) return

  emit("change", nextPage)
}
</script>

<style scoped>
.catalog-pagination {
  margin-top: 1.2rem;
  padding: 0.75rem;
  display: grid;
  grid-template-columns: minmax(0, 1fr) auto;
  gap: 1rem;
  align-items: center;
  border: 1px solid var(--color-border-soft);
  border-radius: 14px;
  background: var(--color-card);
  box-shadow: var(--shadow-xs);
}

.catalog-pagination__summary {
  color: var(--color-text-muted);
  font-size: 0.82rem;
  font-weight: 850;
}

.catalog-pagination__summary strong {
  color: var(--color-dark);
  font-weight: 950;
}

.catalog-pagination__controls {
  display: flex;
  flex-wrap: wrap;
  gap: 0.42rem;
  align-items: center;
  justify-content: flex-end;
}

.catalog-pagination__button,
.catalog-pagination__page {
  min-width: 38px;
  height: 38px;
  padding: 0 0.65rem;
  border: 1px solid var(--color-border);
  border-radius: 10px;
  background: #ffffff;
  color: var(--color-dark);
  font-size: 0.86rem;
  font-weight: 950;
  cursor: pointer;
  transition:
    background var(--transition-base),
    color var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.catalog-pagination__button:hover:not(:disabled),
.catalog-pagination__page:hover:not(:disabled) {
  border-color: var(--color-primary-border);
  color: var(--color-primary);
  box-shadow: var(--shadow-xs);
}

.catalog-pagination__button:disabled,
.catalog-pagination__page:disabled {
  opacity: 0.42;
  cursor: not-allowed;
}

.catalog-pagination__page--active {
  border-color: var(--color-primary);
  background: var(--color-primary);
  color: #ffffff;
  box-shadow: var(--shadow-blue);
}

.catalog-pagination__page--active:hover {
  color: #ffffff;
}

@media (max-width: 767px) {
  .catalog-pagination {
    grid-template-columns: 1fr;
    justify-items: center;
    text-align: center;
  }

  .catalog-pagination__controls {
    justify-content: center;
  }

  .catalog-pagination__button,
  .catalog-pagination__page {
    min-width: 36px;
    height: 36px;
  }
}

@media (prefers-reduced-motion: reduce) {
  .catalog-pagination__button,
  .catalog-pagination__page {
    transition: none;
  }
}
</style>