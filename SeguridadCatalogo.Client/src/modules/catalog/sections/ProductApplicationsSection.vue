<template>
  <section class="product-applications">
    <div class="container">
      <h2>Aplicaciones ideales</h2>
      <p>Soluciones adaptadas a diferentes entornos y necesidades.</p>

      <div class="product-applications__grid">
        <ProductApplicationCard
          v-for="item in items"
          :key="item.title"
          :icon="item.icon"
          :image="item.image"
          :title="item.title"
          :text="item.text"
        />
      </div>
    </div>
  </section>
</template>

<script setup>
import ProductApplicationCard from "@/modules/catalog/components/ProductApplicationCard.vue"

defineProps({
  items: {
    type: Array,
    default: () => []
  }
})
</script>

<style scoped>
.product-applications {
  padding: 0 0 4rem;
}

.product-applications .container {
  padding: 1.8rem;
  border: 1px solid rgba(122, 214, 255, 0.13);
  border-radius: 18px;
  background: rgba(255, 255, 255, 0.035);
}

.product-applications h2 {
  margin: 0;
  color: #ffffff;
  font-size: 1.45rem;
}

.product-applications > .container > p {
  margin: 0.35rem 0 0;
  color: rgba(255, 255, 255, 0.68);
}

.product-applications__grid {
  display: grid;
  grid-template-columns: repeat(5, minmax(0, 1fr));
  gap: 1rem;
  margin-top: 1.4rem;
}

@media (min-width: 768px) and (max-width: 1180px) {
  .product-applications__grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 767px) {
  .product-applications .container {
    width: min(100% - 2rem, var(--container-max-width));
    padding: 1.2rem;
  }

  .product-applications__grid {
    grid-template-columns: 1fr;
  }
}
</style>