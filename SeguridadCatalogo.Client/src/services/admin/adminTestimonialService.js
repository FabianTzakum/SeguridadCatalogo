import apiClient from "@/services/http/apiClient"
import { unwrapData } from "@/services/http/apiResponse"

export async function getAdminTestimonials(params = {}) {
  const response = await apiClient.get("/admin/testimonials", {
    params
  })

  return unwrapData(response, {
    items: [],
    page: 1,
    pageSize: 15,
    totalItems: 0,
    totalPages: 0
  })
}

export async function getAdminTestimonial(id) {
  const response = await apiClient.get(`/admin/testimonials/${id}`)

  return unwrapData(response, null)
}

export async function createAdminTestimonial(payload) {
  const response = await apiClient.post("/admin/testimonials", payload)

  return unwrapData(response, null)
}

export async function updateAdminTestimonial(id, payload) {
  const response = await apiClient.put(`/admin/testimonials/${id}`, payload)

  return unwrapData(response, null)
}

export async function deleteAdminTestimonial(id) {
  const response = await apiClient.delete(`/admin/testimonials/${id}`)

  return unwrapData(response, null)
}
