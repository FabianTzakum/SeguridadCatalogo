import apiClient from "@/services/http/apiClient"
import { unwrapData } from "@/services/http/apiResponse"

export async function getAdminSiteSettings() {
  const response = await apiClient.get("/admin/site-settings")

  return unwrapData(response, {
    settings: {}
  })
}

export async function updateAdminSiteSettings(payload) {
  const response = await apiClient.put("/admin/site-settings", payload)

  return unwrapData(response, null)
}
