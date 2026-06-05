import apiClient from "@/services/http/apiClient"
import { unwrapData } from "@/services/http/apiResponse"

export async function loginAdmin(payload) {
  const response = await apiClient.post("/auth/login", {
    email: payload.email,
    password: payload.password
  })

  return unwrapData(response, null)
}
