<template>
  <header class="home-section-header" :class="{ 'home-section-header--center': center }">
    <span v-if="eyebrow" class="home-section-header__eyebrow">
      {{ eyebrow }}
    </span>

    <h2 class="home-section-header__title">
      <slot />
    </h2>

    <p v-if="text" class="home-section-header__text">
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
.home-section-header {
  max-width: 760px;
  margin-bottom: 2rem;
}

.home-section-header--center {
  margin-inline: auto;
  text-align: center;
}

.home-section-header__eyebrow {
  display: inline-flex;
  margin-bottom: 0.5rem;
  color: var(--color-primary);
  font-size: 0.78rem;
  font-weight: 950;
  letter-spacing: 0.045em;
  text-transform: uppercase;
}

.home-section-header__title {
  margin: 0;
  color: var(--color-dark);
  font-size: clamp(1.8rem, 3.5vw, 2.6rem);
  line-height: 1.08;
  letter-spacing: -0.045em;
}

.home-section-header__title :deep(strong),
.home-section-header__title :deep(span) {
  color: var(--color-primary);
}

.home-section-header__text {
  max-width: 620px;
  margin: 0.8rem auto 0;
  color: var(--color-text-muted);
  font-size: 1rem;
  line-height: 1.65;
}

@media (max-width: 639px) {
  .home-section-header {
    margin-bottom: 1.4rem;
  }

  .home-section-header__title {
    font-size: clamp(1.55rem, 8vw, 2rem);
  }

  .home-section-header__text {
    font-size: 0.95rem;
  }
}
</style>