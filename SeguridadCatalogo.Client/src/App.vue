<template>
  <SiteSeo />

  <AppShell>
    <RouterView />
  </AppShell>
</template>

<script setup>
import AppShell from "@/app/AppShell.vue"
import SiteSeo from "@/components/SiteSeo.vue"
</script>
