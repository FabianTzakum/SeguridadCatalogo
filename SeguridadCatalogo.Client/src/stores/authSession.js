import { defineStore } from "pinia"
import { computed, ref } from "vue"

import { loginAdmin } from "@/services/authService"

const TOKEN_KEY = "seguridad_catalogo_access_token"
const USER_KEY = "seguridad_catalogo_auth_user"

function readStoredUser() {
  try {
    const value = localStorage.getItem(USER_KEY)

    return value ? JSON.parse(value) : null
  } catch {
    return null
  }
}

export const useAuthSession = defineStore("authSession", () => {
  const token = ref(localStorage.getItem(TOKEN_KEY) || "")
  const user = ref(readStoredUser())
  const isLoading = ref(false)
  const error = ref(null)

  const isAuthenticated = computed(() => Boolean(token.value && user.value))
  const isAdmin = computed(() => Boolean(user.value?.isAdmin))

  async function login(credentials) {
    isLoading.value = true
    error.value = null

    try {
      const response = await loginAdmin(credentials)

      token.value = response.accessToken
      user.value = response.user

      localStorage.setItem(TOKEN_KEY, response.accessToken)
      localStorage.setItem(USER_KEY, JSON.stringify(response.user))

      return response
    } catch (exception) {
      error.value = exception
      throw exception
    } finally {
      isLoading.value = false
    }
  }

  function logout() {
    token.value = ""
    user.value = null
    error.value = null

    localStorage.removeItem(TOKEN_KEY)
    localStorage.removeItem(USER_KEY)
  }

  return {
    token,
    user,
    isLoading,
    error,
    isAuthenticated,
    isAdmin,
    login,
    logout
  }
})
