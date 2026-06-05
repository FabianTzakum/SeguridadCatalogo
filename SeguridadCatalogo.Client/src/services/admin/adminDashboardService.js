import apiClient from "@/services/http/apiClient"
import { unwrapData } from "@/services/http/apiResponse"

export async function getAdminDashboard() {
  const response = await apiClient.get("/admin/dashboard")

  return unwrapData(response, {
    totalProducts: 0,
    activeProducts: 0,
    featuredProducts: 0,
    contactRequests: 0,
    newContactRequests: 0,
    testimonials: 0,
    projects: 0,
    metrics: []
  })
}
