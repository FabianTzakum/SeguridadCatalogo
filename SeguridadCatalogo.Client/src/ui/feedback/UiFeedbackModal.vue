<template>
  <Teleport to="body">
    <transition name="ui-feedback-modal">
      <section
        v-if="open"
        class="ui-feedback-modal"
        role="dialog"
        aria-modal="true"
      >
        <button
          class="ui-feedback-modal__backdrop"
          type="button"
          aria-label="Cerrar mensaje"
          @click="$emit('close')"
        />

        <article
          class="ui-feedback-modal__panel"
          :class="`ui-feedback-modal__panel--${type}`"
        >
          <button
            class="ui-feedback-modal__close"
            type="button"
            aria-label="Cerrar"
            @click="$emit('close')"
          >
            <UiIcon name="x" :size="20" />
          </button>

          <div class="ui-feedback-modal__icon">
            <UiIcon :name="resolvedIcon" :size="34" />
          </div>

          <span v-if="eyebrow" class="ui-feedback-modal__eyebrow">
            {{ eyebrow }}
          </span>

          <h2>{{ title }}</h2>

          <p>{{ message }}</p>

          <ul v-if="items.length" class="ui-feedback-modal__items">
            <li v-for="item in items" :key="item">
              {{ item }}
            </li>
          </ul>

          <button
            class="ui-feedback-modal__button"
            type="button"
            @click="$emit('close')"
          >
            {{ buttonText }}
          </button>
        </article>
      </section>
    </transition>
  </Teleport>
</template>

<script setup>
import { computed } from "vue"

import UiIcon from "@/ui/primitives/UiIcon.vue"

const props = defineProps({
  open: {
    type: Boolean,
    default: false
  },
  type: {
    type: String,
    default: "success"
  },
  eyebrow: {
    type: String,
    default: ""
  },
  title: {
    type: String,
    default: "Operación completada"
  },
  message: {
    type: String,
    default: ""
  },
  items: {
    type: Array,
    default: () => []
  },
  buttonText: {
    type: String,
    default: "Entendido"
  }
})

defineEmits(["close"])

const resolvedIcon = computed(() => {
  if (props.type === "error") return "alert"
  if (props.type === "warning") return "shield"
  if (props.type === "info") return "info"

  return "check"
})
</script>

<style scoped>
.ui-feedback-modal {
  position: fixed;
  inset: 0;
  z-index: 9999;
  display: grid;
  place-items: center;
  padding: 1.25rem;
}

.ui-feedback-modal__backdrop {
  position: absolute;
  inset: 0;
  border: 0;
  background: rgba(7, 19, 63, 0.48);
  backdrop-filter: blur(10px);
  cursor: pointer;
}

.ui-feedback-modal__panel {
  position: relative;
  z-index: 1;
  width: min(100%, 460px);
  padding: 2rem;
  display: grid;
  justify-items: center;
  gap: 0.85rem;
  border: 1px solid rgba(219, 229, 245, 0.95);
  border-radius: 28px;
  background:
    radial-gradient(circle at 50% 0%, rgba(0, 87, 255, 0.08), transparent 36%),
    #ffffff;
  color: #07133f;
  text-align: center;
  box-shadow: 0 30px 90px rgba(7, 19, 63, 0.26);
}

.ui-feedback-modal__close {
  position: absolute;
  top: 0.85rem;
  right: 0.85rem;
  width: 38px;
  height: 38px;
  display: grid;
  place-items: center;
  border: 0;
  border-radius: 999px;
  background: #f4f7ff;
  color: #52628e;
  cursor: pointer;
}

.ui-feedback-modal__icon {
  width: 72px;
  height: 72px;
  display: grid;
  place-items: center;
  border-radius: 24px;
}

.ui-feedback-modal__panel--success .ui-feedback-modal__icon {
  background: #ecfdf3;
  color: #079455;
}

.ui-feedback-modal__panel--error .ui-feedback-modal__icon {
  background: #fff1f3;
  color: #d92d20;
}

.ui-feedback-modal__panel--warning .ui-feedback-modal__icon {
  background: #fff7ed;
  color: #f97316;
}

.ui-feedback-modal__panel--info .ui-feedback-modal__icon {
  background: #eaf2ff;
  color: #0057ff;
}

.ui-feedback-modal__eyebrow {
  color: #0057ff;
  font-size: 0.76rem;
  font-weight: 950;
  text-transform: uppercase;
  letter-spacing: 0.1em;
}

.ui-feedback-modal h2 {
  margin: 0;
  font-size: 1.55rem;
  line-height: 1.05;
  letter-spacing: -0.045em;
}

.ui-feedback-modal p {
  margin: 0;
  color: #52628e;
  font-size: 0.98rem;
  line-height: 1.65;
}

.ui-feedback-modal__items {
  width: 100%;
  margin: 0.35rem 0 0;
  padding: 0;
  display: grid;
  gap: 0.45rem;
  list-style: none;
  text-align: left;
}

.ui-feedback-modal__items li {
  padding: 0.7rem 0.85rem;
  border: 1px solid #dce8ff;
  border-radius: 12px;
  background: #f7faff;
  color: #07133f;
  font-size: 0.88rem;
  font-weight: 800;
}

.ui-feedback-modal__button {
  min-height: 46px;
  margin-top: 0.35rem;
  padding: 0 1.35rem;
  border: 0;
  border-radius: 999px;
  background: #0057ff;
  color: #ffffff;
  font-weight: 950;
  cursor: pointer;
  box-shadow: 0 14px 28px rgba(0, 87, 255, 0.2);
}

.ui-feedback-modal-enter-active,
.ui-feedback-modal-leave-active {
  transition: 200ms ease;
}

.ui-feedback-modal-enter-from,
.ui-feedback-modal-leave-to {
  opacity: 0;
}

.ui-feedback-modal-enter-from .ui-feedback-modal__panel,
.ui-feedback-modal-leave-to .ui-feedback-modal__panel {
  transform: translateY(12px) scale(0.98);
}
</style>