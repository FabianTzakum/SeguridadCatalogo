<template>
  <section class="catalog-benefits">
    <div class="container">
      <div class="catalog-benefits__grid">
        <article
          v-for="item in benefits"
          :key="item.title"
          class="catalog-benefits__item"
        >
          <span>
            <UiIcon :name="item.icon" :size="31" />
          </span>

          <div>
            <h3>{{ item.title }}</h3>
            <p>{{ item.text }}</p>
          </div>
        </article>
      </div>
    </div>
  </section>
</template>

<script setup>
import { onMounted, ref } from "vue"

import UiIcon from "@/ui/primitives/UiIcon.vue"
import { getCatalogBenefits } from "@/modules/catalog/services/catalog.repository"

const benefits = ref([])

async function loadBenefits() {
  benefits.value = await getCatalogBenefits()
}

onMounted(loadBenefits)
</script>

<style scoped>
.catalog-benefits {
  padding: 1.6rem 0 4rem;
  background: #ffffff;
}

.catalog-benefits__grid {
  padding: 1.1rem 1.2rem;
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  border: 1px solid rgba(207, 216, 230, 0.95);
  border-radius: 12px;
  background:
    linear-gradient(180deg, #ffffff 0%, #f6f9fd 100%);
}

.catalog-benefits__item {
  display: grid;
  grid-template-columns: auto 1fr;
  align-items: center;
  gap: 0.9rem;
  padding: 0 1.5rem;
  border-right: 1px solid rgba(207, 216, 230, 0.8);
}

.catalog-benefits__item:last-child {
  border-right: 0;
}

.catalog-benefits__item span {
  color: #1d66ff;
}

.catalog-benefits__item h3 {
  margin: 0;
  color: #071a3d;
  font-size: 0.9rem;
}

.catalog-benefits__item p {
  margin: 0.22rem 0 0;
  color: #617398;
  font-size: 0.82rem;
}

@media (min-width: 768px) and (max-width: 1180px) {
  .catalog-benefits__grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 1rem;
  }

  .catalog-benefits__item {
    border-right: 0;
  }
}

@media (max-width: 767px) {
  .catalog-benefits {
    padding: 1.5rem 0 2rem;
  }

  .catalog-benefits__grid {
    width: min(100%, var(--container-max-width));
    margin-inline: auto;
    grid-template-columns: repeat(4, minmax(0, 1fr));
    gap: 0.6rem;
    padding: 1rem 0.5rem;
  }

  .catalog-benefits__item {
    display: grid;
    grid-template-columns: 1fr;
    justify-items: center;
    gap: 0.35rem;
    padding: 0;
    border-right: 0;
    text-align: center;
  }

  .catalog-benefits__item h3 {
    font-size: 0.72rem;
    line-height: 1.1;
  }

  .catalog-benefits__item p {
    font-size: 0.68rem;
    line-height: 1.2;
  }
}
</style>