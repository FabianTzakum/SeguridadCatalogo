<template>
  <section ref="scope" class="product-support" id="contacto">
    <div class="container">
      <article class="product-support__card" data-reveal>
        <span class="product-support__icon">
          <UiIcon name="headphones" :size="38" />
        </span>

        <div class="product-support__content">
          <h2>¿Necesitas asesoría?</h2>

          <p>
            Nuestro equipo está listo para ayudarte a elegir el producto correcto
            para tu proyecto.
          </p>
        </div>

        <button type="button" @click="openCart">
          Ver carrito de cotización
          <span>→</span>
        </button>
      </article>
    </div>
  </section>
</template>

<script setup>
import { useCatalogReveal } from "@/modules/catalog/composables/useCatalogReveal"
import { useQuoteCart } from "@/modules/quote/composables/useQuoteCart"

import UiIcon from "@/ui/primitives/UiIcon.vue"

const { scope } = useCatalogReveal({
  stagger: 90
})

const { openCart } = useQuoteCart()
</script>

<style scoped>
.product-support {
  padding: 0 0 2.3rem;
}

.product-support [data-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.product-support [data-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.product-support__card {
  position: relative;
  overflow: hidden;
  padding: 1.45rem;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr) auto;
  gap: 1.1rem;
  align-items: center;
  border: 1px solid rgba(255, 255, 255, 0.12);
  border-radius: 18px;
  background:
    radial-gradient(circle at 10% 50%, rgba(47, 128, 237, 0.28), transparent 32%),
    linear-gradient(135deg, var(--color-brand-900), var(--color-brand-950));
  color: #ffffff;
  box-shadow: var(--shadow-dark);
}

.product-support__card::before {
  content: "";
  position: absolute;
  inset: -1px;
  background:
    linear-gradient(
      110deg,
      transparent 0%,
      rgba(255, 255, 255, 0.06) 38%,
      rgba(255, 255, 255, 0.16) 50%,
      rgba(255, 255, 255, 0.06) 62%,
      transparent 100%
    );
  transform: translateX(-100%);
  animation: product-support-sheen 4.8s ease-in-out infinite;
  pointer-events: none;
}

.product-support__icon,
.product-support__content,
.product-support button {
  position: relative;
  z-index: 2;
}

.product-support__icon {
  width: 72px;
  height: 72px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 18px;
  background: rgba(47, 128, 237, 0.18);
  color: var(--color-tech);
  animation: product-support-float 3.2s ease-in-out infinite;
}

.product-support h2 {
  margin: 0;
  color: #ffffff;
  font-size: 1.2rem;
  font-weight: 950;
  line-height: 1.15;
}

.product-support p {
  margin: 0.45rem 0 0;
  color: var(--color-white-soft);
  font-size: 0.95rem;
  line-height: 1.5;
}

.product-support button {
  min-width: 250px;
  min-height: 56px;
  padding: 0 1.35rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.6rem;
  border: 0;
  border-radius: 12px;
  background: var(--color-primary);
  color: #ffffff;
  font-size: 0.96rem;
  font-weight: 950;
  box-shadow: var(--shadow-blue);
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    box-shadow var(--transition-base);
}

.product-support button:hover {
  transform: translateY(-2px);
  background: var(--color-primary-hover);
  box-shadow: 0 18px 36px rgba(29, 102, 255, 0.24);
}

.product-support button span {
  transition: transform var(--transition-base);
}

.product-support button:hover span {
  transform: translateX(3px);
}

@keyframes product-support-float {
  0%,
  100% {
    transform: translateY(0);
  }

  50% {
    transform: translateY(-4px);
  }
}

@keyframes product-support-sheen {
  0%,
  72% {
    transform: translateX(-100%);
  }

  100% {
    transform: translateX(100%);
  }
}

@media (max-width: 767px) {
  .product-support {
    padding: 0 0 2rem;
  }

  .product-support .container {
    width: min(100% - 2rem, var(--container-max-width));
  }

  .product-support__card {
    padding: 1.2rem;
    grid-template-columns: 1fr;
    justify-items: start;
    border-radius: 18px;
  }

  .product-support__icon {
    width: 62px;
    height: 62px;
    border-radius: 16px;
  }

  .product-support button {
    width: 100%;
    min-width: 0;
  }
}

@media (prefers-reduced-motion: reduce) {
  .product-support [data-reveal],
  .product-support__card::before,
  .product-support__icon,
  .product-support a,
  .product-support button span {
    opacity: 1;
    transform: none;
    transition: none;
    animation: none;
  }
}
</style>
