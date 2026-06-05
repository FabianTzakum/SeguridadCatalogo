<template>
  <div class="catalog-toolbar">
    <p class="catalog-toolbar__summary">
      Mostrando
      <strong>{{ startLabel }}–{{ endLabel }}</strong>
      de
      <strong>{{ totalLabel }}</strong>
      productos
    </p>

    <div class="catalog-toolbar__actions">
      <label class="catalog-toolbar__label" for="catalog-sort">
        Tipo de ordenamiento:
      </label>

      <div class="catalog-toolbar__select-wrap">
        <select
          id="catalog-sort"
          class="catalog-toolbar__select"
          :value="sort"
          @change="$emit('update:sort', $event.target.value)"
        >
          <option value="recommended">Recomendados</option>
          <option value="name-asc">Nombre A–Z</option>
          <option value="name-desc">Nombre Z–A</option>
          <option value="category">Por categoría</option>
        </select>

        <UiIcon name="chevronDown" :size="16" />
      </div>

      <div class="catalog-toolbar__views" aria-label="Modo de vista">
        <button
          class="catalog-toolbar__view"
          :class="{ 'catalog-toolbar__view--active': viewMode === 'compact' }"
          type="button"
          aria-label="Vista compacta"
          @click="$emit('update:view-mode', 'compact')"
        >
          <UiIcon name="grid" :size="20" />
        </button>

        <button
          class="catalog-toolbar__view"
          :class="{ 'catalog-toolbar__view--active': viewMode === 'list' }"
          type="button"
          aria-label="Vista de lista"
          @click="$emit('update:view-mode', 'list')"
        >
          <UiIcon name="list" :size="20" />
        </button>
      </div>

      <button
        class="catalog-toolbar__filter"
        type="button"
        @click="$emit('open-filters')"
      >
        <UiIcon name="filter" :size="19" />
        <span>Filtrar</span>
      </button>
    </div>
  </div>
</template>

<script setup>
import { computed } from "vue"

import UiIcon from "@/ui/primitives/UiIcon.vue"

const props = defineProps({
  shownCount: {
    type: Number,
    default: 0
  },
  totalLabel: {
    type: Number,
    default: 0
  },
  currentPage: {
    type: Number,
    default: 1
  },
  perPage: {
    type: Number,
    default: 8
  },
  sort: {
    type: String,
    default: "recommended"
  },
  viewMode: {
    type: String,
    default: "compact"
  }
})

defineEmits([
  "update:sort",
  "update:view-mode",
  "open-filters"
])

const startLabel = computed(() => {
  if (!props.shownCount || !props.totalLabel) {
    return 0
  }

  return ((props.currentPage - 1) * props.perPage) + 1
})

const endLabel = computed(() => {
  if (!props.shownCount || !props.totalLabel) {
    return 0
  }

  return Math.min(
    Number(props.totalLabel) || 0,
    ((props.currentPage - 1) * props.perPage) + props.shownCount
  )
})
</script>

<style scoped>
.catalog-toolbar {
  min-height: 58px;
  margin-bottom: 1rem;
  padding: 0.65rem 0.75rem;
  display: grid;
  grid-template-columns: minmax(0, 1fr) auto;
  gap: 1rem;
  align-items: center;
  border: 1px solid var(--color-border-soft);
  border-radius: 14px;
  background: var(--color-card);
  box-shadow: var(--shadow-xs);
}

.catalog-toolbar__summary {
  min-width: 0;
  margin: 0;
  color: var(--color-text-muted);
  font-size: 0.9rem;
  line-height: 1.35;
}

.catalog-toolbar__summary strong {
  color: var(--color-dark);
  font-weight: 950;
}

.catalog-toolbar__actions {
  min-width: 0;
  display: flex;
  align-items: center;
  justify-content: flex-end;
  gap: 0.6rem;
}

.catalog-toolbar__label {
  color: var(--color-text-muted);
  font-size: 0.82rem;
  font-weight: 850;
  white-space: nowrap;
}

