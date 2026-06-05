import axios from "axios"

import { appEnv } from "@/app/config/app.env"

const apiClient = axios.create({
  baseURL: appEnv.apiBaseUrl,
  timeout: 30000,
  headers: {
    Accept: "application/json",
    "Content-Type": "application/json"
  }
})

apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem("seguridad_catalogo_access_token")

  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }

  return config
})

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    const status = error.response?.status

    if (status === 401) {
      localStorage.removeItem("seguridad_catalogo_access_token")
      localStorage.removeItem("seguridad_catalogo_auth_user")
    }

    return Promise.reject(error)
  }
)

export default apiClient
