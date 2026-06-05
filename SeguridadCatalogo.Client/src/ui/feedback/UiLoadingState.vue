<script setup>
defineProps({
  label: {
    type: String,
    default: "Cargando información..."
  }
})
</script>

<template>
  <div
    class="ui-loading-state"
    role="status"
  >
    <span class="ui-loading-state__spinner" />
    <span class="ui-loading-state__label">
      {{ label }}
    </span>
  </div>
</template>

<style scoped>
.ui-loading-state {
  display: inline-flex;
  align-items: center;
  gap: 0.75rem;
  color: var(--color-text-soft);
  font-weight: 700;
}

.ui-loading-state__spinner {
  width: 1.1rem;
  height: 1.1rem;
  border: 2px solid var(--color-border);
  border-top-color: var(--color-primary);
  border-radius: 999px;
  animation: ui-loading-spin 720ms linear infinite;
}

@keyframes ui-loading-spin {
  to {
    transform: rotate(360deg);
  }
}
</style>