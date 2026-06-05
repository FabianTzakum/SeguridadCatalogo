import { onMounted, onUnmounted } from "vue"

export function useHomeGsapMotion(scopeRef, options = {}) {
    let context = null
    let scrollTrigger = null

    const {
        selector = "[data-gsap]",
        y = 22,
        duration = 0.85,
        stagger = 0.08,
        delay = 0,
        start = "top 82%",
        once = true
    } = options

    onMounted(async () => {
        if (typeof window === "undefined") return
        if (!scopeRef.value) return

        const prefersReducedMotion = window.matchMedia(
            "(prefers-reduced-motion: reduce)"
        ).matches

        if (prefersReducedMotion) {
            const elements = scopeRef.value.querySelectorAll(selector)

            elements.forEach((element) => {
                element.style.opacity = "1"
                element.style.transform = "none"
            })

            return
        }

        const gsapModule = await import("gsap")
        const scrollTriggerModule = await import("gsap/ScrollTrigger")

        const gsap = gsapModule.gsap || gsapModule.default || gsapModule
        const ScrollTrigger =
            scrollTriggerModule.ScrollTrigger ||
            scrollTriggerModule.default

        gsap.registerPlugin(ScrollTrigger)

        context = gsap.context(() => {
            const elements = gsap.utils.toArray(selector)

            if (!elements.length) return

            gsap.fromTo(
                elements,
                {
                    autoAlpha: 0,
                    y
                },
                {
                    autoAlpha: 1,
                    y: 0,
                    duration,
                    delay,
                    stagger,
                    ease: "power3.out",
                    scrollTrigger: {
                        trigger: scopeRef.value,
                        start,
                        once
                    }
                }
            )
        }, scopeRef.value)

        scrollTrigger = ScrollTrigger
    })

    onUnmounted(() => {
        if (context) {
            context.revert()
            context = null
        }

        if (scrollTrigger) {
            scrollTrigger.refresh()
        }
    })
}