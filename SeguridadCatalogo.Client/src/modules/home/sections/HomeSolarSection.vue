<template>
  <section id="energia-solar" ref="scope" class="home-solar">
    <div class="home-solar__bg"></div>

    <div class="container home-solar__grid">
      <div class="home-solar__content">
        <span class="home-solar__eyebrow" data-home-reveal>
          Energía solar
        </span>

        <h2 data-home-reveal>
          Reduce tu recibo<br />
          de luz hasta un 80%
        </h2>

        <p data-home-reveal>
          Aprovecha la energía del sol y comienza a ahorrar hoy. Sistemas
          solares eficientes, duraderos y con garantía.
        </p>

        <ul data-home-reveal>
          <li>Hasta 80% de ahorro en tu recibo de luz</li>
          <li>Equipos de alta eficiencia y larga vida útil</li>
          <li>Instalación rápida y garantía por escrito</li>
          <li>Retorno de inversión de 2 a 4 años</li>
        </ul>

        <a class="home-solar__button" href="/contacto" data-home-reveal>
          <span class="home-solar__button-label">
            Conocer más
          </span>
        </a>
      </div>

      <!-- <aside class="home-solar__saving" data-home-reveal>
        <span>♻</span>
        <div>
          <small>Ahorro promedio anual</small>
          <strong>$18,000 MXN</strong>
        </div>
        <span class="home-solar__chart">⌁</span>
      </aside> -->
    </div>
  </section>
</template>

<script setup>
import { useHomeReveal } from "@/modules/home/composables/useHomeReveal"

const { scope } = useHomeReveal({
  stagger: 90,
  rootMargin: "0px 0px -12% 0px"
})
</script>

<style scoped>
.home-solar {
  position: relative;
  overflow: hidden;
  padding: 5.5rem 0;
  background: var(--color-brand-900);
  color: #ffffff;
}

.home-solar [data-home-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.home-solar [data-home-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.home-solar__bg {
  position: absolute;
  inset: 0;
  background:
    linear-gradient(
      90deg,
      rgba(3, 17, 31, 0.98) 0%,
      rgba(3, 17, 31, 0.82) 34%,
      rgba(3, 17, 31, 0.2) 100%
    ),
    url("https://images.unsplash.com/photo-1509391366360-2e959784a276?auto=format&fit=crop&w=1900&q=82") center / cover;
  transform: scale(1.01);
  animation: home-solar-bg-drift 16s ease-in-out infinite alternate;
}

.home-solar__grid {
  position: relative;
  z-index: 2;
  display: grid;
  grid-template-columns: minmax(0, 0.78fr) minmax(280px, 0.52fr);
  gap: 2rem;
  align-items: center;
}

.home-solar__content {
  max-width: 610px;
}

.home-solar__eyebrow {
  display: inline-flex;
  margin-bottom: 0.75rem;
  color: var(--color-secondary);
  font-size: 0.78rem;
  font-weight: 950;
  letter-spacing: 0.06em;
  text-transform: uppercase;
}

.home-solar h2 {
  margin: 0;
  color: #ffffff;
  font-size: clamp(2.45rem, 5vw, 4.3rem);
  line-height: 1;
  letter-spacing: -0.055em;
}

.home-solar p {
  max-width: 500px;
  margin: 1rem 0 0;
  color: var(--color-white-soft);
  font-size: 1.05rem;
  line-height: 1.65;
}

.home-solar ul {
  display: grid;
  gap: 0.65rem;
  margin: 1.35rem 0 0;
  padding: 0;
  list-style: none;
}

.home-solar li {
  position: relative;
  padding-left: 1.6rem;
  color: rgba(255, 255, 255, 0.86);
  font-size: 0.92rem;
  line-height: 1.45;
}

.home-solar li::before {
  content: "✓";
  position: absolute;
  left: 0;
  top: 0.02rem;
  width: 18px;
  height: 18px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 50%;
  background: var(--color-secondary-soft);
  color: var(--color-secondary);
  font-size: 0.7rem;
  font-weight: 950;
}

.home-solar__button {
  position: relative;
  isolation: isolate;
  overflow: hidden;
  width: fit-content;
  min-height: 50px;
  margin-top: 1.5rem;
  padding: 0 1.2rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.85rem;
  border: 1px solid rgba(255, 255, 255, 0.18);
  border-radius: 999px;
  background:
    linear-gradient(135deg, var(--color-secondary), #19bf70);
  color: #ffffff;
  font-size: 0.92rem;
  font-weight: 950;
  letter-spacing: -0.01em;
  box-shadow:
    0 14px 32px rgba(16, 169, 87, 0.22),
    inset 0 1px 0 rgba(255, 255, 255, 0.24);
  transition:
    transform var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base),
    filter var(--transition-base);
}

.home-solar__button::before {
  content: "";
  position: absolute;
  top: -80%;
  left: -55%;
  z-index: -1;
  width: 48%;
  height: 260%;
  background: linear-gradient(
    115deg,
    transparent 0%,
    rgba(255, 255, 255, 0.08) 24%,
    rgba(255, 255, 255, 0.44) 50%,
    rgba(255, 255, 255, 0.08) 76%,
    transparent 100%
  );
  transform: translateX(-170%) rotate(18deg);
  opacity: 0;
  pointer-events: none;
}

.home-solar__button:hover {
  transform: translateY(-2px);
  border-color: rgba(255, 255, 255, 0.3);
  filter: saturate(1.08) brightness(1.02);
  box-shadow:
    0 18px 40px rgba(16, 169, 87, 0.3),
    inset 0 1px 0 rgba(255, 255, 255, 0.3);
}

.home-solar__button:hover::before {
  opacity: 1;
  animation: home-solar-button-shine 760ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)) forwards;
}

