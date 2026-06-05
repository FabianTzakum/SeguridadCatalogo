<template>
  <div class="projects-filter-tabs" role="tablist" aria-label="Filtros de proyectos">
    <button
      v-for="filter in filters"
      :key="getFilterValue(filter)"
      class="projects-filter-tabs__button"
      :class="{
        'projects-filter-tabs__button--active': isActive(filter)
      }"
      type="button"
      role="tab"
      :aria-selected="isActive(filter) ? 'true' : 'false'"
      @click="selectFilter(filter)"
    >
      {{ getFilterLabel(filter) }}
    </button>
  </div>
</template>

<script setup>
const props = defineProps({
  modelValue: {
    type: String,
    default: "all"
  },
  filters: {
    type: Array,
    default: () => []
  }
})

const emit = defineEmits(["update:modelValue"])

function selectFilter(filter) {
  emit("update:modelValue", getFilterValue(filter))
}

function isActive(filter) {
  return normalizeValue(props.modelValue) === normalizeValue(getFilterValue(filter))
}

function getFilterValue(filter) {
  if (!filter) return "all"

  if (typeof filter === "string") {
    return filter
  }

  return String(
    filter.value ??
    filter.slug ??
    filter.id ??
    filter.key ??
    "all"
  )
}

function getFilterLabel(filter) {
  if (!filter) return "Todos"

  if (typeof filter === "string") {
    return filter
  }

  return String(
    filter.label ??
    filter.name ??
    filter.title ??
    filter.value ??
    "Todos"
  )
}

function normalizeValue(value = "") {
  return String(value || "")
    .trim()
    .toLowerCase()
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .replace(/_/g, "-")
    .replace(/\s+/g, "-")
}
</script>

<style scoped>
.projects-filter-tabs {
  display: flex;
  flex-wrap: wrap;
  gap: 0.7rem;
}

.projects-filter-tabs__button {
  min-height: 42px;
  padding: 0 1rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 999px;
  background: #ffffff;
  color: var(--color-text-muted);
  font-size: 0.86rem;
  font-weight: 900;
  cursor: pointer;
  box-shadow: var(--shadow-xs);
  transition:
    transform var(--transition-base),
    border-color var(--transition-base),
    background var(--transition-base),
    color var(--transition-base),
    box-shadow var(--transition-base);
}

.projects-filter-tabs__button:hover {
  transform: translateY(-2px);
  border-color: var(--color-primary-border);
  color: var(--color-primary);
  box-shadow: var(--shadow-sm);
}

.projects-filter-tabs__button--active {
  border-color: var(--color-primary);
  background: var(--color-primary);
  color: #ffffff;
  box-shadow: var(--shadow-blue);
}

.projects-filter-tabs__button--active:hover {
  color: #ffffff;
}

@media (max-width: 767px) {
  .projects-filter-tabs {
    flex-wrap: nowrap;
    overflow-x: auto;
    padding-bottom: 0.15rem;
    scrollbar-width: none;
  }

  .projects-filter-tabs::-webkit-scrollbar {
    display: none;
  }

  .projects-filter-tabs__button {
    flex: 0 0 auto;
  }

  .projects-filter-tabs__button:hover {
    transform: none;
  }
}

@media (prefers-reduced-motion: reduce) {
  .projects-filter-tabs__button {
    transition: none;
    transform: none;
  }

  .projects-filter-tabs__button:hover {
    transform: none;
  }
}
</style>