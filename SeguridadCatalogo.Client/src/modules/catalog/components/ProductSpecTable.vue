<template>
  <article class="product-spec-table">
    <h2>Especificaciones técnicas</h2>

    <div class="product-spec-table__rows">
      <div
        v-for="(row, index) in specs"
        :key="`${row[0]}-${index}`"
        class="product-spec-table__row"
        :style="{ '--row-delay': `${index * 45}ms` }"
      >
        <span>{{ row[0] }}</span>
        <strong>{{ row[1] }}</strong>
      </div>
    </div>
  </article>
</template>

<script setup>
defineProps({
  specs: {
    type: Array,
    default: () => []
  }
})
</script>

<style scoped>
.product-spec-table {
  padding: 1.35rem;
  border: 1px solid var(--color-dark-border);
  border-radius: 18px;
  background:
    radial-gradient(circle at top right, rgba(122, 214, 255, 0.08), transparent 34%),
    rgba(255, 255, 255, 0.035);
  box-shadow: inset 0 1px 0 rgba(255, 255, 255, 0.04);
}

.product-spec-table h2 {
  margin: 0 0 1rem;
  color: #ffffff;
  font-size: 1.1rem;
  letter-spacing: -0.025em;
}

.product-spec-table__rows {
  overflow: hidden;
  border: 1px solid rgba(255, 255, 255, 0.1);
  border-radius: 12px;
}

.product-spec-table__row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  border-bottom: 1px solid rgba(255, 255, 255, 0.1);
  opacity: 0;
  transform: translateY(8px);
  animation: product-spec-row-in 520ms ease forwards;
  animation-delay: var(--row-delay);
  transition:
    background var(--transition-base),
    transform var(--transition-base);
}

.product-spec-table__row:last-child {
  border-bottom: 0;
}

.product-spec-table__row:hover {
  background: rgba(255, 255, 255, 0.04);
}

.product-spec-table__row span,
.product-spec-table__row strong {
  padding: 0.7rem 0.85rem;
  color: var(--color-white-soft);
  font-size: 0.82rem;
  line-height: 1.35;
}

.product-spec-table__row span {
  background: rgba(255, 255, 255, 0.025);
  color: var(--color-white-muted);
}

.product-spec-table__row strong {
  color: #ffffff;
  font-weight: 850;
}

@keyframes product-spec-row-in {
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

@media (max-width: 767px) {
  .product-spec-table {
    padding: 1rem;
  }

  .product-spec-table__row {
    grid-template-columns: 1fr;
  }

  .product-spec-table__row span,
  .product-spec-table__row strong {
    padding: 0.65rem 0.75rem;
  }

  .product-spec-table__row span {
    padding-bottom: 0.25rem;
  }

  .product-spec-table__row strong {
    padding-top: 0.25rem;
  }
}

@media (prefers-reduced-motion: reduce) {
  .product-spec-table__row {
    opacity: 1;
    transform: none;
    animation: none;
    transition: none;
  }
}
</style>