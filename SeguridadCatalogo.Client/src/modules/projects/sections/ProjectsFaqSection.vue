<template>
  <section class="projects-faq">
    <div class="container">
      <h2>Preguntas frecuentes</h2>

      <div class="projects-faq__grid">
        <ProjectFaqItem
          v-for="item in projectFaqs"
          :key="item.question"
          :question="item.question"
          :answer="item.answer"
        />
      </div>
    </div>
  </section>
</template>

<script setup>
import ProjectFaqItem from "@/modules/projects/components/ProjectFaqItem.vue"
import { projectFaqs } from "@/modules/projects/data/projects.mock"
</script>

<style scoped>
.projects-faq {
  padding: 1rem 0 4rem;
  background: #ffffff;
}

.projects-faq h2 {
  margin: 0 0 1.3rem;
  color: #071a3d;
  font-size: 1.65rem;
  letter-spacing: -0.04em;
}

.projects-faq__grid {
  display: grid;
  grid-template-columns: repeat(5, minmax(0, 1fr));
  gap: 0.8rem;
}

@media (min-width: 768px) and (max-width: 1180px) {
  .projects-faq__grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 767px) {
  .projects-faq {
    padding: 1rem 0 3rem;
  }

  .projects-faq .container {
    width: min(100% - 2rem, var(--container-max-width));
  }

  .projects-faq h2 {
    font-size: 1.45rem;
  }

  .projects-faq__grid {
    grid-template-columns: 1fr;
  }
}
</style>