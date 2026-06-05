<template>
  <article class="contact-form-card">
    <header class="contact-form-card__header">
      <h2>Envíanos un mensaje</h2>

      <p>
        Completa el formulario y uno de nuestros especialistas se pondrá en
        contacto contigo.
      </p>
    </header>

    <form class="contact-form-card__form" @submit.prevent="submitForm">
      <div class="contact-form-card__row">
        <label class="contact-form-card__field">
          <span class="contact-form-card__icon">
            <UiIcon name="user" :size="21" />
          </span>

          <input
            v-model.trim="form.name"
            type="text"
            name="name"
            placeholder="Nombre completo"
            autocomplete="name"
          />
        </label>

        <label class="contact-form-card__field">
          <span class="contact-form-card__icon">
            <UiIcon name="mail" :size="21" />
          </span>

          <input
            v-model.trim="form.email"
            type="email"
            name="email"
            placeholder="Correo electrónico"
            autocomplete="email"
          />
        </label>
      </div>

      <p v-if="form.errors.name" class="contact-form-card__error">
        {{ form.errors.name }}
      </p>

      <p v-if="form.errors.email" class="contact-form-card__error">
        {{ form.errors.email }}
      </p>

      <label class="contact-form-card__field">
        <span class="contact-form-card__icon">
          <UiIcon name="phone" :size="21" />
        </span>

        <input
          v-model.trim="form.phone"
          type="tel"
          name="phone"
          placeholder="Teléfono / WhatsApp"
          autocomplete="tel"
        />
      </label>

      <p v-if="form.errors.phone" class="contact-form-card__error">
        {{ form.errors.phone }}
      </p>

      <div class="contact-form-card__dropdown">
        <button
          class="contact-form-card__dropdown-trigger"
          type="button"
          @click="isTypeOpen = !isTypeOpen"
        >
          <span class="contact-form-card__dropdown-icon">
            <UiIcon name="message" :size="21" />
          </span>

          <span
            class="contact-form-card__dropdown-label"
            :class="{ 'is-placeholder': !selectedTypeLabel }"
          >
            {{ selectedTypeLabel || "Selecciona el tipo de solicitud" }}
          </span>

          <UiIcon
            name="chevronDown"
            :size="22"
            class="contact-form-card__dropdown-arrow"
            :class="{ 'is-open': isTypeOpen }"
          />
        </button>

        <transition name="contact-options">
          <div
            v-if="isTypeOpen"
            class="contact-form-card__options"
          >
            <button
              v-for="option in normalizedContactOptions"
              :key="option.value"
              type="button"
              class="contact-form-card__option"
              :class="{ 'is-active': form.type === option.value }"
              @click="selectType(option)"
            >
              <span>
                <strong>{{ option.label }}</strong>
                <small>{{ option.helper }}</small>
              </span>

              <UiIcon
                v-if="form.type === option.value"
                name="check"
                :size="18"
              />
            </button>
          </div>
        </transition>
      </div>

      <p v-if="form.errors.type" class="contact-form-card__error">
        {{ form.errors.type }}
      </p>

      <label class="contact-form-card__textarea">
        <textarea
          v-model.trim="form.message"
          name="message"
          rows="5"
          placeholder="Cuéntanos cómo podemos ayudarte..."
        ></textarea>
      </label>

      <p v-if="form.errors.message" class="contact-form-card__error">
        {{ form.errors.message }}
      </p>

      <button
        class="contact-form-card__button"
        type="submit"
        :disabled="form.processing"
      >
        <template v-if="form.processing">
          Enviando...
        </template>

        <template v-else>
          Enviar mensaje
          <UiIcon name="arrowRight" :size="19" />
        </template>
      </button>

      <p class="contact-form-card__secure">
        <UiIcon name="shield" :size="17" />
        Tu información está protegida
      </p>
    </form>

    <UiFeedbackModal
      :open="modal.open"
      :type="modal.type"
      :eyebrow="modal.eyebrow"
      :title="modal.title"
      :message="modal.message"
      :items="modal.items"
      :button-text="modal.buttonText"
      @close="closeModal"
    />
  </article>
</template>

<script setup>
import { computed, reactive, ref } from "vue"
import { useForm } from "@inertiajs/vue3"

import UiIcon from "@/ui/primitives/UiIcon.vue"
import UiFeedbackModal from "@/ui/feedback/UiFeedbackModal.vue"
import { contactOptions } from "@/modules/contact/data/contact.static"

const isTypeOpen = ref(false)

const form = useForm({
  name: "",
  email: "",
  phone: "",
  type: "",
  message: ""
})

const modal = reactive({
  open: false,
  type: "success",
  eyebrow: "",
  title: "",
  message: "",
  items: [],
  buttonText: "Entendido"
})

