import apiClient from "@/services/http/apiClient"
import { unwrapData } from "@/services/http/apiResponse"

export async function getAdminContactRequests(params = {}) {
  const response = await apiClient.get("/admin/contact-requests", {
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

export async function getAdminContactRequest(id) {
  const response = await apiClient.get(`/admin/contact-requests/${id}`)

  return unwrapData(response, null)
}

export async function updateAdminContactRequest(id, payload) {
  const response = await apiClient.put(`/admin/contact-requests/${id}`, payload)

  return unwrapData(response, null)
}
