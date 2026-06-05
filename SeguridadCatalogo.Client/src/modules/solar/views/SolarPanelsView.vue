<template>
  <main class="solar-page">
    <SolarHeroSection />
    <SolarBenefitsSection />
    <SolarSystemsSection />
    <SolarHowItWorksSection />
    <SolarImpactSection />
    <SolarWhyChooseSection />
    <SolarFaqSection />
  </main>
</template>

<script setup>
import SolarHeroSection from "@/modules/solar/sections/SolarHeroSection.vue"
import SolarBenefitsSection from "@/modules/solar/sections/SolarBenefitsSection.vue"
import SolarSystemsSection from "@/modules/solar/sections/SolarSystemsSection.vue"
import SolarHowItWorksSection from "@/modules/solar/sections/SolarHowItWorksSection.vue"
import SolarImpactSection from "@/modules/solar/sections/SolarImpactSection.vue"
import SolarWhyChooseSection from "@/modules/solar/sections/SolarWhyChooseSection.vue"
import SolarFaqSection from "@/modules/solar/sections/SolarFaqSection.vue"
</script>

<style scoped>
.solar-page {
  overflow: hidden;
  background: var(--color-body);
}
</style>
