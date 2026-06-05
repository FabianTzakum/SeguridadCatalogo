<template>
  <section ref="scope" class="projects-hero">
    <div class="projects-hero__bg"></div>

    <div class="container projects-hero__grid">
      <div class="projects-hero__content">
        <span class="projects-hero__eyebrow" data-projects-reveal>
          Proyectos realizados
        </span>

        <h1 data-projects-reveal>
          Instalaciones reales con
          <span>seguridad profesional</span>
        </h1>

        <p data-projects-reveal>
          Conoce proyectos donde integramos videovigilancia, monitoreo y soluciones
          técnicas para hogares, negocios e instituciones.
        </p>
      </div>

      <!-- <div class="projects-hero__camera" aria-hidden="true"></div> -->
    </div>
  </section>
</template>

<script setup>
import { useProjectsReveal } from "@/modules/projects/composables/useProjectsReveal"

const { scope } = useProjectsReveal({
  stagger: 110,
  rootMargin: "0px 0px -8% 0px"
})
</script>

<style scoped>
.projects-hero {
  position: relative;
  overflow: hidden;
  min-height: 470px;
  background: var(--color-brand-900);
}

.projects-hero [data-projects-reveal] {
  opacity: 0;
  transform: translateY(22px);
  transition:
    opacity 680ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 680ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.projects-hero [data-projects-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.projects-hero__bg {
  position: absolute;
  inset: 0;
  background:
    linear-gradient(
      105deg,
      rgba(3, 17, 31, 0.98) 0%,
      rgba(3, 17, 31, 0.86) 42%,
      rgba(3, 17, 31, 0.28) 100%
    ),
    url("https://images.unsplash.com/photo-1600585154340-be6161a56a0c?auto=format&fit=crop&w=1500&q=82") right center / cover;
}

.projects-hero__bg::after {
  content: "";
  position: absolute;
  inset: auto 0 0;
  height: 150px;
  background:
    linear-gradient(
      180deg,
      transparent 0%,
      rgba(3, 17, 31, 0.68) 58%,
      rgba(3, 17, 31, 0.92) 100%
    );
}

.projects-hero__grid {
  position: relative;
  z-index: 2;
  min-height: 470px;
  display: grid;
  grid-template-columns: minmax(0, 0.72fr) minmax(280px, 0.48fr);
  gap: 2rem;
  align-items: center;
}

.projects-hero__content {
  max-width: 720px;
  color: #ffffff;
}

.projects-hero__eyebrow {
  display: inline-flex;
  margin-bottom: 0.8rem;
  color: var(--color-primary);
  font-size: 0.78rem;
  font-weight: 950;
  letter-spacing: 0.06em;
  text-transform: uppercase;
}

.projects-hero h1 {
  margin: 0;
  color: #ffffff;
  font-size: clamp(2.75rem, 5.4vw, 5rem);
  line-height: 0.98;
  letter-spacing: -0.065em;
}

.projects-hero h1 span {
  color: var(--color-primary);
}

.projects-hero p {
  max-width: 570px;
  margin: 1.15rem 0 0;
  color: var(--color-white-soft);
  font-size: 1.05rem;
  line-height: 1.7;
}

.projects-hero__camera {
  position: relative;
  width: 250px;
  height: 250px;
  justify-self: center;
  border-radius: 50%;
  background:
    radial-gradient(
      circle at center,
      var(--color-brand-950) 0 20%,
      var(--color-dark-soft) 21% 34%,
      var(--color-surface) 35% 64%,
      var(--color-border-strong) 65%
    );
  filter: drop-shadow(0 24px 34px rgba(0, 0, 0, 0.28));
}

@media (min-width: 768px) and (max-width: 1180px) {
  .projects-hero {
    min-height: 430px;
  }

  .projects-hero__grid {
    min-height: 430px;
    grid-template-columns: 1fr;
    padding-block: 4rem;
  }

  .projects-hero__camera {
    display: none;
  }

  .projects-hero__bg {
    background:
      linear-gradient(
        105deg,
        rgba(3, 17, 31, 0.96) 0%,
        rgba(3, 17, 31, 0.82) 54%,
        rgba(3, 17, 31, 0.45) 100%
      ),
      url("https://images.unsplash.com/photo-1600585154340-be6161a56a0c?auto=format&fit=crop&w=1500&q=82") right center / cover;
  }
}

@media (max-width: 767px) {
  .projects-hero {
    min-height: 430px;
    border-radius: 0 0 28px 28px;
  }

  .projects-hero__bg {
    background:
      linear-gradient(
        180deg,
        rgba(3, 17, 31, 0.9) 0%,
        rgba(3, 17, 31, 0.88) 48%,
        rgba(3, 17, 31, 0.96) 100%
      ),
      url("https://images.unsplash.com/photo-1557597774-9d273605dfa9?auto=format&fit=crop&w=900&q=82") center / cover;
  }

  .projects-hero__bg::after {
    height: 140px;
    background:
      linear-gradient(
        180deg,
        transparent 0%,
        rgba(3, 17, 31, 0.78) 55%,
        rgba(3, 17, 31, 0.96) 100%
      );
  }

  .projects-hero__grid {
    min-height: 430px;
    grid-template-columns: 1fr;
    align-items: end;
    padding-block: 3.2rem 5.2rem;
  }

  .projects-hero__content {
    max-width: 100%;
  }

  .projects-hero__eyebrow {
    margin-bottom: 0.7rem;
    font-size: 0.72rem;
  }

  .projects-hero h1 {
    max-width: 360px;
    font-size: clamp(2.05rem, 9.5vw, 2.85rem);
    line-height: 1;
  }

  .projects-hero p {
    max-width: 335px;
    margin-top: 0.9rem;
    font-size: 0.92rem;
    line-height: 1.58;
  }

  .projects-hero__camera {
    display: none;
  }
}

@media (max-width: 380px) {
  .projects-hero h1 {
    font-size: 1.95rem;
  }

  .projects-hero p {
    font-size: 0.87rem;
  }
}

@media (prefers-reduced-motion: reduce) {
  .projects-hero [data-projects-reveal] {
    opacity: 1;
    transform: none;
    transition: none;
  }
}
</style>