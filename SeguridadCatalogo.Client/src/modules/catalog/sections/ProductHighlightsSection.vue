<template>
  <section class="product-highlights">
    <div class="container">
      <div class="product-highlights__grid">
        <ProductFeatureBadge
          v-for="item in items"
          :key="item.title"
          :icon="item.icon"
          :title="item.title"
          :text="item.text"
        />
      </div>
    </div>
  </section>
</template>

<script setup>
import ProductFeatureBadge from "@/modules/catalog/components/ProductFeatureBadge.vue"

defineProps({
  items: {
    type: Array,
    default: () => []
  }
})
</script>

<style scoped>
.product-highlights {
  padding: 0 0 2rem;
}

.product-highlights__grid {
  padding: 1.6rem;
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 2rem;
  border: 1px solid rgba(122, 214, 255, 0.13);
  border-radius: 18px;
  background:
    radial-gradient(circle at top right, rgba(29, 102, 255, 0.08), transparent 38%),
    rgba(255, 255, 255, 0.035);
}

@media (min-width: 768px) and (max-width: 1180px) {
  .product-highlights__grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 767px) {
  .product-highlights {
    display: none;
  }
}
</style>