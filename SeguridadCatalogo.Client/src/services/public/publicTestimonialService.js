import apiClient from "@/services/http/apiClient"
import { unwrapList } from "@/services/http/apiResponse"

function mapTestimonial(item = {}) {
  return {
    id: item.id,
    name: item.name || item.clientName || "",
    role: item.role || item.position || "",
    company: item.company || "",
    quote: item.quote || item.message || item.text || "",
    rating: Number(item.rating || 5),
    image: item.image || item.imageUrl || item.avatarUrl || "",
    project: item.project || item.projectName || "",
    featured: Boolean(item.featured)
  }
}

export async function getPublicFeaturedTestimonials() {
  const response = await apiClient.get("/testimonials/featured")

  return unwrapList(response).map(mapTestimonial)
}
