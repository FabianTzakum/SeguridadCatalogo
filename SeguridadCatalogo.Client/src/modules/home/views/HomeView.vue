<template>
  <main class="home-page">
    <HomeHeroSection />
    <HomeVideoSection />
    <HomeSolutionsSection />
    <HomeBenefitsSection />
    <!-- <HomeFeaturedProductsSection /> -->
    <HomeUseCasesSection />
    <!-- <HomeProcessSection /> -->
    <HomeSolarSection />

    <HomeTestimonialsSection :testimonials="resolvedTestimonials" />
  </main>
</template>

<script setup>
import { computed } from "vue"

import HomeHeroSection from "@/modules/home/sections/HomeHeroSection.vue"
import HomeSolutionsSection from "@/modules/home/sections/HomeSolutionsSection.vue"
import HomeBenefitsSection from "@/modules/home/sections/HomeBenefitsSection.vue"
// import HomeFeaturedProductsSection from "@/modules/home/sections/HomeFeaturedProductsSection.vue"
import HomeUseCasesSection from "@/modules/home/sections/HomeUseCasesSection.vue"
// import HomeProcessSection from "@/modules/home/sections/HomeProcessSection.vue"
import HomeVideoSection from "@/modules/home/sections/HomeVideoSection.vue"
import HomeSolarSection from "@/modules/home/sections/HomeSolarSection.vue"
import HomeTestimonialsSection from "@/modules/home/sections/HomeTestimonialsSection.vue"

const props = defineProps({
  testimonials: {
    type: [Array, Object],
    default: () => []
  }
})

const resolvedTestimonials = computed(() => {
  if (Array.isArray(props.testimonials)) {
    return props.testimonials
  }

  if (Array.isArray(props.testimonials?.data)) {
    return props.testimonials.data
  }

  return []
})
</script>

<style scoped>
.home-page {
  overflow: hidden;
  background: var(--color-body);
}
</style>
