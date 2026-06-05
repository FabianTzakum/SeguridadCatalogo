<template>
  <section class="projects-why">
    <div class="container projects-why__grid">
      <div class="projects-why__desktop-card">
        <h2>¿Por qué elegir nuestras soluciones?</h2>

        <div class="projects-why__features">
          <ProjectFeatureItem
            v-for="item in whyFeatures"
            :key="item.title"
            :icon="item.icon"
            :title="item.title"
            :text="item.text"
          />
        </div>
      </div>

      <div class="projects-why__mobile-card">
        <h2>Tecnología que marca la diferencia</h2>

        <div class="projects-why__features">
          <ProjectFeatureItem
            v-for="item in mobileFeatureItems"
            :key="item.title"
            :icon="item.icon"
            :title="item.title"
            :text="item.text"
          />
        </div>
      </div>
    </div>
  </section>
</template>

<script setup>
import ProjectFeatureItem from "@/modules/projects/components/ProjectFeatureItem.vue"

import {
  mobileFeatureItems,
  whyFeatures
} from "@/modules/projects/data/projects.mock"
</script>

<style scoped>
.projects-why {
  padding: 1.2rem 0;
  background: #ffffff;
}

.projects-why__grid {
  display: grid;
  grid-template-columns: minmax(280px, 0.48fr) minmax(0, 1fr);
  gap: 1.35rem;
}

.projects-why__desktop-card,
.projects-why__mobile-card {
  padding: 1.6rem;
  border-radius: 18px;
}

.projects-why__desktop-card {
  background:
    radial-gradient(circle at top right, rgba(29, 102, 255, 0.08), transparent 38%),
    #f6f9ff;
}

.projects-why__mobile-card {
  display: none;
}

.projects-why h2 {
  max-width: 380px;
  margin: 0;
  color: #071a3d;
  font-size: 1.6rem;
  line-height: 1.16;
  letter-spacing: -0.04em;
}

.projects-why h2::after {
  content: "";
  width: 52px;
  height: 3px;
  display: block;
  margin-top: 1rem;
  border-radius: 999px;
  background: #1d66ff;
}

.projects-why__features {
  display: grid;
  gap: 1.1rem;
  margin-top: 1.5rem;
}

@media (min-width: 768px) and (max-width: 1180px) {
  .projects-why__grid {
    grid-template-columns: 1fr;
  }

  .projects-why__desktop-card {
    display: block;
  }
}

@media (max-width: 767px) {
  .projects-why {
    padding: 1rem 0;
  }

  .projects-why__grid {
    width: min(100% - 2rem, var(--container-max-width));
    grid-template-columns: 1fr;
  }

  .projects-why__desktop-card {
    display: none;
  }

  .projects-why__mobile-card {
    display: block;
    padding: 1.5rem;
    border-radius: 18px;
    background:
      radial-gradient(circle at top right, rgba(29, 102, 255, 0.24), transparent 38%),
      #06152e;
    color: #ffffff;
  }

  .projects-why h2 {
    color: #ffffff;
    font-size: 1.75rem;
  }

  .projects-why h2::after {
    display: none;
  }

  .projects-why__features {
    gap: 1.5rem;
    margin-top: 1.8rem;
  }
}
</style>