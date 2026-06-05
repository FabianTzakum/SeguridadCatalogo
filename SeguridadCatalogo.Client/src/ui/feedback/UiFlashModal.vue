<script setup>
import { computed, ref, watch } from "vue"

import UiIcon from "@/ui/primitives/UiIcon.vue"

const props = defineProps({
  flash: {
    type: Object,
    default: () => ({
      success: "",
      error: ""
    })
  }
})

const isOpen = ref(false)

const type = computed(() => {
  if (props.flash?.error) {
    return "error"
  }

  if (props.flash?.success) {
    return "success"
  }

  return ""
})

const title = computed(() => {
  return type.value === "error" ? "Algo salió mal" : "Operación realizada"
})

const message = computed(() => {
  return props.flash?.error || props.flash?.success || ""
})

watch(
  () => message.value,
  (value) => {
    if (value) {
      isOpen.value = true
    }
  },
  {
    immediate: true
  }
)

function close() {
  isOpen.value = false
}
</script>

<template>
  <Teleport to="body">
    <div
      v-if="isOpen && message"
      class="ui-flash-modal"
      role="dialog"
      aria-modal="true"
    >
      <button
        class="ui-flash-modal__backdrop"
        type="button"
        aria-label="Cerrar mensaje"
        @click="close"
      />

      <article
        class="ui-flash-modal__panel"
        :class="`ui-flash-modal__panel--${type}`"
      >
        <button
          class="ui-flash-modal__close"
          type="button"
          aria-label="Cerrar"
          @click="close"
        >
          <UiIcon name="x" :size="20" />
        </button>

        <div class="ui-flash-modal__icon">
          <UiIcon
            :name="type === 'error' ? 'warning' : 'checkCircle'"
            :size="32"
          />
        </div>

        <h2>{{ title }}</h2>

        <p>{{ message }}</p>

        <button
          class="ui-flash-modal__button"
          type="button"
          @click="close"
        >
          Entendido
        </button>
      </article>
    </div>
  </Teleport>
</template>

<style scoped>
.ui-flash-modal {
  position: fixed;
  inset: 0;
  z-index: 9999;
  display: grid;
  place-items: center;
  padding: 1.2rem;
}

.ui-flash-modal__backdrop {
  position: absolute;
  inset: 0;
  border: 0;
  background: rgba(7, 19, 63, 0.46);
  backdrop-filter: blur(10px);
  cursor: pointer;
}

.ui-flash-modal__panel {
  position: relative;
  z-index: 1;
  width: min(100%, 430px);
  display: grid;
  justify-items: center;
  gap: 0.85rem;
  padding: 2rem;
  border: 1px solid rgba(219, 229, 245, 0.9);
  border-radius: 26px;
  background: #ffffff;
  color: #07133f;
  text-align: center;
  box-shadow: 0 28px 80px rgba(7, 19, 63, 0.24);
  animation: ui-flash-modal-in 220ms ease both;
}

.ui-flash-modal__close {
  position: absolute;
  top: 0.85rem;
  right: 0.85rem;
  width: 36px;
  height: 36px;
  display: grid;
  place-items: center;
  border: 0;
  border-radius: 999px;
  background: #f4f7ff;
  color: #52628e;
  cursor: pointer;
}

.ui-flash-modal__icon {
  width: 68px;
  height: 68px;
  display: grid;
  place-items: center;
  border-radius: 22px;
}

.ui-flash-modal__panel--success .ui-flash-modal__icon {
  color: #079455;
  background: #ecfdf3;
}

.ui-flash-modal__panel--error .ui-flash-modal__icon {
  color: #d92d20;
  background: #fff1f3;
}

.ui-flash-modal h2 {
  margin: 0;
  font-size: 1.45rem;
  letter-spacing: -0.04em;
}

.ui-flash-modal p {
  margin: 0;
  color: #52628e;
  line-height: 1.65;
}

.ui-flash-modal__button {
  min-height: 46px;
  margin-top: 0.4rem;
  padding: 0 1.4rem;
  border: 0;
  border-radius: 999px;
  background: #0057ff;
  color: #ffffff;
  font-weight: 900;
  cursor: pointer;
}

@keyframes ui-flash-modal-in {
  from {
    opacity: 0;
    transform: translateY(14px) scale(0.98);
  }

  to {
    opacity: 1;
    transform: translateY(0) scale(1);
  }
}
</style>
