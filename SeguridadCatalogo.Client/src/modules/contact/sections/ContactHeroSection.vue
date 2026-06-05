<template>
  <section ref="scope" class="contact-hero">
    <div class="contact-hero__split contact-hero__split--dark">
      <div class="contact-hero__bg"></div>

      <div class="contact-hero__content">
        <span class="contact-hero__eyebrow" data-contact-reveal>
          {{ contactHero.eyebrow }}
        </span>

        <h1 data-contact-reveal>
          Hablemos de tu
          <span>seguridad y energía</span>
          inteligente
        </h1>

        <div class="contact-hero__line" data-contact-reveal></div>

        <p data-contact-reveal>
          {{ contactHero.text }}
        </p>

        <div class="contact-hero__benefits">
          <article
            v-for="item in contactHero.benefits"
            :key="item.title"
            data-contact-reveal
          >
            <span>
              <UiIcon :name="item.icon" :size="22" />
            </span>

            <div>
              <strong>{{ item.title }}</strong>
              <small>{{ item.text }}</small>
            </div>
          </article>
        </div>
      </div>
    </div>

    <div class="contact-hero__split contact-hero__split--light">
      <div class="contact-hero__form-wrap" data-contact-reveal>
        <ContactFormCard />
      </div>
    </div>
  </section>
</template>

<script setup>
import { useContactReveal } from "@/modules/contact/composables/useContactReveal"

import UiIcon from "@/ui/primitives/UiIcon.vue"
import ContactFormCard from "@/modules/contact/components/ContactFormCard.vue"
import { contactHero } from "@/modules/contact/data/contact.static"

const { scope } = useContactReveal({
  stagger: 95,
  rootMargin: "0px 0px -8% 0px"
})
</script>

<style scoped>
.contact-hero {
  display: grid;
  grid-template-columns: 0.95fr 1.05fr;
  min-height: 720px;
  background: var(--color-surface);
}

.contact-hero [data-contact-reveal] {
  opacity: 0;
  transform: translateY(20px);
  transition:
    opacity 640ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 640ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.contact-hero [data-contact-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.contact-hero__split {
  position: relative;
  min-width: 0;
}

.contact-hero__split--dark {
  overflow: hidden;
  background: var(--color-brand-900);
}

.contact-hero__split--light {
  display: grid;
  align-items: center;
  padding: 3rem clamp(2rem, 6vw, 6rem);
  background:
    radial-gradient(circle at top right, var(--color-primary-subtle), transparent 30%),
    var(--color-surface);
}

.contact-hero__bg {
  position: absolute;
  inset: 0;
  background:
    linear-gradient(
      90deg,
      rgba(3, 17, 31, 0.98) 0%,
      rgba(3, 17, 31, 0.86) 48%,
      rgba(3, 17, 31, 0.55) 100%
    ),
    url("https://images.unsplash.com/photo-1600607687920-4e2a09cf159d?auto=format&fit=crop&w=1400&q=82") center / cover;
}

.contact-hero__content {
  position: relative;
  z-index: 2;
  width: min(100% - 4rem, 560px);
  margin-left: auto;
  padding: 5rem 0;
  color: #ffffff;
}

.contact-hero__eyebrow {
  display: inline-flex;
  color: var(--color-primary);
  font-size: 0.78rem;
  font-weight: 950;
  letter-spacing: 0.08em;
  text-transform: uppercase;
}

.contact-hero h1 {
  margin: 0.8rem 0 0;
  color: #ffffff;
  font-size: clamp(2.8rem, 5.4vw, 5rem);
  line-height: 0.98;
  letter-spacing: -0.065em;
}

.contact-hero h1 span {
  color: var(--color-primary);
}

.contact-hero__line {
  width: 58px;
  height: 3px;
  margin: 1.35rem 0 0;
  border-radius: var(--radius-pill);
  background: var(--color-primary);
  transform-origin: left;
}

.contact-hero__line.is-visible {
  animation: contact-line-in 760ms ease both;
}

.contact-hero p {
  max-width: 500px;
  margin: 1.2rem 0 0;
  color: var(--color-white-soft);
  font-size: 1.04rem;
  line-height: 1.72;
}

.contact-hero__benefits {
  display: grid;
  gap: 0.85rem;
  margin-top: 2rem;
}

.contact-hero__benefits article {
  display: grid;
  grid-template-columns: auto 1fr;
  gap: 0.75rem;
  align-items: center;
}

.contact-hero__benefits article > span {
  width: 46px;
  height: 46px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 15px;
  background: rgba(47, 128, 237, 0.16);
  color: var(--color-primary);
}

.contact-hero__benefits strong {
  display: block;
  color: #ffffff;
  font-size: 0.92rem;
  font-weight: 950;
}

.contact-hero__benefits small {
  display: block;
  margin-top: 0.25rem;
  color: var(--color-white-soft);
  font-size: 0.82rem;
  line-height: 1.35;
}

.contact-hero__form-wrap {
  width: min(100%, 720px);
}

@keyframes contact-line-in {
  from {
    opacity: 0;
    transform: scaleX(0);
  }

  to {
    opacity: 1;
    transform: scaleX(1);
  }
}

@media (max-width: 1023px) {
  .contact-hero {
    grid-template-columns: 1fr;
  }

  .contact-hero__split--light {
    padding: 0 1rem 2.4rem;
    background: var(--color-body);
  }

  .contact-hero__content {
    width: min(100% - 2rem, var(--container-max-width));
    margin-inline: auto;
    padding: 3.2rem 0 8.8rem;
  }

  .contact-hero__form-wrap {
    width: min(100% - 1.5rem, var(--container-max-width));
    margin: -7rem auto 0;
    position: relative;
    z-index: 5;
  }
}

@media (max-width: 767px) {
  .contact-hero {
    min-height: auto;
  }

  .contact-hero__bg {
    background:
      linear-gradient(
        180deg,
        rgba(3, 17, 31, 0.88) 0%,
        rgba(3, 17, 31, 0.94) 58%,
        rgba(3, 17, 31, 0.98) 100%
      ),
      url("https://images.unsplash.com/photo-1600607687920-4e2a09cf159d?auto=format&fit=crop&w=900&q=82") center / cover;
  }

  .contact-hero__content {
    padding: 2.5rem 0 7.6rem;
  }

  .contact-hero h1 {
    max-width: 350px;
    font-size: clamp(2.35rem, 11vw, 3.35rem);
  }

  .contact-hero p {
    max-width: 340px;
    font-size: 0.98rem;
  }

  .contact-hero__benefits {
    display: none;
  }

  .contact-hero__form-wrap {
    width: min(100% - 2rem, var(--container-max-width));
    margin-top: -6rem;
  }
}

@media (prefers-reduced-motion: reduce) {
  .contact-hero [data-contact-reveal],
  .contact-hero__line.is-visible {
    opacity: 1;
    transform: none;
    transition: none;
    animation: none;
  }
}
</style>