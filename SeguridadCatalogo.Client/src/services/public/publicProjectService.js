import apiClient from "@/services/http/apiClient"
import { unwrapData } from "@/services/http/apiResponse"
import { buildCleanParams } from "@/services/http/queryBuilder"
import { normalizePagedResult } from "@/services/http/pagination"
import { mapProject, mapProjectDetail, mapProjectFilter, mapProjectStat } from "@/mappers/projectMapper"

export async function getPublicProjects(params = {}) {
  const response = await apiClient.get("/projects", {
    params: buildCleanParams({
      search: params.search,
      category: params.category,
      service: params.service,
      page: params.page || 1,
      pageSize: params.pageSize || 9,
      sort: params.sort
    })
  })

  const data = unwrapData(response, {})
  const paged = normalizePagedResult(data.projects || data, params.pageSize || 9)

  return {
    stats: Array.isArray(data.stats) ? data.stats.map(mapProjectStat) : [],
    filters: Array.isArray(data.filters) ? data.filters.map(mapProjectFilter) : [],
    activeFilter: data.activeFilter || params.category || "all",
    projects: {
      ...paged,
      data: paged.items.map(mapProject)
    }
  }
}

export async function getPublicProjectBySlug(slug) {
  const response = await apiClient.get(`/projects/${slug}`)
  const data = unwrapData(response, null)

  return mapProjectDetail(data)
}
