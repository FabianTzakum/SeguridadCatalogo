<template>
  <section class="product-includes">
    <div class="container">
      <div class="product-includes__card">
        <h2>¿Qué incluye tu proyecto?</h2>

        <div class="product-includes__grid">
          <ProductIncludedItem
            v-for="item in items"
            :key="item.title"
            :icon="item.icon"
            :title="item.title"
          />
        </div>
      </div>
    </div>
  </section>
</template>

<script setup>
import ProductIncludedItem from "@/modules/catalog/components/ProductIncludedItem.vue"

defineProps({
  items: {
    type: Array,
    default: () => []
  }
})
</script>

<style scoped>
.product-includes {
  padding: 0 0 2rem;
}

.product-includes__card {
  padding: 1.8rem;
  border: 1px solid rgba(122, 214, 255, 0.13);
  border-radius: 18px;
  background: rgba(255, 255, 255, 0.035);
}

.product-includes h2 {
  margin: 0 0 1.5rem;
  color: #ffffff;
  font-size: 1.4rem;
}

.product-includes__grid {
  display: grid;
  grid-template-columns: repeat(6, minmax(0, 1fr));
  gap: 1rem;
}

@media (min-width: 768px) and (max-width: 1180px) {
  .product-includes__grid {
    grid-template-columns: repeat(3, minmax(0, 1fr));
  }
}

@media (max-width: 767px) {
  .product-includes .container {
    width: min(100% - 2rem, var(--container-max-width));
  }

  .product-includes__card {
    padding: 1.2rem;
  }

  .product-includes__grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 1.3rem 1rem;
  }
}
</style>