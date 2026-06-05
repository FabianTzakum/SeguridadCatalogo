<template>
  <div class="section-heading" :class="{ 'section-heading--center': align === 'center' }">
    <p v-if="eyebrow" class="section-heading__eyebrow">{{ eyebrow }}</p>

    <h2 v-if="title" class="section-heading__title">{{ title }}</h2>

    <p v-if="text" class="section-heading__text">{{ text }}</p>
  </div>
</template>

<script setup>
defineProps({
  eyebrow: {
    type: String,
    default: ""
  },
  title: {
    type: String,
    default: ""
  },
  text: {
    type: String,
    default: ""
  },
  align: {
    type: String,
    default: "left",
    validator: (value) => ["left", "center"].includes(value)
  }
})
</script>

<style scoped>
.section-heading {
  max-width: 760px;
  display: grid;
  gap: 12px;
}

.section-heading--center {
  margin-inline: auto;
  text-align: center;
}

.section-heading__eyebrow {
  margin: 0;
  color: var(--color-accent);
  font-size: 0.78rem;
  font-weight: 850;
  letter-spacing: 0.13em;
  text-transform: uppercase;
}

.section-heading__title {
  margin: 0;
  color: var(--color-text);
  font-size: clamp(2rem, 5vw, 3.5rem);
  line-height: 0.98;
  letter-spacing: -0.06em;
}

.section-heading__text {
  margin: 0;
  color: var(--color-muted);
  font-size: clamp(1rem, 2vw, 1.1rem);
  line-height: 1.75;
}
</style>
