<template>
  <div class="app-shell">
    <header
      class="app-shell__header"
      :class="{ 'app-shell__header--scrolled': isScrolled }"
    >
      <div class="container app-shell__nav">
        <RouterLink
          class="app-shell__brand"
          to="/"
          aria-label="Ir al inicio"
          @click="closeMobileMenu"
        >
          <span class="app-shell__brand-mark">
            <span>SC</span>
          </span>

          <span class="app-shell__brand-text">
            <small>Seguridad</small>
            <strong>SeguridadCatalogo</strong>
          </span>
        </RouterLink>

        <nav
          id="app-mobile-menu"
          class="app-shell__links"
          :class="{ 'app-shell__links--open': mobileMenuOpen }"
          aria-label="Navegación principal"
        >
          <RouterLink
            v-for="link in publicNavigation"
            :key="link.label"
            class="app-shell__link"
            :class="{ 'app-shell__link--active': isActiveLink(link.href) }"
            :to="link.href"
            @click="closeMobileMenu"
          >
            <span>{{ link.label }}</span>
            <UiIcon class="app-shell__link-icon" name="chevronRight" :size="17" />
          </RouterLink>

          <RouterLink
            class="app-shell__mobile-cta"
            :to="publicNavigationCta.href"
            @click="closeMobileMenu"
          >
            {{ publicNavigationCta.label }}
            <UiIcon name="arrowRight" :size="18" />
          </RouterLink>

          <div class="app-shell__mobile-contact">
            <a
              v-if="publicNavigationContact.whatsapp"
              :href="publicNavigationContact.whatsapp"
              target="_blank"
              rel="noopener noreferrer"
              @click="closeMobileMenu"
            >
              <UiIcon name="whatsapp" :size="18" />
              WhatsApp
            </a>

            <a
              v-if="publicNavigationContact.phone"
              :href="phoneHref"
              @click="closeMobileMenu"
            >
              <UiIcon name="phone" :size="18" />
              {{ publicNavigationContact.phone }}
            </a>
          </div>
        </nav>

        <div class="app-shell__actions">
          <a
            v-if="publicNavigationContact.phone"
            class="app-shell__phone"
            :href="phoneHref"
          >
            <UiIcon name="phone" :size="17" />
            <span>{{ publicNavigationContact.phone }}</span>
          </a>

          <RouterLink
            class="app-shell__cta"
            :to="publicNavigationCta.href"
          >
            {{ publicNavigationCta.label }}
            <UiIcon name="arrowRight" :size="18" />
          </RouterLink>

          <button
            class="app-shell__menu"
            type="button"
            :aria-expanded="mobileMenuOpen"
            aria-controls="app-mobile-menu"
            aria-label="Abrir menú"
            @click="toggleMobileMenu"
          >
            <UiIcon :name="mobileMenuOpen ? 'x' : 'menu'" :size="24" />
          </button>
        </div>
      </div>
    </header>

    <main class="app-shell__main">
      <slot />
    </main>

    <footer class="app-shell__footer">
      <div class="container app-shell__footer-grid">
        <div class="app-shell__footer-brand">
          <span class="app-shell__brand-mark">
            <span>SC</span>
          </span>

          <div>
            <strong>SeguridadCatalogo</strong>
            <p>
              Soluciones de seguridad, videovigilancia, redes y energía solar
              para hogares, negocios e instalaciones profesionales.
            </p>
          </div>
        </div>

        <nav class="app-shell__footer-links" aria-label="Navegación inferior">
          <RouterLink
            v-for="link in publicNavigation"
            :key="link.label"
            :to="link.href"
          >
            {{ link.label }}
          </RouterLink>
        </nav>

        <div class="app-shell__footer-contact">
          <a
            v-if="publicNavigationContact.whatsapp"
            :href="publicNavigationContact.whatsapp"
            target="_blank"
            rel="noopener noreferrer"
          >
            WhatsApp
          </a>

          <a
            v-if="publicNavigationContact.phone"
            :href="phoneHref"
          >
            {{ publicNavigationContact.phone }}
          </a>

          <a
            v-if="publicNavigationContact.email"
            :href="emailHref"
          >
            {{ publicNavigationContact.email }}
          </a>
        </div>
      </div>

      <div class="container app-shell__footer-bottom">
        <span>
          © {{ currentYear }} SeguridadCatalogo. Todos los derechos reservados.
        </span>

        <RouterLink to="/admin/login">
          Administrador
        </RouterLink>
      </div>
    </footer>

    <a
      v-if="publicNavigationContact.whatsapp"
      class="app-shell__whatsapp"
      :href="publicNavigationContact.whatsapp"
      target="_blank"
      rel="noopener noreferrer"
      aria-label="Contactar por WhatsApp"
    >
      <UiIcon name="whatsapp" :size="26" :stroke-width="2.4" />
    </a>
  </div>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, ref, watch } from "vue"
import { useRoute } from "vue-router"

import UiIcon from "@/ui/primitives/UiIcon.vue"
import {
  publicNavigation,
  publicNavigationContact,
  publicNavigationCta
} from "@/app/config/app.routes"

