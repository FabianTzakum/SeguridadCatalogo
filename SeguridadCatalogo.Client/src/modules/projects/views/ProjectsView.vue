<template>
  <main class="projects-page">
    <ProjectsHeroSection :stats="resolvedStats" />

    <ProjectsGallerySection
      :filters="resolvedFilters"
      :projects="resolvedProjects"
      :active-filter="resolvedActiveFilter"
    />

    <!-- <ProjectsWhySection /> -->
    <ProjectsProcessSection />
    <!-- <ProjectsCtaSection /> -->
    <!-- <ProjectsFaqSection /> -->
  </main>
</template>

<script setup>
import { computed } from "vue"
import { useRoute } from "vue-router"

import ProjectsHeroSection from "@/modules/projects/sections/ProjectsHeroSection.vue"
import ProjectsGallerySection from "@/modules/projects/sections/ProjectsGallerySection.vue"
// import ProjectsWhySection from "@/modules/projects/sections/ProjectsWhySection.vue"
import ProjectsProcessSection from "@/modules/projects/sections/ProjectsProcessSection.vue"
// import ProjectsCtaSection from "@/modules/projects/sections/ProjectsCtaSection.vue"
// import ProjectsFaqSection from "@/modules/projects/sections/ProjectsFaqSection.vue"

import {
  projectFilters,
  projectStats,
  projects
} from "@/modules/projects/data/projects.mock"

const route = useRoute()

const resolvedActiveFilter = computed(() => {
  return String(route.query.categoria || route.query.filter || "all")
})

const resolvedStats = computed(() => {
  return projectStats || []
})

const resolvedFilters = computed(() => {
  return projectFilters || []
})

const resolvedProjects = computed(() => {
  if (resolvedActiveFilter.value === "all") {
    return {
      data: projects || []
    }
  }

  const filteredProjects = (projects || []).filter((project) => {
    const category = String(project.category || project.categorySlug || project.type || "").toLowerCase()
    const active = String(resolvedActiveFilter.value).toLowerCase()

    return category === active || project.tags?.includes(resolvedActiveFilter.value)
  })

  return {
    data: filteredProjects
  }
})
</script>

<style scoped>
.projects-page {
  overflow: hidden;
  background: var(--color-body);
}
</style>
