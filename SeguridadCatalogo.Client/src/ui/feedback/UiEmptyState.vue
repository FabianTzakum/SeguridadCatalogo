<script setup>
import UiIcon from "@/ui/primitives/UiIcon.vue"

defineProps({
  icon: {
    type: String,
    default: "info"
  },

  title: {
    type: String,
    default: "Sin resultados"
  },

  description: {
    type: String,
    default: "No encontramos información para mostrar."
  }
})
</script>

<template>
  <div class="ui-empty-state">
    <div class="ui-empty-state__icon">
      <UiIcon :name="icon" />
    </div>

    <h3 class="ui-empty-state__title">
      {{ title }}
    </h3>

    <p class="ui-empty-state__description">
      {{ description }}
    </p>
  </div>
</template>

<style scoped>
.ui-empty-state {
  display: grid;
  justify-items: center;
  gap: 0.8rem;
  padding: 2rem;
  border: 1px dashed var(--color-border);
  border-radius: var(--radius-xl);
  text-align: center;
  background: var(--color-surface);
}

.ui-empty-state__icon {
  display: grid;
  place-items: center;
  width: 3rem;
  height: 3rem;
  border-radius: 999px;
  color: var(--color-primary);
  background: var(--color-primary-soft);
}

.ui-empty-state__title {
  font-size: 1.1rem;
  color: var(--color-text);
}

.ui-empty-state__description {
  max-width: 28rem;
  line-height: 1.6;
  color: var(--color-text-soft);
}
</style>