<template>
  <div class="product-gallery">
    <div class="product-gallery__main">
      <!-- <span v-if="label" class="product-gallery__label">
        {{ label }}
      </span> -->

      <button
        class="product-gallery__arrow product-gallery__arrow--prev"
        type="button"
        aria-label="Imagen anterior"
        :disabled="safeImages.length <= 1"
        @click="goToPrevious"
      >
        <UiIcon name="chevronLeft" :size="26" />
      </button>

      <div class="product-gallery__stage">
        <img
          v-if="activeImage"
          :key="activeImage"
          :src="activeImage"
          :alt="alt"
          class="product-gallery__image"
          loading="eager"
          decoding="async"
          @error="handleImageError"
        />

        <span
          v-else
          class="product-gallery__placeholder"
        >
          <UiIcon name="image" :size="42" />
          Sin imagen disponible
        </span>
      </div>

      <button
        class="product-gallery__arrow product-gallery__arrow--next"
        type="button"
        aria-label="Imagen siguiente"
        :disabled="safeImages.length <= 1"
        @click="goToNext"
      >
        <UiIcon name="chevronRight" :size="26" />
      </button>
    </div>

    <div
      v-if="safeImages.length > 1"
      class="product-gallery__dots"
      aria-label="Selector de imágenes"
    >
      <button
        v-for="(image, index) in safeImages"
        :key="`dot-${image}-${index}`"
        type="button"
        :class="{ 'product-gallery__dot--active': image === activeImage }"
        :aria-label="`Cambiar a imagen ${index + 1}`"
        @click="setActiveImage(image)"
      ></button>
    </div>

    <div
      v-if="safeImages.length > 1"
      class="product-gallery__thumbs"
    >
      <button
        v-for="(image, index) in safeImages"
        :key="`thumb-${image}-${index}`"
        class="product-gallery__thumb"
        :class="{ 'product-gallery__thumb--active': image === activeImage }"
        type="button"
        :aria-label="`Ver miniatura ${index + 1}`"
        @click="setActiveImage(image)"
      >
        <img
          :src="image"
          :alt="`${alt} miniatura ${index + 1}`"
          loading="lazy"
          decoding="async"
        />
      </button>
    </div>
  </div>
</template>

<script setup>
import { computed, ref, watch } from "vue"

import UiIcon from "@/ui/primitives/UiIcon.vue"

const props = defineProps({
  images: {
    type: Array,
    default: () => []
  },
  alt: {
    type: String,
    default: ""
  },
  label: {
    type: String,
    default: ""
  }
})

const activeImage = ref("")

const safeImages = computed(() => {
  return [...new Set(
    props.images
      .filter(Boolean)
      .map((image) => String(image).trim())
      .filter(Boolean)
  )]
})

const activeIndex = computed(() => {
  const index = safeImages.value.findIndex((image) => image === activeImage.value)

  return index >= 0 ? index : 0
})

function setActiveImage(image) {
  if (!image || image === activeImage.value) {
    return
  }

  activeImage.value = image
  preloadImage(image)
}

function goToPrevious() {
  if (safeImages.value.length <= 1) return

  const nextIndex =
    activeIndex.value === 0
      ? safeImages.value.length - 1
      : activeIndex.value - 1

  setActiveImage(safeImages.value[nextIndex])
}

function goToNext() {
  if (safeImages.value.length <= 1) return

  const nextIndex =
    activeIndex.value >= safeImages.value.length - 1
      ? 0
      : activeIndex.value + 1

  setActiveImage(safeImages.value[nextIndex])
}

function preloadImage(src) {
  if (!src || typeof window === "undefined") {
    return
  }

  const image = new Image()
  image.src = src
}

function preloadAllImages(images = []) {
  images.forEach((image) => preloadImage(image))
}

function handleImageError() {
  const fallback = safeImages.value.find((image) => image !== activeImage.value)

  if (fallback) {
    activeImage.value = fallback
    return
  }

  activeImage.value = ""
}

watch(
  safeImages,
  (images) => {
    if (!images.length) {
      activeImage.value = ""
      return
    }

    preloadAllImages(images)

    if (!images.includes(activeImage.value)) {
      activeImage.value = images[0]
    }
  },
  {
    immediate: true
  }
)
</script>

<style scoped>
.product-gallery {
  display: grid;
  gap: 1rem;
}

