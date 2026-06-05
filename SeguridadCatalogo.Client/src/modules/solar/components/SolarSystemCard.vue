<template>
  <article class="solar-system-card">
    <div class="solar-system-card__media">
      <img :src="image" :alt="title" loading="lazy" />

      <span class="solar-system-card__icon">
        <UiIcon :name="icon" :size="28" />
      </span>
    </div>

    <div class="solar-system-card__body">
      <h3>{{ title }}</h3>

      <p>{{ text }}</p>

      <ul v-if="bullets?.length">
        <li
          v-for="item in bullets"
          :key="item"
        >
          {{ item }}
        </li>
      </ul>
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
  image: {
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
  },
  bullets: {
    type: Array,
    default: () => []
  }
})
</script>

<style scoped>
.solar-system-card {
  overflow: hidden;
  border: 1px solid rgba(226, 233, 244, 0.95);
  border-radius: 24px;
  background: #ffffff;
  box-shadow: 0 22px 54px rgba(15, 23, 42, 0.06);
  transition:
    transform var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.solar-system-card:hover {
  transform: translateY(-5px);
  border-color: rgba(16, 169, 87, 0.22);
  box-shadow: 0 30px 70px rgba(15, 23, 42, 0.085);
}

.solar-system-card__media {
  position: relative;
  height: 210px;
  overflow: hidden;
  background: #edf8f2;
}

.solar-system-card__media::after {
  content: "";
  position: absolute;
  inset: 0;
  /* background:
    linear-gradient(180deg, rgba(3, 17, 31, 0) 35%, rgba(3, 17, 31, 0.26) 100%),
    radial-gradient(circle at top right, rgba(16, 169, 87, 0.2), transparent 34%); */
  pointer-events: none;
}

.solar-system-card__media img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition:
    transform 820ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    filter 820ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.solar-system-card:hover .solar-system-card__media img {
  transform: scale(1.045);
  filter: saturate(1.08) contrast(1.03);
}

.solar-system-card__icon {
  position: absolute;
  left: 1rem;
  bottom: 1rem;
  z-index: 3;
  width: 54px;
  height: 54px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 18px;
  background: rgba(255, 255, 255, 0.9);
  color: #10a957;
  box-shadow: 0 18px 36px rgba(15, 23, 42, 0.12);
  backdrop-filter: blur(12px);
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    color var(--transition-base);
}

.solar-system-card:hover .solar-system-card__icon {
  transform: translateY(-3px) scale(1.04);
  background: #10a957;
  color: #ffffff;
}

.solar-system-card__body {
  padding: 1.35rem;
}

.solar-system-card h3 {
  margin: 0;
  color: #071a3d;
  font-size: 1.15rem;
  font-weight: 950;
  line-height: 1.25;
  letter-spacing: -0.03em;
}

.solar-system-card p {
  margin: 0.7rem 0 0;
  color: #5f6f92;
  font-size: 0.9rem;
  line-height: 1.62;
}

.solar-system-card ul {
  display: grid;
  gap: 0.48rem;
  margin: 1rem 0 0;
  padding: 0;
  list-style: none;
}

.solar-system-card li {
  position: relative;
  padding-left: 1.1rem;
  color: #32415f;
  font-size: 0.82rem;
  line-height: 1.45;
}

.solar-system-card li::before {
  content: "";
  position: absolute;
  left: 0;
  top: 0.52rem;
  width: 6px;
  height: 6px;
  border-radius: 50%;
  background: #10a957;
  box-shadow: 0 0 0 4px rgba(16, 169, 87, 0.1);
}

@media (max-width: 639px) {
  .solar-system-card {
    border-radius: 20px;
  }

  .solar-system-card:hover {
    transform: none;
  }

  .solar-system-card__media {
    height: 180px;
  }

  .solar-system-card:hover .solar-system-card__media img,
  .solar-system-card:hover .solar-system-card__icon {
    transform: none;
  }

  .solar-system-card__body {
    padding: 1.1rem;
  }
}

@media (prefers-reduced-motion: reduce) {
  .solar-system-card,
  .solar-system-card__media img,
  .solar-system-card__icon {
    transition: none;
    transform: none;
    filter: none;
  }

  .solar-system-card:hover,
  .solar-system-card:hover .solar-system-card__media img,
  .solar-system-card:hover .solar-system-card__icon {
    transform: none;
  }
}
</style>