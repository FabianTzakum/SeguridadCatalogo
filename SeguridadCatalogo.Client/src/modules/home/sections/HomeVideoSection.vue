<template>
  <section id="video-presentacion" ref="scope" class="home-video">
    <div class="home-video__ambient" aria-hidden="true"></div>

    <div class="container">
      <div class="home-video__header" data-home-reveal>
        <!-- <span class="home-video__eyebrow">
          Conoce nuestro trabajo
        </span>

        <h2>
          Soluciones instaladas con orden, precisión y visión profesional
        </h2>

        <p>
          Mira cómo una instalación bien planeada puede transformar la seguridad,
          conectividad y control de un espacio sin complicar la operación diaria.
        </p> -->
      </div>

      <div class="home-video__frame-wrap" data-home-reveal>
        <div class="home-video__frame">
          <video
            class="home-video__player"
            controls
            playsinline
            preload="metadata"
            
          >
            <!-- <source src="/storage/videos/home-video.mp4" type="video/mp4" /> -->
            Tu navegador no soporta la reproducción de video.
          </video>

          <!-- <div class="home-video__badge">
            <span class="home-video__badge-dot"></span>
            Video de presentación
          </div> -->
        </div>
      </div>

      <!-- <div class="home-video__footer" data-home-reveal>
        <div class="home-video__item">
          <strong>Instalaciones limpias</strong>
          <span>Cableado, ubicación y configuración pensados para durar.</span>
        </div>

        <div class="home-video__item">
          <strong>Equipos profesionales</strong>
          <span>Soluciones seleccionadas según el tipo de proyecto.</span>
        </div>

        <div class="home-video__item">
          <strong>Asesoría clara</strong>
          <span>Te ayudamos a elegir sin venderte cosas innecesarias.</span>
        </div>
      </div> -->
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
.home-video {
  position: relative;
  overflow: hidden;
  padding: 5rem 0;
  /* background:
    linear-gradient(180deg, #ffffff 0%, #f7faff 100%); */
}

.home-video__ambient {
  position: absolute;
  inset: 0;
  /* background:
    radial-gradient(circle at 14% 18%, rgba(47, 128, 237, 0.1), transparent 32%),
    radial-gradient(circle at 88% 12%, rgba(3, 17, 31, 0.06), transparent 28%),
    linear-gradient(180deg, rgba(255, 255, 255, 0), rgba(29, 102, 255, 0.035)); */
  pointer-events: none;
}

.home-video > .container {
  position: relative;
  z-index: 1;
}

