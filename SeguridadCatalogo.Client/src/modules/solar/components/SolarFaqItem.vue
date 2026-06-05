<template>
  <article class="solar-faq-item" :class="{ 'solar-faq-item--open': isOpen }">
    <button
      class="solar-faq-item__trigger"
      type="button"
      :aria-expanded="isOpen ? 'true' : 'false'"
      @click="toggle"
    >
      <span class="solar-faq-item__number">
        {{ formattedIndex }}
      </span>

      <strong>{{ question }}</strong>

      <span class="solar-faq-item__icon">
        <UiIcon :name="isOpen ? 'chevronDown' : 'chevronRight'" :size="22" />
      </span>
    </button>

    <div
      class="solar-faq-item__panel"
      :style="panelStyle"
    >
      <div ref="answerContent" class="solar-faq-item__answer">
        <p>{{ answer }}</p>
      </div>
    </div>
  </article>
</template>

<script setup>
import { computed, nextTick, onBeforeUnmount, ref, watch } from "vue"

import UiIcon from "@/ui/primitives/UiIcon.vue"

const props = defineProps({
  question: {
    type: String,
    required: true
  },
  answer: {
    type: String,
    required: true
  },
  index: {
    type: Number,
    required: true
  }
})

const isOpen = ref(false)
const answerContent = ref(null)
const panelHeight = ref(0)

let scrollLockFrame = null
let scrollLockTimeout = null

const formattedIndex = computed(() => {
  return String(props.index).padStart(2, "0")
})

const panelStyle = computed(() => {
  return {
    height: isOpen.value ? `${panelHeight.value}px` : "0px",
    opacity: isOpen.value ? "1" : "0"
  }
})

function toggle(event) {
  const currentScrollY = typeof window !== "undefined" ? window.scrollY : 0

  if (event?.currentTarget) {
    event.currentTarget.blur()
  }

  lockWindowScrollPosition(currentScrollY, 360)

  isOpen.value = !isOpen.value

  updatePanelHeight()
}

async function updatePanelHeight() {
  await nextTick()

  if (!answerContent.value) {
    panelHeight.value = 0
    return
  }

  panelHeight.value = answerContent.value.scrollHeight
}

function lockWindowScrollPosition(scrollY, duration = 320) {
  if (typeof window === "undefined") return

  cancelScrollLock()

  const startedAt = performance.now()

  const keepPosition = (time) => {
    window.scrollTo({
      top: scrollY,
      left: window.scrollX,
      behavior: "auto"
    })

    if (time - startedAt < duration) {
      scrollLockFrame = window.requestAnimationFrame(keepPosition)
    }
  }

  scrollLockFrame = window.requestAnimationFrame(keepPosition)

  scrollLockTimeout = window.setTimeout(() => {
    cancelScrollLock()
  }, duration + 80)
}

function cancelScrollLock() {
  if (typeof window === "undefined") return

  if (scrollLockFrame) {
    window.cancelAnimationFrame(scrollLockFrame)
    scrollLockFrame = null
  }

  if (scrollLockTimeout) {
    window.clearTimeout(scrollLockTimeout)
    scrollLockTimeout = null
  }
}

watch(
  () => props.answer,
  () => {
    updatePanelHeight()
  },
  {
    immediate: true
  }
)

onBeforeUnmount(() => {
  cancelScrollLock()
})
</script>

<style scoped>
.solar-faq-item {
  overflow: hidden;
  border: 1px solid rgba(226, 233, 244, 0.95);
  border-radius: 18px;
  background: #ffffff;
  box-shadow: 0 18px 42px rgba(15, 23, 42, 0.045);
  scroll-margin-top: 120px;
}

.solar-faq-item__trigger {
  width: 100%;
  min-height: 70px;
  padding: 1rem 1.1rem;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr) auto;
  gap: 0.9rem;
  align-items: center;
  border: 0;
  background: transparent;
  color: #071a3d;
  text-align: left;
  cursor: pointer;
}

.solar-faq-item__trigger:focus {
  outline: none;
}

.solar-faq-item__trigger:focus-visible {
  outline: 3px solid rgba(16, 169, 87, 0.22);
  outline-offset: -3px;
}

.solar-faq-item__number {
  width: 42px;
  height: 42px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 14px;
  background: #f7fbff;
  color: #10a957;
  font-size: 0.78rem;
  font-weight: 950;
}

.solar-faq-item__trigger strong {
  color: #071a3d;
  font-size: 0.96rem;
  font-weight: 950;
  line-height: 1.35;
}

.solar-faq-item__icon {
  width: 38px;
  height: 38px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 12px;
  color: #10a957;
  transition:
    transform var(--transition-base),
    background var(--transition-base);
}

.solar-faq-item--open .solar-faq-item__icon {
  background: #f7fbff;
}

.solar-faq-item__panel {
  overflow: hidden;
  height: 0;
  opacity: 0;
  transition:
    height 260ms ease,
    opacity 180ms ease;
  will-change: height;
}

.solar-faq-item__answer {
  padding: 0 1.1rem 1.15rem 4.9rem;
}

.solar-faq-item__answer p {
  margin: 0;
  color: #5f6f92;
  font-size: 0.92rem;
  line-height: 1.7;
}

@media (max-width: 639px) {
  .solar-faq-item {
    border-radius: 16px;
  }

  .solar-faq-item__trigger {
    min-height: 64px;
    padding: 0.9rem;
    gap: 0.7rem;
  }

  .solar-faq-item__number {
    width: 38px;
    height: 38px;
    border-radius: 12px;
  }

  .solar-faq-item__trigger strong {
    font-size: 0.88rem;
  }

  .solar-faq-item__icon {
    width: 34px;
    height: 34px;
  }

  .solar-faq-item__answer {
    padding: 0 0.9rem 1rem 4.45rem;
  }

  .solar-faq-item__answer p {
    font-size: 0.86rem;
  }
}

@media (max-width: 380px) {
  .solar-faq-item__trigger {
    grid-template-columns: auto minmax(0, 1fr) auto;
  }

  .solar-faq-item__answer {
    padding-left: 0.9rem;
  }
}

@media (prefers-reduced-motion: reduce) {
  .solar-faq-item__icon,
  .solar-faq-item__panel {
    transition: none;
  }
}
</style>