const route = useRoute()

const mobileMenuOpen = ref(false)
const scrollY = ref(0)

const currentYear = new Date().getFullYear()

const isScrolled = computed(() => scrollY.value > 10)

const phoneHref = computed(() => {
  const phone = String(publicNavigationContact.phone || "").replace(/[^\d+]/g, "")

  return phone ? `tel:${phone}` : ""
})

const emailHref = computed(() => {
  return publicNavigationContact.email ? `mailto:${publicNavigationContact.email}` : ""
})

function toggleMobileMenu() {
  mobileMenuOpen.value = !mobileMenuOpen.value
}

function closeMobileMenu() {
  mobileMenuOpen.value = false
}

function isActiveLink(href) {
  if (href === "/") {
    return route.path === "/"
  }

  return route.path.startsWith(href)
}

function handleScroll() {
  scrollY.value = window.scrollY || 0
}

watch(
  () => route.fullPath,
  () => {
    closeMobileMenu()
  }
)

onMounted(() => {
  handleScroll()
  window.addEventListener("scroll", handleScroll, { passive: true })
})

onBeforeUnmount(() => {
  window.removeEventListener("scroll", handleScroll)
})
</script>

<style scoped>
.app-shell {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  background: var(--color-body, #f6f7fb);
  color: var(--color-text, #101828);
}

.app-shell__header {
  position: sticky;
  top: 0;
  z-index: 80;
  border-bottom: 1px solid rgba(234, 236, 240, 0.7);
  background: rgba(255, 255, 255, 0.86);
  backdrop-filter: blur(18px);
  transition:
    box-shadow 0.22s ease,
    background 0.22s ease,
    border-color 0.22s ease;
}

.app-shell__header--scrolled {
  border-color: rgba(208, 213, 221, 0.85);
  background: rgba(255, 255, 255, 0.94);
  box-shadow: 0 18px 45px rgba(16, 24, 40, 0.08);
}

.app-shell__nav {
  min-height: 78px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 24px;
}

.app-shell__brand {
  min-width: 0;
  display: inline-flex;
  align-items: center;
  gap: 12px;
  color: inherit;
  text-decoration: none;
}

.app-shell__brand-mark {
  width: 46px;
  height: 46px;
  flex: 0 0 auto;
  display: grid;
  place-items: center;
  border-radius: 18px;
  color: #ffffff;
  background:
    radial-gradient(circle at 30% 20%, rgba(255, 255, 255, 0.28), transparent 34%),
    linear-gradient(135deg, #b42318 0%, #101828 92%);
  box-shadow: 0 16px 32px rgba(16, 24, 40, 0.18);
}

.app-shell__brand-mark span {
  font-size: 0.86rem;
  font-weight: 900;
  letter-spacing: 0.04em;
}

.app-shell__brand-text {
  display: grid;
  gap: 2px;
  line-height: 1;
}

.app-shell__brand-text small {
  color: var(--color-muted, #667085);
  font-size: 0.72rem;
  font-weight: 800;
  letter-spacing: 0.12em;
  text-transform: uppercase;
}

.app-shell__brand-text strong {
  color: var(--color-text, #101828);
  font-size: 1rem;
  font-weight: 900;
  letter-spacing: -0.02em;
}

.app-shell__links {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 4px;
}

.app-shell__link {
  position: relative;
  min-height: 42px;
  padding: 0 13px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 6px;
  border-radius: 999px;
  color: var(--color-muted, #667085);
  text-decoration: none;
  font-size: 0.92rem;
  font-weight: 800;
  transition:
    color 0.2s ease,
    background 0.2s ease,
    transform 0.2s ease;
}

.app-shell__link:hover,
.app-shell__link--active {
  color: var(--color-text, #101828);
  background: var(--color-primary-soft, #f2f4f7);
}

.app-shell__link:hover {
  transform: translateY(-1px);
}

.app-shell__link-icon {
  display: none;
}

.app-shell__actions {
  display: inline-flex;
  align-items: center;
  gap: 10px;
}

.app-shell__phone,
.app-shell__cta,
.app-shell__mobile-cta {
  min-height: 44px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  border-radius: 999px;
  text-decoration: none;
  font-size: 0.9rem;
  font-weight: 900;
  white-space: nowrap;
}

.app-shell__phone {
  padding: 0 14px;
  color: var(--color-text, #101828);
  background: #ffffff;
  border: 1px solid var(--color-border, #eaecf0);
}

.app-shell__cta {
  padding: 0 18px;
  color: #ffffff;
  background: var(--color-primary, #101828);
  box-shadow: 0 14px 28px rgba(16, 24, 40, 0.18);
}

.app-shell__mobile-cta {
  display: none;
}

.app-shell__menu {
  width: 46px;
  height: 46px;
  display: none;
  place-items: center;
  border: 1px solid var(--color-border, #eaecf0);
  border-radius: 16px;
  color: var(--color-text, #101828);
  background: #ffffff;
  cursor: pointer;
}

.app-shell__main {
  flex: 1 0 auto;
  min-height: 70vh;
}

.app-shell__footer {
  padding: 58px 0 24px;
  color: #ffffff;
  background:
    radial-gradient(circle at top right, rgba(180, 35, 24, 0.28), transparent 32%),
    #101828;
}

.app-shell__footer-grid {
  display: grid;
  grid-template-columns: minmax(0, 1.35fr) 0.7fr 0.9fr;
  gap: 32px;
  align-items: start;
}

.app-shell__footer-brand {
  display: flex;
  gap: 14px;
  align-items: flex-start;
}

.app-shell__footer-brand strong {
  display: block;
  margin-bottom: 8px;
  color: #ffffff;
  font-size: 1.14rem;
  font-weight: 900;
}

.app-shell__footer-brand p {
  max-width: 520px;
  margin: 0;
  color: rgba(255, 255, 255, 0.68);
  line-height: 1.7;
}

.app-shell__footer-links,
.app-shell__footer-contact {
  display: grid;
  gap: 10px;
}

.app-shell__footer-links a,
.app-shell__footer-contact a {
  width: fit-content;
  color: rgba(255, 255, 255, 0.72);
  text-decoration: none;
  font-size: 0.94rem;
  font-weight: 700;
  transition: color 0.2s ease;
}

.app-shell__footer-links a:hover,
.app-shell__footer-contact a:hover {
  color: #ffffff;
}

.app-shell__footer-bottom {
  margin-top: 36px;
  padding-top: 22px;
  display: flex;
  justify-content: space-between;
  gap: 16px;
  border-top: 1px solid rgba(255, 255, 255, 0.12);
  color: rgba(255, 255, 255, 0.58);
  font-size: 0.88rem;
}

.app-shell__footer-bottom a {
  color: rgba(255, 255, 255, 0.7);
  text-decoration: none;
}

.app-shell__whatsapp {
  position: fixed;
  right: 22px;
  bottom: 22px;
  z-index: 85;
  width: 58px;
  height: 58px;
  display: grid;
  place-items: center;
  border-radius: 999px;
  color: #ffffff;
  background: #25d366;
  box-shadow: 0 18px 44px rgba(37, 211, 102, 0.34);
  transition:
    transform 0.2s ease,
    box-shadow 0.2s ease;
}

.app-shell__whatsapp:hover {
  transform: translateY(-3px) scale(1.02);
  box-shadow: 0 22px 52px rgba(37, 211, 102, 0.42);
}

.app-shell__mobile-contact {
  display: none;
}

@media (max-width: 1080px) {
  .app-shell__phone {
    display: none;
  }
}

@media (max-width: 920px) {
  .app-shell__nav {
    min-height: 72px;
  }

  .app-shell__links {
    position: fixed;
    top: 82px;
    left: 16px;
    right: 16px;
    z-index: 90;
    padding: 14px;
    display: grid;
    gap: 8px;
    border: 1px solid rgba(234, 236, 240, 0.96);
    border-radius: 24px;
    background: rgba(255, 255, 255, 0.98);
    box-shadow: 0 28px 68px rgba(16, 24, 40, 0.16);
    transform: translateY(-14px);
    opacity: 0;
    pointer-events: none;
    visibility: hidden;
    transition:
      opacity 0.22s ease,
      transform 0.22s ease,
      visibility 0.22s ease;
  }

  .app-shell__links--open {
    transform: translateY(0);
    opacity: 1;
    pointer-events: auto;
    visibility: visible;
  }

  .app-shell__link {
    min-height: 48px;
    padding: 0 14px;
    justify-content: space-between;
    border-radius: 16px;
    color: var(--color-text, #101828);
    background: var(--color-primary-soft, #f2f4f7);
  }

  .app-shell__link-icon {
    display: block;
  }

  .app-shell__cta {
    display: none;
  }

  .app-shell__mobile-cta {
    min-height: 50px;
    margin-top: 4px;
    display: inline-flex;
    color: #ffffff;
    background: var(--color-primary, #101828);
  }

  .app-shell__mobile-contact {
    margin-top: 6px;
    padding-top: 10px;
    display: grid;
    gap: 8px;
    border-top: 1px solid var(--color-border, #eaecf0);
  }

  .app-shell__mobile-contact a {
    min-height: 42px;
    display: inline-flex;
    align-items: center;
    gap: 9px;
    color: var(--color-muted, #667085);
    text-decoration: none;
    font-weight: 800;
  }

  .app-shell__menu {
    display: grid;
  }

  .app-shell__footer-grid {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 640px) {
  .app-shell__brand-text small {
    display: none;
  }

  .app-shell__brand-text strong {
    font-size: 0.94rem;
  }

  .app-shell__brand-mark {
    width: 42px;
    height: 42px;
    border-radius: 15px;
  }

  .app-shell__footer-bottom {
    flex-direction: column;
  }

  .app-shell__whatsapp {
    right: 16px;
    bottom: 16px;
    width: 54px;
    height: 54px;
  }
}
</style>
