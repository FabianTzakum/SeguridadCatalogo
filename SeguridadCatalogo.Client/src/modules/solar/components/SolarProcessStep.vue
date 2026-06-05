<template>
  <article class="solar-process-step">
    <div class="solar-process-step__top">
      <span class="solar-process-step__number">
        {{ formattedNumber }}
      </span>

      <span class="solar-process-step__icon">
        <UiIcon :name="icon" :size="28" />
      </span>
    </div>

    <h3>{{ title }}</h3>

    <p>{{ text }}</p>
  </article>
</template>

<script setup>
import { computed } from "vue"

import UiIcon from "@/ui/primitives/UiIcon.vue"

const props = defineProps({
  icon: {
    type: String,
    required: true
  },
  number: {
    type: Number,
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

const formattedNumber = computed(() => {
  return String(props.number).padStart(2, "0")
})
</script>

<style scoped>
.solar-process-step {
  position: relative;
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

.solar-process-step:hover {
  transform: translateY(-4px);
  border-color: rgba(16, 169, 87, 0.22);
  box-shadow: 0 26px 62px rgba(15, 23, 42, 0.075);
}

.solar-process-step__top {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 1rem;
}

.solar-process-step__number {
  color: rgba(7, 26, 61, 0.16);
  font-size: 2rem;
  font-weight: 950;
  line-height: 1;
  letter-spacing: -0.06em;
}

.solar-process-step__icon {
  width: 54px;
  height: 54px;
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

.solar-process-step:hover .solar-process-step__icon {
  transform: scale(1.04);
  background: #10a957;
  color: #ffffff;
}

.solar-process-step h3 {
  margin: 1rem 0 0;
  color: #071a3d;
  font-size: 1rem;
  font-weight: 950;
  line-height: 1.25;
  letter-spacing: -0.025em;
}

.solar-process-step p {
  margin: 0.65rem 0 0;
  color: #5f6f92;
  font-size: 0.86rem;
  line-height: 1.62;
}

@media (max-width: 639px) {
  .solar-process-step {
    padding: 1rem;
    border-radius: 18px;
  }

  .solar-process-step:hover,
  .solar-process-step:hover .solar-process-step__icon {
    transform: none;
  }
}

@media (prefers-reduced-motion: reduce) {
  .solar-process-step,
  .solar-process-step__icon {
    transition: none;
    transform: none;
  }

  .solar-process-step:hover,
  .solar-process-step:hover .solar-process-step__icon {
    transform: none;
  }
}
</style>