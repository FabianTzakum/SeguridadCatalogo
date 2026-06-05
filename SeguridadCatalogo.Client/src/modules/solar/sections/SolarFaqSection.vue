<template>
  <section ref="scope" class="solar-faq">
    <div class="container">
      <div class="solar-faq__shell">
        <aside class="solar-faq__intro">
          <span class="solar-faq__eyebrow" data-solar-reveal>
            Preguntas frecuentes
          </span>

          <h2 data-solar-reveal>
            Resolvemos tus dudas sobre energía solar
          </h2>

          <p data-solar-reveal>
            Conoce lo más importante antes de instalar paneles solares en tu hogar,
            negocio o industria.
          </p>

          <div class="solar-faq__support-card" data-solar-reveal>
            <span class="solar-faq__support-icon">
              <UiIcon name="help" :size="22" />
            </span>

            <div>
              <strong>¿Necesitas asesoría?</strong>
              <p>Te ayudamos a calcular ahorro, inversión y retorno.</p>

              <a href="/contacto">
                Solicitar asesoría
                <UiIcon name="arrowRight" :size="16" />
              </a>
            </div>
          </div>
        </aside>

        <div class="solar-faq__content">
          <div
            v-for="(item, index) in faqs"
            :key="item.question"
            class="solar-faq__item-reveal"
            data-solar-reveal
          >
            <SolarFaqItem
              :question="item.question"
              :answer="item.answer"
              :index="index + 1"
            />
          </div>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup>
import { useSolarReveal } from "@/modules/solar/composables/useSolarReveal"

import UiIcon from "@/ui/primitives/UiIcon.vue"
import SolarFaqItem from "@/modules/solar/components/SolarFaqItem.vue"
import { faqs } from "@/modules/solar/data/solar.static"

const { scope } = useSolarReveal({
  stagger: 75,
  rootMargin: "0px 0px -12% 0px"
})
</script>

<style scoped>
.solar-faq {
  position: relative;
  overflow: hidden;
  overflow-anchor: none;
  padding: 5.4rem 0;
  background: #ffffff;
}

.solar-faq [data-solar-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.solar-faq [data-solar-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.solar-faq__shell {
  position: relative;
  z-index: 2;
  display: grid;
  grid-template-columns: minmax(280px, 0.78fr) minmax(0, 1.22fr);
  gap: 3rem;
  align-items: start;
  overflow-anchor: none;
}

/*
  IMPORTANTE:
  Antes estaba sticky. Eso causaba que el bloque izquierdo
  bajara/subiera cuando se abría un FAQ.
*/
.solar-faq__intro {
  position: relative;
  top: auto;
  align-self: start;
  overflow-anchor: none;
  transform: none;
}

.solar-faq__eyebrow {
  display: inline-flex;
  margin-bottom: 0.8rem;
  color: #10a957;
  font-size: 0.78rem;
  font-weight: 950;
  letter-spacing: 0.06em;
  text-transform: uppercase;
}

.solar-faq__intro h2 {
  max-width: 460px;
  margin: 0;
  color: #071a3d;
  font-size: clamp(2rem, 3.4vw, 3rem);
  line-height: 1.08;
  letter-spacing: -0.055em;
}

.solar-faq__intro p {
  max-width: 430px;
  margin: 1rem 0 0;
  color: #5f6f92;
  font-size: 1rem;
  line-height: 1.75;
}

.solar-faq__support-card {
  margin-top: 2rem;
  padding: 1.1rem;
  display: grid;
  grid-template-columns: auto 1fr;
  gap: 0.9rem;
  border: 1px solid rgba(226, 233, 244, 0.95);
  border-radius: 22px;
  background: #ffffff;
  box-shadow: 0 22px 50px rgba(15, 23, 42, 0.06);
  transition:
    transform var(--transition-base),
    box-shadow var(--transition-base);
}

.solar-faq__support-card:hover {
  transform: translateY(-3px);
  box-shadow: 0 28px 62px rgba(15, 23, 42, 0.08);
}

.solar-faq__support-icon {
  width: 46px;
  height: 46px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 16px;
  background: #f7fbff;
  color: #10a957;
  font-size: 1.15rem;
  font-weight: 950;
}

.solar-faq__support-card strong {
  display: block;
  color: #071a3d;
  font-size: 0.95rem;
  font-weight: 950;
}

.solar-faq__support-card p {
  margin: 0.3rem 0 0;
  color: #5f6f92;
  font-size: 0.84rem;
  line-height: 1.5;
}

.solar-faq__support-card a {
  width: fit-content;
  min-height: 40px;
  margin-top: 0.85rem;
  padding: 0 0.85rem;
  display: inline-flex;
  align-items: center;
  gap: 0.45rem;
  border-radius: 12px;
  background: #10a957;
  color: #ffffff;
  font-size: 0.78rem;
  font-weight: 950;
}

.solar-faq__support-card a svg {
  flex: 0 0 auto;
  transition: transform var(--transition-base);
}

.solar-faq__support-card a:hover svg {
  transform: translateX(3px);
}

.solar-faq__content {
  display: grid;
  gap: 0.9rem;
  overflow-anchor: none;
}

.solar-faq__item-reveal {
  min-width: 0;
  overflow-anchor: none;
}

.solar-faq__item-reveal > * {
  transition:
    box-shadow var(--transition-base),
    border-color var(--transition-base);
}

.solar-faq__item-reveal > *:hover {
  transform: none;
}

@media (max-width: 1023px) {
  .solar-faq__shell {
    grid-template-columns: 1fr;
    gap: 2rem;
  }

  .solar-faq__intro {
    position: relative;
    top: auto;
  }
}

@media (max-width: 639px) {
  .solar-faq {
    padding: 3.8rem 0;
  }

  .solar-faq__shell {
    gap: 1.6rem;
  }

  .solar-faq__intro {
    text-align: left;
  }

  .solar-faq__eyebrow {
    margin-bottom: 0.65rem;
    font-size: 0.72rem;
  }

  .solar-faq__intro h2 {
    max-width: 340px;
    font-size: clamp(1.75rem, 8.5vw, 2.35rem);
    line-height: 1.1;
  }

  .solar-faq__intro > p {
    max-width: 340px;
    margin-top: 0.9rem;
    font-size: 0.92rem;
    line-height: 1.7;
  }

  .solar-faq__support-card {
    margin-top: 1.35rem;
    padding: 1rem;
    border-radius: 20px;
  }

  .solar-faq__support-card:hover {
    transform: none;
  }

  .solar-faq__support-icon {
    width: 42px;
    height: 42px;
    border-radius: 14px;
  }

  .solar-faq__support-card a {
    min-height: 46px;
    border-radius: 14px;
  }

  .solar-faq__content {
    gap: 0.75rem;
  }
}

@media (max-width: 380px) {
  .solar-faq__intro h2 {
    font-size: 1.72rem;
  }

  .solar-faq__support-card {
    grid-template-columns: 1fr;
  }

  .solar-faq__support-icon {
    width: 40px;
    height: 40px;
  }
}

@media (prefers-reduced-motion: reduce) {
  .solar-faq [data-solar-reveal],
  .solar-faq__support-card,
  .solar-faq__support-card a svg,
  .solar-faq__item-reveal > * {
    opacity: 1;
    transform: none;
    transition: none;
  }

  .solar-faq__support-card:hover,
  .solar-faq__support-card a:hover svg {
    transform: none;
  }
}
</style>