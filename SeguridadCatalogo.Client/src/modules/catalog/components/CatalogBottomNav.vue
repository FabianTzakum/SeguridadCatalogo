<template>
  <nav class="catalog-bottom-nav" aria-label="Navegación móvil">
    <a href="/">
      <UiIcon name="home" :size="22" />
      <span>Inicio</span>
    </a>

    <a class="catalog-bottom-nav__active" href="/catalogo">
      <UiIcon name="grid" :size="22" />
      <span>Productos</span>
    </a>

    <a href="/#servicios">
      <UiIcon name="wrench" :size="22" />
      <span>Servicios</span>
    </a>

    <a href="#contacto">
      <UiIcon name="file" :size="22" />
      <span>Cotizar</span>
    </a>

    <a href="#contacto">
      <UiIcon name="phone" :size="22" />
      <span>Contacto</span>
    </a>
  </nav>
</template>

<script setup>
import UiIcon from "@/ui/primitives/UiIcon.vue"
</script>

<style scoped>
.catalog-bottom-nav {
  display: none;
}

@media (max-width: 767px) {
  .catalog-bottom-nav {
    position: fixed;
    left: 0.8rem;
    right: 0.8rem;
    bottom: 0.7rem;
    z-index: 65;
    min-height: 68px;
    padding: 0.45rem 0.4rem;
    display: grid;
    grid-template-columns: repeat(5, minmax(0, 1fr));
    border: 1px solid var(--color-border-soft);
    border-radius: 18px;
    background: rgba(255, 255, 255, 0.96);
    box-shadow: var(--shadow-md);
    backdrop-filter: blur(14px);
  }

  .catalog-bottom-nav a {
    display: grid;
    justify-items: center;
    align-content: center;
    gap: 0.2rem;
    color: var(--color-text-muted);
    font-size: 0.68rem;
    font-weight: 700;
  }

  .catalog-bottom-nav__active {
    color: var(--color-primary) !important;
  }
}
</style>