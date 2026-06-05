<template>
  <main class="admin-login">
    <section class="admin-login__card">
      <div class="admin-login__brand">
        <span>SC</span>
        <div>
          <p>Panel administrativo</p>
          <h1>SeguridadCatalogo</h1>
        </div>
      </div>

      <form class="admin-login__form" @submit.prevent="submit">
        <label>
          <span>Correo electrónico</span>
          <input v-model="form.email" type="email" autocomplete="email" required />
        </label>

        <label>
          <span>Contraseña</span>
          <input v-model="form.password" type="password" autocomplete="current-password" required />
        </label>

        <p v-if="errorMessage" class="admin-login__error">
          {{ errorMessage }}
        </p>

        <button type="submit" :disabled="authSession.isLoading">
          {{ authSession.isLoading ? "Ingresando..." : "Ingresar" }}
        </button>
      </form>

      <p class="admin-login__hint">
        Usuario demo: admin@seguridadcatalogo.com / Admin123!
      </p>
    </section>
  </main>
</template>

<script setup>
import { reactive, ref } from "vue"
import { useRouter } from "vue-router"

import { getApiMessage } from "@/services/http/apiResponse"
import { useAuthSession } from "@/stores/authSession"

const router = useRouter()
const authSession = useAuthSession()

const errorMessage = ref("")

const form = reactive({
  email: "admin@seguridadcatalogo.com",
  password: "Admin123!"
})

async function submit() {
  errorMessage.value = ""

  try {
    await authSession.login(form)
    router.push({ name: "admin.dashboard" })
  } catch (error) {
    errorMessage.value = getApiMessage(error, "No se pudo iniciar sesión.")
  }
}
</script>

<style scoped>
.admin-login {
  min-height: 100vh;
  display: grid;
  place-items: center;
  padding: 24px;
  background:
    radial-gradient(circle at top right, rgba(180, 35, 24, 0.14), transparent 30%),
    #f6f7fb;
}

.admin-login__card {
  width: min(100%, 440px);
  padding: 28px;
  display: grid;
  gap: 24px;
  border: 1px solid #eaecf0;
  border-radius: 28px;
  background: #ffffff;
  box-shadow: 0 28px 70px rgba(16, 24, 40, 0.12);
}

.admin-login__brand {
  display: flex;
  gap: 14px;
  align-items: center;
}

.admin-login__brand > span {
  width: 54px;
  height: 54px;
  display: grid;
  place-items: center;
  border-radius: 18px;
  color: #ffffff;
  background: linear-gradient(135deg, #b42318, #101828);
  font-weight: 900;
}

.admin-login__brand p,
.admin-login__brand h1 {
  margin: 0;
}

.admin-login__brand p {
  color: #667085;
  font-size: 0.82rem;
  font-weight: 800;
  text-transform: uppercase;
  letter-spacing: 0.1em;
}

.admin-login__brand h1 {
  color: #101828;
  font-size: 1.5rem;
  letter-spacing: -0.04em;
}

.admin-login__form {
  display: grid;
  gap: 16px;
}

.admin-login label {
  display: grid;
  gap: 8px;
}

.admin-login label span {
  color: #344054;
  font-size: 0.88rem;
  font-weight: 800;
}

.admin-login input {
  min-height: 46px;
  padding: 0 14px;
  border: 1px solid #d0d5dd;
  border-radius: 14px;
  outline: none;
  font: inherit;
}

.admin-login input:focus {
  border-color: #b42318;
  box-shadow: 0 0 0 4px rgba(180, 35, 24, 0.12);
}

.admin-login button {
  min-height: 48px;
  border: 0;
  border-radius: 999px;
  color: #ffffff;
  background: #101828;
  font-weight: 900;
  cursor: pointer;
}

.admin-login button:disabled {
  opacity: 0.6;
  cursor: wait;
}

.admin-login__error {
  margin: 0;
  padding: 10px 12px;
  border-radius: 14px;
  color: #b42318;
  background: #fff5f3;
  font-size: 0.9rem;
  font-weight: 700;
}

.admin-login__hint {
  margin: 0;
  color: #667085;
  font-size: 0.86rem;
  line-height: 1.5;
}
</style>
