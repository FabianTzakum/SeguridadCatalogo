import { mapProduct } from "@/mappers/productMapper"
import { mapProject } from "@/mappers/projectMapper"

const defaultHomePage = {
  hero: {
    eyebrow: "",
    title: "",
    text: "",
    image: "",
    primaryAction: null,
    secondaryAction: null,
    stats: []
  },
  solutions: [],
  benefits: [],
  useCases: [],
  process: [],
  solar: null,
  video: null,
  featuredProducts: [],
  featuredProjects: [],
  testimonials: []
}

function mapAction(action = null) {
  if (!action) {
    return null
  }

  return {
    label: action.label || action.text || "",
    to: action.to || action.url || action.href || "",
    external: Boolean(action.external)
  }
}

function mapSimpleCard(item = {}) {
  return {
    id: item.id || item.key || item.title,
    icon: item.icon || "shield",
    eyebrow: item.eyebrow || "",
    title: item.title || "",
    text: item.text || item.description || "",
    image: item.image || item.imageUrl || "",
    items: item.items || item.features || []
  }
}

function mapMetric(item = {}) {
  return {
    id: item.id || item.label,
    value: item.value || item.number || "",
    label: item.label || item.title || "",
    text: item.text || item.description || ""
  }
}

function mapTestimonial(item = {}) {
  return {
    id: item.id,
    name: item.name || item.clientName || "",
    role: item.role || item.position || "",
    company: item.company || "",
    quote: item.quote || item.message || item.text || "",
    rating: Number(item.rating || 5),
    image: item.image || item.imageUrl || ""
  }
}

export function mapHomePage(data = {}) {
  const source = data || {}

  return {
    ...defaultHomePage,
    hero: {
      ...defaultHomePage.hero,
      ...(source.hero || {}),
      primaryAction: mapAction(source.hero?.primaryAction),
      secondaryAction: mapAction(source.hero?.secondaryAction),
      stats: Array.isArray(source.hero?.stats) ? source.hero.stats.map(mapMetric) : []
    },
    solutions: Array.isArray(source.solutions) ? source.solutions.map(mapSimpleCard) : [],
    benefits: Array.isArray(source.benefits) ? source.benefits.map(mapSimpleCard) : [],
    useCases: Array.isArray(source.useCases) ? source.useCases.map(mapSimpleCard) : [],
    process: Array.isArray(source.process) ? source.process.map(mapSimpleCard) : [],
    solar: source.solar || null,
    video: source.video || null,
    featuredProducts: Array.isArray(source.featuredProducts)
      ? source.featuredProducts.map(mapProduct)
      : [],
    featuredProjects: Array.isArray(source.featuredProjects)
      ? source.featuredProjects.map(mapProject)
      : [],
    testimonials: Array.isArray(source.testimonials)
      ? source.testimonials.map(mapTestimonial)
      : []
  }
}
