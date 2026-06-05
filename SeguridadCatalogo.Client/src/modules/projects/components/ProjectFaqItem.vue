<template>
  <article class="project-faq-item">
    <button type="button" @click="open = !open">
      <span>{{ question }}</span>
      <strong>{{ open ? "−" : "+" }}</strong>
    </button>

    <p v-if="open">
      {{ answer }}
    </p>
  </article>
</template>

<script setup>
import { ref } from "vue"

defineProps({
  question: {
    type: String,
    required: true
  },
  answer: {
    type: String,
    required: true
  }
})

const open = ref(false)
</script>

<style scoped>
.project-faq-item {
  border: 1px solid rgba(207, 216, 230, 0.95);
  border-radius: 12px;
  background: #ffffff;
}

.project-faq-item button {
  width: 100%;
  min-height: 54px;
  padding: 0 1rem;
  display: grid;
  grid-template-columns: 1fr auto;
  gap: 1rem;
  align-items: center;
  border: 0;
  background: transparent;
  color: #071a3d;
  text-align: left;
  font-weight: 850;
}

.project-faq-item strong {
  color: #42577c;
}

.project-faq-item p {
  margin: 0;
  padding: 0 1rem 1rem;
  color: #42577c;
  font-size: 0.88rem;
  line-height: 1.6;
}
</style>