<template>
  <article class="solar-benefit-card">
    <span class="solar-benefit-card__icon">
      <UiIcon :name="icon" :size="28" />
    </span>

    <h3>{{ title }}</h3>

    <p>{{ text }}</p>
  </article>
</template>

<script setup>
import UiIcon from "@/ui/primitives/UiIcon.vue"

defineProps({
  icon: {
    type: String,
    required: true
  },
  title: {
    type: String,
    required: true
  },
  text: {
    type: String,
    required: true
  }
})
</script>

<style scoped>
.solar-benefit-card {
  min-width: 0;
  padding: 1.25rem;
  border: 1px solid rgba(226, 233, 244, 0.95);
  border-radius: 22px;
  background: #ffffff;
  box-shadow: 0 20px 50px rgba(15, 23, 42, 0.055);
  transition:
    transform var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.solar-benefit-card:hover {
  transform: translateY(-3px);
  border-color: rgba(16, 169, 87, 0.22);
  box-shadow: 0 26px 62px rgba(15, 23, 42, 0.075);
}

.solar-benefit-card__icon {
  width: 54px;
  height: 54px;
  margin-bottom: 1rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 18px;
  background: rgba(16, 169, 87, 0.1);
  color: #10a957;
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    color var(--transition-base);
}

.solar-benefit-card:hover .solar-benefit-card__icon {
  transform: translateY(-2px) scale(1.04);
  background: #10a957;
  color: #ffffff;
}

.solar-benefit-card h3 {
  margin: 0;
  color: #071a3d;
  font-size: 1rem;
  font-weight: 950;
  line-height: 1.25;
  letter-spacing: -0.025em;
}

.solar-benefit-card p {
  margin: 0.65rem 0 0;
  color: #5f6f92;
  font-size: 0.86rem;
  line-height: 1.62;
}

@media (max-width: 639px) {
  .solar-benefit-card {
    padding: 1rem;
    border-radius: 18px;
  }

  .solar-benefit-card__icon {
    width: 48px;
    height: 48px;
    margin-bottom: 0.8rem;
  }

  .solar-benefit-card h3 {
    font-size: 0.9rem;
  }

  .solar-benefit-card p {
    font-size: 0.78rem;
    line-height: 1.5;
  }

  .solar-benefit-card:hover,
  .solar-benefit-card:hover .solar-benefit-card__icon {
    transform: none;
  }
}

@media (prefers-reduced-motion: reduce) {
  .solar-benefit-card,
  .solar-benefit-card__icon {
    transition: none;
    transform: none;
  }

  .solar-benefit-card:hover,
  .solar-benefit-card:hover .solar-benefit-card__icon {
    transform: none;
  }
}
</style>