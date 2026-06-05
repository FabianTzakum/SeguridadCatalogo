import { defineStore } from "pinia"
import { computed, ref } from "vue"

import {
  getPublicCatalogFilters,
  getPublicCatalogProducts,
  getPublicProductBySlug
} from "@/services/public/publicCatalogService"

const emptyProducts = {
  data: [],
  total: 0,
  page: 1,
  perPage: 8,
  totalPages: 1
}

const emptyFilters = {
  q: "",
  categoria: "",
  orden: "featured"
}

export const useCatalogStore = defineStore("publicCatalog", () => {
  const products = ref({ ...emptyProducts })
  const categories = ref([])
  const filters = ref({ ...emptyFilters })
  const product = ref(null)
  const relatedProducts = ref([])

  const isLoading = ref(false)
  const isDetailLoading = ref(false)
  const error = ref(null)

  const pagination = computed(() => ({
    total: products.value.total || 0,
    page: products.value.page || 1,
    perPage: products.value.perPage || 8,
    totalPages: products.value.totalPages || 1
  }))

  async function loadCatalog(params = {}) {
    isLoading.value = true
    error.value = null

    filters.value = {
      ...filters.value,
      ...params
    }

    try {
      const response = await getPublicCatalogProducts({
        search: filters.value.q,
        category: filters.value.categoria,
        sort: filters.value.orden,
        page: filters.value.page || 1,
        pageSize: filters.value.perPage || 8
      })

      products.value = {
        data: response.items || [],
        total: response.totalItems || 0,
        page: response.page || 1,
        perPage: response.pageSize || 8,
        totalPages: response.totalPages || 1
      }

      categories.value = response.filters?.categories || categories.value

      return products.value
    } catch (exception) {
      error.value = exception

      products.value = {
        ...emptyProducts
      }

      return products.value
    } finally {
      isLoading.value = false
    }
  }

  async function loadFilters() {
    try {
      const response = await getPublicCatalogFilters()

      categories.value = response.categories || []

      return categories.value
    } catch {
      categories.value = []

      return categories.value
    }
  }

  async function loadProductBySlug(slug) {
    isDetailLoading.value = true
    error.value = null

    try {
      const response = await getPublicProductBySlug(slug)

      product.value = response
      relatedProducts.value = response?.relatedProducts || []

      return response
    } catch (exception) {
      error.value = exception
      product.value = null
      relatedProducts.value = []

      return null
    } finally {
      isDetailLoading.value = false
    }
  }

  function setFilters(nextFilters = {}) {
    filters.value = {
      ...filters.value,
      ...nextFilters
    }
  }

  function resetCatalog() {
    products.value = { ...emptyProducts }
    filters.value = { ...emptyFilters }
    error.value = null
  }

  return {
    products,
    categories,
    filters,
    pagination,
    product,
    relatedProducts,
    isLoading,
    isDetailLoading,
    error,
    loadCatalog,
    loadFilters,
    loadProductBySlug,
    setFilters,
    resetCatalog
  }
})
