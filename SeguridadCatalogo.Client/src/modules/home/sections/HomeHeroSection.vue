<template>
  <section ref="scope" class="home-hero">
    <div
      class="home-hero__bg"
      :style="heroBackgroundStyle"
      aria-hidden="true"
    ></div>

    <div class="container home-hero__grid">
      <div class="home-hero__content">
        <h1 class="home-hero__title" data-home-reveal>
          Seguridad y energía <span>inteligente</span> para tu hogar o negocio
        </h1>

        <p class="home-hero__text" data-home-reveal>
          {{ homeHero.description }}
        </p>

        <div class="home-hero__actions" data-home-reveal>
          <a
            class="home-hero__button home-hero__button--primary"
            :href="homeHero.primaryAction.href"
          >
            {{ homeHero.primaryAction.label }}
            <UiIcon name="arrowRight" :size="18" />
          </a>

          <a
            class="home-hero__button home-hero__button--secondary"
            :href="homeHero.secondaryAction.href"
          >
            {{ homeHero.secondaryAction.label }}
            <UiIcon name="sparkles" :size="18" />
          </a>

          <a
            class="home-hero__button home-hero__button--catalog"
            href="/catalogo"
          >
            Ver catálogo
            <UiIcon name="layoutGrid" :size="18" />
          </a>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup>
import { computed } from "vue"

import { useHomeReveal } from "@/modules/home/composables/useHomeReveal"
import UiIcon from "@/ui/primitives/UiIcon.vue"
import { homeHero } from "@/modules/home/data/home.static"

const { scope } = useHomeReveal({
  stagger: 90,
  rootMargin: "0px 0px -8% 0px"
})

const heroBackgroundStyle = computed(() => ({
  "--home-hero-bg-image": `url("${homeHero.image}")`
}))
</script>

<style scoped>
.home-hero {
  position: relative;
  overflow: hidden;
  min-height: 650px;
  padding: 4.8rem 0 0;
  background: var(--color-brand-900);
  color: var(--color-text-inverted);
}

.home-hero__bg {
  position: absolute;
  inset: 0;
  background:
    linear-gradient(
      90deg,
      rgba(3, 17, 31, 0.96) 0%,
      rgba(3, 17, 31, 0.84) 42%,
      rgba(3, 17, 31, 0.56) 76%,
      rgba(3, 17, 31, 0.72) 100%
    ),
    radial-gradient(circle at 18% 24%, rgba(47, 128, 237, 0.24), transparent 34%),
    radial-gradient(circle at 84% 18%, rgba(12, 194, 170, 0.14), transparent 32%),
    var(--home-hero-bg-image) center / cover;
  transform: scale(1.02);
  animation: home-hero-bg-drift 14s ease-in-out infinite alternate;
}

.home-hero__bg::before {
  content: "";
  position: absolute;
  inset: 0;
  background-image:
    linear-gradient(rgba(255, 255, 255, 0.035) 1px, transparent 1px),
    linear-gradient(90deg, rgba(255, 255, 255, 0.035) 1px, transparent 1px);
  background-size: 52px 52px;
  mask-image: linear-gradient(180deg, rgba(0, 0, 0, 0.78), transparent 82%);
  opacity: 0.5;
}