const normalizedContactOptions = computed(() => {
  return contactOptions
    .filter((option) => option.value !== "")
    .map((option) => ({
      ...option,
      helper: getOptionHelper(option.value)
    }))
})

const selectedTypeLabel = computed(() => {
  return normalizedContactOptions.value.find((option) => option.value === form.type)?.label || ""
})

function getOptionHelper(value) {
  const helpers = {
    seguridad: "Cámaras, alarmas, control de acceso o vigilancia.",
    "energia-solar": "Soluciones solares, ahorro energético o instalación.",
    instalacion: "Instalación, cableado, configuración o montaje.",
    soporte: "Soporte técnico, revisión o mantenimiento.",
    proyecto: "Proyecto empresarial o solución completa.",
    general: "Dudas generales, atención o información comercial."
  }

  return helpers[value] || "Cuéntanos el motivo de tu solicitud."
}

function selectType(option) {
  form.type = option.value
  isTypeOpen.value = false
}

function openModal(payload) {
  Object.assign(modal, {
    open: true,
    type: payload.type || "success",
    eyebrow: payload.eyebrow || "",
    title: payload.title || "",
    message: payload.message || "",
    items: payload.items || [],
    buttonText: payload.buttonText || "Entendido"
  })
}

function closeModal() {
  modal.open = false
}

function validateBeforeSubmit() {
  const missing = []

  if (!form.name) {
    missing.push("Nombre completo")
  }

  if (!form.email) {
    missing.push("Correo electrónico")
  }

  if (form.email && !isValidEmail(form.email)) {
    missing.push("Correo electrónico válido")
  }

  if (!form.phone) {
    missing.push("Teléfono / WhatsApp")
  }

  if (form.phone && onlyDigits(form.phone).length < 10) {
    missing.push("Teléfono con al menos 10 dígitos")
  }

  if (!form.type) {
    missing.push("Tipo de solicitud")
  }

  if (!form.message) {
    missing.push("Mensaje")
  }

  if (form.message && form.message.length < 10) {
    missing.push("Mensaje con más detalle")
  }

  if (missing.length) {
    openModal({
      type: "warning",
      eyebrow: "Datos incompletos",
      title: "Falta información para enviar tu mensaje",
      message: "Completa los siguientes datos para que podamos registrar tu petición y responderte correctamente.",
      items: missing,
      buttonText: "Completar datos"
    })

    return false
  }

  return true
}

function isValidEmail(value) {
  return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)
}

function onlyDigits(value) {
  return String(value || "").replace(/\D/g, "")
}

function submitForm() {
  if (form.processing) return

  if (!validateBeforeSubmit()) {
    return
  }

  form.post("/contacto", {
    preserveScroll: true,
    onSuccess: () => {
      form.reset()

      openModal({
        type: "success",
        eyebrow: "Mensaje enviado",
        title: "Tu petición fue registrada correctamente",
        message: "Nuestro equipo revisará tu mensaje y podrá contactarte por correo o teléfono.",
        buttonText: "Perfecto"
      })
    },
    onError: () => {
      openModal({
        type: "error",
        eyebrow: "No se pudo enviar",
        title: "Revisa los datos del formulario",
        message: "Hay información incompleta o inválida. Corrige los campos marcados e intenta nuevamente.",
        items: Object.values(form.errors || {}).filter(Boolean),
        buttonText: "Revisar"
      })
    }
  })
}
</script>

<style scoped>
.contact-form-card {
  width: 100%;
  padding: clamp(1.35rem, 3vw, 2.3rem);
  border: 1px solid var(--color-border-soft);
  border-radius: 26px;
  background:
    radial-gradient(circle at top right, var(--color-primary-subtle), transparent 34%),
    rgba(255, 255, 255, 0.98);
  box-shadow: var(--shadow-lg);
}

.contact-form-card__header h2 {
  margin: 0;
  color: var(--color-dark);
  font-size: clamp(1.45rem, 2.4vw, 2rem);
  line-height: 1.1;
  letter-spacing: -0.045em;
}

.contact-form-card__header p {
  max-width: 520px;
  margin: 0.75rem 0 0;
  color: var(--color-text-muted);
  font-size: 0.98rem;
  line-height: 1.55;
}

.contact-form-card__form {
  display: grid;
  gap: 0.95rem;
  margin-top: 1.65rem;
}

.contact-form-card__row {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 0.95rem;
}

.contact-form-card__error {
  margin: -0.45rem 0 0;
  color: #c0392b;
  font-size: 0.8rem;
  font-weight: 800;
}

