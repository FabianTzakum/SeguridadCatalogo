<script setup>
defineProps({
  id: {
    type: String,
    default: null
  },

  label: {
    type: String,
    default: null
  },

  modelValue: {
    type: [String, Number],
    default: ""
  },

  type: {
    type: String,
    default: "text"
  },

  placeholder: {
    type: String,
    default: ""
  },

  error: {
    type: String,
    default: null
  },

  help: {
    type: String,
    default: null
  }
})

defineEmits(["update:modelValue"])
</script>

<template>
  <label class="ui-input">
    <span
      v-if="label"
      class="ui-input__label"
    >
      {{ label }}
    </span>

    <input
      :id="id"
      class="ui-input__control"
      :class="{ 'ui-input__control--error': error }"
      :type="type"
      :value="modelValue"
      :placeholder="placeholder"
      @input="$emit('update:modelValue', $event.target.value)"
    >

    <span
      v-if="error"
      class="ui-input__error"
    >
      {{ error }}
    </span>

    <span
      v-else-if="help"
      class="ui-input__help"
    >
      {{ help }}
    </span>
  </label>
</template>

<style scoped>
.ui-input {
  display: grid;
  gap: 0.45rem;
}

.ui-input__label {
  font-size: 0.88rem;
  font-weight: 800;
  color: var(--color-text);
}

.ui-input__control {
  width: 100%;
  min-height: 2.9rem;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-md);
  padding: 0 0.9rem;
  color: var(--color-text);
  background: var(--color-surface);
  outline: none;
  transition:
    border-color var(--transition-fast),
    box-shadow var(--transition-fast);
}

.ui-input__control:focus {
  border-color: var(--color-primary);
  box-shadow: 0 0 0 4px rgba(15, 76, 129, 0.12);
}

.ui-input__control--error {
  border-color: var(--color-danger);
}

.ui-input__error {
  font-size: 0.8rem;
  font-weight: 700;
  color: var(--color-danger);
}

.ui-input__help {
  font-size: 0.8rem;
  color: var(--color-text-soft);
}
</style>