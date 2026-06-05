<template>
  <section class="page-loading-state" :aria-label="label">
    <div class="page-loading-state__spinner" aria-hidden="true">
      <UiIcon name="loader" :size="30" :stroke-width="2.2" />
    </div>

    <div class="page-loading-state__content">
      <p class="page-loading-state__eyebrow">{{ eyebrow }}</p>
      <h2>{{ title }}</h2>
      <p>{{ text }}</p>
    </div>
  </section>
</template>

<script setup>
import UiIcon from "@/ui/primitives/UiIcon.vue"

defineProps({
  label: {
    type: String,
    default: "Cargando contenido"
  },
  eyebrow: {
    type: String,
    default: "Cargando"
  },
  title: {
    type: String,
    default: "Preparando información"
  },
  text: {
    type: String,
    default: "Estamos preparando la información para mostrarte las soluciones disponibles."
  }
})
</script>

<style scoped>
.page-loading-state {
  width: min(100% - 32px, var(--container-width));
  min-height: 360px;
  margin-inline: auto;
  display: grid;
  place-items: center;
  gap: 20px;
  text-align: center;
}

.page-loading-state__spinner {
  width: 68px;
  height: 68px;
  display: grid;
  place-items: center;
  border-radius: 999px;
  color: var(--color-primary);
  background: #ffffff;
  box-shadow: var(--shadow-soft);
}

.page-loading-state__spinner svg {
  animation: page-loading-rotate 0.85s linear infinite;
}

.page-loading-state__content {
  max-width: 520px;
  display: grid;
  gap: 8px;
}

.page-loading-state__eyebrow {
  margin: 0;
  color: var(--color-accent);
  font-size: 0.78rem;
  font-weight: 800;
  letter-spacing: 0.12em;
  text-transform: uppercase;
}

.page-loading-state h2 {
  margin: 0;
  color: var(--color-text);
  font-size: clamp(1.7rem, 4vw, 2.6rem);
  letter-spacing: -0.04em;
}

.page-loading-state p {
  margin: 0;
  color: var(--color-muted);
  line-height: 1.7;
}

@keyframes page-loading-rotate {
  to {
    transform: rotate(360deg);
  }
}
</style>
