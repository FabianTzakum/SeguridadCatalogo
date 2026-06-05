const routeMap = {
  home: "/",
  "home.index": "/",

  catalog: "/catalogo",
  "catalog.index": "/catalogo",
  "catalog.show": "/catalogo/:slug",

  projects: "/proyectos",
  "projects.index": "/proyectos",

  solar: "/paneles-solares",
  "solar.index": "/paneles-solares",

  contact: "/contacto",
  "contact.index": "/contacto",

  quote: "/cotizacion",
  "quote.checkout": "/cotizacion",

  "admin.login": "/admin/login",
  "admin.dashboard": "/admin",
  "admin.products.index": "/admin/productos",
  "admin.products.create": "/admin/productos/nuevo",
  "admin.projects.index": "/admin/proyectos",
  "admin.requests.index": "/admin/solicitudes",
  "admin.testimonials.index": "/admin/testimonios",
  "admin.settings": "/admin/configuracion"
}

function applyParams(path, params = {}) {
  let nextPath = path

  Object.entries(params || {}).forEach(([key, value]) => {
    nextPath = nextPath.replace(`:${key}`, encodeURIComponent(String(value)))
  })

  return nextPath
}

export function route(name, params = {}) {
  const path = routeMap[name] || "/"

  if (typeof params === "string" || typeof params === "number") {
    if (path.includes(":slug")) {
      return path.replace(":slug", encodeURIComponent(String(params)))
    }

    if (path.includes(":id")) {
      return path.replace(":id", encodeURIComponent(String(params)))
    }

    return path
  }

  return applyParams(path, params)
}

if (typeof window !== "undefined") {
  window.route = route
}