.catalog-toolbar__select-wrap {
  position: relative;
  min-width: 178px;
  display: inline-flex;
  align-items: center;
}

.catalog-toolbar__select {
  width: 100%;
  min-height: 40px;
  padding: 0 2rem 0 0.75rem;
  appearance: none;
  border: 1px solid var(--color-border);
  border-radius: 10px;
  outline: 0;
  background: #ffffff;
  color: var(--color-dark);
  font: inherit;
  font-size: 0.86rem;
  font-weight: 850;
  cursor: pointer;
  transition:
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.catalog-toolbar__select:focus {
  border-color: var(--color-primary);
  box-shadow: 0 0 0 4px var(--color-primary-soft);
}

.catalog-toolbar__select-wrap svg {
  position: absolute;
  right: 0.72rem;
  color: var(--color-text-muted);
  pointer-events: none;
}

.catalog-toolbar__views {
  display: inline-flex;
  gap: 0.4rem;
  align-items: center;
}

.catalog-toolbar__view,
.catalog-toolbar__filter {
  min-width: 40px;
  height: 40px;
  border: 1px solid var(--color-border);
  border-radius: 10px;
  background: #ffffff;
  color: var(--color-text-muted);
  font-size: 0.86rem;
  font-weight: 850;
  cursor: pointer;
  transition:
    background var(--transition-base),
    color var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base),
    transform var(--transition-base);
}

.catalog-toolbar__view {
  display: inline-flex;
  align-items: center;
  justify-content: center;
}

.catalog-toolbar__filter {
  padding: 0 0.8rem;
  display: none;
  align-items: center;
  justify-content: center;
  gap: 0.45rem;
}

.catalog-toolbar__view:hover,
.catalog-toolbar__filter:hover {
  transform: translateY(-1px);
  border-color: var(--color-primary-border);
  color: var(--color-primary);
  box-shadow: var(--shadow-xs);
}

.catalog-toolbar__view--active {
  border-color: var(--color-primary);
  background: var(--color-primary);
  color: #ffffff;
  box-shadow: var(--shadow-blue);
}

.catalog-toolbar__view--active:hover {
  color: #ffffff;
}

@media (max-width: 1180px) {
  .catalog-toolbar__filter {
    display: inline-flex;
  }
}

@media (max-width: 767px) {
  .catalog-toolbar {
    min-height: 0;
    padding: 0.7rem;
    grid-template-columns: 1fr;
    gap: 0.7rem;
    border-radius: 14px;
  }

  .catalog-toolbar__summary {
    font-size: 0.82rem;
  }

  .catalog-toolbar__actions {
    width: 100%;
    display: grid;
    grid-template-columns: minmax(0, 1fr) auto auto;
    gap: 0.55rem;
  }

  .catalog-toolbar__label {
    display: none;
  }

  .catalog-toolbar__select-wrap {
    min-width: 0;
  }

  .catalog-toolbar__select {
    min-height: 42px;
    font-size: 0.82rem;
  }

  .catalog-toolbar__views {
    gap: 0.35rem;
  }

  .catalog-toolbar__view {
    width: 42px;
    height: 42px;
  }

  .catalog-toolbar__filter {
    width: 42px;
    height: 42px;
    padding: 0;
  }

  .catalog-toolbar__filter span {
    display: none;
  }
}

@media (max-width: 380px) {
  .catalog-toolbar__actions {
    grid-template-columns: 1fr auto;
  }

  .catalog-toolbar__views {
    display: none;
  }

  .catalog-toolbar__filter {
    width: 100%;
    padding: 0 0.8rem;
  }

  .catalog-toolbar__filter span {
    display: inline;
  }
}

@media (prefers-reduced-motion: reduce) {
  .catalog-toolbar__select,
  .catalog-toolbar__view,
  .catalog-toolbar__filter {
    transition: none;
  }

  .catalog-toolbar__view:hover,
  .catalog-toolbar__filter:hover {
    transform: none;
  }
}
</style>