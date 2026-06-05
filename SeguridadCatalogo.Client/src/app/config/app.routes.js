export const publicNavigation = [
  {
    label: "Inicio",
    href: "/",
    routeName: "home"
  },
  {
    label: "Catálogo",
    href: "/catalogo",
    routeName: "catalog.index"
  },
  {
    label: "Proyectos",
    href: "/proyectos",
    routeName: "projects.index"
  },
  {
    label: "Paneles solares",
    href: "/paneles-solares",
    routeName: "solar.index"
  },
  {
    label: "Contacto",
    href: "/contacto",
    routeName: "contact"
  }
]

export const publicNavigationCta = {
  label: "Cotizar instalación",
  href: "/contacto",
  routeName: "contact"
}

export const publicNavigationContact = {
  whatsapp:
    "https://wa.me/529990000000?text=Hola%2C%20quiero%20solicitar%20informaci%C3%B3n%20sobre%20sus%20soluciones%20de%20seguridad.",
  phone: "+52 999 000 0000",
  email: "contacto@seguridadcatalogo.com"
}

export const adminNavigation = [
  {
    name: "admin.dashboard",
    label: "Dashboard",
    icon: "layoutDashboard",
    to: {
      name: "admin.dashboard"
    }
  },
  {
    name: "admin.products.index",
    label: "Productos",
    icon: "package",
    to: {
      name: "admin.products.index"
    }
  },
  {
    name: "admin.projects.index",
    label: "Proyectos",
    icon: "briefcase",
    to: {
      name: "admin.projects.index"
    }
  },
  {
    name: "admin.requests.index",
    label: "Solicitudes",
    icon: "clipboard",
    to: {
      name: "admin.requests.index"
    }
  },
  {
    name: "admin.testimonials.index",
    label: "Testimonios",
    icon: "messageSquareQuote",
    to: {
      name: "admin.testimonials.index"
    }
  },
  {
    name: "admin.settings",
    label: "Configuración",
    icon: "settings",
    to: {
      name: "admin.settings"
    }
  }
]
