import { onMounted, onUnmounted, ref } from "vue"

export function useContactReveal(options = {}) {
    const scope = ref(null)
    let observer = null
    let timeouts = []

    const {
        selector = "[data-contact-reveal]",
        visibleClass = "is-visible",
        rootMargin = "0px 0px -12% 0px",
        threshold = 0.12,
        stagger = 80,
        once = true
    } = options

    function clearTimeouts() {
        timeouts.forEach((timeout) => window.clearTimeout(timeout))
        timeouts = []
    }

    onMounted(() => {
        if (typeof window === "undefined") return
        if (!scope.value) return

        const elements = Array.from(scope.value.querySelectorAll(selector))

        if (!elements.length) return

        const prefersReducedMotion = window.matchMedia(
            "(prefers-reduced-motion: reduce)"
        ).matches

        if (prefersReducedMotion || !("IntersectionObserver" in window)) {
            elements.forEach((element) => {
                element.classList.add(visibleClass)
            })

            return
        }

        observer = new IntersectionObserver(
            (entries) => {
                entries.forEach((entry) => {
                    if (!entry.isIntersecting) return

                    const index = elements.indexOf(entry.target)
                    const delay = Math.max(0, index) * stagger

                    const timeout = window.setTimeout(() => {
                        entry.target.classList.add(visibleClass)
                    }, delay)

                    timeouts.push(timeout)

                    if (once && observer) {
                        observer.unobserve(entry.target)
                    }
                })
            },
            {
                root: null,
                rootMargin,
                threshold
            }
        )

        elements.forEach((element) => observer.observe(element))
    })

    onUnmounted(() => {
        clearTimeouts()

        if (observer) {
            observer.disconnect()
            observer = null
        }
    })

    return {
        scope
    }
}