.contact-form-card__field {
  min-height: 54px;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr);
  align-items: center;
  gap: 0.65rem;
  padding: 0 0.95rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 15px;
  background: #ffffff;
  color: var(--color-dark);
  transition:
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.contact-form-card__field:focus-within,
.contact-form-card__textarea:focus-within,
.contact-form-card__dropdown:focus-within {
  border-color: var(--color-primary);
  box-shadow: 0 0 0 4px var(--color-primary-subtle);
}

.contact-form-card__icon {
  display: inline-flex;
  color: var(--color-primary);
}

.contact-form-card input,
.contact-form-card textarea {
  width: 100%;
  min-width: 0;
  border: 0;
  outline: 0;
  background: transparent;
  color: var(--color-dark);
  font: inherit;
}

.contact-form-card__dropdown {
  position: relative;
  border: 1px solid var(--color-border-soft);
  border-radius: 15px;
  background: #ffffff;
  transition:
    border-color var(--transition-base),
    box-shadow var(--transition-base);
}

.contact-form-card__dropdown-trigger {
  width: 100%;
  min-height: 56px;
  padding: 0 0.95rem;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr) auto;
  gap: 0.65rem;
  align-items: center;
  border: 0;
  background: transparent;
  color: var(--color-dark);
  font: inherit;
  text-align: left;
  cursor: pointer;
}

.contact-form-card__dropdown-icon,
.contact-form-card__dropdown-arrow {
  display: inline-flex;
  color: var(--color-primary);
}

.contact-form-card__dropdown-arrow {
  transition: transform var(--transition-base);
}

.contact-form-card__dropdown-arrow.is-open {
  transform: rotate(180deg);
}

.contact-form-card__dropdown-label {
  min-width: 0;
  overflow: hidden;
  color: var(--color-dark);
  font-weight: 850;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.contact-form-card__dropdown-label.is-placeholder {
  color: var(--color-text-muted);
  font-weight: 500;
}

.contact-form-card__options {
  position: absolute;
  top: calc(100% + 0.55rem);
  left: 0;
  right: 0;
  z-index: 30;
  max-height: 320px;
  overflow-y: auto;
  padding: 0.55rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 18px;
  background: #ffffff;
  box-shadow: 0 22px 54px rgba(7, 27, 47, 0.14);
}

.contact-form-card__option {
  width: 100%;
  padding: 0.82rem 0.9rem;
  display: grid;
  grid-template-columns: minmax(0, 1fr) auto;
  gap: 0.7rem;
  align-items: center;
  border: 0;
  border-radius: 14px;
  background: transparent;
  color: var(--color-dark);
  text-align: left;
  cursor: pointer;
  transition:
    background var(--transition-base),
    color var(--transition-base);
}

.contact-form-card__option:hover,
.contact-form-card__option.is-active {
  background: var(--color-primary-subtle);
}

.contact-form-card__option strong {
  display: block;
  color: var(--color-dark);
  font-size: 0.9rem;
}

.contact-form-card__option small {
  display: block;
  margin-top: 0.22rem;
  color: var(--color-text-muted);
  font-size: 0.76rem;
  line-height: 1.35;
}

.contact-form-card__option svg {
  color: var(--color-primary);
}

.contact-form-card__textarea {
  display: block;
  min-height: 136px;
  padding: 0.95rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 15px;
  background: #ffffff;
}

.contact-form-card textarea {
  resize: vertical;
}

.contact-form-card__button {
  min-height: 54px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.55rem;
  border: 0;
  border-radius: 15px;
  background: var(--color-primary);
  color: #ffffff;
  font-size: 0.95rem;
  font-weight: 950;
  cursor: pointer;
  box-shadow: var(--shadow-blue);
  transition:
    transform var(--transition-base),
    box-shadow var(--transition-base),
    opacity var(--transition-base);
}

.contact-form-card__button:hover {
  transform: translateY(-2px);
  box-shadow: var(--shadow-blue-lg);
}

.contact-form-card__button:disabled {
  opacity: 0.62;
  cursor: not-allowed;
  transform: none;
}

.contact-form-card__secure {
  margin: 0;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.45rem;
  color: var(--color-text-muted);
  font-size: 0.82rem;
  font-weight: 800;
}

.contact-form-card__secure svg {
  color: var(--color-primary);
}

.contact-options-enter-active,
.contact-options-leave-active {
  transition: 160ms ease;
}

.contact-options-enter-from,
.contact-options-leave-to {
  opacity: 0;
  transform: translateY(-6px);
}

@media (max-width: 640px) {
  .contact-form-card {
    border-radius: 22px;
  }

  .contact-form-card__row {
    grid-template-columns: 1fr;
  }

  .contact-form-card__options {
    position: relative;
    top: auto;
    margin: 0 0.55rem 0.55rem;
    box-shadow: none;
  }
}
</style>