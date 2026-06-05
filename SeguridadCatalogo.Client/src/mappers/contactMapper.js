function clean(value) {
  return String(value || "").trim()
}

export function mapContactRequestPayload(payload = {}) {
  return {
    name: clean(payload.name || payload.full_name || payload.nombre),
    email: clean(payload.email || payload.correo),
    phone: clean(payload.phone || payload.telefono),
    company: clean(payload.company || payload.empresa),
    subject: clean(payload.subject || payload.serviceType || payload.type || payload.tipo || "Solicitud de información"),
    serviceType: clean(payload.serviceType || payload.type || payload.tipo),
    message: clean(payload.message || payload.mensaje),
    source: clean(payload.source || "website")
  }
}

export function mapQuoteRequestPayload(payload = {}) {
  return {
    name: clean(payload.name || payload.full_name || payload.nombre),
    email: clean(payload.email || payload.correo),
    phone: clean(payload.phone || payload.telefono),
    company: clean(payload.company || payload.empresa),
    projectType: clean(payload.projectType || payload.serviceType || payload.tipoProyecto),
    budgetRange: clean(payload.budgetRange || payload.budget || payload.presupuesto),
    location: clean(payload.location || payload.ubicacion),
    message: clean(payload.message || payload.mensaje),
    products: Array.isArray(payload.products) ? payload.products : [],
    source: clean(payload.source || "website")
  }
}
