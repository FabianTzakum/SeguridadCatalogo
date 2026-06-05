<template>
  <section
    ref="scope"
    class="home-testimonials"
  >
    <div class="container">
      <div data-home-reveal>
        <HomeSectionHeader eyebrow="Lo que dicen nuestros clientes">
        </HomeSectionHeader>
      </div>

      <div
        v-if="testimonialItems.length"
        class="home-testimonials__carousel"
        data-home-reveal
        @mouseenter="pauseAutoplay"
        @mouseleave="resumeAutoplay"
        @focusin="pauseAutoplay"
        @focusout="resumeAutoplay"
      >
        <button
          class="home-testimonials__nav home-testimonials__nav--prev"
          type="button"
          aria-label="Testimonio anterior"
          @click="goToPrevious"
        >
          <UiIcon name="chevronLeft" :size="22" />
        </button>

        <div
          ref="viewport"
          class="home-testimonials__viewport"
          @pointerdown="handlePointerDown"
          @pointermove="handlePointerMove"
          @pointerup="handlePointerUp"
          @pointercancel="handlePointerCancel"
          @touchstart.passive="pauseAutoplay"
        >
          <div
            class="home-testimonials__track"
            :style="trackStyle"
          >
            <article
              v-for="(item, index) in testimonialItems"
              :key="item.id || item.name"
              class="home-testimonials__card"
              :class="{ 'home-testimonials__card--active': activeIndex === index }"
              :aria-hidden="activeIndex !== index ? 'true' : 'false'"
            >
              <div class="home-testimonials__person">
                <img
                  :src="item.avatar"
                  :alt="item.name"
                  loading="lazy"
                />

                <div>
                  <h3>{{ item.name }}</h3>

                  <div
                    class="home-testimonials__stars"
                    :aria-label="`${item.rating} de 5 estrellas`"
                  >
                    <span
                      v-for="star in 5"
                      :key="`testimonial-${item.id || item.name}-star-${star}`"
                      :class="{ 'is-muted': star > item.rating }"
                    >
                      ★
                    </span>
                  </div>
                </div>
              </div>

              <p>“{{ item.text }}”</p>

              <strong>{{ item.location || item.projectName || item.service || item.company || item.role }}</strong>
            </article>
          </div>
        </div>

        <button
          class="home-testimonials__nav home-testimonials__nav--next"
          type="button"
          aria-label="Siguiente testimonio"
          @click="goToNext"
        >
          <UiIcon name="chevronRight" :size="22" />
        </button>
      </div>

      <div
        v-if="testimonialItems.length > 1"
        class="home-testimonials__dots"
        aria-label="Selector de testimonios"
        data-home-reveal
      >
        <button
          v-for="(item, index) in testimonialItems"
          :key="`testimonial-dot-${item.id || item.name}`"
          class="home-testimonials__dot"
          :class="{ 'home-testimonials__dot--active': activeIndex === index }"
          type="button"
          :aria-label="`Ver testimonio de ${item.name}`"
          :aria-current="activeIndex === index ? 'true' : 'false'"
          @click="goToTestimonial(index)"
        >
          <span></span>
        </button>
      </div>

      <div class="home-testimonials__cta" data-home-reveal>
        <div>
          <h2>Protege tu inversión y ahorra energía hoy</h2>

          <p>
            Estamos listos para ayudarte a tener seguridad y eficiencia en un solo lugar.
          </p>
        </div>

        <div class="home-testimonials__cta-actions">
          <a
            class="home-testimonials__button home-testimonials__button--primary"
            href="/contacto"
          >
            Cotizar ahora
            <UiIcon name="arrowRight" :size="18" />
          </a>

          <a
            class="home-testimonials__button home-testimonials__button--secondary"
            :href="whatsappCta.href"
            target="_blank"
            rel="noopener noreferrer"
          >
            {{ whatsappCta.label || "WhatsApp" }}
            <UiIcon name="whatsapp" :size="18" />
          </a>
        </div>
      </div>

      <div class="home-testimonials__trust">
        <article
          v-for="item in trustItems"
          :key="item.title"
          class="home-testimonials__trust-item"
          data-home-reveal
        >
          <UiIcon :name="item.icon" :size="34" />

          <h3>{{ item.title }}</h3>

          <p>{{ item.text }}</p>
        </article>
      </div>
    </div>
  </section>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, ref, watch } from "vue"

import { useHomeReveal } from "@/modules/home/composables/useHomeReveal"

