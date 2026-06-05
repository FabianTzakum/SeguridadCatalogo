<template>
  <article class="project-metric">
    <span class="project-metric__icon">
      <UiIcon :name="icon" :size="22" />
    </span>

    <div>
      <strong>{{ value }}</strong>
      <p>{{ label }}</p>
    </div>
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
.project-metric {
  display: grid;
  grid-template-columns: auto 1fr;
  gap: 0.75rem;
  align-items: center;
}

.project-metric__icon {
  width: 46px;
  height: 46px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border: 1px solid var(--color-tech-border);
  border-radius: 14px;
  background: rgba(255, 255, 255, 0.08);
  color: var(--color-tech);
}

.project-metric strong {
  display: block;
  color: #ffffff;
  font-size: 1.25rem;
  font-weight: 950;
  line-height: 1;
  letter-spacing: -0.04em;
}

.project-metric p {
  margin: 0.25rem 0 0;
  color: var(--color-white-soft);
  font-size: 0.78rem;
  line-height: 1.25;
}

@media (max-width: 767px) {
  .project-metric {
    grid-template-columns: 1fr;
    justify-items: center;
    gap: 0.45rem;
    text-align: center;
  }

  .project-metric__icon {
    width: 42px;
    height: 42px;
  }

  .project-metric strong {
    font-size: 1.05rem;
  }

  .project-metric p {
    font-size: 0.72rem;
  }
}
</style>