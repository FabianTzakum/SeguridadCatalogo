<template>
  <AdminLayout>
    <section class="admin-product-form">
      <header class="admin-product-form__header">
        <div>
          <p>Catálogo</p>
          <h1>{{ mode === "edit" ? "Editar producto" : "Nuevo producto" }}</h1>
        </div>

        <RouterLink to="/admin/productos">
          Volver
        </RouterLink>
      </header>

      <form class="admin-product-form__grid" @submit.prevent="submit">
        <label>
          <span>Nombre</span>
          <input v-model="form.name" required />
        </label>

        <label>
          <span>Slug</span>
          <input v-model="form.slug" placeholder="se-genera-si-lo-dejas-vacio" />
        </label>

        <label>
          <span>SKU</span>
          <input v-model="form.sku" />
        </label>

        <label>
          <span>Modelo</span>
          <input v-model="form.model" />
        </label>

        <label>
          <span>Imagen principal URL</span>
          <input v-model="form.mainImageUrl" />
        </label>

        <label>
          <span>Garantía meses</span>
          <input v-model.number="form.warrantyMonths" type="number" min="0" />
        </label>

        <label>
          <span>Stock</span>
          <input v-model.number="form.stockQuantity" type="number" min="0" />
        </label>

        <label>
          <span>Estado stock</span>
          <select v-model="form.stockStatus">
            <option value="in_stock">En stock</option>
            <option value="backorder">Bajo pedido</option>
            <option value="out_of_stock">Sin stock</option>
          </select>
        </label>

        <label class="admin-product-form__full">
          <span>Descripción corta</span>
          <textarea v-model="form.shortDescription" rows="3" />
        </label>

        <label class="admin-product-form__full">
          <span>Descripción</span>
          <textarea v-model="form.description" rows="6" />
        </label>

        <label class="admin-product-form__full">
          <span>Características JSON</span>
          <textarea v-model="form.featuresJson" rows="4" />
        </label>

        <label>
          <span>Destacado</span>
          <select v-model="form.isFeatured">
            <option :value="false">No</option>
            <option :value="true">Sí</option>
          </select>
        </label>

        <label>
          <span>Activo</span>
          <select v-model="form.isActive">
            <option :value="true">Sí</option>
            <option :value="false">No</option>
          </select>
        </label>

        <div class="admin-product-form__actions">
          <button type="submit" :disabled="isSubmitting">
            {{ isSubmitting ? "Guardando..." : "Guardar producto" }}
          </button>
        </div>
      </form>
    </section>
  </AdminLayout>
</template>

<script setup>
import { onMounted, reactive, ref } from "vue"
import { useRoute, useRouter } from "vue-router"

import AdminLayout from "@/modules/admin/layouts/AdminLayout.vue"
import {
  createAdminProduct,
  getAdminProduct,
  updateAdminProduct
} from "@/services/admin/adminProductService"

const props = defineProps({
  mode: {
    type: String,
    required: true
  }
})

const route = useRoute()
const router = useRouter()

const isSubmitting = ref(false)

const form = reactive({
  name: "",
  shortName: "",
  slug: "",
  sku: "",
  model: "",
  badge: "",
  shortDescription: "",
  description: "",
  mainImageUrl: "",
  warrantyMonths: 12,
  price: null,
  currency: "MXN",
  stockQuantity: 0,
  stockStatus: "in_stock",
  isFeatured: false,
  isActive: true,
  sortOrder: 0,
  featuresJson: "[]",
  applicationsJson: "[]",
  includesJson: "[]",
  quickSpecsJson: "[]",
  technicalSpecsJson: "[]"
})

async function loadProduct() {
  if (props.mode !== "edit") {
    return
  }

  const product = await getAdminProduct(route.params.id)

  Object.assign(form, {
    ...form,
    ...product
  })
}

async function submit() {
  isSubmitting.value = true

  try {
    if (props.mode === "edit") {
      await updateAdminProduct(route.params.id, form)
    } else {
      await createAdminProduct(form)
    }

    router.push({ name: "admin.products.index" })
  } finally {
    isSubmitting.value = false
  }
}

onMounted(loadProduct)
</script>

<style scoped>
.admin-product-form {
  display: grid;
  gap: 22px;
}

.admin-product-form__header {
  display: flex;
  justify-content: space-between;
  gap: 16px;
  align-items: center;
}

.admin-product-form__header p,
.admin-product-form__header h1 {
  margin: 0;
}

.admin-product-form__header p {
  color: #b42318;
  font-size: 0.8rem;
  font-weight: 900;
  text-transform: uppercase;
  letter-spacing: 0.12em;
}

.admin-product-form__header h1 {
  color: #101828;
  font-size: clamp(2rem, 4vw, 3rem);
  letter-spacing: -0.06em;
}

.admin-product-form__header a {
  min-height: 42px;
  padding: 0 16px;
  display: inline-flex;
  align-items: center;
  border-radius: 999px;
  color: #101828;
  background: #ffffff;
  border: 1px solid #d0d5dd;
  font-weight: 900;
}

.admin-product-form__grid {
  padding: 22px;
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 16px;
  border: 1px solid #eaecf0;
  border-radius: 24px;
  background: #ffffff;
}

.admin-product-form label {
  display: grid;
  gap: 8px;
}

.admin-product-form label span {
  color: #344054;
  font-size: 0.86rem;
  font-weight: 800;
}

.admin-product-form input,
.admin-product-form textarea,
.admin-product-form select {
  width: 100%;
  min-height: 44px;
  padding: 10px 12px;
  border: 1px solid #d0d5dd;
  border-radius: 14px;
  outline: none;
  font: inherit;
}

.admin-product-form textarea {
  resize: vertical;
}

.admin-product-form__full,
.admin-product-form__actions {
  grid-column: 1 / -1;
}

.admin-product-form__actions {
  display: flex;
  justify-content: flex-end;
}

.admin-product-form__actions button {
  min-height: 46px;
  padding: 0 20px;
  border: 0;
  border-radius: 999px;
  color: #ffffff;
  background: #101828;
  font-weight: 900;
}

@media (max-width: 760px) {
  .admin-product-form__grid {
    grid-template-columns: 1fr;
  }
}
</style>