import UiIcon from "@/ui/primitives/UiIcon.vue"
import HomeSectionHeader from "@/modules/home/components/HomeSectionHeader.vue"
import { trustItems } from "@/modules/home/data/home.static"
import { whatsappCta } from "@/modules/contact/data/contact.static"

const props = defineProps({
  testimonials: {
    type: [Object, Array],
    default: () => ({
      data: []
    })
  }
})

const { scope } = useHomeReveal({
  stagger: 85
})

const activeIndex = ref(0)
const isPaused = ref(false)
const pointerStartX = ref(0)
const pointerDeltaX = ref(0)
const isDragging = ref(false)

let autoplayTimer = null

const autoplayDelay = 3800
const swipeThreshold = 54

const testimonialItems = computed(() => {
  const rawItems = Array.isArray(props.testimonials?.data)
    ? props.testimonials.data
    : Array.isArray(props.testimonials)
      ? props.testimonials
      : []

  return rawItems
    .map(normalizeTestimonial)
    .filter((item) => item.name && item.text)
})

const trackStyle = computed(() => {
  return {
    transform: `translate3d(calc(${activeIndex.value * -100}% + ${pointerDeltaX.value}px), 0, 0)`
  }
})

watch(
  () => testimonialItems.value.length,
  () => {
    activeIndex.value = 0
    restartAutoplay()
  }
)

function normalizeTestimonial(item) {
  const rating = Number(item.rating || 5)

  return {
    id: item.id,
    name: item.name || item.clientName || item.client_name || item.customerName || item.customer_name || "Cliente",
    role: item.role || item.clientRole || item.client_role || "",
    company: item.company || item.businessName || item.business_name || "",
    avatar:
      item.avatar ||
      item.avatarUrl ||
      item.avatar_url ||
      "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?auto=format&fit=crop&w=240&q=80",
    text: item.text || item.quote || item.comment || item.content || item.message || "",
    rating: Number.isNaN(rating) ? 5 : Math.max(1, Math.min(5, Math.round(rating))),
    service: item.service || "",
    projectName: item.projectName || item.project_name || "",
    source: item.source || item.sourcePage || item.source_page || "",
    location: item.location || item.city || ""
  }
}

function goToTestimonial(index) {
  if (!testimonialItems.value.length) return

  const safeIndex = normalizeIndex(index)

  activeIndex.value = safeIndex
  restartAutoplay()
}

function goToPrevious() {
  goToTestimonial(activeIndex.value - 1)
}

function goToNext() {
  goToTestimonial(activeIndex.value + 1)
}

function normalizeIndex(index) {
  const total = testimonialItems.value.length

  if (!total) return 0

  if (index < 0) {
    return total - 1
  }

  if (index >= total) {
    return 0
  }

  return index
}

function startAutoplay() {
  stopAutoplay()

  if (testimonialItems.value.length <= 1) return
  if (isPaused.value) return

  autoplayTimer = window.setInterval(() => {
    activeIndex.value = normalizeIndex(activeIndex.value + 1)
  }, autoplayDelay)
}

function stopAutoplay() {
  if (autoplayTimer) {
    window.clearInterval(autoplayTimer)
    autoplayTimer = null
  }
}

function restartAutoplay() {
  stopAutoplay()

  window.setTimeout(() => {
    startAutoplay()
  }, 180)
}

function pauseAutoplay() {
  isPaused.value = true
  stopAutoplay()
}

function resumeAutoplay() {
  isPaused.value = false
  startAutoplay()
}

function handlePointerDown(event) {
  if (testimonialItems.value.length <= 1) return

  pauseAutoplay()

  isDragging.value = true
  pointerStartX.value = event.clientX
  pointerDeltaX.value = 0
}

function handlePointerMove(event) {
  if (!isDragging.value) return

  pointerDeltaX.value = event.clientX - pointerStartX.value
}

function handlePointerUp() {
  if (!isDragging.value) return

  const delta = pointerDeltaX.value

  if (Math.abs(delta) > swipeThreshold) {
    if (delta < 0) {
      activeIndex.value = normalizeIndex(activeIndex.value + 1)
    } else {
      activeIndex.value = normalizeIndex(activeIndex.value - 1)
    }
  }

  pointerDeltaX.value = 0
  isDragging.value = false

  window.setTimeout(() => {
    resumeAutoplay()
  }, 900)
}

function handlePointerCancel() {
  pointerDeltaX.value = 0
  isDragging.value = false

  window.setTimeout(() => {
    resumeAutoplay()
  }, 900)
}

onMounted(() => {
  startAutoplay()
})

onBeforeUnmount(() => {
  stopAutoplay()
})
</script>

