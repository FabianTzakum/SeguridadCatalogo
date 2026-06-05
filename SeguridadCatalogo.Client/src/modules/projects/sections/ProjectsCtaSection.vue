<template>
  <section class="projects-cta">
    <div class="container">
      <div class="projects-cta__card">
        <div>
          <span>¿Tienes un proyecto en mente?</span>

          <h2>
            Hablemos de cómo podemos llevar seguridad a tu espacio
          </h2>

          <p>
            Solicita una asesoría gratuita y recibe una propuesta personalizada
            sin compromiso.
          </p>
        </div>

        <div class="projects-cta__actions">
          <a class="projects-cta__primary" href="#contacto">
            Cotizar mi proyecto
            <span>→</span>
          </a>

          <a class="projects-cta__secondary" href="https://wa.me/521234567890">
            Hablar por WhatsApp
            <span>⊙</span>
          </a>
        </div>
      </div>

      <div class="projects-cta__mobile-image">
        <p>
          Protegemos espacios. Generamos confianza. Creamos tranquilidad.
        </p>

        <span>SI</span>
      </div>
    </div>
  </section>
</template>

<style scoped>
.projects-cta {
  padding: 1.2rem 0 4rem;
  background: #ffffff;
}

.projects-cta__card {
  padding: 2rem;
  display: grid;
  grid-template-columns: minmax(0, 0.9fr) minmax(360px, 0.7fr);
  gap: 2rem;
  align-items: center;
  border-radius: 18px;
  background:
    radial-gradient(circle at right, rgba(29, 102, 255, 0.22), transparent 32%),
    #06152e;
  color: #ffffff;
}

.projects-cta__card span {
  color: rgba(255, 255, 255, 0.64);
  font-size: 0.75rem;
  font-weight: 950;
  letter-spacing: 0.08em;
  text-transform: uppercase;
}

.projects-cta h2 {
  max-width: 540px;
  margin: 0.65rem 0 0;
  color: #ffffff;
  font-size: 2rem;
  line-height: 1.15;
  letter-spacing: -0.045em;
}

.projects-cta p {
  max-width: 450px;
  margin: 0.85rem 0 0;
  color: rgba(255, 255, 255, 0.76);
  line-height: 1.6;
}

.projects-cta__actions {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1rem;
}

.projects-cta__primary,
.projects-cta__secondary {
  min-height: 58px;
  padding: 0 1.3rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.65rem;
  border-radius: 9px;
  font-weight: 950;
}

.projects-cta__primary {
  background: #1d66ff;
  color: #ffffff;
}

.projects-cta__secondary {
  border: 1px solid rgba(255, 255, 255, 0.35);
  color: #ffffff;
}

.projects-cta__mobile-image {
  display: none;
}

@media (min-width: 768px) and (max-width: 1180px) {
  .projects-cta__card {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 767px) {
  .projects-cta {
    padding: 1rem 0;
  }

  .projects-cta__card {
    width: min(100% - 2rem, var(--container-max-width));
    margin-inline: auto;
    padding: 1.5rem;
    grid-template-columns: 1fr;
    border-radius: 18px;
    background: #ffffff;
    color: #071a3d;
    box-shadow: 0 18px 40px rgba(15, 23, 42, 0.045);
  }

  .projects-cta__card span {
    display: none;
  }

  .projects-cta h2 {
    color: #071a3d;
    font-size: 1.75rem;
  }

  .projects-cta p {
    color: #42577c;
  }

  .projects-cta__actions {
    grid-template-columns: 1fr;
  }

  .projects-cta__primary,
  .projects-cta__secondary {
    min-height: 54px;
    border-radius: 12px;
  }

  .projects-cta__secondary {
    border-color: rgba(207, 216, 230, 0.95);
    color: #1d66ff;
  }

  .projects-cta__mobile-image {
    width: min(100% - 2rem, var(--container-max-width));
    min-height: 260px;
    margin: 1rem auto 0;
    padding: 1.4rem;
    display: flex;
    align-items: flex-end;
    justify-content: space-between;
    border-radius: 18px;
    background:
      linear-gradient(180deg, rgba(4, 16, 38, 0.4), rgba(4, 16, 38, 0.95)),
      url("https://images.unsplash.com/photo-1557597774-9d273605dfa9?auto=format&fit=crop&w=900&q=82") center / cover;
    color: #ffffff;
  }

  .projects-cta__mobile-image p {
    max-width: 230px;
    margin: 0;
    color: #ffffff;
    font-size: 1.35rem;
    line-height: 1.35;
  }

  .projects-cta__mobile-image span {
    width: 42px;
    height: 42px;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    border: 2px solid #ffffff;
    border-radius: 12px;
    font-weight: 950;
  }
}
</style>