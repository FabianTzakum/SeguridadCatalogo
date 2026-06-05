import { defineStore } from "pinia"
import { computed, ref } from "vue"

import { homeStaticPage } from "@/modules/home/data/home.static"

export const useHomeStore = defineStore("publicHome", () => {
  const page = ref(homeStaticPage)
  const isLoading = ref(false)
  const error = ref(null)
  const hasLoaded = ref(true)

  const hero = computed(() => page.value?.hero || null)
  const solutions = computed(() => page.value?.solutions || [])
  const benefits = computed(() => page.value?.benefits || [])
  const solar = computed(() => page.value?.solar || null)
  const useCases = computed(() => page.value?.useCases || [])
  const process = computed(() => page.value?.process || [])
  const featuredProducts = computed(() => page.value?.featuredProducts || [])
  const featuredProjects = computed(() => page.value?.featuredProjects || [])
  const testimonials = computed(() => page.value?.testimonials || [])

  function loadHomePage() {
    page.value = homeStaticPage
    hasLoaded.value = true
    isLoading.value = false
    error.value = null

    return Promise.resolve(page.value)
  }

  function resetHomePage() {
    page.value = homeStaticPage
    hasLoaded.value = true
    isLoading.value = false
    error.value = null
  }

  return {
    page,
    hero,
    solutions,
    benefits,
    solar,
    useCases,
    process,
    featuredProducts,
    featuredProjects,
    testimonials,
    isLoading,
    error,
    hasLoaded,
    loadHomePage,
    resetHomePage
  }
})
