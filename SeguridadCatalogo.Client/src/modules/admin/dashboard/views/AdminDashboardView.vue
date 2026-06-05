<template>
  <AdminLayout>
    <section class="admin-dashboard">
      <header class="admin-dashboard__header">
        <div>
          <p>Resumen general</p>
          <h1>Panel administrativo</h1>
        </div>

        <RouterLink to="/admin/productos/nuevo">
          Nuevo producto
        </RouterLink>
      </header>

      <div class="admin-dashboard__grid">
        <article
          v-for="metric in dashboard.metrics"
          :key="metric.label"
          class="admin-dashboard__metric"
        >
          <span>
            <UiIcon :name="metric.icon" :size="24" />
          </span>

          <div>
            <strong>{{ metric.value }}</strong>
            <p>{{ metric.label }}</p>
          </div>
        </article>
      </div>
    </section>
  </AdminLayout>
</template>

<script setup>
import { onMounted, ref } from "vue"

import AdminLayout from "@/modules/admin/layouts/AdminLayout.vue"
import UiIcon from "@/ui/primitives/UiIcon.vue"
import { getAdminDashboard } from "@/services/admin/adminDashboardService"

const dashboard = ref({
  metrics: []
})

onMounted(async () => {
  dashboard.value = await getAdminDashboard()
})
</script>

<style scoped>
.admin-dashboard {
  display: grid;
  gap: 24px;
}

.admin-dashboard__header {
  display: flex;
  justify-content: space-between;
  gap: 18px;
  align-items: center;
}

.admin-dashboard__header p,
.admin-dashboard__header h1 {
  margin: 0;
}

.admin-dashboard__header p {
  color: #b42318;
  font-size: 0.8rem;
  font-weight: 900;
  text-transform: uppercase;
  letter-spacing: 0.12em;
}

.admin-dashboard__header h1 {
  color: #101828;
  font-size: clamp(2rem, 4vw, 3rem);
  letter-spacing: -0.06em;
}

.admin-dashboard__header a {
  min-height: 44px;
  padding: 0 18px;
  display: inline-flex;
  align-items: center;
  border-radius: 999px;
  color: #ffffff;
  background: #101828;
  font-weight: 900;
}

.admin-dashboard__grid {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 16px;
}

.admin-dashboard__metric {
  padding: 20px;
  display: flex;
  gap: 14px;
  border: 1px solid #eaecf0;
  border-radius: 22px;
  background: #ffffff;
  box-shadow: 0 18px 44px rgba(16, 24, 40, 0.06);
}

.admin-dashboard__metric > span {
  width: 48px;
  height: 48px;
  display: grid;
  place-items: center;
  border-radius: 16px;
  color: #ffffff;
  background: #b42318;
}

.admin-dashboard__metric strong {
  display: block;
  color: #101828;
  font-size: 1.8rem;
  line-height: 1;
}

.admin-dashboard__metric p {
  margin: 6px 0 0;
  color: #667085;
  font-weight: 700;
}

@media (max-width: 1100px) {
  .admin-dashboard__grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 640px) {
  .admin-dashboard__header {
    display: grid;
  }

  .admin-dashboard__grid {
    grid-template-columns: 1fr;
  }
}
</style>
