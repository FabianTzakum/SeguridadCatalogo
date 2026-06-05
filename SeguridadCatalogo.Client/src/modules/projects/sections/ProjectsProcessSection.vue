<template>
  <section ref="scope" class="projects-process">
    <div class="container">
      <div class="projects-process__card" data-projects-reveal>
        <div class="projects-process__content">
          <span data-projects-reveal>Proceso de trabajo</span>

          <h2 data-projects-reveal>
            Así llevamos tu proyecto de seguridad
          </h2>
        </div>

        <div class="projects-process__steps">
          <ProjectProcessStep
            v-for="(item, index) in processSteps"
            :key="item.title"
            :number="index + 1"
            :title="item.title"
            :text="item.text"
            data-projects-reveal
          />
        </div>
      </div>

      <div class="projects-process__mobile-card" data-projects-reveal>
        <h2 data-projects-reveal>¿Cómo implementamos tu proyecto?</h2>

        <div class="projects-process__mobile-steps">
          <ProjectProcessStep
            v-for="(item, index) in processSteps"
            :key="item.title"
            :number="index + 1"
            :title="item.title"
            :text="item.text"
            data-projects-reveal
          />
        </div>
      </div>
    </div>
  </section>
</template>

<script setup>
import { useProjectsReveal } from "@/modules/projects/composables/useProjectsReveal"

import ProjectProcessStep from "@/modules/projects/components/ProjectProcessStep.vue"
import { processSteps } from "@/modules/projects/data/projects.mock"

const { scope } = useProjectsReveal({
  stagger: 80,
  rootMargin: "0px 0px -12% 0px"
})
</script>

<style scoped>
.projects-process {
  padding: 1.2rem 0;
  background: #ffffff;
}

/* Motion layer only */
.projects-process [data-projects-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.projects-process [data-projects-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.projects-process__card {
  position: relative;
  overflow: hidden;
  padding: 2.4rem 2rem;
  display: grid;
  grid-template-columns: 290px minmax(0, 1fr);
  gap: 2rem;
  align-items: center;
  border-radius: 18px;
  background:
    linear-gradient(90deg, rgba(4, 16, 38, 0.98), rgba(4, 16, 38, 0.86)),
    url("https://images.unsplash.com/photo-1557597774-9d273605dfa9?auto=format&fit=crop&w=1500&q=82") center / cover;
  color: #ffffff;
}

.projects-process__content span {
  color: #7ab6ff;
  font-size: 0.76rem;
  font-weight: 950;
  letter-spacing: 0.08em;
  text-transform: uppercase;
}

.projects-process__content h2 {
  margin: 0.8rem 0 0;
  color: #ffffff;
  font-size: 2rem;
  line-height: 1.15;
  letter-spacing: -0.045em;
}

.projects-process__steps {
  position: relative;
  display: grid;
  grid-template-columns: repeat(5, minmax(0, 1fr));
  gap: 1rem;
}

.projects-process__steps::before {
  content: "";
  position: absolute;
  left: 8%;
  right: 8%;
  top: 29px;
  height: 1px;
  background: rgba(122, 214, 255, 0.38);
  transform-origin: left;
  animation: projects-process-line-in 900ms ease both;
}

.projects-process__mobile-card {
  display: none;
}

@keyframes projects-process-line-in {
  from {
    opacity: 0;
    transform: scaleX(0);
  }

  to {
    opacity: 1;
    transform: scaleX(1);
  }
}

@media (min-width: 768px) and (max-width: 1180px) {
  .projects-process__card {
    grid-template-columns: 1fr;
  }

  .projects-process__steps {
    grid-template-columns: repeat(3, minmax(0, 1fr));
  }

  .projects-process__steps::before {
    display: none;
  }
}

@media (max-width: 767px) {
  .projects-process {
    padding: 1rem 0;
  }

  .projects-process__card {
    display: none;
  }

  .projects-process__mobile-card {
    width: min(100% - 2rem, var(--container-max-width));
    margin-inline: auto;
    padding: 1.3rem;
    display: block;
    border: 1px solid rgba(207, 216, 230, 0.95);
    border-radius: 18px;
    background:
      radial-gradient(circle at bottom right, rgba(29, 102, 255, 0.08), transparent 38%),
      #ffffff;
    box-shadow: 0 18px 40px rgba(15, 23, 42, 0.045);
  }

  .projects-process__mobile-card h2 {
    margin: 0;
    color: #071a3d;
    font-size: 1.45rem;
    line-height: 1.16;
    letter-spacing: -0.04em;
  }

  .projects-process__mobile-steps {
    position: relative;
    display: grid;
    gap: 1.15rem;
    margin-top: 1.4rem;
  }

  .projects-process__mobile-steps::before {
    content: "";
    position: absolute;
    left: 15px;
    top: 18px;
    bottom: 20px;
    width: 2px;
    background: rgba(29, 102, 255, 0.2);
    transform-origin: top;
    animation: projects-process-mobile-line-in 900ms ease both;
  }
}

@keyframes projects-process-mobile-line-in {
  from {
    opacity: 0;
    transform: scaleY(0);
  }

  to {
    opacity: 1;
    transform: scaleY(1);
  }
}

@media (prefers-reduced-motion: reduce) {
  .projects-process [data-projects-reveal],
  .projects-process__steps::before,
  .projects-process__mobile-steps::before {
    opacity: 1;
    transform: none;
    transition: none;
    animation: none;
  }
}
</style>