.home-video [data-home-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.home-video [data-home-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.home-video__header {
  max-width: 760px;
  margin: 0 auto 2.2rem;
  text-align: center;
}

.home-video__eyebrow {
  display: inline-flex;
  margin-bottom: 0.8rem;
  color: var(--color-primary);
  font-size: 0.76rem;
  font-weight: 950;
  letter-spacing: 0.11em;
  text-transform: uppercase;
}

.home-video__header h2 {
  max-width: 760px;
  margin: 0 auto;
  color: var(--color-dark);
  font-size: clamp(2rem, 4.6vw, 3.6rem);
  line-height: 1;
  letter-spacing: -0.06em;
}

.home-video__header p {
  max-width: 620px;
  margin: 1rem auto 0;
  color: var(--color-text-muted);
  font-size: 1rem;
  line-height: 1.68;
}

.home-video__frame-wrap {
  position: relative;
  max-width: 980px;
  margin: 0 auto;
  padding: 0.78rem;
  border: 1px solid rgba(29, 102, 255, 0.12);
  border-radius: 30px;
  background:
    linear-gradient(180deg, rgba(255, 255, 255, 0.96), rgba(246, 249, 255, 0.94));
  box-shadow:
    0 28px 80px rgba(6, 19, 39, 0.12),
    inset 0 1px 0 rgba(255, 255, 255, 0.9);
}

.home-video__frame-wrap::before {
  content: "";
  position: absolute;
  inset: -1px;
  z-index: -1;
  border-radius: 31px;
  background:
    linear-gradient(
      135deg,
      rgba(29, 102, 255, 0.24),
      rgba(255, 255, 255, 0),
      rgba(3, 17, 31, 0.12)
    );
  opacity: 0.65;
}

.home-video__frame {
  position: relative;
  overflow: hidden;
  border-radius: 24px;
  background: var(--color-brand-900);
  aspect-ratio: 16 / 9;
}

.home-video__frame::before {
  content: "";
  position: absolute;
  inset: 0;
  z-index: 2;
  pointer-events: none;
  background:
    linear-gradient(180deg, rgba(3, 17, 31, 0.08), transparent 35%),
    radial-gradient(circle at top right, rgba(255, 255, 255, 0.18), transparent 28%);
}

.home-video__player {
  width: 100%;
  height: 100%;
  display: block;
  object-fit: cover;
  background: var(--color-brand-900);
}

.home-video__badge {
  position: absolute;
  left: 1rem;
  bottom: 1rem;
  z-index: 3;
  min-height: 34px;
  padding: 0 0.78rem;
  display: inline-flex;
  align-items: center;
  gap: 0.45rem;
  border: 1px solid rgba(255, 255, 255, 0.18);
  border-radius: 999px;
  background: rgba(3, 17, 31, 0.52);
  color: rgba(255, 255, 255, 0.92);
  font-size: 0.76rem;
  font-weight: 900;
  backdrop-filter: blur(14px);
}

.home-video__badge-dot {
  width: 7px;
  height: 7px;
  border-radius: 999px;
  background: var(--color-primary);
  box-shadow: 0 0 0 5px rgba(29, 102, 255, 0.18);
}

.home-video__footer {
  max-width: 980px;
  margin: 1rem auto 0;
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 0.9rem;
}

.home-video__item {
  min-height: 104px;
  padding: 1rem;
  display: grid;
  align-content: start;
  gap: 0.38rem;
  border: 1px solid rgba(29, 102, 255, 0.1);
  border-radius: 20px;
  background: rgba(255, 255, 255, 0.74);
  box-shadow: 0 14px 34px rgba(6, 19, 39, 0.055);
  backdrop-filter: blur(10px);
}

.home-video__item strong {
  color: var(--color-dark);
  font-size: 0.95rem;
  line-height: 1.25;
  letter-spacing: -0.025em;
}

.home-video__item span {
  color: var(--color-text-muted);
  font-size: 0.84rem;
  line-height: 1.5;
}

@media (min-width: 640px) and (max-width: 1023px) {
  .home-video {
    padding: 4.4rem 0;
  }

  .home-video__footer {
    grid-template-columns: 1fr;
  }

  .home-video__item {
    min-height: auto;
  }
}

@media (max-width: 639px) {
  .home-video {
    padding: 3.6rem 0;
  }

  .home-video__header {
    margin-bottom: 1.6rem;
    text-align: left;
  }

  .home-video__header h2 {
    font-size: clamp(2rem, 10vw, 2.75rem);
  }

  .home-video__header p {
    font-size: 0.96rem;
  }

  .home-video__frame-wrap {
    padding: 0.5rem;
    border-radius: 22px;
  }

  .home-video__frame-wrap::before {
    border-radius: 23px;
  }

  .home-video__frame {
    border-radius: 17px;
    aspect-ratio: 4 / 5;
  }

  .home-video__badge {
    left: 0.75rem;
    bottom: 0.75rem;
  }

  .home-video__footer {
    grid-template-columns: 1fr;
    margin-top: 0.85rem;
  }

  .home-video__item {
    min-height: auto;
  }
}

@media (prefers-reduced-motion: reduce) {
  .home-video [data-home-reveal] {
    opacity: 1;
    transform: none;
    transition: none;
  }
}
</style>