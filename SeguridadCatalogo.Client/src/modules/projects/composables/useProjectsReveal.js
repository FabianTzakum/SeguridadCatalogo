import { nextTick, onMounted, onUnmounted, ref } from "vue"

export function useProjectsReveal(options = {}) {
    const scope = ref(null)

    let observer = null
    let mutationObserver = null
    let timeouts = []
    let observedElements = new WeakSet()

    const {
        selector = "[data-projects-reveal]",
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

    function revealImmediately(elements) {
        elements.forEach((element) => {
            element.classList.add(visibleClass)
        })
    }

    function observeElements() {
        if (!scope.value) return

        const elements = Array.from(scope.value.querySelectorAll(selector))

        if (!elements.length) return

        const prefersReducedMotion = window.matchMedia(
            "(prefers-reduced-motion: reduce)"
        ).matches

        if (prefersReducedMotion || !("IntersectionObserver" in window)) {
            revealImmediately(elements)
            return
        }

        elements.forEach((element) => {
            if (observedElements.has(element)) return

            observedElements.add(element)
            observer.observe(element)
        })
    }

    function setupObserver() {
        observer = new IntersectionObserver(
            (entries) => {
                entries.forEach((entry) => {
                    if (!entry.isIntersecting) return

                    const elements = Array.from(scope.value?.querySelectorAll(selector) || [])
                    const index = elements.indexOf(entry.target)
                    const delay = Math.max(0, index) * stagger

                    const timeout = window.setTimeout(() => {
                        entry.target.classList.add(visibleClass)
                    }, delay)

                    timeouts.push(timeout)

                    if (once) {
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
    }

    function setupMutationObserver() {
        if (!("MutationObserver" in window)) return
        if (!scope.value) return

        mutationObserver = new MutationObserver(() => {
            nextTick(() => {
                observeElements()
            })
        })

        mutationObserver.observe(scope.value, {
            childList: true,
            subtree: true
        })
    }

    onMounted(() => {
        if (typeof window === "undefined") return
        if (!scope.value) return

        setupObserver()
        observeElements()
        setupMutationObserver()
    })

    onUnmounted(() => {
        clearTimeouts()

        if (observer) {
            observer.disconnect()
            observer = null
        }

        if (mutationObserver) {
            mutationObserver.disconnect()
            mutationObserver = null
        }

        observedElements = new WeakSet()
    })

    return {
        scope,
        observeElements
    }
}