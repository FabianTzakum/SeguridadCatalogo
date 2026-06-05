import apiClient from "@/services/http/apiClient"
import { unwrapData } from "@/services/http/apiResponse"
import { mapQuoteRequestPayload } from "@/mappers/contactMapper"

export async function createPublicQuoteRequest(payload) {
  const response = await apiClient.post("/quotes", mapQuoteRequestPayload(payload))

  return unwrapData(response, null)
}
