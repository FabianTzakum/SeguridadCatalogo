function mapProjectImage(item = {}) {
  return {
    id: item.id,
    url: item.url || item.imageUrl || item.path || "",
    alt: item.alt || item.altText || item.title || "",
    sortOrder: Number(item.sortOrder || item.order || 0),
    isCover: Boolean(item.isCover || item.cover)
  }
}

function mapProjectResult(item = {}) {
  return {
    id: item.id || item.label,
    label: item.label || item.title || "",
    value: item.value || "",
    text: item.text || item.description || "",
    icon: item.icon || "checkCircle"
  }
}

function mapProjectSpec(item = {}) {
  return {
    id: item.id || item.label,
    label: item.label || item.name || "",
    value: item.value || "",
    icon: item.icon || "info"
  }
}

export function mapProjectStat(item = {}) {
  return {
    id: item.id || item.label,
    value: item.value || item.number || "",
    label: item.label || item.title || "",
    text: item.text || item.description || ""
  }
}

export function mapProjectFilter(item = {}) {
  return {
    id: item.id || item.value || item.slug,
    label: item.label || item.name || item.title || "",
    value: item.value || item.slug || item.id || "all",
    count: Number(item.count || item.total || 0)
  }
}

export function mapProject(item = {}) {
  return {
    id: item.id,
    title: item.title || item.name || "",
    slug: item.slug || "",
    summary: item.summary || item.shortDescription || item.description || "",
    description: item.description || "",
    category: item.category || item.categoryName || "",
    categorySlug: item.categorySlug || item.category?.slug || "",
    client: item.client || item.clientName || "",
    location: item.location || "",
    year: item.year || "",
    service: item.service || item.serviceType || "",
    image: item.image || item.imageUrl || item.coverImage || "",
    badge: item.badge || "",
    featured: Boolean(item.featured),
    results: Array.isArray(item.results) ? item.results.map(mapProjectResult) : [],
    tags: item.tags || [],
    createdAt: item.createdAt || null,
    updatedAt: item.updatedAt || null
  }
}

export function mapProjectDetail(item = {}) {
  if (!item) {
    return null
  }

  const project = mapProject(item)

  return {
    ...project,
    challenge: item.challenge || item.problem || "",
    solution: item.solution || "",
    impact: item.impact || item.resultsDescription || "",
    story: item.story || item.content || "",
    gallery: Array.isArray(item.gallery) ? item.gallery.map(mapProjectImage) : [],
    images: Array.isArray(item.images) ? item.images.map(mapProjectImage) : [],
    specs: Array.isArray(item.specs) ? item.specs.map(mapProjectSpec) : [],
    relatedProjects: Array.isArray(item.relatedProjects) ? item.relatedProjects.map(mapProject) : [],
    seo: item.seo || {}
  }
}
