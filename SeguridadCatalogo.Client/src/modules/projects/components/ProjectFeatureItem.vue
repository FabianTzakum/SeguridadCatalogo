<template>
  <article class="project-feature-item">
    <span>
      <UiIcon :name="icon" :size="28" />
    </span>

    <div>
      <h3>{{ title }}</h3>
      <p>{{ text }}</p>
    </div>
  </article>
</template>

<script setup>
import UiIcon from "@/ui/primitives/UiIcon.vue"

defineProps({
  icon: {
    type: String,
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
.project-feature-item {
  display: grid;
  grid-template-columns: auto 1fr;
  gap: 0.9rem;
  align-items: start;
}

.project-feature-item span {
  width: 44px;
  height: 44px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  color: #1d66ff;
}

.project-feature-item h3 {
  margin: 0;
  color: #071a3d;
  font-size: 0.96rem;
  font-weight: 950;
}

.project-feature-item p {
  margin: 0.35rem 0 0;
  color: #42577c;
  font-size: 0.82rem;
  line-height: 1.45;
}

@media (max-width: 767px) {
  .project-feature-item {
    gap: 1rem;
  }

  .project-feature-item span {
    width: 56px;
    height: 56px;
    border-radius: 50%;
    background: rgba(29, 102, 255, 0.1);
  }

  .project-feature-item h3 {
    color: #ffffff;
  }

  .project-feature-item p {
    color: rgba(255, 255, 255, 0.72);
    font-size: 0.86rem;
  }
}
</style>