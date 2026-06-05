import { computed, onBeforeUnmount, onMounted, ref } from "vue"

const width = ref(typeof window === "undefined" ? 1200 : window.innerWidth)

function updateWidth() {
  width.value = window.innerWidth
}

export function useBreakpoint() {
  onMounted(() => {
    updateWidth()
    window.addEventListener("resize", updateWidth, { passive: true })
  })

  onBeforeUnmount(() => {
    window.removeEventListener("resize", updateWidth)
  })

  const isMobile = computed(() => width.value < 768)
  const isTablet = computed(() => width.value >= 768 && width.value < 1024)
  const isDesktop = computed(() => width.value >= 1024)
  const isLargeDesktop = computed(() => width.value >= 1280)

  return {
    width,
    isMobile,
    isTablet,
    isDesktop,
    isLargeDesktop
  }
}
