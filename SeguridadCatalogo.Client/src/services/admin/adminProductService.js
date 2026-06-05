import apiClient from "@/services/http/apiClient"
import { unwrapData } from "@/services/http/apiResponse"

export async function getAdminProducts(params = {}) {
  const response = await apiClient.get("/admin/products", {
    params: {
      search: params.search || "",
      page: params.page || 1,
      pageSize: params.pageSize || 12
    }
  })

  return unwrapData(response, {
    items: [],
    page: 1,
    pageSize: 12,
    totalItems: 0,
    totalPages: 0
  })
}

export async function getAdminProduct(id) {
  const response = await apiClient.get(`/admin/products/${id}`)

  return unwrapData(response, null)
}

export async function createAdminProduct(payload) {
  const response = await apiClient.post("/admin/products", payload)

  return unwrapData(response, null)
}

export async function updateAdminProduct(id, payload) {
  const response = await apiClient.put(`/admin/products/${id}`, payload)

  return unwrapData(response, null)
}

export async function deleteAdminProduct(id) {
  const response = await apiClient.delete(`/admin/products/${id}`)

  return unwrapData(response, null)
}
