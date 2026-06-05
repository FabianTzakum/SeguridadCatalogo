import apiClient from "@/services/http/apiClient"
import { unwrapData } from "@/services/http/apiResponse"

export async function getAdminProjects(params = {}) {
  const response = await apiClient.get("/admin/projects", {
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

export async function getAdminProject(id) {
  const response = await apiClient.get(`/admin/projects/${id}`)

  return unwrapData(response, null)
}

export async function createAdminProject(payload) {
  const response = await apiClient.post("/admin/projects", payload)

  return unwrapData(response, null)
}

export async function updateAdminProject(id, payload) {
  const response = await apiClient.put(`/admin/projects/${id}`, payload)

  return unwrapData(response, null)
}

export async function deleteAdminProject(id) {
  const response = await apiClient.delete(`/admin/projects/${id}`)

  return unwrapData(response, null)
}
