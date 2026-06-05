<template>
  <section class="page-error-state" :aria-label="label">
    <div class="page-error-state__icon" aria-hidden="true">
      <UiIcon name="alert" :size="32" :stroke-width="2.2" />
    </div>

    <div class="page-error-state__content">
      <p class="page-error-state__eyebrow">{{ eyebrow }}</p>
      <h2>{{ title }}</h2>
      <p>{{ message }}</p>
    </div>

    <button v-if="showRetry" class="page-error-state__button" type="button" @click="$emit('retry')">
      Reintentar
    </button>
  </section>
</template>

<script setup>
import UiIcon from "@/ui/primitives/UiIcon.vue"

defineEmits(["retry"])

defineProps({
  label: {
    type: String,
    default: "Error al cargar contenido"
  },
  eyebrow: {
    type: String,
    default: "No se pudo cargar"
  },
  title: {
    type: String,
    default: "Hubo un problema al mostrar la información"
  },
  message: {
    type: String,
    default: "No pudimos cargar el contenido en este momento. Intenta nuevamente."
  },
  showRetry: {
    type: Boolean,
    default: true
  }
})
</script>

<style scoped>
.page-error-state {
  width: min(100% - 32px, 760px);
  min-height: 360px;
  margin-inline: auto;
  display: grid;
  place-items: center;
  gap: 18px;
  text-align: center;
}

.page-error-state__icon {
  width: 72px;
  height: 72px;
  display: grid;
  place-items: center;
  border-radius: 999px;
  color: var(--color-accent);
  background: #fff5f3;
}

.page-error-state__content {
  display: grid;
  gap: 8px;
}

.page-error-state__eyebrow {
  margin: 0;
  color: var(--color-accent);
  font-size: 0.78rem;
  font-weight: 800;
  letter-spacing: 0.12em;
  text-transform: uppercase;
}

.page-error-state h2 {
  margin: 0;
  color: var(--color-text);
  font-size: clamp(1.7rem, 4vw, 2.55rem);
  letter-spacing: -0.04em;
}

.page-error-state p {
  margin: 0;
  color: var(--color-muted);
  line-height: 1.7;
}

.page-error-state__button {
  min-height: 44px;
  padding: 0 18px;
  border: 0;
  border-radius: 999px;
  color: #ffffff;
  background: var(--color-primary);
  font-weight: 800;
}
</style>
