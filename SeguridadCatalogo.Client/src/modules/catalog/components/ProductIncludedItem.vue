<template>
  <article class="product-included-item">
    <span>
      <UiIcon :name="icon" :size="28" />
    </span>

    <p>{{ title }}</p>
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
  }
})
</script>

<style scoped>
.product-included-item {
  display: grid;
  justify-items: center;
  gap: 0.7rem;
  text-align: center;
  transition:
    transform var(--transition-base),
    opacity var(--transition-base);
}

.product-included-item:hover {
  transform: translateY(-3px);
}

.product-included-item span {
  position: relative;
  width: 62px;
  height: 62px;
  overflow: hidden;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border: 1px solid rgba(122, 214, 255, 0.13);
  border-radius: 50%;
  color: #ffffff;
  background: rgba(255, 255, 255, 0.035);
  transition:
    background var(--transition-base),
    border-color var(--transition-base),
    transform var(--transition-base);
}

.product-included-item span::before {
  content: "";
  position: absolute;
  inset: -35%;
  background:
    conic-gradient(
      from 180deg,
      transparent,
      rgba(122, 214, 255, 0.2),
      transparent
    );
  opacity: 0;
  animation: product-included-spin 3s linear infinite;
  transition: opacity var(--transition-base);
}

.product-included-item:hover span {
  transform: scale(1.04);
  border-color: rgba(122, 214, 255, 0.32);
  background: rgba(122, 214, 255, 0.08);
}

.product-included-item:hover span::before {
  opacity: 1;
}

.product-included-item span svg {
  position: relative;
  z-index: 2;
}

.product-included-item p {
  max-width: 120px;
  margin: 0;
  color: rgba(255, 255, 255, 0.78);
  font-size: 0.82rem;
  line-height: 1.45;
}

@keyframes product-included-spin {
  to {
    transform: rotate(360deg);
  }
}

@media (max-width: 767px) {
  .product-included-item:hover {
    transform: none;
  }

  .product-included-item span {
    width: 56px;
    height: 56px;
  }

  .product-included-item p {
    font-size: 0.78rem;
  }
}

@media (prefers-reduced-motion: reduce) {
  .product-included-item,
  .product-included-item span,
  .product-included-item span::before {
    transition: none;
    animation: none;
    transform: none;
  }

  .product-included-item:hover,
  .product-included-item:hover span {
    transform: none;
  }
}
</style>