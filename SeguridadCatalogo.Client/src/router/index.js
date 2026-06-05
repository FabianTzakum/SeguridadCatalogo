import { createRouter, createWebHistory } from "vue-router"

import { useAuthSession } from "@/stores/authSession"

const routes = [
  {
    path: "/",
    name: "home",
    component: () => import("@/modules/home/views/HomeView.vue"),
    meta: { title: "Inicio" }
  },
  {
    path: "/catalogo",
    name: "catalog.index",
    component: () => import("@/modules/catalog/views/CatalogView.vue"),
    meta: { title: "Catálogo" }
  },
  {
    path: "/catalogo/:slug",
    name: "catalog.show",
    component: () => import("@/modules/catalog/views/ProductShowView.vue"),
    props: true,
    meta: { title: "Producto" }
  },
  {
    path: "/proyectos",
    name: "projects.index",
    component: () => import("@/modules/projects/views/ProjectsView.vue"),
    meta: { title: "Proyectos" }
  },
  {
    path: "/paneles-solares",
    name: "solar.index",
    component: () => import("@/modules/solar/views/SolarPanelsView.vue"),
    meta: { title: "Paneles solares" }
  },
  {
    path: "/contacto",
    name: "contact",
    component: () => import("@/modules/contact/views/ContactView.vue"),
    meta: { title: "Contacto" }
  },
  {
    path: "/cotizacion",
    name: "quote.checkout",
    component: () => import("@/modules/quote/views/QuoteCheckoutView.vue"),
    meta: { title: "Cotización" }
  },
  {
    path: "/admin/login",
    name: "admin.login",
    component: () => import("@/modules/admin/auth/views/AdminLoginView.vue"),
    meta: {
      guestOnly: true,
      title: "Acceso administrador"
    }
  },
  {
    path: "/admin",
    name: "admin.dashboard",
    component: () => import("@/modules/admin/dashboard/views/AdminDashboardView.vue"),
    meta: {
      requiresAuth: true,
      title: "Panel administrativo"
    }
  },
  {
    path: "/admin/productos",
    name: "admin.products.index",
    component: () => import("@/modules/admin/products/views/AdminProductsView.vue"),
    meta: {
      requiresAuth: true,
      title: "Productos"
    }
  },
  {
    path: "/admin/productos/nuevo",
    name: "admin.products.create",
    component: () => import("@/modules/admin/products/views/AdminProductCreateView.vue"),
    meta: {
      requiresAuth: true,
      title: "Nuevo producto"
    }
  },
  {
    path: "/admin/productos/:id/editar",
    name: "admin.products.edit",
    component: () => import("@/modules/admin/products/views/AdminProductEditView.vue"),
    props: true,
    meta: {
      requiresAuth: true,
      title: "Editar producto"
    }
  },
  {
    path: "/:pathMatch(.*)*",
    name: "not-found",
    component: () => import("@/modules/shared/views/NotFoundView.vue"),
    meta: { title: "Página no encontrada" }
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes,
  scrollBehavior() {
    return {
      top: 0,
      behavior: "smooth"
    }
  }
})

router.beforeEach((to) => {
  const authSession = useAuthSession()

  if (to.meta.requiresAuth && !authSession.isAuthenticated) {
    return {
      name: "admin.login",
      query: {
        redirect: to.fullPath
      }
    }
  }

  if (to.meta.guestOnly && authSession.isAuthenticated) {
    return {
      name: "admin.dashboard"
    }
  }

  return true
})

export default router
