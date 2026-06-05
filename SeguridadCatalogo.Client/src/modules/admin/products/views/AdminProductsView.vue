<template>
  <AdminLayout>
    <section class="admin-products">
      <header class="admin-products__header">
        <div>
          <p>Catálogo</p>
          <h1>Productos</h1>
        </div>

        <RouterLink to="/admin/productos/nuevo">
          Nuevo producto
        </RouterLink>
      </header>

      <div class="admin-products__toolbar">
        <input
          v-model="query.search"
          type="search"
          placeholder="Buscar producto..."
          @keyup.enter="loadProducts"
        />

        <button type="button" @click="loadProducts">
          Buscar
        </button>
      </div>

      <div class="admin-products__table">
        <article
          v-for="product in products.items"
          :key="product.id"
          class="admin-products__row"
        >
          <img v-if="product.image" :src="product.image" :alt="product.name" />

          <span v-else class="admin-products__empty">
            <UiIcon name="package" :size="22" />
          </span>

          <div>
            <strong>{{ product.name }}</strong>
            <small>{{ product.sku || "Sin SKU" }} · {{ product.categoryName || "Sin categoría" }}</small>
          </div>

          <span class="admin-products__status" :class="{ 'admin-products__status--inactive': !product.isActive }">
            {{ product.isActive ? "Activo" : "Inactivo" }}
          </span>

          <div class="admin-products__actions">
            <RouterLink :to="`/admin/productos/${product.id}/editar`">
              Editar
            </RouterLink>

            <button type="button" @click="removeProduct(product.id)">
              Eliminar
            </button>
          </div>
        </article>
      </div>
    </section>
  </AdminLayout>
</template>

<script setup>
import { onMounted, reactive, ref } from "vue"

import AdminLayout from "@/modules/admin/layouts/AdminLayout.vue"
import UiIcon from "@/ui/primitives/UiIcon.vue"
import {
  deleteAdminProduct,
  getAdminProducts
} from "@/services/admin/adminProductService"

const query = reactive({
  search: "",
  page: 1,
  pageSize: 12
})

const products = ref({
  items: [],
  page: 1,
  pageSize: 12,
  totalItems: 0,
  totalPages: 0
})

async function loadProducts() {
  products.value = await getAdminProducts(query)
}

async function removeProduct(id) {
  const confirmed = window.confirm("¿Eliminar este producto?")

  if (!confirmed) {
    return
  }

  await deleteAdminProduct(id)
  await loadProducts()
}

onMounted(loadProducts)
</script>

<style scoped>
.admin-products {
  display: grid;
  gap: 20px;
}

.admin-products__header,
.admin-products__toolbar {
  display: flex;
  justify-content: space-between;
  gap: 16px;
  align-items: center;
}

.admin-products__header p,
.admin-products__header h1 {
  margin: 0;
}

.admin-products__header p {
  color: #b42318;
  font-size: 0.8rem;
  font-weight: 900;
  text-transform: uppercase;
  letter-spacing: 0.12em;
}

.admin-products__header h1 {
  color: #101828;
  font-size: clamp(2rem, 4vw, 3rem);
  letter-spacing: -0.06em;
}

.admin-products__header a,
.admin-products__toolbar button {
  min-height: 44px;
  padding: 0 18px;
  border: 0;
  border-radius: 999px;
  color: #ffffff;
  background: #101828;
  font-weight: 900;
  cursor: pointer;
}

.admin-products__toolbar input {
  width: min(100%, 420px);
  min-height: 44px;
  padding: 0 14px;
  border: 1px solid #d0d5dd;
  border-radius: 14px;
  outline: none;
}

.admin-products__table {
  display: grid;
  gap: 10px;
}

.admin-products__row {
  padding: 14px;
  display: grid;
  grid-template-columns: 64px minmax(0, 1fr) auto auto;
  gap: 14px;
  align-items: center;
  border: 1px solid #eaecf0;
  border-radius: 18px;
  background: #ffffff;
}

.admin-products__row img,
.admin-products__empty {
  width: 64px;
  height: 64px;
  border-radius: 16px;
  object-fit: cover;
  background: #f2f4f7;
}

.admin-products__empty {
  display: grid;
  place-items: center;
  color: #667085;
}

.admin-products__row strong,
.admin-products__row small {
  display: block;
}

.admin-products__row strong {
  color: #101828;
}

.admin-products__row small {
  margin-top: 4px;
  color: #667085;
}

.admin-products__status {
  padding: 7px 10px;
  border-radius: 999px;
  color: #067647;
  background: #ecfdf3;
  font-size: 0.78rem;
  font-weight: 900;
}

.admin-products__status--inactive {
  color: #b42318;
  background: #fff5f3;
}

.admin-products__actions {
  display: flex;
  gap: 8px;
}

.admin-products__actions a,
.admin-products__actions button {
  min-height: 36px;
  padding: 0 12px;
  border: 1px solid #d0d5dd;
  border-radius: 999px;
  color: #101828;
  background: #ffffff;
  font-weight: 800;
  cursor: pointer;
}

@media (max-width: 860px) {
  .admin-products__header,
  .admin-products__toolbar {
    display: grid;
  }

  .admin-products__row {
    grid-template-columns: 54px minmax(0, 1fr);
  }

  .admin-products__status,
  .admin-products__actions {
    grid-column: 2;
  }
}
</style>
