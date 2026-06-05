<script setup>
import { computed } from "vue"

const props = defineProps({
  as: {
    type: String,
    default: "button"
  },
  href: {
    type: String,
    default: null
  },
  to: {
    type: [String, Object],
    default: null
  },
  type: {
    type: String,
    default: "button"
  },
  variant: {
    type: String,
    default: "primary",
    validator: (value) => ["primary", "secondary", "ghost", "danger"].includes(value)
  },
  size: {
    type: String,
    default: "md",
    validator: (value) => ["sm", "md", "lg"].includes(value)
  },
  disabled: {
    type: Boolean,
    default: false
  }
})

const isExternalHref = computed(() => {
  return typeof props.href === "string" && /^https?:\/\//i.test(props.href)
})

const component = computed(() => {
  if (props.to || (props.href && !isExternalHref.value)) {
    return "RouterLink"
  }

  if (props.href && isExternalHref.value) {
    return "a"
  }

  return props.as
})

const linkTarget = computed(() => {
  return props.to || props.href || undefined
})
</script>

<template>
  <component
    :is="component"
    :to="component === 'RouterLink' ? linkTarget : undefined"
    :href="component === 'a' ? href : undefined"
    :target="component === 'a' ? '_blank' : undefined"
    :rel="component === 'a' ? 'noopener noreferrer' : undefined"
    :type="component === 'button' ? type : undefined"
    class="ui-button"
    :class="[
      `ui-button--${variant}`,
      `ui-button--${size}`,
      {
        'ui-button--disabled': disabled
      }
    ]"
    :disabled="component === 'button' ? disabled : undefined"
  >
    <slot />
  </component>
</template>

<style scoped>
.ui-button {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.55rem;
  border: 0;
  border-radius: 999px;
  font-weight: 800;
  line-height: 1;
  text-align: center;
  text-decoration: none;
  transition:
    transform var(--transition-fast),
    box-shadow var(--transition-fast),
    background var(--transition-fast),
    color var(--transition-fast);
}

.ui-button:hover {
  transform: translateY(-1px);
}

.ui-button--sm {
  min-height: 2.3rem;
  padding: 0 0.9rem;
  font-size: 0.82rem;
}

.ui-button--md {
  min-height: 2.8rem;
  padding: 0 1.15rem;
  font-size: 0.92rem;
}

.ui-button--lg {
  min-height: 3.25rem;
  padding: 0 1.35rem;
  font-size: 1rem;
}

.ui-button--primary {
  color: #ffffff;
  background: var(--color-primary);
  box-shadow: 0 12px 28px rgba(15, 76, 129, 0.24);
}

.ui-button--secondary {
  color: #ffffff;
  background: var(--color-secondary);
}

.ui-button--ghost {
  color: var(--color-text);
  background: var(--color-surface-soft);
}

.ui-button--danger {
  color: #ffffff;
  background: var(--color-danger);
}

.ui-button--disabled {
  opacity: 0.58;
  pointer-events: none;
}
</style>
