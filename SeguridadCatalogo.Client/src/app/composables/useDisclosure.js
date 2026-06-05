import { ref } from "vue"

export function useDisclosure(initialValue = false) {
  const isOpen = ref(Boolean(initialValue))

  function open() {
    isOpen.value = true
  }

  function close() {
    isOpen.value = false
  }

  function toggle() {
    isOpen.value = !isOpen.value
  }

  function set(value) {
    isOpen.value = Boolean(value)
  }

  return {
    isOpen,
    open,
    close,
    toggle,
    set
  }
}
