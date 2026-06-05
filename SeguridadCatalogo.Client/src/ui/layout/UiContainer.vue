<script setup>
defineProps({
  size: {
    type: String,
    default: "default",
    validator: (value) => ["default", "narrow", "wide", "full"].includes(value)
  }
})
</script>

<template>
  <div
    class="ui-container"
    :class="`ui-container--${size}`"
  >
    <slot />
  </div>
</template>

<style scoped>
.ui-container {
  width: min(100% - 2rem, var(--container-max));
  margin-inline: auto;
}

.ui-container--narrow {
  width: min(100% - 2rem, 920px);
}

.ui-container--wide {
  width: min(100% - 2rem, 1360px);
}

.ui-container--full {
  width: min(100% - 1rem, 100%);
}

@media (max-width: 639px) {
  .ui-container {
    width: min(100% - 1.25rem, var(--container-max));
  }
}
</style>