.product-gallery__main {
  position: relative;
  min-height: 520px;
  overflow: hidden;
  display: grid;
  place-items: center;
  border-radius: 22px;
  background:
    radial-gradient(circle at center, rgba(255, 255, 255, 0.98), transparent 38%),
    radial-gradient(circle at 30% 20%, var(--color-primary-subtle), transparent 34%),
    linear-gradient(180deg, #ffffff 0%, var(--color-card-soft) 100%);
}

.product-gallery__main::before {
  content: "";
  position: absolute;
  inset: 1rem;
  z-index: 1;
  border: 1px solid rgba(47, 128, 237, 0.08);
  border-radius: 18px;
  pointer-events: none;
}

.product-gallery__main::after {
  content: "";
  position: absolute;
  left: 50%;
  bottom: 4.5rem;
  z-index: 1;
  width: 45%;
  height: 22px;
  border-radius: 50%;
  background: rgba(7, 27, 47, 0.1);
  filter: blur(12px);
  transform: translateX(-50%);
  pointer-events: none;
}

.product-gallery__stage {
  position: relative;
  z-index: 2;
  width: 100%;
  min-height: 420px;
  display: grid;
  place-items: center;
  padding: 2.2rem 4.25rem;
}

.product-gallery__image {
  position: relative;
  z-index: 2;
  display: block;
  width: min(78%, 520px);
  max-width: 520px;
  height: 420px;
  max-height: 420px;
  object-fit: contain;
  object-position: center;
  filter: drop-shadow(0 22px 28px rgba(7, 27, 47, 0.16));
  transform: translateY(0) scale(1);
  animation:
    product-gallery-swap 260ms ease both,
    product-gallery-float 5.2s ease-in-out infinite 280ms;
  transition:
    transform 420ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    filter 420ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.product-gallery__main:hover .product-gallery__image {
  transform: scale(1.018) translateY(-2px);
  filter: drop-shadow(0 26px 32px rgba(7, 27, 47, 0.18));
}

.product-gallery__placeholder {
  position: relative;
  z-index: 2;
  display: grid;
  justify-items: center;
  gap: 0.55rem;
  color: var(--color-text-soft);
  font-size: 0.9rem;
  font-weight: 850;
}

.product-gallery__label {
  position: absolute;
  left: 1.2rem;
  top: 1.2rem;
  z-index: 8;
  max-width: calc(100% - 2.4rem);
  min-height: 32px;
  padding: 0 0.8rem;
  display: inline-flex;
  align-items: center;
  border-radius: var(--radius-pill);
  background: rgba(255, 255, 255, 0.9);
  color: var(--color-primary);
  font-size: 0.76rem;
  font-weight: 950;
  box-shadow: var(--shadow-xs);
  backdrop-filter: blur(10px);
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  pointer-events: none;
}

.product-gallery__arrow {
  position: absolute;
  top: 50%;
  z-index: 9;
  width: 52px;
  height: 52px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border: 1px solid var(--color-border-soft);
  border-radius: 50%;
  background: rgba(255, 255, 255, 0.9);
  color: var(--color-dark);
  cursor: pointer;
  box-shadow: var(--shadow-sm);
  transform: translateY(-50%);
  backdrop-filter: blur(12px);
  transition:
    background var(--transition-base),
    color var(--transition-base),
    border-color var(--transition-base),
    opacity var(--transition-base),
    box-shadow var(--transition-base);
}

.product-gallery__arrow:hover:not(:disabled) {
  border-color: var(--color-primary-border);
  background: var(--color-primary);
  color: #ffffff;
  box-shadow: var(--shadow-blue);
}

.product-gallery__arrow:disabled {
  opacity: 0.35;
  cursor: not-allowed;
}

.product-gallery__arrow--prev {
  left: 1rem;
}

.product-gallery__arrow--next {
  right: 1rem;
}

.product-gallery__dots {
  display: flex;
  justify-content: center;
  gap: 0.45rem;
}

.product-gallery__dots button {
  width: 9px;
  height: 9px;
  padding: 0;
  border: 0;
  border-radius: var(--radius-pill);
  background: var(--color-border);
  cursor: pointer;
  transition:
    width var(--transition-base),
    background var(--transition-base),
    transform var(--transition-base);
}

.product-gallery__dots button:hover {
  transform: scale(1.18);
  background: var(--color-primary-border);
}

.product-gallery__dot--active {
  width: 28px !important;
  background: var(--color-primary) !important;
}

.product-gallery__thumbs {
  display: grid;
  grid-template-columns: repeat(5, minmax(0, 1fr));
  gap: 0.7rem;
}

.product-gallery__thumb {
  position: relative;
  height: 86px;
  overflow: hidden;
  display: grid;
  place-items: center;
  border: 1px solid var(--color-border-soft);
  border-radius: 14px;
  background: #ffffff;
  cursor: pointer;
  box-shadow: var(--shadow-xs);
  transition:
    border-color var(--transition-base),
    box-shadow var(--transition-base),
    background var(--transition-base);
}

.product-gallery__thumb::after {
  content: "";
  position: absolute;
  inset: auto 12% 0.45rem;
  height: 7px;
  border-radius: 50%;
  background: rgba(7, 27, 47, 0.08);
  filter: blur(5px);
}

.product-gallery__thumb:hover {
  border-color: var(--color-primary-border);
  box-shadow: var(--shadow-sm);
}

.product-gallery__thumb img {
  position: relative;
  z-index: 2;
  width: 82%;
  height: 64px;
  object-fit: contain;
  filter: drop-shadow(0 8px 10px rgba(7, 27, 47, 0.1));
  transition: transform var(--transition-base);
}

.product-gallery__thumb:hover img {
  transform: scale(1.04);
}

.product-gallery__thumb--active {
  border-color: var(--color-primary);
  background: var(--color-primary-soft);
  box-shadow: 0 0 0 4px var(--color-primary-soft);
}

@keyframes product-gallery-swap {
  from {
    opacity: 0;
    transform: translateY(8px) scale(0.985);
    filter:
      blur(3px)
      drop-shadow(0 18px 22px rgba(7, 27, 47, 0.13));
  }

  to {
    opacity: 1;
    transform: translateY(0) scale(1);
    filter:
      blur(0)
      drop-shadow(0 22px 28px rgba(7, 27, 47, 0.16));
  }
}

@keyframes product-gallery-float {
  0%,
  100% {
    translate: 0 0;
  }

  50% {
    translate: 0 -4px;
  }
}

@media (max-width: 1180px) {
  .product-gallery__main {
    min-height: 440px;
  }

  .product-gallery__stage {
    min-height: 350px;
    padding: 2rem 4rem;
  }

  .product-gallery__image {
    width: min(76%, 480px);
    max-width: 480px;
    height: 350px;
    max-height: 350px;
  }
}

@media (max-width: 767px) {
  .product-gallery {
    gap: 0.75rem;
  }

  .product-gallery__main {
    min-height: 310px;
    border-radius: 0;
  }

  .product-gallery__main::before {
    inset: 0.75rem;
    border-radius: 16px;
  }

  .product-gallery__main::after {
    bottom: 2.2rem;
    width: 54%;
    height: 16px;
  }

  .product-gallery__stage {
    min-height: 240px;
    padding: 2.1rem 3.25rem 1.4rem;
  }

  .product-gallery__image {
    width: min(80%, 300px);
    max-width: 300px;
    height: 230px;
    max-height: 230px;
  }

  .product-gallery__main:hover .product-gallery__image {
    transform: none;
  }

  .product-gallery__label {
    left: 0.85rem;
    top: 0.85rem;
    min-height: 28px;
    max-width: calc(100% - 1.7rem);
    font-size: 0.68rem;
  }

  .product-gallery__arrow {
    width: 44px;
    height: 44px;
  }

  .product-gallery__arrow--prev {
    left: 0.55rem;
  }

  .product-gallery__arrow--next {
    right: 0.55rem;
  }

  .product-gallery__thumbs {
    display: none;
  }
}

@media (max-width: 390px) {
  .product-gallery__main {
    min-height: 280px;
  }

  .product-gallery__stage {
    min-height: 214px;
    padding-inline: 3rem;
  }

  .product-gallery__image {
    width: min(82%, 260px);
    max-width: 260px;
    height: 204px;
    max-height: 204px;
  }
}

@media (prefers-reduced-motion: reduce) {
  .product-gallery__image,
  .product-gallery__arrow,
  .product-gallery__dots button,
  .product-gallery__thumb,
  .product-gallery__thumb img {
    transition: none;
    animation: none;
    transform: none;
    filter: none;
  }

  .product-gallery__main:hover .product-gallery__image,
  .product-gallery__thumb:hover img {
    transform: none;
  }
}
</style>