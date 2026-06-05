import apiClient from "@/services/http/apiClient"
import { unwrapData } from "@/services/http/apiResponse"
import { mapContactRequestPayload } from "@/mappers/contactMapper"

export async function createPublicContactRequest(payload) {
  const response = await apiClient.post("/contact-requests", mapContactRequestPayload(payload))

  return unwrapData(response, null)
}
