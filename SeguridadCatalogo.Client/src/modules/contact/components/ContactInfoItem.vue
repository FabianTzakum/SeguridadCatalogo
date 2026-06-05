<template>
  <component
    :is="tagName"
    class="contact-info-item"
    :class="{
      'contact-info-item--static': !item.href,
      'contact-info-item--email': item.icon === 'mail',
      'contact-info-item--schedule': item.title.toLowerCase().includes('horario')
    }"
    v-bind="linkAttrs"
  >
    <span class="contact-info-item__icon">
      <UiIcon :name="item.icon" :size="23" />
    </span>

    <span class="contact-info-item__content">
      <strong>{{ item.title }}</strong>
      <small>{{ item.text }}</small>
    </span>

    <span
      v-if="item.href"
      class="contact-info-item__arrow"
    >
      <UiIcon name="chevronRight" :size="22" />
    </span>
  </component>
</template>

<script setup>
import { computed } from "vue"
import UiIcon from "@/ui/primitives/UiIcon.vue"

const props = defineProps({
  item: {
    type: Object,
    required: true
  }
})

const tagName = computed(() => {
  return props.item.href ? "a" : "article"
})

const linkAttrs = computed(() => {
  if (!props.item.href) {
    return {}
  }

  const isExternal = String(props.item.href).startsWith("http")

  return {
    href: props.item.href,
    target: isExternal ? "_blank" : undefined,
    rel: isExternal ? "noopener noreferrer" : undefined
  }
})
</script>

<style scoped>
.contact-info-item {
  min-width: 0;
  padding: 1rem;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr) auto;
  gap: 0.85rem;
  align-items: center;
  border-right: 1px solid var(--color-border-soft);
  color: var(--color-dark);
  transition:
    background var(--transition-base),
    color var(--transition-base);
}

.contact-info-item:last-child {
  border-right: 0;
}

.contact-info-item:not(.contact-info-item--static):hover {
  background: var(--color-primary-subtle);
}

.contact-info-item__icon {
  width: 48px;
  height: 48px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
  border-radius: 50%;
  background: var(--color-primary);
  color: #ffffff;
  box-shadow: var(--shadow-blue);
}

.contact-info-item__content {
  min-width: 0;
  display: grid;
  gap: 0.22rem;
}

.contact-info-item__content strong {
  color: var(--color-dark);
  font-size: 0.88rem;
  font-weight: 950;
  line-height: 1.15;
}

.contact-info-item__content small {
  max-width: 100%;
  white-space: pre-line;
  color: var(--color-text);
  font-size: 0.82rem;
  line-height: 1.38;
  overflow-wrap: anywhere;
  word-break: normal;
}

.contact-info-item--email .contact-info-item__content small {
  font-size: 0.78rem;
  line-height: 1.35;
}

.contact-info-item__arrow {
  display: none;
  color: var(--color-text-muted);
}

.contact-info-item--static {
  cursor: default;
}

@media (min-width: 1181px) {
  .contact-info-item {
    min-height: 96px;
  }

  .contact-info-item--email {
    padding-inline: 1.15rem;
  }

  .contact-info-item--schedule .contact-info-item__content small {
    font-size: 0.8rem;
    line-height: 1.45;
  }
}

@media (max-width: 767px) {
  .contact-info-item {
    min-height: 76px;
    padding: 0.9rem 1rem;
    border-right: 0;
    border-bottom: 1px solid var(--color-border-soft);
    background: var(--color-card);
  }

  .contact-info-item:last-child {
    border-bottom: 0;
  }

  .contact-info-item:not(.contact-info-item--static):hover {
    background: var(--color-card);
  }

  .contact-info-item__icon {
    width: 44px;
    height: 44px;
  }

  .contact-info-item__arrow {
    display: inline-flex;
  }

  .contact-info-item--email .contact-info-item__content small {
    font-size: 0.82rem;
  }
}

@media (prefers-reduced-motion: reduce) {
  .contact-info-item {
    transition: none;
  }
}
</style>