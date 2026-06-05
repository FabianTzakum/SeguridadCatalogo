<script setup>
defineProps({
  items: {
    type: Array,
    default: () => []
  }
})
</script>

<template>
  <nav
    v-if="items.length"
    class="ui-breadcrumb"
    aria-label="Breadcrumb"
  >
    <ol class="ui-breadcrumb__list">
      <li
        v-for="(item, index) in items"
        :key="`${item.label}-${index}`"
        class="ui-breadcrumb__item"
      >
        <RouterLink
          v-if="item.href && index < items.length - 1"
          class="ui-breadcrumb__link"
          :to="item.href"
        >
          {{ item.label }}
        </RouterLink>

        <span
          v-else
          class="ui-breadcrumb__current"
        >
          {{ item.label }}
        </span>

        <span
          v-if="index < items.length - 1"
          class="ui-breadcrumb__separator"
        >
          /
        </span>
      </li>
    </ol>
  </nav>
</template>

<style scoped>
.ui-breadcrumb__list {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 0.4rem;
}

.ui-breadcrumb__item {
  display: inline-flex;
  align-items: center;
  gap: 0.4rem;
  font-size: 0.86rem;
}

.ui-breadcrumb__link {
  color: var(--color-primary);
  font-weight: 800;
}

.ui-breadcrumb__current {
  color: var(--color-text-soft);
}

.ui-breadcrumb__separator {
  color: var(--color-text-muted);
}
</style>
