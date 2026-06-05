<template>
  <article class="project-card">
    <div class="project-card__media">
      <img :src="project.image" :alt="project.title" />

      <span class="project-card__badge">
        {{ project.badge }}
      </span>
    </div>

    <div class="project-card__body">
      <span class="project-card__category">
        {{ project.desktopTitle || project.badge }}
      </span>

      <h3>{{ project.title }}</h3>

      <p>
        {{ project.desktopText || project.text }}
      </p>

      <div class="project-card__specs">
        <span
          v-for="item in project.specs"
          :key="item.label"
        >
          <UiIcon :name="item.icon" :size="17" />
          {{ item.label }}
        </span>
      </div>

      <!-- <div class="project-card__results">
        <article
          v-for="item in project.results"
          :key="item.value"
        >
          <strong>{{ item.value }}</strong>
          <span>{{ item.label }}</span>
        </article>
      </div> -->
    </div>
  </article>
</template>

<script setup>
import UiIcon from "@/ui/primitives/UiIcon.vue"

defineProps({
  project: {
    type: Object,
    required: true
  }
})
</script>

<style scoped>
.project-card {
  overflow: hidden;
  border: 1px solid var(--color-border-soft);
  border-radius: 18px;
  background: var(--color-card);
  box-shadow: var(--shadow-sm);
  transition:
    transform var(--transition-base),
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.project-card:hover {
  transform: translateY(-5px);
  border-color: var(--color-primary-border);
  box-shadow: var(--shadow-md);
}

.project-card__media {
  position: relative;
  height: 220px;
  overflow: hidden;
  background: var(--color-surface-soft);
}

.project-card__media::before {
  content: "";
  position: absolute;
  inset: 0;
  z-index: 1;
  background:
    linear-gradient(180deg, transparent 38%, rgba(3, 17, 31, 0.72)),
    radial-gradient(circle at top right, var(--color-tech-soft), transparent 34%);
}

.project-card__media img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition: transform var(--transition-slow);
}

.project-card:hover .project-card__media img {
  transform: scale(1.055);
}

.project-card__badge {
  position: absolute;
  left: 1rem;
  bottom: 1rem;
  z-index: 2;
  min-height: 30px;
  padding: 0 0.75rem;
  display: inline-flex;
  align-items: center;
  border-radius: var(--radius-pill);
  background: var(--color-primary);
  color: #ffffff;
  font-size: 0.75rem;
  font-weight: 950;
}

.project-card__body {
  padding: 1.15rem;
}

.project-card__category {
  display: inline-flex;
  color: var(--color-primary);
  font-size: 0.72rem;
  font-weight: 950;
  letter-spacing: 0.055em;
  text-transform: uppercase;
}

.project-card h3 {
  margin: 0.5rem 0 0;
  color: var(--color-dark);
  font-size: 1.12rem;
  line-height: 1.15;
  letter-spacing: -0.035em;
}

.project-card p {
  margin: 0.55rem 0 0;
  color: var(--color-text-muted);
  font-size: 0.88rem;
  line-height: 1.55;
}

.project-card__specs {
  display: flex;
  flex-wrap: wrap;
  gap: 0.45rem;
  margin-top: 1rem;
}

.project-card__specs span {
  min-height: 30px;
  padding: 0 0.65rem;
  display: inline-flex;
  align-items: center;
  gap: 0.35rem;
  border-radius: var(--radius-pill);
  background: var(--color-primary-soft);
  color: var(--color-primary);
  font-size: 0.72rem;
  font-weight: 850;
}

.project-card__results {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 0.65rem;
  margin-top: 1rem;
}

.project-card__results article {
  padding: 0.75rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 12px;
  background: var(--color-surface);
}

.project-card__results strong {
  display: block;
  color: var(--color-secondary);
  font-size: 1.05rem;
  font-weight: 950;
  line-height: 1;
}

.project-card__results span {
  display: block;
  margin-top: 0.25rem;
  color: var(--color-text-muted);
  font-size: 0.72rem;
  line-height: 1.2;
}

@media (min-width: 768px) and (max-width: 1180px) {
  .project-card__media {
    height: 200px;
  }
}

@media (max-width: 767px) {
  .project-card {
    border-radius: 18px;
  }

  .project-card__media {
    height: 190px;
  }

  .project-card__body {
    padding: 1rem;
  }

  .project-card h3 {
    font-size: 1.02rem;
  }

  .project-card p {
    font-size: 0.84rem;
  }
}

@media (prefers-reduced-motion: reduce) {
  .project-card,
  .project-card__media img {
    transition: none;
  }

  .project-card:hover {
    transform: none;
  }

  .project-card:hover .project-card__media img {
    transform: none;
  }
}
</style>