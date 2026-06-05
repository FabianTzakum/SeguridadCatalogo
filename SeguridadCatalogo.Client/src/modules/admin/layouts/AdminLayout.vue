<template>
  <main class="admin-layout">
    <aside class="admin-layout__sidebar">
      <RouterLink class="admin-layout__brand" to="/">
        <span>SC</span>
        <strong>SeguridadCatalogo</strong>
      </RouterLink>

      <nav class="admin-layout__nav">
        <RouterLink
          v-for="item in adminNavigation"
          :key="item.name"
          class="admin-layout__nav-link"
          :to="item.to"
        >
          <UiIcon :name="item.icon" :size="18" />
          <span>{{ item.label }}</span>
        </RouterLink>
      </nav>

      <button class="admin-layout__logout" type="button" @click="logout">
        <UiIcon name="logout" :size="18" />
        Cerrar sesión
      </button>
    </aside>

    <section class="admin-layout__content">
      <slot />
    </section>
  </main>
</template>

<script setup>
import { useRouter } from "vue-router"

import { adminNavigation } from "@/app/config/app.routes"
import { useAuthSession } from "@/stores/authSession"
import UiIcon from "@/ui/primitives/UiIcon.vue"

const router = useRouter()
const authSession = useAuthSession()

function logout() {
  authSession.logout()
  router.push({ name: "admin.login" })
}
</script>

<style scoped>
.admin-layout {
  min-height: 100vh;
  display: grid;
  grid-template-columns: 280px minmax(0, 1fr);
  background: #f6f7fb;
}

.admin-layout__sidebar {
  position: sticky;
  top: 0;
  height: 100vh;
  padding: 22px;
  display: flex;
  flex-direction: column;
  gap: 22px;
  background: #101828;
  color: #ffffff;
}

.admin-layout__brand {
  display: flex;
  align-items: center;
  gap: 12px;
  color: #ffffff;
}

.admin-layout__brand span {
  width: 44px;
  height: 44px;
  display: grid;
  place-items: center;
  border-radius: 16px;
  background: #b42318;
  font-weight: 900;
}

.admin-layout__brand strong {
  font-size: 1rem;
}

.admin-layout__nav {
  display: grid;
  gap: 8px;
}

.admin-layout__nav-link,
.admin-layout__logout {
  min-height: 44px;
  padding: 0 12px;
  display: flex;
  align-items: center;
  gap: 10px;
  border: 0;
  border-radius: 14px;
  color: rgba(255, 255, 255, 0.76);
  background: transparent;
  font: inherit;
  font-weight: 800;
  text-align: left;
  cursor: pointer;
}

.admin-layout__nav-link.router-link-active,
.admin-layout__nav-link:hover,
.admin-layout__logout:hover {
  color: #ffffff;
  background: rgba(255, 255, 255, 0.1);
}

.admin-layout__logout {
  margin-top: auto;
}

.admin-layout__content {
  min-width: 0;
  padding: 28px;
}

@media (max-width: 920px) {
  .admin-layout {
    grid-template-columns: 1fr;
  }

  .admin-layout__sidebar {
    position: static;
    height: auto;
  }

  .admin-layout__content {
    padding: 18px;
  }
}
</style>
