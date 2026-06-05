import apiClient from "@/services/http/apiClient"
import { unwrapData } from "@/services/http/apiResponse"

export async function getSiteSettings() {
  const response = await apiClient.get("/site")

  return unwrapData(response, {
    company: {},
    branding: {},
    contact: {},
    social: {},
    seo: {},
    navigation: {},
    settings: {}
  })
}
