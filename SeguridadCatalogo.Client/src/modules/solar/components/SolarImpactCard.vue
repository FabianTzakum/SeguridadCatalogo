<template>
  <article class="solar-impact-card">
    <UiIcon :name="icon" :size="42" />

    <strong>{{ value }}</strong>
    <span>{{ label }}</span>
  </article>
</template>

<script setup>
import UiIcon from "@/ui/primitives/UiIcon.vue"

defineProps({
  icon: {
    type: String,
    required: true
  },
  value: {
    type: String,
    required: true
  },
  label: {
    type: String,
    required: true
  }
})
</script>

<style scoped>
.solar-impact-card {
  min-height: 155px;
  padding: 1.2rem;
  display: grid;
  align-content: center;
  justify-items: center;
  gap: 0.65rem;
  border: 1px solid rgba(122, 214, 255, 0.15);
  border-radius: 16px;
  background: rgba(255, 255, 255, 0.035);
  color: #10e66d;
  text-align: center;
}

.solar-impact-card strong {
  color: #ffffff;
  font-size: 1.45rem;
  font-weight: 950;
  letter-spacing: -0.04em;
}

.solar-impact-card span {
  color: rgba(255, 255, 255, 0.7);
  font-size: 0.82rem;
}

@media (max-width: 639px) {
  .solar-impact-card {
    min-height: 126px;
    grid-template-columns: auto 1fr;
    justify-items: start;
    text-align: left;
  }

  .solar-impact-card strong,
  .solar-impact-card span {
    grid-column: 2;
  }

  .solar-impact-card strong {
    font-size: 1.3rem;
  }
}
</style>