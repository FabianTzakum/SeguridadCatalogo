import apiClient from "@/services/http/apiClient"
import { unwrapData } from "@/services/http/apiResponse"
import { buildCleanParams } from "@/services/http/queryBuilder"
import { normalizePagedResult } from "@/services/http/pagination"
import { mapProduct, mapProductDetail, mapProductFilters } from "@/mappers/productMapper"

export async function getPublicCatalogProducts(params = {}) {
  const response = await apiClient.get("/catalog/products", {
    params: buildCleanParams({
      search: params.search,
      category: params.category,
      brand: params.brand,
      type: params.type,
      featured: params.featured,
      page: params.page || 1,
      pageSize: params.pageSize || 12,
      sort: params.sort
    })
  })

  const data = unwrapData(response, {})
  const paged = normalizePagedResult(data.products || data, params.pageSize || 12)

  return {
    ...paged,
    items: paged.items.map(mapProduct),
    filters: mapProductFilters(data.filters || {})
  }
}

export async function getPublicProductBySlug(slug) {
  const response = await apiClient.get(`/catalog/products/${slug}`)
  const data = unwrapData(response, null)

  return mapProductDetail(data)
}

export async function getPublicCatalogFilters() {
  const response = await apiClient.get("/catalog/filters")
  const data = unwrapData(response, {})

  return mapProductFilters(data)
}
