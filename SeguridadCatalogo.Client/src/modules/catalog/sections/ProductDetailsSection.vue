<template>
  <section ref="scope" class="product-details">
    <div class="container">
      <article class="product-details__accordion" data-reveal>
        <div
          v-for="(section, index) in visibleSections"
          :key="section.key"
          class="product-details__item"
          :class="{ 'product-details__item--open': activeIndex === index }"
        >
          <button
            type="button"
            class="product-details__trigger"
            @click="toggle(index)"
          >
            <span class="product-details__icon">
              <UiIcon :name="getSectionIcon(section)" :size="22" />
            </span>

            <strong>{{ section.title }}</strong>

            <span class="product-details__chevron">
              <UiIcon
                :name="activeIndex === index ? 'chevronDown' : 'chevronRight'"
                :size="22"
              />
            </span>
          </button>

          <Transition name="product-details-panel">
            <div
              v-if="activeIndex === index"
              class="product-details__panel"
            >
              <template v-if="section.type === 'rich_text'">
                <div class="product-details__text">
                  <p
                    v-for="paragraph in getRichText(section)"
                    :key="paragraph"
                  >
                    {{ paragraph }}
                  </p>
                </div>
              </template>

              <template v-else-if="section.type === 'bullet_list'">
                <ul
                  v-if="getListItems(section).length"
                  class="product-details__list"
                >
                  <li
                    v-for="item in getListItems(section)"
                    :key="item"
                  >
                    {{ item }}
                  </li>
                </ul>

                <p v-else class="product-details__empty">
                  Información no disponible.
                </p>
              </template>

              <template v-else-if="section.type === 'documents'">
                <div
                  v-if="getResourceItems(section).length"
                  class="product-details__resources"
                >
                  <a
                    v-for="item in getResourceItems(section)"
                    :key="item.url"
                    :href="item.url"
                    target="_blank"
                    rel="noopener noreferrer"
                    class="product-details__resource"
                  >
                    <span class="product-details__resource-icon">
                      <UiIcon name="fileBox" :size="20" />
                    </span>

                    <span>
                      <strong>{{ cleanResourceTitle(item.title) }}</strong>
                      <small>{{ getResourceTypeLabel(item.type) }}</small>
                    </span>

                    <UiIcon name="arrowRight" :size="18" />
                  </a>
                </div>

                <p v-else class="product-details__empty">
                  Documentos no disponibles.
                </p>
              </template>

              <template v-else-if="section.type === 'videos'">
                <div
                  v-if="getResourceItems(section).length"
                  class="product-details__resources"
                >
                  <a
                    v-for="item in getResourceItems(section)"
                    :key="item.url"
                    :href="item.url"
                    target="_blank"
                    rel="noopener noreferrer"
                    class="product-details__resource"
                  >
                    <span class="product-details__resource-icon">
                      <UiIcon name="play" :size="20" />
                    </span>

                    <span>
                      <strong>{{ item.title || "Video" }}</strong>
                      <small>Recurso multimedia</small>
                    </span>

                    <UiIcon name="arrowRight" :size="18" />
                  </a>
                </div>

                <p v-else class="product-details__empty">
                  Videos no disponibles.
                </p>
              </template>

              <template v-else-if="section.type === 'faq_list'">
                <div
                  v-if="getFaqItems(section).length"
                  class="product-details__faq"
                >
                  <article
                    v-for="item in getFaqItems(section)"
                    :key="item.question"
                    class="product-details__faq-item"
                  >
                    <strong>{{ item.question }}</strong>
                    <p>{{ item.answer }}</p>
                  </article>
                </div>

                <p v-else class="product-details__empty">
                  Preguntas frecuentes no disponibles.
                </p>
              </template>

              <template v-else>
                <div class="product-details__text">
                  <p
                    v-for="paragraph in getFallbackText(section)"
                    :key="paragraph"
                  >
                    {{ paragraph }}
                  </p>
                </div>
              </template>
            </div>
          </Transition>
        </div>
      </article>
    </div>
  </section>
</template>

<script setup>
import { computed, ref, watch } from "vue"

import { useCatalogReveal } from "@/modules/catalog/composables/useCatalogReveal"

import UiIcon from "@/ui/primitives/UiIcon.vue"

const props = defineProps({
  product: {
    type: Object,
    required: true
  }
})

const { scope } = useCatalogReveal({
  stagger: 80
})

const activeIndex = ref(0)

const sectionIconMap = {
  general_info: "file",
  main_features: "check",
  technical_specs: "settings",
  includes: "package",
  documents: "fileBox",
  videos: "play",
  faq: "help"
}

