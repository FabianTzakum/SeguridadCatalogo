<template>
  <article class="solar-stat-item">
    <span class="solar-stat-item__icon">
      <UiIcon :name="icon" :size="24" />
    </span>

    <div>
      <strong>{{ title }}</strong>
      <p>{{ text }}</p>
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
.solar-stat-item {
  min-width: 0;
  padding: 1rem;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr);
  gap: 0.75rem;
  align-items: center;
  border: 1px solid rgba(16, 169, 87, 0.14);
  border-radius: 18px;
  background: #ffffff;
  box-shadow: 0 18px 44px rgba(15, 23, 42, 0.055);
  transition:
    transform var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.solar-stat-item:hover {
  transform: translateY(-3px);
  border-color: rgba(16, 169, 87, 0.26);
  box-shadow: 0 24px 54px rgba(15, 23, 42, 0.075);
}

.solar-stat-item__icon {
  width: 46px;
  height: 46px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 15px;
  background: rgba(16, 169, 87, 0.1);
  color: #10a957;
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    color var(--transition-base);
}

.solar-stat-item:hover .solar-stat-item__icon {
  transform: scale(1.04);
  background: #10a957;
  color: #ffffff;
}

.solar-stat-item strong {
  display: block;
  color: #071a3d;
  font-size: 0.92rem;
  font-weight: 950;
  line-height: 1.25;
}

.solar-stat-item p {
  margin: 0.24rem 0 0;
  color: #5f6f92;
  font-size: 0.78rem;
  line-height: 1.45;
}

@media (max-width: 639px) {
  .solar-stat-item:hover,
  .solar-stat-item:hover .solar-stat-item__icon {
    transform: none;
  }
}

@media (prefers-reduced-motion: reduce) {
  .solar-stat-item,
  .solar-stat-item__icon {
    transition: none;
    transform: none;
  }

  .solar-stat-item:hover,
  .solar-stat-item:hover .solar-stat-item__icon {
    transform: none;
  }
}
</style>