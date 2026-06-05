import apiClient from "@/services/http/apiClient"
import { unwrapData } from "@/services/http/apiResponse"
import { mapHomePage } from "@/mappers/homeMapper"

export async function getPublicHomePage() {
  const response = await apiClient.get("/home")
  const data = unwrapData(response, null)

  return mapHomePage(data)
}
