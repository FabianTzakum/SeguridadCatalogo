<script setup>
defineProps({
  variant: {
    type: String,
    default: "default",
    validator: (value) => ["default", "soft", "dark"].includes(value)
  }
})
</script>

<template>
  <main
    class="ui-page"
    :class="`ui-page--${variant}`"
  >
    <slot />
  </main>
</template>

<style scoped>
.ui-page {
  min-height: 100vh;
  background: var(--color-bg);
}

.ui-page--soft {
  background:
    radial-gradient(circle at top left, rgba(15, 76, 129, 0.12), transparent 30rem),
    var(--color-bg);
}

.ui-page--dark {
  color: #ffffff;
  background: #07111f;
}
</style>