<script setup>
defineProps({
  variant: {
    type: String,
    default: "default",
    validator: (value) => ["default", "primary", "success", "warning", "danger", "soft"].includes(value)
  }
})
</script>

<template>
  <span
    class="ui-badge"
    :class="`ui-badge--${variant}`"
  >
    <slot />
  </span>
</template>

<style scoped>
.ui-badge {
  display: inline-flex;
  align-items: center;
  width: fit-content;
  min-height: 1.7rem;
  padding: 0 0.65rem;
  border-radius: 999px;
  font-size: 0.76rem;
  font-weight: 800;
  line-height: 1;
}

.ui-badge--default {
  color: var(--color-text);
  background: var(--color-surface-soft);
}

.ui-badge--primary {
  color: #ffffff;
  background: var(--color-primary);
}

.ui-badge--success {
  color: #ffffff;
  background: var(--color-success);
}

.ui-badge--warning {
  color: #422006;
  background: #fde68a;
}

.ui-badge--danger {
  color: #ffffff;
  background: var(--color-danger);
}

.ui-badge--soft {
  color: var(--color-primary);
  background: var(--color-primary-soft);
}
</style>