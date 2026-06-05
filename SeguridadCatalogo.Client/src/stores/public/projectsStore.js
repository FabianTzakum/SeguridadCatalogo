import { defineStore } from "pinia"
import { computed, ref } from "vue"

import {
  getPublicProjectBySlug,
  getPublicProjects
} from "@/services/public/publicProjectService"

export const useProjectsStore = defineStore("publicProjects", () => {
  const stats = ref([])
  const filters = ref([])
  const projects = ref({
    data: [],
    page: 1,
    pageSize: 9,
    totalItems: 0,
    totalPages: 0,
    hasPreviousPage: false,
    hasNextPage: false
  })

  const projectDetail = ref(null)
  const activeFilter = ref("all")

  const query = ref({
    search: "",
    category: "",
    service: "",
    page: 1,
    pageSize: 9,
    sort: ""
  })

  const isLoading = ref(false)
  const isDetailLoading = ref(false)
  const error = ref(null)

  const projectList = computed(() => projects.value.data || [])
  const hasProjects = computed(() => projectList.value.length > 0)

  async function loadProjects(params = {}) {
    isLoading.value = true
    error.value = null

    query.value = {
      ...query.value,
      ...params
    }

    try {
      const response = await getPublicProjects(query.value)

      stats.value = response.stats || []
      filters.value = response.filters || []
      activeFilter.value = response.activeFilter || query.value.category || "all"
      projects.value = response.projects || {
        data: [],
        page: 1,
        pageSize: 9,
        totalItems: 0,
        totalPages: 0,
        hasPreviousPage: false,
        hasNextPage: false
      }

      return response
    } catch (exception) {
      error.value = exception
      throw exception
    } finally {
      isLoading.value = false
    }
  }

  async function loadProjectBySlug(slug) {
    isDetailLoading.value = true
    error.value = null

    try {
      projectDetail.value = await getPublicProjectBySlug(slug)

      return projectDetail.value
    } catch (exception) {
      error.value = exception
      throw exception
    } finally {
      isDetailLoading.value = false
    }
  }

  function setQuery(nextQuery = {}) {
    query.value = {
      ...query.value,
      ...nextQuery
    }
  }

  function resetQuery() {
    query.value = {
      search: "",
      category: "",
      service: "",
      page: 1,
      pageSize: 9,
      sort: ""
    }

    activeFilter.value = "all"
  }

  return {
    stats,
    filters,
    projects,
    projectDetail,
    activeFilter,
    query,
    isLoading,
    isDetailLoading,
    error,
    projectList,
    hasProjects,
    loadProjects,
    loadProjectBySlug,
    setQuery,
    resetQuery
  }
})
