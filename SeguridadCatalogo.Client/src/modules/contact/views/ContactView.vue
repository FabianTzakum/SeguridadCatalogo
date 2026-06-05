<template>
  <main class="contact-page">
    <ContactHeroSection />
    <ContactDirectSection />
    <ContactWhatsappSection />
  </main>
</template>

<script setup>
import ContactHeroSection from "@/modules/contact/sections/ContactHeroSection.vue"
import ContactDirectSection from "@/modules/contact/sections/ContactDirectSection.vue"
import ContactWhatsappSection from "@/modules/contact/sections/ContactWhatsappSection.vue"
</script>

<style scoped>
.contact-page {
  overflow: hidden;
  background: var(--color-body);
}
</style>
