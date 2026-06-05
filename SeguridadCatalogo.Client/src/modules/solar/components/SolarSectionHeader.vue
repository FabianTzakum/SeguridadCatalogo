<template>
  <header
    class="solar-section-header"
    :class="{ 'solar-section-header--center': center }"
  >
    <span v-if="eyebrow" class="solar-section-header__eyebrow">
      {{ eyebrow }}
    </span>

    <h2 class="solar-section-header__title">
      <slot />
    </h2>

    <p v-if="text" class="solar-section-header__text">
      {{ text }}
    </p>
  </header>
</template>

<script setup>
defineProps({
  eyebrow: {
    type: String,
    default: ""
  },
  text: {
    type: String,
    default: ""
  },
  center: {
    type: Boolean,
    default: true
  }
})
</script>

<style scoped>
.solar-section-header {
  max-width: 720px;
}

.solar-section-header--center {
  margin-inline: auto;
  text-align: center;
}

.solar-section-header__eyebrow {
  display: inline-flex;
  margin-bottom: 0.65rem;
  color: #10a957;
  font-size: 0.78rem;
  font-weight: 950;
  letter-spacing: 0.05em;
  text-transform: uppercase;
}

.solar-section-header__title {
  margin: 0;
  color: #071a3d;
  font-size: clamp(1.9rem, 3.3vw, 3rem);
  line-height: 1.08;
  letter-spacing: -0.05em;
}

.solar-section-header__title :deep(span) {
  color: #10a957;
}

.solar-section-header__text {
  max-width: 620px;
  margin: 0.85rem auto 0;
  color: #5f6f92;
  font-size: 1rem;
  line-height: 1.7;
}

@media (max-width: 639px) {
  .solar-section-header__title {
    font-size: clamp(1.75rem, 8.4vw, 2.35rem);
  }

  .solar-section-header__text {
    font-size: 0.94rem;
  }
}
</style>