const visibleSections = computed(() => {
  const sections = Array.isArray(props.product.detailSections)
    ? props.product.detailSections
    : []

  return sections.filter((section) => {
    if (!section?.key || !section?.title) {
      return false
    }

    if (section.type === "rich_text") {
      return getRichText(section).length > 0
    }

    if (section.type === "bullet_list") {
      return getListItems(section).length > 0
    }

    if (section.type === "documents" || section.type === "videos") {
      return getResourceItems(section).length > 0
    }

    if (section.type === "faq_list") {
      return getFaqItems(section).length > 0
    }

    return getFallbackText(section).length > 0
  })
})

function toggle(index) {
  activeIndex.value = activeIndex.value === index ? -1 : index
}

function getSectionIcon(section) {
  return sectionIconMap[section.key] || "file"
}

function getRichText(section) {
  const content = section?.payload?.content

  if (Array.isArray(content)) {
    return content
      .map((item) => String(item || "").trim())
      .filter(Boolean)
  }

  const text = section?.payload?.text

  if (!text) {
    return []
  }

  return String(text)
    .split("\n")
    .map((item) => item.trim())
    .filter(Boolean)
}

function getListItems(section) {
  const items = section?.payload?.items

  if (Array.isArray(items)) {
    return items
      .map((item) => String(item || "").trim())
      .filter(Boolean)
  }

  const text = section?.payload?.text

  if (!text) {
    return []
  }

  return String(text)
    .split("\n")
    .map((item) => item.trim())
    .filter(Boolean)
}

function getResourceItems(section) {
  const items = section?.payload?.items

  if (!Array.isArray(items)) {
    return []
  }

  return items.filter((item) => item?.url)
}

function getFaqItems(section) {
  const items = section?.payload?.items

  if (!Array.isArray(items)) {
    return []
  }

  return items.filter((item) => item?.question && item?.answer)
}

function getFallbackText(section) {
  const text = section?.payload?.text

  if (!text) {
    return []
  }

  return String(text)
    .split("\n")
    .map((item) => item.trim())
    .filter(Boolean)
}

function cleanResourceTitle(title = "") {
  return String(title)
    .replace(/\.(pdf|png|jpg|jpeg|webp)$/i, "")
    .replace(/-/g, " ")
    .trim()
}

function getResourceTypeLabel(type = "") {
  const labels = {
    document: "Documento",
    datasheet_es: "Ficha técnica en español",
    datasheet_en: "Ficha técnica en inglés",
    manual_es: "Manual en español",
    manual_en: "Manual en inglés"
  }

  return labels[type] || "Documento técnico"
}

watch(
  () => props.product.slug,
  () => {
    activeIndex.value = 0
  }
)
</script>

<style scoped>
.product-details {
  padding: 0 0 2.2rem;
}

.product-details [data-reveal] {
  opacity: 0;
  transform: translateY(18px);
  transition:
    opacity 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1)),
    transform 620ms var(--motion-ease-out, cubic-bezier(0.22, 1, 0.36, 1));
}

.product-details [data-reveal].is-visible {
  opacity: 1;
  transform: translateY(0);
}

.product-details__accordion {
  overflow: hidden;
  border: 1px solid var(--color-border-soft);
  border-radius: 18px;
  background: var(--color-card);
  box-shadow: var(--shadow-sm);
}

.product-details__item {
  border-bottom: 1px solid var(--color-border-soft);
}

.product-details__item:last-child {
  border-bottom: 0;
}

.product-details__trigger {
  width: 100%;
  min-height: 58px;
  padding: 0.85rem 1.2rem;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr) auto;
  gap: 1rem;
  align-items: center;
  border: 0;
  background: transparent;
  color: var(--color-dark);
  text-align: left;
  transition:
    background var(--transition-base),
    color var(--transition-base);
}

.product-details__trigger:hover {
  background: var(--color-primary-subtle);
}

.product-details__icon {
  width: 40px;
  height: 40px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 11px;
  background: var(--color-primary-soft);
  color: var(--color-primary);
  transition:
    transform var(--transition-base),
    background var(--transition-base),
    color var(--transition-base);
}

.product-details__item--open .product-details__icon {
  transform: scale(1.04);
  background: var(--color-primary);
  color: #ffffff;
}

.product-details__trigger strong {
  min-width: 0;
  color: var(--color-dark);
  font-size: 0.96rem;
  font-weight: 950;
  line-height: 1.25;
}

.product-details__chevron {
  display: inline-flex;
  color: var(--color-dark);
  transition: transform var(--transition-base);
}

.product-details__item--open .product-details__chevron {
  transform: rotate(0deg);
}

.product-details__panel {
  padding: 0 1.2rem 1.25rem 5rem;
}

