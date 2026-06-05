<template>
  <section ref="scope" class="projects-gallery">
    <div class="container projects-gallery__container">
      <div class="projects-gallery__filters-card" data-projects-reveal>
        <ProjectsFilterTabs
          v-model="activeFilter"
          :filters="projectFilters"
        />
      </div>

      <div class="projects-gallery__grid">
        <ProjectCard
          v-for="project in filteredProjects"
          :key="project.id"
          :project="project"
          data-projects-reveal
        />
      </div>

      <div
        v-if="!filteredProjects.length"
        class="projects-gallery__empty"
      >
        <strong>No hay proyectos para este filtro.</strong>
        <p>Revisa que el filtro coincida con la categoría del proyecto.</p>
      </div>

      <button class="projects-gallery__load" type="button" data-projects-reveal>
        Cargar más proyectos
        <UiIcon name="chevronDown" :size="18" />
      </button>
    </div>
  </section>
</template>

<script setup>
import { computed, nextTick, ref, watch } from "vue"

import { useProjectsReveal } from "@/modules/projects/composables/useProjectsReveal"

import UiIcon from "@/ui/primitives/UiIcon.vue"
import ProjectsFilterTabs from "@/modules/projects/components/ProjectsFilterTabs.vue"
import ProjectCard from "@/modules/projects/components/ProjectCard.vue"

import {
  projectFilters,
  projects
} from "@/modules/projects/data/projects.mock"

const activeFilter = ref(getInitialFilter())

const { scope, observeElements } = useProjectsReveal({
  stagger: 70,
  rootMargin: "0px 0px -12% 0px"
})

const filteredProjects = computed(() => {
  const filter = normalizeValue(activeFilter.value)

  if (filter === "all" || filter === "todos") {
    return projects
  }

  return projects.filter((project) => {
    const values = getProjectFilterValues(project)

    return values.includes(filter)
  })
})

watch(
  activeFilter,
  async () => {
    await nextTick()
    observeElements()
  }
)

function getInitialFilter() {
  if (!Array.isArray(projectFilters) || !projectFilters.length) {
    return "all"
  }

  return getFilterValue(projectFilters[0])
}

function getFilterValue(filter) {
  if (!filter) return "all"

  if (typeof filter === "string") {
    return filter
  }

  return String(
    filter.value ??
    filter.slug ??
    filter.id ??
    filter.key ??
    "all"
  )
}

function getProjectFilterValues(project = {}) {
  const rawValues = [
    project.category,
    project.categorySlug,
    project.category_id,
    project.categoryId,
    project.type,
    project.filter,
    project.slug,
    project.status
  ]

  if (project.category && typeof project.category === "object") {
    rawValues.push(
      project.category.value,
      project.category.slug,
      project.category.id,
      project.category.key,
      project.category.name,
      project.category.title,
      project.category.label
    )
  }

  if (Array.isArray(project.tags)) {
    rawValues.push(...project.tags)
  }

  if (Array.isArray(project.categories)) {
    rawValues.push(...project.categories)
  }

  return rawValues
    .flatMap((value) => extractNormalizedValues(value))
    .filter(Boolean)
}

function extractNormalizedValues(value) {
  if (!value) return []

  if (typeof value === "object") {
    return [
      value.value,
      value.slug,
      value.id,
      value.key,
      value.name,
      value.title,
      value.label
    ]
      .filter(Boolean)
      .map((item) => normalizeValue(item))
  }

  return [normalizeValue(value)]
}

function normalizeValue(value = "") {
  return String(value || "")
    .trim()
    .toLowerCase()
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .replace(/_/g, "-")
    .replace(/\s+/g, "-")
}
</script>

<style scoped>
.projects-gallery {
  position: relative;
  padding: 2.2rem 0 1.4rem;
  background:
    radial-gradient(circle at top right, var(--color-primary-subtle), transparent 32%),
    var(--color-body);
}

.projects-gallery [data-projects-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 600ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 600ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.projects-gallery [data-projects-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.projects-gallery__filters-card {
  position: relative;
  z-index: 4;
}

.projects-gallery__grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 1.35rem;
  margin-top: 2rem;
}

.projects-gallery__empty {
  margin-top: 1.4rem;
  padding: 1.25rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 18px;
  background: #ffffff;
  text-align: center;
  box-shadow: var(--shadow-xs);
}

.projects-gallery__empty strong {
  display: block;
  color: var(--color-dark);
  font-size: 1rem;
  font-weight: 950;
}

.projects-gallery__empty p {
  margin: 0.35rem 0 0;
  color: var(--color-text-muted);
  font-size: 0.88rem;
}

.projects-gallery__load {
  display: none;
}

@media (min-width: 768px) and (max-width: 1180px) {
  .projects-gallery__grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 767px) {
  .projects-gallery {
    padding: 0 0 1rem;
    background:
      linear-gradient(
        180deg,
        var(--color-surface) 0%,
        var(--color-body) 28%,
        var(--color-body) 100%
      );
  }

  .projects-gallery__container {
    width: min(100% - 2rem, var(--container-max-width));
  }

  .projects-gallery__filters-card {
    margin-top: -3.15rem;
    padding: 0.75rem;
    border: 1px solid var(--color-border-soft);
    border-radius: 22px;
    background:
      radial-gradient(circle at top right, var(--color-primary-subtle), transparent 38%),
      rgba(255, 255, 255, 0.98);
    box-shadow:
      0 18px 40px rgba(7, 27, 47, 0.12),
      inset 0 1px 0 rgba(255, 255, 255, 0.85);
    backdrop-filter: blur(14px);
  }

  .projects-gallery__grid {
    margin-top: 1.15rem;
    grid-template-columns: 1fr;
    gap: 1.1rem;
  }

  .projects-gallery__load {
    width: 100%;
    min-height: 48px;
    margin: 1.4rem auto 0;
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 0.45rem;
    border: 1px solid var(--color-border-soft);
    border-radius: 14px;
    background: var(--color-card);
    color: var(--color-primary);
    font-size: 0.9rem;
    font-weight: 950;
    box-shadow: var(--shadow-xs);
  }
}

@media (prefers-reduced-motion: reduce) {
  .projects-gallery [data-projects-reveal] {
    opacity: 1;
    transform: none;
    transition: none;
  }
}
</style>