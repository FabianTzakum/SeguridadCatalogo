<template>
  <article class="product-application-card">
    <img :src="image" :alt="title" />

    <div>
      <span>
        <UiIcon :name="icon" :size="25" />
      </span>

      <div>
        <h3>{{ title }}</h3>
        <p>{{ text }}</p>
      </div>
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
  }
})
</script>

<style scoped>
.product-application-card {
  overflow: hidden;
  border-radius: 14px;
  background: rgba(255, 255, 255, 0.035);
}

.product-application-card img {
  width: 100%;
  height: 120px;
  object-fit: cover;
}

.product-application-card > div {
  padding: 0.8rem;
  display: grid;
  grid-template-columns: auto 1fr;
  gap: 0.75rem;
}

.product-application-card span {
  width: 42px;
  height: 42px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border: 1px solid rgba(122, 214, 255, 0.13);
  border-radius: 50%;
  color: #1d66ff;
}

.product-application-card h3 {
  margin: 0;
  color: #ffffff;
  font-size: 0.95rem;
}

.product-application-card p {
  margin: 0.25rem 0 0;
  color: rgba(255, 255, 255, 0.68);
  font-size: 0.78rem;
  line-height: 1.4;
}

@media (max-width: 767px) {
  .product-application-card {
    position: relative;
  }

  .product-application-card img {
    height: 150px;
  }

  .product-application-card > div {
    position: absolute;
    inset: auto 0 0;
    background: linear-gradient(180deg, transparent, rgba(3, 13, 29, 0.96));
  }
}
</style>