.home-solar__button-label {
  position: relative;
  z-index: 1;
  line-height: 1;
}



.home-solar__button:hover {
  transform: translateX(2px);
  background: rgba(255, 255, 255, 0.23);
}

.home-solar__saving {
  justify-self: end;
  width: min(100%, 330px);
  margin-top: 2.4rem;
  padding: 1rem 1.15rem;
  display: grid;
  grid-template-columns: auto 1fr auto;
  align-items: center;
  gap: 0.75rem;
  border-radius: 14px;
  background: var(--color-card);
  color: var(--color-dark);
  box-shadow: var(--shadow-dark);
  animation: savingFloat 4s ease-in-out infinite;
}

.home-solar__saving > span:first-child {
  width: 42px;
  height: 42px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 12px;
  background: var(--color-secondary-soft);
  color: var(--color-secondary);
  font-weight: 950;
}

.home-solar__saving small {
  display: block;
  color: var(--color-text-muted);
  font-size: 0.76rem;
}

.home-solar__saving strong {
  display: block;
  margin-top: 0.1rem;
  color: var(--color-dark);
  font-size: 1rem;
}

.home-solar__chart {
  color: var(--color-secondary);
  font-size: 2rem;
}

@keyframes home-solar-bg-drift {
  from {
    transform: scale(1.01) translate3d(0, 0, 0);
  }

  to {
    transform: scale(1.045) translate3d(-0.8%, -0.4%, 0);
  }
}

@keyframes home-solar-button-shine {
  from {
    transform: translateX(-170%) rotate(18deg);
  }

  to {
    transform: translateX(430%) rotate(18deg);
  }
}

@keyframes savingFloat {
  0%,
  100% {
    transform: translateY(0);
  }

  50% {
    transform: translateY(-10px);
  }
}

@media (min-width: 640px) and (max-width: 1023px) {
  .home-solar {
    padding: 4.5rem 0;
  }

  .home-solar__grid {
    grid-template-columns: 1fr;
  }

  .home-solar__saving {
    justify-self: start;
    margin-top: 0.5rem;
  }
}

@media (max-width: 639px) {
  .home-solar {
    padding: 4rem 0 13rem;
  }

  .home-solar__bg {
    background:
      linear-gradient(
        180deg,
        rgba(3, 17, 31, 0.98) 0%,
        rgba(3, 17, 31, 0.9) 45%,
        rgba(3, 17, 31, 0.48) 100%
      ),
      url("https://images.unsplash.com/photo-1509391366360-2e959784a276?auto=format&fit=crop&w=900&q=82") center bottom / cover;
  }

  .home-solar__grid {
    grid-template-columns: 1fr;
  }

  .home-solar h2 {
    font-size: clamp(2rem, 10vw, 2.9rem);
  }

  .home-solar p {
    font-size: 0.96rem;
  }

  .home-solar__button {
    width: 100%;
    justify-content: space-between;
  }

  .home-solar__saving {
    position: absolute;
    left: 1rem;
    right: 1rem;
    bottom: 2rem;
    width: auto;
    margin: 0;
  }
}

@media (prefers-reduced-motion: reduce) {
  .home-solar [data-home-reveal] {
    opacity: 1;
    transform: none;
    transition: none;
  }

  .home-solar__bg,
  .home-solar__button,
  .home-solar__button::before,
  .home-solar__button-arrow,
  .home-solar__saving {
    transform: none;
    transition: none;
    animation: none;
  }

  .home-solar__button:hover,
  .home-solar__button:hover .home-solar__button-arrow {
    transform: none;
  }
}
</style>