<style scoped>
.home-testimonials {
  padding: 4.2rem 0 3.2rem;
  background: var(--color-body);
}

.home-testimonials [data-home-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 600ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 600ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.home-testimonials [data-home-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.home-testimonials__carousel {
  position: relative;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr) auto;
  gap: 1rem;
  align-items: center;
}

.home-testimonials__viewport {
  overflow: hidden;
  min-width: 0;
  border-radius: 18px;
  cursor: grab;
  touch-action: pan-y;
}

.home-testimonials__viewport:active {
  cursor: grabbing;
}

.home-testimonials__track {
  display: flex;
  width: 100%;
  transition: transform 720ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
  will-change: transform;
}

.home-testimonials__card {
  flex: 0 0 100%;
  min-width: 100%;
  padding: 1.6rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 18px;
  background:
    radial-gradient(circle at top right, var(--color-primary-subtle), transparent 34%),
    var(--color-card);
  box-shadow: var(--shadow-xs);
  opacity: 0.68;
  transform: scale(0.97);
  transition:
    opacity 520ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 520ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.home-testimonials__card--active {
  opacity: 1;
  transform: scale(1);
  border-color: var(--color-primary-border);
  box-shadow: var(--shadow-md);
}

.home-testimonials__person {
  display: grid;
  grid-template-columns: auto 1fr;
  gap: 0.8rem;
  align-items: center;
}

.home-testimonials__person img {
  width: 58px;
  height: 58px;
  border: 3px solid #ffffff;
  border-radius: 50%;
  object-fit: cover;
  box-shadow: var(--shadow-xs);
  transition: transform var(--transition-base);
}

.home-testimonials__card--active .home-testimonials__person img {
  transform: scale(1.04);
}

.home-testimonials__person h3 {
  margin: 0;
  color: var(--color-dark);
  font-size: 0.98rem;
  font-weight: 950;
}

.home-testimonials__stars {
  margin-top: 0.2rem;
  color: #f5b301;
  font-size: 0.82rem;
  letter-spacing: 0.04em;
}

.home-testimonials__stars span.is-muted {
  color: rgba(245, 179, 1, 0.24);
}

.home-testimonials__card p {
  max-width: 850px;
  margin: 1.05rem 0 0;
  color: var(--color-text-muted);
  font-size: clamp(1rem, 1.8vw, 1.18rem);
  line-height: 1.7;
}

.home-testimonials__card > strong {
  display: block;
  margin-top: 1rem;
  color: var(--color-primary);
  font-size: 0.84rem;
  font-weight: 950;
}

.home-testimonials__nav {
  width: 46px;
  height: 46px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border: 1px solid var(--color-border-soft);
  border-radius: 50%;
  background: #ffffff;
  color: var(--color-dark);
  cursor: pointer;
  box-shadow: var(--shadow-xs);
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    color var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.home-testimonials__nav:hover {
  transform: translateY(-2px);
  border-color: var(--color-primary-border);
  background: var(--color-primary);
  color: #ffffff;
  box-shadow: var(--shadow-blue);
}

.home-testimonials__dots {
  display: flex;
  justify-content: center;
  gap: 0.55rem;
  margin-top: 1.25rem;
}

.home-testimonials__dot {
  position: relative;
  width: 34px;
  height: 12px;
  padding: 0;
  border: 0;
  border-radius: 999px;
  background: transparent;
  cursor: pointer;
}

.home-testimonials__dot span {
  position: absolute;
  left: 0;
  top: 50%;
  width: 8px;
  height: 8px;
  border-radius: 999px;
  background: var(--color-border);
  transform: translateY(-50%);
  transition:
    width var(--transition-base),
    background var(--transition-base),
    transform var(--transition-base);
}

.home-testimonials__dot:hover span {
  background: var(--color-primary-border);
  transform: translateY(-50%) scale(1.12);
}

.home-testimonials__dot--active span {
  width: 34px;
  background: var(--color-primary);
}

.home-testimonials__dot--active span::after {
  content: "";
  position: absolute;
  inset: 0;
  border-radius: inherit;
  background: rgba(255, 255, 255, 0.35);
  transform-origin: left;
  animation: home-testimonial-dot-progress 6200ms linear both;
}

.home-testimonials__cta {
  margin-top: 2rem;
  padding: 1.35rem;
  display: grid;
  grid-template-columns: minmax(0, 1fr) auto;
  gap: 1rem;
  align-items: center;
  border-radius: 18px;
  background:
    radial-gradient(circle at top right, rgba(47, 128, 237, 0.26), transparent 34%),
    var(--gradient-dark);
  color: #ffffff;
  box-shadow: var(--shadow-dark);
}

.home-testimonials__cta h2 {
  margin: 0;
  color: #ffffff;
  font-size: clamp(1.35rem, 3vw, 2rem);
  line-height: 1.08;
  letter-spacing: -0.045em;
}

.home-testimonials__cta p {
  margin: 0.45rem 0 0;
  color: var(--color-white-soft);
  font-size: 0.92rem;
  line-height: 1.55;
}

.home-testimonials__cta-actions {
  display: flex;
  gap: 0.65rem;
  align-items: center;
}

.home-testimonials__button {
  min-height: 46px;
  padding: 0 1rem;
  display: inline-flex;
  align-items: center;
  gap: 0.45rem;
  border-radius: 13px;
  font-size: 0.86rem;
  font-weight: 950;
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    color var(--transition-base);
}

.home-testimonials__button:hover {
  transform: translateY(-2px);
}

.home-testimonials__button svg {
  flex: 0 0 auto;
  transition: transform var(--transition-base);
}

.home-testimonials__button:hover svg {
  transform: translateX(3px);
}

.home-testimonials__button--primary {
  background: #ffffff;
  color: var(--color-primary);
}

.home-testimonials__button--secondary {
  border: 1px solid rgba(255, 255, 255, 0.16);
  background: rgba(255, 255, 255, 0.08);
  color: #ffffff;
}

.home-testimonials__trust {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 1rem;
  margin-top: 1.25rem;
}

.home-testimonials__trust-item {
  padding: 1rem;
  display: grid;
  gap: 0.4rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 14px;
  background: var(--color-card);
  text-align: center;
  box-shadow: var(--shadow-xs);
  transition:
    transform var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.home-testimonials__trust-item:hover {
  transform: translateY(-3px);
  border-color: var(--color-primary-border);
  box-shadow: var(--shadow-sm);
}

.home-testimonials__trust-item svg {
  margin-inline: auto;
  color: var(--color-primary);
  transition: transform var(--transition-base);
}

.home-testimonials__trust-item:hover svg {
  transform: scale(1.08);
}

.home-testimonials__trust-item h3 {
  margin: 0;
  color: var(--color-dark);
  font-size: 0.95rem;
}

.home-testimonials__trust-item p {
  margin: 0;
  color: var(--color-text-muted);
  font-size: 0.8rem;
  line-height: 1.45;
}

@keyframes home-testimonial-dot-progress {
  from {
    transform: scaleX(0);
  }

  to {
    transform: scaleX(1);
  }
}

@media (min-width: 1024px) {
  .home-testimonials__card {
    padding: 2rem;
  }
}

@media (max-width: 1023px) {
  .home-testimonials__carousel {
    grid-template-columns: 1fr;
  }

  .home-testimonials__nav {
    display: none;
  }

  .home-testimonials__viewport {
    margin-inline: -0.15rem;
  }

  .home-testimonials__card {
    padding: 1.35rem;
  }

  .home-testimonials__cta {
    grid-template-columns: 1fr;
  }

  .home-testimonials__cta-actions {
    flex-wrap: wrap;
  }
}

@media (max-width: 639px) {
  .home-testimonials {
    padding: 3.4rem 0 2.8rem;
  }

  .home-testimonials__card {
    padding: 1.15rem;
  }

  .home-testimonials__card p {
    font-size: 0.94rem;
  }

  .home-testimonials__cta-actions {
    display: grid;
  }

  .home-testimonials__button {
    justify-content: center;
  }

  .home-testimonials__trust {
    grid-template-columns: 1fr;
  }

  .home-testimonials__trust-item:hover,
  .home-testimonials__button:hover {
    transform: none;
  }
}

@media (prefers-reduced-motion: reduce) {
  .home-testimonials [data-home-reveal],
  .home-testimonials__track,
  .home-testimonials__card,
  .home-testimonials__person img,
  .home-testimonials__nav,
  .home-testimonials__dot span,
  .home-testimonials__dot--active span::after,
  .home-testimonials__button,
  .home-testimonials__button svg,
  .home-testimonials__trust-item,
  .home-testimonials__trust-item svg {
    opacity: 1;
    transform: none;
    transition: none;
    animation: none;
  }

  .home-testimonials__nav:hover,
  .home-testimonials__dot:hover span,
  .home-testimonials__button:hover,
  .home-testimonials__button:hover svg,
  .home-testimonials__trust-item:hover,
  .home-testimonials__trust-item:hover svg {
    transform: none;
  }
}
</style>
