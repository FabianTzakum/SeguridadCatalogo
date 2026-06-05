<template>
  <article class="project-process-step">
    <span class="project-process-step__number">
      {{ number }}
    </span>

    <div>
      <h3>{{ title }}</h3>
      <p>{{ text }}</p>
    </div>
  </article>
</template>

<script setup>
defineProps({
  number: {
    type: [String, Number],
    required: true
  },
  title: {
    type: String,
    required: true
  },
  text: {
    type: String,
    required: true
  }
})
</script>

<style scoped>
.project-process-step {
  position: relative;
  display: grid;
  justify-items: center;
  text-align: center;
}

.project-process-step__number {
  position: relative;
  z-index: 2;
  width: 58px;
  height: 58px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border: 1px solid var(--color-tech-border);
  border-radius: 50%;
  background: rgba(8, 32, 51, 0.92);
  color: #ffffff;
  font-size: 1.15rem;
  font-weight: 950;
  box-shadow: 0 16px 32px rgba(3, 17, 31, 0.18);
}

.project-process-step h3 {
  margin: 1rem 0 0;
  color: #ffffff;
  font-size: 0.98rem;
}

.project-process-step p {
  max-width: 155px;
  margin: 0.45rem auto 0;
  color: var(--color-white-soft);
  font-size: 0.82rem;
  line-height: 1.45;
}

@media (max-width: 767px) {
  .project-process-step {
    grid-template-columns: auto 1fr;
    justify-items: start;
    gap: 0.85rem;
    text-align: left;
  }

  .project-process-step__number {
    width: 34px;
    height: 34px;
    border: 0;
    background: var(--color-primary);
    font-size: 0.78rem;
    box-shadow: var(--shadow-blue);
  }

  .project-process-step h3 {
    margin: 0;
    color: var(--color-dark);
  }

  .project-process-step p {
    max-width: none;
    margin-inline: 0;
    color: var(--color-text-muted);
  }
}
</style>