.home-hero [data-home-reveal] {
  opacity: 0;
  transform: translateY(22px);
  transition:
    opacity 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.home-hero [data-home-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.home-hero__grid {
  position: relative;
  z-index: 2;
  min-height: 560px;
  display: grid;
  align-items: center;
}

.home-hero__content {
  max-width: 760px;
}

.home-hero__title {
  margin: 0.8rem 0 0;
  color: #ffffff;
  font-size: clamp(2.8rem, 6vw, 5.45rem);
  line-height: 0.96;
  letter-spacing: -0.075em;
}

.home-hero__title span {
  position: relative;
  display: inline-block;
  color: var(--color-primary);
}

.home-hero__text {
  max-width: 620px;
  margin: 1.15rem 0 0;
  color: rgba(255, 255, 255, 0.78);
  font-size: 1.08rem;
  line-height: 1.68;
}

.home-hero__actions {
  display: flex;
  flex-wrap: wrap;
  gap: 0.85rem;
  margin-top: 1.65rem;
}

.home-hero__button {
  min-height: 54px;
  padding: 0 1.25rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.55rem;
  border-radius: 16px;
  font-size: 0.95rem;
  font-weight: 950;
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    color var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.home-hero__button:hover {
  transform: translateY(-2px);
}

.home-hero__button svg {
  flex: 0 0 auto;
  transition: transform var(--transition-base);
}

.home-hero__button:hover svg {
  transform: translateX(3px);
}

.home-hero__button--primary {
  background: #ffffff;
  color: var(--color-primary);
  box-shadow: 0 18px 44px rgba(255, 255, 255, 0.14);
}

.home-hero__button--primary:hover {
  box-shadow: 0 22px 54px rgba(255, 255, 255, 0.2);
}

.home-hero__button--secondary {
  border: 1px solid rgba(255, 255, 255, 0.16);
  background: rgba(255, 255, 255, 0.08);
  color: #ffffff;
  backdrop-filter: blur(12px);
}

.home-hero__button--secondary:hover {
  border-color: rgba(255, 255, 255, 0.26);
  background: rgba(255, 255, 255, 0.13);
}

.home-hero__button--catalog {
  border: 1px solid rgba(255, 255, 255, 0.12);
  background:
    linear-gradient(
      180deg,
      rgba(255, 255, 255, 0.115) 0%,
      rgba(255, 255, 255, 0.055) 100%
    );
  color: rgba(255, 255, 255, 0.88);
  backdrop-filter: blur(12px);
  box-shadow:
    inset 0 1px 0 rgba(255, 255, 255, 0.08),
    0 14px 34px rgba(0, 0, 0, 0.12);
}

.home-hero__button--catalog:hover {
  border-color: rgba(255, 255, 255, 0.24);
  background:
    linear-gradient(
      180deg,
      rgba(255, 255, 255, 0.15) 0%,
      rgba(255, 255, 255, 0.075) 100%
    );
  color: #ffffff;
  box-shadow:
    inset 0 1px 0 rgba(255, 255, 255, 0.12),
    0 18px 44px rgba(0, 0, 0, 0.16);
}

.home-hero__button--catalog svg {
  opacity: 0.86;
}

.home-hero__button--catalog:hover svg {
  opacity: 1;
}

@keyframes home-hero-bg-drift {
  from {
    transform: scale(1.02) translate3d(0, 0, 0);
  }

  to {
    transform: scale(1.05) translate3d(-0.8%, -0.5%, 0);
  }
}

@media (max-width: 767px) {
  .home-hero {
    min-height: 620px;
    padding: 4.2rem 0 2.6rem;
  }

  .home-hero__bg {
    background:
      linear-gradient(
        180deg,
        rgba(3, 17, 31, 0.95) 0%,
        rgba(3, 17, 31, 0.86) 48%,
        rgba(3, 17, 31, 0.66) 100%
      ),
      radial-gradient(circle at 20% 22%, rgba(47, 128, 237, 0.2), transparent 34%),
      var(--home-hero-bg-image) center / cover;
  }

  .home-hero__grid {
    min-height: 500px;
    align-items: end;
  }

  .home-hero__content {
    max-width: 100%;
  }

  .home-hero__title {
    font-size: clamp(2.45rem, 13vw, 3.85rem);
  }

  .home-hero__text {
    max-width: 34ch;
    font-size: 0.98rem;
    line-height: 1.58;
  }

  .home-hero__actions {
    display: grid;
    gap: 0.78rem;
  }

  .home-hero__button {
    width: 100%;
    min-height: 54px;
  }
}

@media (prefers-reduced-motion: reduce) {
  .home-hero [data-home-reveal],
  .home-hero__bg,
  .home-hero__button,
  .home-hero__button svg {
    opacity: 1;
    transform: none;
    transition: none;
    animation: none;
  }

  .home-hero__button:hover,
  .home-hero__button:hover svg {
    transform: none;
  }
}
</style>