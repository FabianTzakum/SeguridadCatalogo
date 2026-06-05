<script setup>
defineProps({
  compact: {
    type: Boolean,
    default: false
  },

  bleed: {
    type: Boolean,
    default: false
  }
})
</script>

<template>
  <section
    class="ui-section"
    :class="{
      'ui-section--compact': compact,
      'ui-section--bleed': bleed
    }"
  >
    <slot />
  </section>
</template>

<style scoped>
.ui-section {
  padding-block: clamp(4rem, 8vw, 7rem);
}

.ui-section--compact {
  padding-block: clamp(2.5rem, 5vw, 4.5rem);
}

.ui-section--bleed {
  padding-inline: 0;
}
</style>