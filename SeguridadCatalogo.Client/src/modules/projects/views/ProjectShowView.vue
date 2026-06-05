<template>
  <main class="page-shell">
    <section class="container" style="padding: 80px 0;">
      <h1>Detalle de proyecto</h1>
      <p class="text-muted">
        Proyecto: {{ slug }}
      </p>
    </section>
  </main>
</template>

<script setup>
defineProps({
  slug: {
    type: String,
    required: true
  }
})
</script>