.product-details-panel-enter-active,
.product-details-panel-leave-active {
  overflow: hidden;
  transition:
    opacity 220ms ease,
    transform 220ms ease;
}

.product-details-panel-enter-from,
.product-details-panel-leave-to {
  opacity: 0;
  transform: translateY(-6px);
}

.product-details__text {
  max-width: 860px;
  display: grid;
  gap: 0.75rem;
}

.product-details__text p {
  margin: 0;
  color: var(--color-text);
  font-size: 0.93rem;
  line-height: 1.68;
}

.product-details__list {
  max-width: 900px;
  display: grid;
  gap: 0.55rem;
  margin: 0;
  padding: 0;
  list-style: none;
}

.product-details__list li {
  position: relative;
  padding-left: 1.45rem;
  color: var(--color-text);
  font-size: 0.93rem;
  line-height: 1.58;
}

.product-details__list li::before {
  content: "";
  position: absolute;
  left: 0;
  top: 0.55rem;
  width: 7px;
  height: 7px;
  border-radius: 50%;
  background: var(--color-primary);
  box-shadow: 0 0 0 4px var(--color-primary-soft);
}

.product-details__resources {
  max-width: 900px;
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 0.75rem;
}

.product-details__resource {
  min-width: 0;
  min-height: 72px;
  padding: 0.85rem;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr) auto;
  gap: 0.8rem;
  align-items: center;
  border: 1px solid var(--color-border-soft);
  border-radius: 14px;
  background: var(--color-surface);
  color: var(--color-dark);
  transition:
    transform var(--transition-base),
    border-color var(--transition-base),
    background var(--transition-base),
    box-shadow var(--transition-base);
}

.product-details__resource:hover {
  transform: translateY(-2px);
  border-color: var(--color-primary-border);
  background: #ffffff;
  box-shadow: var(--shadow-xs);
}

.product-details__resource-icon {
  width: 42px;
  height: 42px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 12px;
  background: var(--color-primary-soft);
  color: var(--color-primary);
}

.product-details__resource strong {
  display: -webkit-box;
  overflow: hidden;
  color: var(--color-dark);
  font-size: 0.86rem;
  font-weight: 950;
  line-height: 1.25;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
}

.product-details__resource small {
  display: block;
  margin-top: 0.25rem;
  color: var(--color-text-muted);
  font-size: 0.76rem;
  font-weight: 800;
}

.product-details__faq {
  max-width: 860px;
  display: grid;
  gap: 0.75rem;
}

.product-details__faq-item {
  padding: 0.9rem 1rem;
  border: 1px solid var(--color-border-soft);
  border-radius: 14px;
  background: var(--color-surface);
}

.product-details__faq-item strong {
  display: block;
  color: var(--color-dark);
  font-size: 0.92rem;
  font-weight: 950;
  line-height: 1.35;
}

.product-details__faq-item p {
  margin: 0.4rem 0 0;
  color: var(--color-text-muted);
  font-size: 0.88rem;
  line-height: 1.55;
}

.product-details__empty {
  margin: 0;
  color: var(--color-text-soft);
  font-size: 0.9rem;
  font-style: italic;
}

@media (max-width: 767px) {
  .product-details {
    padding: 0.8rem 0 2rem;
  }

  .product-details .container {
    width: min(100% - 2rem, var(--container-max-width));
  }

  .product-details__accordion {
    border-radius: 18px;
  }

  .product-details__trigger {
    min-height: 54px;
    padding: 0.7rem 0.9rem;
    gap: 0.75rem;
  }

  .product-details__trigger:hover {
    background: transparent;
  }

  .product-details__icon {
    width: 36px;
    height: 36px;
  }

  .product-details__trigger strong {
    font-size: 0.9rem;
  }

  .product-details__panel {
    padding: 0 0.9rem 1.05rem 4rem;
  }

  .product-details__text p,
  .product-details__list li {
    font-size: 0.88rem;
  }

  .product-details__resources {
    grid-template-columns: 1fr;
  }

  .product-details__resource {
    min-height: 68px;
  }
}

@media (max-width: 420px) {
  .product-details__panel {
    padding-left: 0.9rem;
  }

  .product-details__trigger {
    grid-template-columns: auto minmax(0, 1fr) auto;
  }
}

@media (prefers-reduced-motion: reduce) {
  .product-details [data-reveal],
  .product-details__trigger,
  .product-details__resource,
  .product-details__icon,
  .product-details__chevron,
  .product-details-panel-enter-active,
  .product-details-panel-leave-active {
    opacity: 1;
    transform: none;
    transition: none;
  }
}
</style>