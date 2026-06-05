<template>
  <article class="product-feature-badge">
    <span>
      <UiIcon :name="icon" :size="27" />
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
.product-feature-badge {
  display: grid;
  grid-template-columns: auto 1fr;
  gap: 0.8rem;
  align-items: start;
  transition:
    transform var(--transition-base),
    opacity var(--transition-base);
}

.product-feature-badge:hover {
  transform: translateY(-3px);
}

.product-feature-badge span {
  position: relative;
  width: 52px;
  height: 52px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border: 1px solid var(--color-dark-border);
  border-radius: 50%;
  color: var(--color-tech);
  background: rgba(255, 255, 255, 0.035);
  overflow: hidden;
  transition:
    background var(--transition-base),
    border-color var(--transition-base),
    color var(--transition-base),
    transform var(--transition-base);
}

.product-feature-badge span::before {
  content: "";
  position: absolute;
  inset: -30%;
  background:
    radial-gradient(circle, rgba(122, 214, 255, 0.22), transparent 52%);
  opacity: 0;
  transform: scale(0.72);
  transition:
    opacity var(--transition-base),
    transform var(--transition-base);
}

.product-feature-badge:hover span {
  transform: translateY(-1px) scale(1.03);
  border-color: rgba(122, 214, 255, 0.28);
  background: rgba(122, 214, 255, 0.08);
  color: #ffffff;
}

.product-feature-badge:hover span::before {
  opacity: 1;
  transform: scale(1);
}

.product-feature-badge span svg {
  position: relative;
  z-index: 2;
}

.product-feature-badge strong {
  display: block;
  color: #ffffff;
  font-size: 0.96rem;
  font-weight: 950;
}

.product-feature-badge p {
  margin: 0.35rem 0 0;
  color: var(--color-white-soft);
  font-size: 0.84rem;
  line-height: 1.55;
}

@media (max-width: 767px) {
  .product-feature-badge {
    grid-template-columns: 1fr;
  }

  .product-feature-badge:hover {
    transform: none;
  }

  .product-feature-badge span {
    width: 46px;
    height: 46px;
  }

  .product-feature-badge p {
    font-size: 0.78rem;
  }
}

@media (prefers-reduced-motion: reduce) {
  .product-feature-badge,
  .product-feature-badge span,
  .product-feature-badge span::before {
    transition: none;
    transform: none;
  }

  .product-feature-badge:hover,
  .product-feature-badge:hover span {
    transform: none;
  }
}
</style>